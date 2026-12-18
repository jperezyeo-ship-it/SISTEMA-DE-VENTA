using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace SISTEMA_DE_VENTA
{
    [Serializable]
    public class AppUser
    {
        public string Username { get; set; }
        public string DisplayName { get; set; }
        public string Role { get; set; }
        public string PasswordHash { get; set; }
    }

    [Serializable]
    public class Product
    {
        public string Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string SupplierId { get; set; }
        public decimal Cost { get; set; }
        public decimal Price { get; set; }
        public decimal Stock { get; set; }
        public decimal MinimumStock { get; set; }
    }

    [Serializable]
    public class Supplier
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
    }

    [Serializable]
    public class SaleLine
    {
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Total { get { return Quantity * UnitPrice; } }
    }

    [Serializable]
    public class Sale
    {
        public string Id { get; set; }
        public string ShiftId { get; set; }
        public string Username { get; set; }
        public DateTime Date { get; set; }
        public decimal Total { get; set; }
        public decimal Tendered { get; set; }
        public decimal Change { get; set; }
        public List<SaleLine> Lines { get; set; }
        public Sale() { Lines = new List<SaleLine>(); }
    }

    [Serializable]
    public class PurchaseLine
    {
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public decimal Total { get { return Quantity * UnitCost; } }
    }

    [Serializable]
    public class Purchase
    {
        public string Id { get; set; }
        public string ShiftId { get; set; }
        public string Username { get; set; }
        public string SupplierId { get; set; }
        public string SupplierName { get; set; }
        public DateTime Date { get; set; }
        public bool PaidInCash { get; set; }
        public decimal Total { get; set; }
        public List<PurchaseLine> Lines { get; set; }
        public Purchase() { Lines = new List<PurchaseLine>(); }
    }

    [Serializable]
    public class WasteRecord
    {
        public string Id { get; set; }
        public string ShiftId { get; set; }
        public string Username { get; set; }
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Quantity { get; set; }
        public string Reason { get; set; }
        public DateTime Date { get; set; }
    }

    [Serializable]
    public class CashShift
    {
        public string Id { get; set; }
        public string Username { get; set; }
        public DateTime StartedAt { get; set; }
        public decimal OpeningCash { get; set; }
        public bool IsClosed { get; set; }
        public DateTime? ClosedAt { get; set; }
        public decimal? CountedCash { get; set; }
        public decimal? ExpectedCash { get; set; }
    }

    [Serializable]
    public class CashMovement
    {
        public string Id { get; set; }
        public string ShiftId { get; set; }
        public string Username { get; set; }
        public DateTime Date { get; set; }
        public string Type { get; set; }
        public string Description { get; set; }
        public string Direction { get; set; }
        public decimal Amount { get; set; }
    }

    [Serializable]
    public class InventoryMovement
    {
        public string Id { get; set; }
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public DateTime Date { get; set; }
        public string Type { get; set; }
        public string Username { get; set; }
        public decimal Quantity { get; set; }
        public string Notes { get; set; }
    }

    [Serializable]
    public class AppState
    {
        public List<AppUser> Users { get; set; }
        public List<Product> Products { get; set; }
        public List<Supplier> Suppliers { get; set; }
        public List<Sale> Sales { get; set; }
        public List<Purchase> Purchases { get; set; }
        public List<WasteRecord> WasteRecords { get; set; }
        public List<CashShift> Shifts { get; set; }
        public List<CashMovement> CashMovements { get; set; }
        public List<InventoryMovement> InventoryMovements { get; set; }

        public AppState()
        {
            Users = new List<AppUser>();
            Products = new List<Product>();
            Suppliers = new List<Supplier>();
            Sales = new List<Sale>();
            Purchases = new List<Purchase>();
            WasteRecords = new List<WasteRecord>();
            Shifts = new List<CashShift>();
            CashMovements = new List<CashMovement>();
            InventoryMovements = new List<InventoryMovement>();
        }
    }

    internal sealed class SalesStore
    {
        private static readonly object InstanceLock = new object();
        private static SalesStore Instance;
        private readonly string _connectionString;
        private readonly string _databaseName;
        private readonly object _sync = new object();
        private long _version;
        private AppState _baseline;
        public AppState State { get; private set; }

        private SalesStore()
        {
            string configuredConnection = ConfigurationManager.AppSettings["SqlServerConnection"];
            _databaseName = ConfigurationManager.AppSettings["SqlServerDatabase"];
            if (string.IsNullOrWhiteSpace(configuredConnection) || string.IsNullOrWhiteSpace(_databaseName))
                throw new ConfigurationErrorsException("Configure SqlServerConnection y SqlServerDatabase en el archivo de configuración de la aplicación.");
            if (_databaseName.Any(c => !(char.IsLetterOrDigit(c) || c == '_')))
                throw new ConfigurationErrorsException("El nombre de la base SQL Server solo puede contener letras, números y guion bajo.");

            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(configuredConnection);
            builder.InitialCatalog = _databaseName;
            _connectionString = builder.ConnectionString;
            InitializeDatabase();
            LoadState();
        }

        public static SalesStore Current
        {
            get
            {
                lock (InstanceLock)
                {
                    if (Instance == null) Instance = new SalesStore();
                    return Instance;
                }
            }
        }

        private SqlConnection OpenConnection()
        {
            SqlConnection connection = new SqlConnection(_connectionString);
            connection.Open();
            return connection;
        }

        private void InitializeDatabase()
        {
            try
            {
                using (SqlConnection connection = OpenConnection())
                using (SqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = "IF OBJECT_ID(N'dbo.SalesAppState', N'U') IS NULL BEGIN CREATE TABLE dbo.SalesAppState (StateId int NOT NULL CONSTRAINT PK_SalesAppState PRIMARY KEY CONSTRAINT CK_SalesAppState_Id CHECK (StateId = 1), Version bigint NOT NULL, StateXml xml NOT NULL); END";
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("No se pudo inicializar la base SQL Server '" + _databaseName + "'. Revise SqlServerConnection en SISTEMA DE VENTA.exe.config, que la base y el servicio existan y que la cuenta configurada tenga permiso para crear tablas.", ex);
            }
        }

        private void LoadState()
        {
            using (SqlConnection connection = OpenConnection())
            using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
            using (SqlCommand command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = "SELECT Version, CONVERT(nvarchar(max), StateXml) FROM dbo.SalesAppState WITH (UPDLOCK, HOLDLOCK) WHERE StateId = 1";
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        _version = reader.GetInt64(0);
                        State = DeserializeState(reader.GetString(1));
                        reader.Close();
                    }
                    else
                    {
                        reader.Close();
                        State = LoadLegacyState() ?? CreateInitialState();
                        command.CommandText = "INSERT INTO dbo.SalesAppState (StateId, Version, StateXml) VALUES (1, 1, CONVERT(xml, @state))";
                        command.Parameters.Add("@state", SqlDbType.Xml).Value = SerializeState(State);
                        command.ExecuteNonQuery();
                        _version = 1;
                    }
                }
                transaction.Commit();
                _baseline = CloneState(State);
            }
        }

        private AppState LoadLegacyState()
        {
            string legacyPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SistemaVentasBasico", "datos.xml");
            if (!File.Exists(legacyPath)) return null;
            try
            {
                using (FileStream stream = File.OpenRead(legacyPath))
                    return (AppState)new XmlSerializer(typeof(AppState)).Deserialize(stream);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("No se pudo migrar el archivo de datos anterior " + legacyPath + ". El archivo se conservó y no se modificó la base SQL Server.", ex);
            }
        }

        private static string SerializeState(AppState state)
        {
            using (StringWriter writer = new StringWriter(CultureInfo.InvariantCulture))
            {
                new XmlSerializer(typeof(AppState)).Serialize(writer, state);
                return writer.ToString();
            }
        }

        private static AppState DeserializeState(string xml)
        {
            using (StringReader reader = new StringReader(xml))
            {
                AppState state = (AppState)new XmlSerializer(typeof(AppState)).Deserialize(reader);
                if (state == null) throw new InvalidDataException("El estado SQL Server está vacío.");
                return state;
            }
        }

        private static AppState CloneState(AppState state)
        {
            return DeserializeState(SerializeState(state));
        }

        private static string GetEntityId<T>(T entity) where T : class
        {
            PropertyInfo id = typeof(T).GetProperty("Id");
            if (id == null) throw new InvalidOperationException("La entidad no tiene identificador.");
            return Convert.ToString(id.GetValue(entity, null), CultureInfo.InvariantCulture);
        }

        private static bool EntityValuesEqual(object left, object right)
        {
            if (left == null || right == null) return left == right;
            foreach (PropertyInfo property in left.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public))
            {
                if (!property.CanRead || property.GetIndexParameters().Length != 0 || property.Name == "Lines") continue;
                if (!object.Equals(property.GetValue(left, null), property.GetValue(right, null))) return false;
            }
            return true;
        }

        private static void MergeCollection<T>(List<T> baseline, List<T> local, List<T> latest, bool stockDelta = false) where T : class
        {
            PropertyInfo[] properties = typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Public).Where(property => property.CanRead && property.CanWrite && property.GetIndexParameters().Length == 0 && property.Name != "Id" && property.Name != "Lines").ToArray();

            foreach (T original in baseline)
            {
                string id = GetEntityId(original);
                T changed = local.FirstOrDefault(entity => GetEntityId(entity) == id);
                T current = latest.FirstOrDefault(entity => GetEntityId(entity) == id);
                if (changed == null)
                {
                    if (current == null) continue;
                    if (!EntityValuesEqual(original, current))
                        throw new DBConcurrencyException("No se puede eliminar un registro que otra caja modificó. Vuelva a abrir el formulario y actualice la información.");
                    latest.Remove(current);
                    continue;
                }
                if (current == null)
                    throw new DBConcurrencyException("Otro usuario eliminó un registro que esta caja estaba modificando. Vuelva a abrir el formulario.");

                foreach (PropertyInfo property in properties)
                {
                    object before = property.GetValue(original, null);
                    object localValue = property.GetValue(changed, null);
                    if (object.Equals(before, localValue)) continue;
                    object currentValue = property.GetValue(current, null);
                    if (stockDelta && property.Name == "Stock")
                    {
                        decimal updatedStock = Convert.ToDecimal(currentValue, CultureInfo.InvariantCulture) + Convert.ToDecimal(localValue, CultureInfo.InvariantCulture) - Convert.ToDecimal(before, CultureInfo.InvariantCulture);
                        if (updatedStock < 0m)
                            throw new DBConcurrencyException("Otra caja modificó las existencias. La operación dejaría el inventario en negativo; actualice la venta o merma e inténtelo de nuevo.");
                        property.SetValue(current, updatedStock, null);
                    }
                    else
                    {
                        if (!object.Equals(currentValue, before) && !object.Equals(currentValue, localValue))
                            throw new DBConcurrencyException("Otra caja cambió el mismo dato. Cierre y vuelva a abrir el formulario para revisar la información actualizada.");
                        property.SetValue(current, localValue, null);
                    }
                }
            }

            foreach (T added in local.Where(entity => !baseline.Any(original => GetEntityId(original) == GetEntityId(entity))))
            {
                string id = GetEntityId(added);
                if (latest.Any(entity => GetEntityId(entity) == id)) continue;
                latest.Add(CloneEntity(added));
            }
        }

        private static T CloneEntity<T>(T entity) where T : class
        {
            return (T)typeof(object).GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(entity, null);
        }

        private static void SynchronizeCollection<T>(List<T> destination, List<T> source) where T : class
        {
            PropertyInfo[] properties = typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Public).Where(property => property.CanRead && property.CanWrite && property.GetIndexParameters().Length == 0 && property.Name != "Lines").ToArray();
            List<T> synchronized = new List<T>();
            foreach (T sourceEntity in source)
            {
                string id = GetEntityId(sourceEntity);
                T existing = destination.FirstOrDefault(entity => GetEntityId(entity) == id);
                if (existing == null) existing = CloneEntity(sourceEntity);
                else
                    foreach (PropertyInfo property in properties)
                        property.SetValue(existing, property.GetValue(sourceEntity, null), null);
                synchronized.Add(existing);
            }
            destination.Clear();
            destination.AddRange(synchronized);
        }

        private static void SynchronizeState(AppState destination, AppState source)
        {
            SynchronizeCollection(destination.Users, source.Users);
            SynchronizeCollection(destination.Products, source.Products);
            SynchronizeCollection(destination.Suppliers, source.Suppliers);
            SynchronizeCollection(destination.Sales, source.Sales);
            SynchronizeCollection(destination.Purchases, source.Purchases);
            SynchronizeCollection(destination.WasteRecords, source.WasteRecords);
            SynchronizeCollection(destination.Shifts, source.Shifts);
            SynchronizeCollection(destination.CashMovements, source.CashMovements);
            SynchronizeCollection(destination.InventoryMovements, source.InventoryMovements);
        }

        private static AppState MergeState(AppState baseline, AppState local, AppState latest)
        {
            MergeCollection(baseline.Users, local.Users, latest.Users);
            MergeCollection(baseline.Products, local.Products, latest.Products, true);
            MergeCollection(baseline.Suppliers, local.Suppliers, latest.Suppliers);
            MergeCollection(baseline.Sales, local.Sales, latest.Sales);
            MergeCollection(baseline.Purchases, local.Purchases, latest.Purchases);
            MergeCollection(baseline.WasteRecords, local.WasteRecords, latest.WasteRecords);
            MergeCollection(baseline.Shifts, local.Shifts, latest.Shifts);
            MergeCollection(baseline.CashMovements, local.CashMovements, latest.CashMovements);
            MergeCollection(baseline.InventoryMovements, local.InventoryMovements, latest.InventoryMovements);
            return latest;
        }

        private static AppState CreateInitialState()
        {
            AppState state = new AppState();
            state.Users.Add(new AppUser { Username = "admin", DisplayName = "Administrador", Role = "Administrador", PasswordHash = HashPassword("1234") });
            state.Users.Add(new AppUser { Username = "cajero1", DisplayName = "Cajero 1", Role = "Cajero", PasswordHash = HashPassword("2345") });
            state.Users.Add(new AppUser { Username = "cajero2", DisplayName = "Cajero 2", Role = "Cajero", PasswordHash = HashPassword("3456") });
            Supplier supplier = new Supplier { Id = Guid.NewGuid().ToString("N"), Name = "Proveedor inicial", Phone = "", Email = "", Address = "" };
            state.Suppliers.Add(supplier);
            state.Products.Add(new Product { Id = Guid.NewGuid().ToString("N"), Code = "AGUA001", Name = "Agua embotellada", SupplierId = supplier.Id, Cost = 8m, Price = 12m, Stock = 20m, MinimumStock = 5m });
            state.Products.Add(new Product { Id = Guid.NewGuid().ToString("N"), Code = "GAL001", Name = "Galletas", SupplierId = supplier.Id, Cost = 10m, Price = 15m, Stock = 15m, MinimumStock = 5m });
            return state;
        }

        public static string HashPassword(string password)
        {
            using (SHA256 algorithm = SHA256.Create())
                return Convert.ToBase64String(algorithm.ComputeHash(Encoding.UTF8.GetBytes(password ?? "")));
        }

        public AppUser Authenticate(string username, string password)
        {
            string normalized = (username ?? "").Trim();
            string hash = HashPassword(password);
            return State.Users.FirstOrDefault(u => string.Equals(u.Username, normalized, StringComparison.OrdinalIgnoreCase) && u.PasswordHash == hash);
        }

        public CashShift FindOpenShift(string username)
        {
            return State.Shifts.LastOrDefault(s => !s.IsClosed && string.Equals(s.Username, username, StringComparison.OrdinalIgnoreCase));
        }

        public void Save()
        {
            lock (_sync)
            {
                try
                {
                    using (SqlConnection connection = OpenConnection())
                    using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.Transaction = transaction;
                        command.CommandText = "SELECT Version, CONVERT(nvarchar(max), StateXml) FROM dbo.SalesAppState WITH (UPDLOCK, HOLDLOCK) WHERE StateId = 1";
                        long databaseVersion;
                        AppState latestState;
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read()) throw new DBConcurrencyException("No existe el estado inicial en la base de datos.");
                            databaseVersion = reader.GetInt64(0);
                            latestState = DeserializeState(reader.GetString(1));
                        }

                        AppState stateToSave = databaseVersion == _version ? State : MergeState(_baseline, State, latestState);
                        command.CommandText = "UPDATE dbo.SalesAppState SET Version = Version + 1, StateXml = CONVERT(xml, @state) WHERE StateId = 1 AND Version = @version";
                        command.Parameters.Add("@state", SqlDbType.Xml).Value = SerializeState(stateToSave);
                        command.Parameters.Add("@version", SqlDbType.BigInt).Value = databaseVersion;
                        if (command.ExecuteNonQuery() != 1)
                            throw new DBConcurrencyException("No se guardaron los cambios porque el estado de SQL Server cambió. Vuelva a intentarlo.");
                        transaction.Commit();
                        if (!object.ReferenceEquals(stateToSave, State)) SynchronizeState(State, stateToSave);
                        _version = databaseVersion + 1;
                        _baseline = CloneState(State);
                    }
                }
                catch (DBConcurrencyException) { throw; }
                catch (Exception ex)
                {
                    throw new InvalidOperationException("No se pudieron guardar los datos en SQL Server. Revise la conexión, los permisos y que el servicio esté disponible.", ex);
                }
            }
        }
    }

    internal static class SalesUi
    {
        public static DataGridView Grid()
        {
            return new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, RowHeadersVisible = false, BackgroundColor = Color.White };
        }

        public static DataTable Table(params string[] columns)
        {
            DataTable table = new DataTable();
            foreach (string column in columns) table.Columns.Add(column);
            return table;
        }

        public static Button Button(string text)
        {
            return new Button { Text = text, AutoSize = true, Height = 34, BackColor = Color.Teal, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Margin = new Padding(5) };
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr handle, int message, IntPtr wParam, string text);

        public static TextBox TextBox(string placeholder, int width)
        {
            TextBox textBox = new TextBox { Width = width, Margin = new Padding(5) };
            textBox.HandleCreated += (sender, args) => SendMessage(textBox.Handle, 0x1501, IntPtr.Zero, placeholder);
            return textBox;
        }

        public static NumericUpDown Number(int decimals, decimal minimum, decimal maximum, decimal value, int width)
        {
            return new NumericUpDown { DecimalPlaces = decimals, Minimum = minimum, Maximum = maximum, Value = value, Increment = decimals == 0 ? 1m : 0.25m, Width = width, ThousandsSeparator = true, Margin = new Padding(5) };
        }

        public static Label Heading(string text)
        {
            return new Label { Text = text, AutoSize = true, Font = new Font("Segoe UI", 17, FontStyle.Bold), ForeColor = Color.Teal, Margin = new Padding(8) };
        }

        public static void ShowError(Exception ex)
        {
            MessageBox.Show(ex.GetBaseException().Message, "No se pudo completar la operación", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    internal abstract class ModuleForm : Form
    {
        protected readonly SalesStore Store = SalesStore.Current;
        protected readonly AppUser User;
        protected readonly CashShift Shift;

        protected ModuleForm(string title, AppUser user, CashShift shift)
        {
            User = user;
            Shift = shift;
            Text = title;
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1000, 650);
            MinimumSize = new Size(800, 500);
            Font = new Font("Segoe UI", 9);
        }

        protected void AddMovement(string type, string productId, string productName, decimal quantity, string notes)
        {
            Store.State.InventoryMovements.Add(new InventoryMovement { Id = Guid.NewGuid().ToString("N"), ProductId = productId, ProductName = productName, Date = DateTime.Now, Type = type, Username = User.Username, Quantity = quantity, Notes = notes });
        }

        protected void AddCashMovement(string type, string description, string direction, decimal amount)
        {
            Store.State.CashMovements.Add(new CashMovement { Id = Guid.NewGuid().ToString("N"), ShiftId = Shift.Id, Username = User.Username, Date = DateTime.Now, Type = type, Description = description, Direction = direction, Amount = amount });
        }
    }

    internal sealed class DashboardForm : Form
    {
        private readonly AppUser _user;
        private CashShift _shift;
        private readonly Label _status;
        private bool _ready;

        public DashboardForm(AppUser user)
        {
            _user = user;
            Text = "Sistema de ventas - Menú principal";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1000, 650);
            MinimumSize = new Size(850, 550);
            BackColor = Color.FromArgb(245, 248, 249);
            FlowLayoutPanel menu = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(25), AutoScroll = true };
            Label title = SalesUi.Heading("SISTEMA DE VENTAS");
            title.Dock = DockStyle.Top;
            _status = new Label { Text = "Usuario: " + user.DisplayName + " | Rol: " + user.Role, Dock = DockStyle.Top, Height = 35, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(15, 0, 0, 0) };
            Controls.Add(menu);
            Controls.Add(_status);
            Controls.Add(title);
            AddModuleButton(menu, "Ventas", () => new SalesForm(_user, _shift));
            AddModuleButton(menu, "Alta de productos", () => new ProductsForm(_user, _shift), true);
            AddModuleButton(menu, "Proveedores y productos", () => new SuppliersForm(_user, _shift), true);
            AddModuleButton(menu, "Compras y recepción", () => new PurchasesForm(_user, _shift), true);
            AddModuleButton(menu, "Inventario", () => new InventoryForm(_user, _shift));
            AddModuleButton(menu, "Merma", () => new WasteForm(_user, _shift));
            AddModuleButton(menu, "Corte de caja", () => new CashCutForm(_user, _shift));
            Button logout = SalesUi.Button("Cerrar sesión");
            logout.Click += (s, e) => Close();
            menu.Controls.Add(logout);
            Shown += DashboardShown;
        }

        private void AddModuleButton(FlowLayoutPanel panel, string text, Func<Form> create, bool adminOnly = false)
        {
            Button button = SalesUi.Button(text);
            button.Width = 210;
            button.Height = 70;
            button.Enabled = !adminOnly || _user.Role == "Administrador";
            button.Click += (s, e) =>
            {
                if (!_ready || _shift == null || _shift.IsClosed) return;
                using (Form form = create()) form.ShowDialog(this);
                _status.Text = "Usuario: " + _user.DisplayName + " | Rol: " + _user.Role + " | Turno desde: " + _shift.StartedAt.ToString("g");
            };
            panel.Controls.Add(button);
        }

        private void DashboardShown(object sender, EventArgs e)
        {
            _shift = SalesStore.Current.FindOpenShift(_user.Username);
            if (_shift == null)
            {
                using (OpeningCashDialog dialog = new OpeningCashDialog())
                {
                    if (dialog.ShowDialog(this) != DialogResult.OK)
                    {
                        Close();
                        return;
                    }
                    _shift = new CashShift { Id = Guid.NewGuid().ToString("N"), Username = _user.Username, StartedAt = DateTime.Now, OpeningCash = dialog.Amount, IsClosed = false };
                    SalesStore.Current.State.Shifts.Add(_shift);
                    try { SalesStore.Current.Save(); }
                    catch (Exception ex) { SalesUi.ShowError(ex); Close(); return; }
                }
            }
            _ready = true;
            _status.Text = "Usuario: " + _user.DisplayName + " | Rol: " + _user.Role + " | Turno desde: " + _shift.StartedAt.ToString("g");
        }
    }

    internal sealed class OpeningCashDialog : Form
    {
        private readonly NumericUpDown _amount;
        public decimal Amount { get { return _amount.Value; } }

        public OpeningCashDialog()
        {
            Text = "Apertura de caja";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(380, 150);
            Label label = new Label { Text = "Ingrese el efectivo inicial del turno:", AutoSize = true, Location = new Point(15, 15) };
            _amount = SalesUi.Number(2, 0m, 100000000m, 0m, 220);
            _amount.Location = new Point(20, 45);
            Button open = SalesUi.Button("Abrir turno");
            open.Location = new Point(20, 90);
            open.DialogResult = DialogResult.OK;
            Button cancel = new Button { Text = "Cancelar", Location = new Point(150, 90), Width = 90, Height = 34, DialogResult = DialogResult.Cancel };
            Controls.AddRange(new Control[] { label, _amount, open, cancel });
            AcceptButton = open;
            CancelButton = cancel;
        }
    }

    internal sealed class SalesForm : ModuleForm
    {
        private readonly ComboBox _product;
        private readonly NumericUpDown _quantity;
        private readonly NumericUpDown _tendered;
        private readonly DataGridView _grid;
        private readonly Label _totalLabel;
        private readonly List<SaleLine> _cart = new List<SaleLine>();

        public SalesForm(AppUser user, CashShift shift) : base("Ventas", user, shift)
        {
            TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(12) };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
            Controls.Add(layout);
            layout.Controls.Add(SalesUi.Heading("Registrar venta"), 0, 0);
            FlowLayoutPanel add = new FlowLayoutPanel { Dock = DockStyle.Fill };
            _product = ProductCombo();
            _quantity = SalesUi.Number(2, 0.01m, 100000m, 1m, 100);
            Button addButton = SalesUi.Button("Agregar producto");
            addButton.Click += AddLine;
            add.Controls.AddRange(new Control[] { new Label { Text = "Producto", AutoSize = true, Padding = new Padding(0, 10, 0, 0) }, _product, new Label { Text = "Cantidad", AutoSize = true, Padding = new Padding(0, 10, 0, 0) }, _quantity, addButton });
            layout.Controls.Add(add, 0, 1);
            _grid = SalesUi.Grid();
            layout.Controls.Add(_grid, 0, 2);
            FlowLayoutPanel footer = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            _totalLabel = new Label { AutoSize = true, Font = new Font("Segoe UI", 13, FontStyle.Bold), Padding = new Padding(5, 8, 20, 0) };
            _tendered = SalesUi.Number(2, 0m, 100000000m, 0m, 140);
            Button remove = SalesUi.Button("Quitar línea");
            remove.Click += RemoveLine;
            Button complete = SalesUi.Button("Cobrar y finalizar");
            complete.Click += CompleteSale;
            footer.Controls.AddRange(new Control[] { _totalLabel, new Label { Text = "Recibido", AutoSize = true, Padding = new Padding(0, 10, 0, 0) }, _tendered, remove, complete });
            layout.Controls.Add(footer, 0, 3);
            RefreshCart();
        }

        private ComboBox ProductCombo()
        {
            ComboBox combo = new ComboBox { Width = 300, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(5) };
            combo.DataSource = Store.State.Products.Where(p => p.Stock > 0).ToList();
            combo.DisplayMember = "Name";
            combo.ValueMember = "Id";
            return combo;
        }

        private void AddLine(object sender, EventArgs e)
        {
            Product product = _product.SelectedItem as Product;
            if (product == null) { MessageBox.Show("No hay productos disponibles con existencias."); return; }
            decimal inCart = _cart.Where(line => line.ProductId == product.Id).Sum(line => line.Quantity);
            if (inCart + _quantity.Value > product.Stock) { MessageBox.Show("La cantidad supera las existencias disponibles."); return; }
            SaleLine line = _cart.FirstOrDefault(item => item.ProductId == product.Id);
            if (line == null) _cart.Add(new SaleLine { ProductId = product.Id, ProductName = product.Name, Quantity = _quantity.Value, UnitPrice = product.Price });
            else line.Quantity += _quantity.Value;
            RefreshCart();
        }

        private void RemoveLine(object sender, EventArgs e)
        {
            if (_grid.CurrentRow == null) return;
            string id = Convert.ToString(_grid.CurrentRow.Cells["Id"].Value);
            _cart.RemoveAll(line => line.ProductId == id);
            RefreshCart();
        }

        private decimal Total { get { return _cart.Sum(line => line.Total); } }

        private void RefreshCart()
        {
            DataTable table = SalesUi.Table("Id", "Producto", "Cantidad", "Precio", "Importe");
            foreach (SaleLine line in _cart) table.Rows.Add(line.ProductId, line.ProductName, line.Quantity.ToString("N2"), line.UnitPrice.ToString("C2"), line.Total.ToString("C2"));
            _grid.DataSource = table;
            if (_grid.Columns.Contains("Id")) _grid.Columns["Id"].Visible = false;
            _totalLabel.Text = "Total: " + Total.ToString("C2");
        }

        private void CompleteSale(object sender, EventArgs e)
        {
            if (_cart.Count == 0) { MessageBox.Show("Agregue al menos un producto."); return; }
            if (_tendered.Value < Total) { MessageBox.Show("El efectivo recibido no cubre el total."); return; }
            foreach (SaleLine line in _cart)
            {
                Product product = Store.State.Products.FirstOrDefault(p => p.Id == line.ProductId);
                if (product == null || product.Stock < line.Quantity) { MessageBox.Show("Las existencias cambiaron. Actualice la venta e intente de nuevo."); return; }
            }
            decimal total = Total;
            Sale sale = new Sale { Id = Guid.NewGuid().ToString("N"), ShiftId = Shift.Id, Username = User.Username, Date = DateTime.Now, Total = total, Tendered = _tendered.Value, Change = _tendered.Value - total, Lines = _cart.Select(line => new SaleLine { ProductId = line.ProductId, ProductName = line.ProductName, Quantity = line.Quantity, UnitPrice = line.UnitPrice }).ToList() };
            foreach (SaleLine line in sale.Lines)
            {
                Product product = Store.State.Products.First(p => p.Id == line.ProductId);
                product.Stock -= line.Quantity;
                AddMovement("Venta", product.Id, product.Name, -line.Quantity, "Venta " + sale.Id);
            }
            Store.State.Sales.Add(sale);
            AddCashMovement("Venta", "Venta " + sale.Id, "Entrada", total);
            try
            {
                Store.Save();
                MessageBox.Show("Venta registrada. Cambio: " + sale.Change.ToString("C2"), "Venta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _cart.Clear();
                _tendered.Value = 0;
                _product.DataSource = Store.State.Products.Where(p => p.Stock > 0).ToList();
                RefreshCart();
            }
            catch (Exception ex) { SalesUi.ShowError(ex); }
        }
    }

    internal sealed class ProductsForm : ModuleForm
    {
        private readonly DataGridView _grid;
        private readonly TextBox _code;
        private readonly TextBox _name;
        private readonly NumericUpDown _cost;
        private readonly NumericUpDown _price;
        private readonly NumericUpDown _minimum;
        private readonly ComboBox _supplier;
        private string _editingId;

        public ProductsForm(AppUser user, CashShift shift) : base("Alta de productos", user, shift)
        {
            TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1, Padding = new Padding(12) };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 120)); layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(layout); layout.Controls.Add(SalesUi.Heading("Productos"), 0, 0);
            FlowLayoutPanel fields = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true };
            _code = SalesUi.TextBox("Código", 120); _name = SalesUi.TextBox("Nombre del producto", 200); _cost = SalesUi.Number(2, 0m, 100000000m, 0m, 120); _price = SalesUi.Number(2, 0m, 100000000m, 0m, 120); _minimum = SalesUi.Number(2, 0m, 100000m, 0m, 100); _supplier = new ComboBox { Width = 180, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(5) };
            Button save = SalesUi.Button("Guardar producto"); save.Click += SaveProduct; Button delete = SalesUi.Button("Eliminar seleccionado"); delete.Click += DeleteProduct; Button clear = SalesUi.Button("Limpiar"); clear.Click += (s, e) => ClearFields();
            fields.Controls.AddRange(new Control[] { _code, _name, _cost, _price, _minimum, _supplier, save, delete, clear });
            layout.Controls.Add(fields, 0, 1); _grid = SalesUi.Grid(); _grid.SelectionChanged += SelectProduct; layout.Controls.Add(_grid, 0, 2);
            RefreshData();
        }

        private void RefreshData()
        {
            _supplier.DataSource = null; _supplier.DataSource = Store.State.Suppliers.ToList(); _supplier.DisplayMember = "Name"; _supplier.ValueMember = "Id";
            DataTable table = SalesUi.Table("Id", "Código", "Producto", "Proveedor", "Costo", "Precio", "Existencia", "Mínimo");
            foreach (Product p in Store.State.Products) table.Rows.Add(p.Id, p.Code, p.Name, (Store.State.Suppliers.FirstOrDefault(s => s.Id == p.SupplierId) ?? new Supplier { Name = "" }).Name, p.Cost.ToString("C2"), p.Price.ToString("C2"), p.Stock.ToString("N2"), p.MinimumStock.ToString("N2"));
            _grid.DataSource = table; if (_grid.Columns.Contains("Id")) _grid.Columns["Id"].Visible = false;
        }

        private void SelectProduct(object sender, EventArgs e)
        {
            if (_grid.CurrentRow == null || _grid.CurrentRow.Cells["Id"].Value == null) return;
            Product p = Store.State.Products.FirstOrDefault(item => item.Id == Convert.ToString(_grid.CurrentRow.Cells["Id"].Value));
            if (p == null) return;
            _editingId = p.Id; _code.Text = p.Code; _name.Text = p.Name; _cost.Value = Math.Min(_cost.Maximum, p.Cost); _price.Value = Math.Min(_price.Maximum, p.Price); _minimum.Value = Math.Min(_minimum.Maximum, p.MinimumStock);
            if (!string.IsNullOrEmpty(p.SupplierId)) _supplier.SelectedValue = p.SupplierId;
        }

        private void ClearFields() { _editingId = null; _code.Clear(); _name.Clear(); _cost.Value = 0; _price.Value = 0; _minimum.Value = 0; if (_supplier.Items.Count > 0) _supplier.SelectedIndex = 0; }

        private void SaveProduct(object sender, EventArgs e)
        {
            string code = _code.Text.Trim(); string name = _name.Text.Trim();
            if (code.Length == 0 || name.Length == 0) { MessageBox.Show("Capture el código y el nombre del producto."); return; }
            if (Store.State.Products.Any(p => p.Code.Equals(code, StringComparison.OrdinalIgnoreCase) && p.Id != _editingId)) { MessageBox.Show("Ya existe un producto con ese código."); return; }
            Product product = _editingId == null ? new Product { Id = Guid.NewGuid().ToString("N"), Stock = 0m } : Store.State.Products.First(p => p.Id == _editingId);
            product.Code = code; product.Name = name; product.Cost = _cost.Value; product.Price = _price.Value; product.MinimumStock = _minimum.Value; product.SupplierId = _supplier.SelectedValue == null ? "" : Convert.ToString(_supplier.SelectedValue);
            if (_editingId == null) Store.State.Products.Add(product);
            try { Store.Save(); RefreshData(); ClearFields(); }
            catch (Exception ex) { SalesUi.ShowError(ex); }
        }

        private void DeleteProduct(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_editingId)) { MessageBox.Show("Seleccione un producto."); return; }
            Product product = Store.State.Products.First(p => p.Id == _editingId);
            if (product.Stock != 0 || Store.State.Sales.Any(x => x.Lines.Any(line => line.ProductId == product.Id)) || Store.State.Purchases.Any(x => x.Lines.Any(line => line.ProductId == product.Id)) || Store.State.WasteRecords.Any(x => x.ProductId == product.Id)) { MessageBox.Show("No se puede eliminar: el producto tiene existencias o movimientos registrados."); return; }
            if (MessageBox.Show("¿Eliminar el producto seleccionado?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            Store.State.Products.Remove(product);
            try { Store.Save(); RefreshData(); ClearFields(); } catch (Exception ex) { SalesUi.ShowError(ex); }
        }
    }

    internal sealed class SuppliersForm : ModuleForm
    {
        private readonly DataGridView _grid;
        private readonly TextBox _name, _phone, _email, _address;
        private string _editingId;

        public SuppliersForm(AppUser user, CashShift shift) : base("Proveedores", user, shift)
        {
            TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1, Padding = new Padding(12) };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 120)); layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); Controls.Add(layout); layout.Controls.Add(SalesUi.Heading("Proveedores y sus productos"), 0, 0);
            FlowLayoutPanel fields = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true };
            _name = SalesUi.TextBox("Razón social / nombre", 180); _phone = SalesUi.TextBox("Teléfono", 130); _email = SalesUi.TextBox("Correo", 180); _address = SalesUi.TextBox("Dirección", 200);
            Button save = SalesUi.Button("Guardar proveedor"); save.Click += SaveSupplier; Button delete = SalesUi.Button("Eliminar proveedor"); delete.Click += DeleteSupplier; Button clear = SalesUi.Button("Limpiar"); clear.Click += (s, e) => ClearFields();
            fields.Controls.AddRange(new Control[] { _name, _phone, _email, _address, save, delete, clear }); layout.Controls.Add(fields, 0, 1);
            _grid = SalesUi.Grid(); _grid.SelectionChanged += SelectSupplier; layout.Controls.Add(_grid, 0, 2); RefreshData();
        }

        private void RefreshData()
        {
            DataTable table = SalesUi.Table("Id", "Proveedor", "Teléfono", "Correo", "Dirección", "Productos relacionados");
            foreach (Supplier supplier in Store.State.Suppliers)
            {
                string products = string.Join(", ", Store.State.Products.Where(p => p.SupplierId == supplier.Id).Select(p => p.Name).ToArray());
                table.Rows.Add(supplier.Id, supplier.Name, supplier.Phone, supplier.Email, supplier.Address, products);
            }
            _grid.DataSource = table; if (_grid.Columns.Contains("Id")) _grid.Columns["Id"].Visible = false;
        }

        private void SelectSupplier(object sender, EventArgs e)
        {
            if (_grid.CurrentRow == null || _grid.CurrentRow.Cells["Id"].Value == null) return;
            Supplier supplier = Store.State.Suppliers.FirstOrDefault(x => x.Id == Convert.ToString(_grid.CurrentRow.Cells["Id"].Value));
            if (supplier == null) return;
            _editingId = supplier.Id; _name.Text = supplier.Name; _phone.Text = supplier.Phone; _email.Text = supplier.Email; _address.Text = supplier.Address;
        }

        private void ClearFields() { _editingId = null; _name.Clear(); _phone.Clear(); _email.Clear(); _address.Clear(); }

        private void SaveSupplier(object sender, EventArgs e)
        {
            if (_name.Text.Trim().Length == 0) { MessageBox.Show("Capture el nombre del proveedor."); return; }
            Supplier supplier = _editingId == null ? new Supplier { Id = Guid.NewGuid().ToString("N") } : Store.State.Suppliers.First(x => x.Id == _editingId);
            supplier.Name = _name.Text.Trim(); supplier.Phone = _phone.Text.Trim(); supplier.Email = _email.Text.Trim(); supplier.Address = _address.Text.Trim();
            if (_editingId == null) Store.State.Suppliers.Add(supplier);
            try { Store.Save(); RefreshData(); ClearFields(); } catch (Exception ex) { SalesUi.ShowError(ex); }
        }

        private void DeleteSupplier(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_editingId)) { MessageBox.Show("Seleccione un proveedor."); return; }
            if (Store.State.Products.Any(p => p.SupplierId == _editingId) || Store.State.Purchases.Any(p => p.SupplierId == _editingId)) { MessageBox.Show("No se puede eliminar: hay productos o compras relacionados."); return; }
            if (MessageBox.Show("¿Eliminar el proveedor?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            Store.State.Suppliers.RemoveAll(x => x.Id == _editingId);
            try { Store.Save(); RefreshData(); ClearFields(); } catch (Exception ex) { SalesUi.ShowError(ex); }
        }
    }

    internal sealed class PurchasesForm : ModuleForm
    {
        private readonly ComboBox _supplier, _product;
        private readonly NumericUpDown _quantity, _cost;
        private readonly CheckBox _paid;
        private readonly DataGridView _grid;
        private readonly Label _total;
        private readonly List<PurchaseLine> _lines = new List<PurchaseLine>();

        public PurchasesForm(AppUser user, CashShift shift) : base("Compras y recepción", user, shift)
        {
            TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 4, ColumnCount = 1, Padding = new Padding(12) };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 90)); layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55)); Controls.Add(layout); layout.Controls.Add(SalesUi.Heading("Compra y recepción de mercancía"), 0, 0);
            FlowLayoutPanel add = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true };
            _supplier = new ComboBox { Width = 180, DropDownStyle = ComboBoxStyle.DropDownList, DataSource = Store.State.Suppliers.ToList(), DisplayMember = "Name", ValueMember = "Id", Margin = new Padding(5) };
            _product = new ComboBox { Width = 180, DropDownStyle = ComboBoxStyle.DropDownList, DataSource = Store.State.Products.ToList(), DisplayMember = "Name", ValueMember = "Id", Margin = new Padding(5) };
            _quantity = SalesUi.Number(2, 0.01m, 1000000m, 1m, 100); _cost = SalesUi.Number(2, 0m, 100000000m, 0m, 100); _paid = new CheckBox { Text = "Pagada en efectivo", AutoSize = true, Checked = true, Padding = new Padding(5, 8, 5, 0) };
            Button addLine = SalesUi.Button("Agregar artículo"); addLine.Click += AddLine;
            add.Controls.AddRange(new Control[] { new Label { Text = "Proveedor", AutoSize = true, Padding = new Padding(0, 10, 0, 0) }, _supplier, new Label { Text = "Producto", AutoSize = true, Padding = new Padding(0, 10, 0, 0) }, _product, _quantity, _cost, addLine, _paid }); layout.Controls.Add(add, 0, 1);
            _grid = SalesUi.Grid(); layout.Controls.Add(_grid, 0, 2);
            FlowLayoutPanel footer = new FlowLayoutPanel { Dock = DockStyle.Fill }; _total = new Label { AutoSize = true, Font = new Font("Segoe UI", 12, FontStyle.Bold), Padding = new Padding(5, 8, 20, 0) }; Button remove = SalesUi.Button("Quitar línea"); remove.Click += (s, e) => { if (_grid.CurrentRow != null) { string id = Convert.ToString(_grid.CurrentRow.Cells["Id"].Value); _lines.RemoveAll(line => line.ProductId == id); RefreshLines(); } }; Button receive = SalesUi.Button("Registrar compra y recibir"); receive.Click += ReceivePurchase; footer.Controls.AddRange(new Control[] { _total, remove, receive }); layout.Controls.Add(footer, 0, 3); RefreshLines();
        }

        private void AddLine(object sender, EventArgs e)
        {
            Product product = _product.SelectedItem as Product;
            if (_supplier.SelectedItem == null || product == null) { MessageBox.Show("Registre y seleccione un proveedor y un producto."); return; }
            PurchaseLine line = _lines.FirstOrDefault(x => x.ProductId == product.Id);
            if (line == null) _lines.Add(new PurchaseLine { ProductId = product.Id, ProductName = product.Name, Quantity = _quantity.Value, UnitCost = _cost.Value });
            else { line.Quantity += _quantity.Value; line.UnitCost = _cost.Value; }
            RefreshLines();
        }

        private decimal Total { get { return _lines.Sum(x => x.Total); } }

        private void RefreshLines()
        {
            DataTable table = SalesUi.Table("Id", "Producto", "Cantidad", "Costo unitario", "Importe");
            foreach (PurchaseLine line in _lines) table.Rows.Add(line.ProductId, line.ProductName, line.Quantity.ToString("N2"), line.UnitCost.ToString("C2"), line.Total.ToString("C2"));
            _grid.DataSource = table; if (_grid.Columns.Contains("Id")) _grid.Columns["Id"].Visible = false; _total.Text = "Total compra: " + Total.ToString("C2");
        }

        private void ReceivePurchase(object sender, EventArgs e)
        {
            Supplier supplier = _supplier.SelectedItem as Supplier;
            if (supplier == null || _lines.Count == 0) { MessageBox.Show("Seleccione proveedor y agregue artículos a la compra."); return; }
            Purchase purchase = new Purchase { Id = Guid.NewGuid().ToString("N"), ShiftId = Shift.Id, Username = User.Username, SupplierId = supplier.Id, SupplierName = supplier.Name, Date = DateTime.Now, PaidInCash = _paid.Checked, Total = Total, Lines = _lines.Select(x => new PurchaseLine { ProductId = x.ProductId, ProductName = x.ProductName, Quantity = x.Quantity, UnitCost = x.UnitCost }).ToList() };
            foreach (PurchaseLine line in purchase.Lines)
            {
                Product product = Store.State.Products.FirstOrDefault(x => x.Id == line.ProductId);
                if (product == null) { MessageBox.Show("Un producto de la compra ya no existe."); return; }
                product.Stock += line.Quantity; product.Cost = line.UnitCost; AddMovement("Recepción de compra", product.Id, product.Name, line.Quantity, "Compra " + purchase.Id + " / " + supplier.Name);
            }
            Store.State.Purchases.Add(purchase);
            if (purchase.PaidInCash) AddCashMovement("Compra", "Compra " + purchase.Id + " / " + supplier.Name, "Salida", purchase.Total);
            try { Store.Save(); MessageBox.Show("Compra registrada y existencias actualizadas."); _lines.Clear(); RefreshLines(); }
            catch (Exception ex) { SalesUi.ShowError(ex); }
        }
    }

    internal sealed class InventoryForm : ModuleForm
    {
        private readonly DataGridView _products;
        private readonly DataGridView _movements;

        public InventoryForm(AppUser user, CashShift shift) : base("Inventario", user, shift)
        {
            TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1, Padding = new Padding(12) };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48)); layout.RowStyles.Add(new RowStyle(SizeType.Percent, 55)); layout.RowStyles.Add(new RowStyle(SizeType.Percent, 45)); Controls.Add(layout); layout.Controls.Add(SalesUi.Heading("Existencias y movimientos de inventario"), 0, 0);
            _products = SalesUi.Grid(); _movements = SalesUi.Grid(); layout.Controls.Add(_products, 0, 1); layout.Controls.Add(_movements, 0, 2); RefreshData();
        }

        private void RefreshData()
        {
            DataTable products = SalesUi.Table("Código", "Producto", "Proveedor", "Existencia", "Mínimo", "Estado");
            foreach (Product p in Store.State.Products) products.Rows.Add(p.Code, p.Name, (Store.State.Suppliers.FirstOrDefault(s => s.Id == p.SupplierId) ?? new Supplier { Name = "" }).Name, p.Stock.ToString("N2"), p.MinimumStock.ToString("N2"), p.Stock <= p.MinimumStock ? "REABASTECER" : "Disponible");
            _products.DataSource = products;
            DataTable movements = SalesUi.Table("Fecha", "Producto", "Movimiento", "Cantidad", "Usuario", "Notas");
            foreach (InventoryMovement m in Store.State.InventoryMovements.OrderByDescending(x => x.Date).Take(250)) movements.Rows.Add(m.Date.ToString("g"), m.ProductName, m.Type, m.Quantity.ToString("N2"), m.Username, m.Notes);
            _movements.DataSource = movements;
        }
    }

    internal sealed class WasteForm : ModuleForm
    {
        private readonly ComboBox _product;
        private readonly NumericUpDown _quantity;
        private readonly TextBox _reason;
        private readonly DataGridView _grid;

        public WasteForm(AppUser user, CashShift shift) : base("Registro de merma", user, shift)
        {
            TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1, Padding = new Padding(12) };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70)); layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); Controls.Add(layout); layout.Controls.Add(SalesUi.Heading("Merma / pérdida de producto"), 0, 0);
            FlowLayoutPanel fields = new FlowLayoutPanel { Dock = DockStyle.Fill };
            _product = new ComboBox { Width = 250, DropDownStyle = ComboBoxStyle.DropDownList, DataSource = Store.State.Products.ToList(), DisplayMember = "Name", ValueMember = "Id", Margin = new Padding(5) }; _quantity = SalesUi.Number(2, 0.01m, 1000000m, 1m, 110); _reason = SalesUi.TextBox("Motivo de merma", 250); Button register = SalesUi.Button("Registrar merma"); register.Click += RegisterWaste;
            fields.Controls.AddRange(new Control[] { _product, _quantity, _reason, register }); layout.Controls.Add(fields, 0, 1); _grid = SalesUi.Grid(); layout.Controls.Add(_grid, 0, 2); RefreshData();
        }

        private void RefreshData()
        {
            DataTable table = SalesUi.Table("Fecha", "Producto", "Cantidad", "Motivo", "Usuario");
            foreach (WasteRecord w in Store.State.WasteRecords.OrderByDescending(x => x.Date)) table.Rows.Add(w.Date.ToString("g"), w.ProductName, w.Quantity.ToString("N2"), w.Reason, w.Username);
            _grid.DataSource = table;
        }

        private void RegisterWaste(object sender, EventArgs e)
        {
            Product product = _product.SelectedItem as Product;
            string reason = _reason.Text.Trim();
            if (product == null || reason.Length == 0) { MessageBox.Show("Seleccione un producto e indique el motivo."); return; }
            if (product.Stock < _quantity.Value) { MessageBox.Show("La merma no puede superar las existencias actuales."); return; }
            WasteRecord waste = new WasteRecord { Id = Guid.NewGuid().ToString("N"), ShiftId = Shift.Id, Username = User.Username, ProductId = product.Id, ProductName = product.Name, Quantity = _quantity.Value, Reason = reason, Date = DateTime.Now };
            product.Stock -= waste.Quantity; Store.State.WasteRecords.Add(waste); AddMovement("Merma", product.Id, product.Name, -waste.Quantity, reason);
            try { Store.Save(); _reason.Clear(); RefreshData(); MessageBox.Show("Merma registrada y existencias actualizadas."); } catch (Exception ex) { SalesUi.ShowError(ex); }
        }
    }

    internal sealed class CashCutForm : ModuleForm
    {
        private readonly DataGridView _grid;
        private readonly Label _summary;
        private readonly NumericUpDown _counted;
        private readonly Button _closeButton;

        public CashCutForm(AppUser user, CashShift shift) : base("Corte de caja", user, shift)
        {
            TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1, Padding = new Padding(12) };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48)); layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100)); Controls.Add(layout); layout.Controls.Add(SalesUi.Heading("Corte de caja del turno"), 0, 0); _grid = SalesUi.Grid(); layout.Controls.Add(_grid, 0, 1);
            FlowLayoutPanel footer = new FlowLayoutPanel { Dock = DockStyle.Fill }; _summary = new Label { AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), Padding = new Padding(5) }; _counted = SalesUi.Number(2, 0m, 100000000m, 0m, 140); _closeButton = SalesUi.Button("Cerrar turno"); _closeButton.Click += CloseShift; footer.Controls.AddRange(new Control[] { _summary, new Label { Text = "Efectivo contado", AutoSize = true, Padding = new Padding(0, 10, 0, 0) }, _counted, _closeButton }); layout.Controls.Add(footer, 0, 2); RefreshData();
        }

        private void RefreshData()
        {
            List<CashMovement> movements = Store.State.CashMovements.Where(m => m.ShiftId == Shift.Id).OrderBy(m => m.Date).ToList();
            DataTable table = SalesUi.Table("Fecha", "Tipo", "Descripción", "Entrada", "Salida", "Usuario");
            foreach (CashMovement movement in movements) table.Rows.Add(movement.Date.ToString("g"), movement.Type, movement.Description, movement.Direction == "Entrada" ? movement.Amount.ToString("C2") : "", movement.Direction == "Salida" ? movement.Amount.ToString("C2") : "", movement.Username);
            _grid.DataSource = table;
            decimal sales = movements.Where(m => m.Type == "Venta" && m.Direction == "Entrada").Sum(m => m.Amount);
            decimal expenses = movements.Where(m => m.Direction == "Salida").Sum(m => m.Amount);
            decimal expected = Shift.OpeningCash + movements.Where(m => m.Direction == "Entrada").Sum(m => m.Amount) - expenses;
            _summary.Text = "Apertura: " + Shift.OpeningCash.ToString("C2") + " | Ventas en efectivo: " + sales.ToString("C2") + " | Salidas: " + expenses.ToString("C2") + " | Efectivo esperado: " + expected.ToString("C2");
            if (Shift.IsClosed) { _counted.Value = Math.Min(_counted.Maximum, Shift.CountedCash ?? 0m); _counted.Enabled = false; _closeButton.Enabled = false; _summary.Text += " | Diferencia: " + ((Shift.CountedCash ?? 0m) - (Shift.ExpectedCash ?? expected)).ToString("C2") + " | CERRADO"; }
        }

        private void CloseShift(object sender, EventArgs e)
        {
            if (Shift.IsClosed) { MessageBox.Show("Este turno ya está cerrado."); return; }
            if (MessageBox.Show("¿Confirmar el cierre del turno? Esta acción no se puede deshacer.", "Cierre de caja", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            List<CashMovement> movements = Store.State.CashMovements.Where(m => m.ShiftId == Shift.Id).ToList();
            decimal expected = Shift.OpeningCash + movements.Where(m => m.Direction == "Entrada").Sum(m => m.Amount) - movements.Where(m => m.Direction == "Salida").Sum(m => m.Amount);
            Shift.IsClosed = true; Shift.ClosedAt = DateTime.Now; Shift.CountedCash = _counted.Value; Shift.ExpectedCash = expected;
            try { Store.Save(); RefreshData(); MessageBox.Show("Turno cerrado. Diferencia: " + (_counted.Value - expected).ToString("C2"), "Corte registrado", MessageBoxButtons.OK, MessageBoxIcon.Information); }
            catch (Exception ex) { Shift.IsClosed = false; Shift.ClosedAt = null; Shift.CountedCash = null; Shift.ExpectedCash = null; SalesUi.ShowError(ex); }
        }
    }
}
