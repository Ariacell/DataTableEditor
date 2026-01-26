using DataTableEditor.Views;

namespace DataTableEditor;

public sealed partial class MainPage : Page
{
    private readonly List<TableViewModel> _tables = [];
    public MainPage()
    {
        this.InitializeComponent();
    
        LoadTables();
        BuildNavigation();

        // Select first table by default
        if (NavView.MenuItems.FirstOrDefault() is NavigationViewItem item)
        {
            NavView.SelectedItem = item;
        }

    }




      private void LoadTables()
    {
        // Example tables
        _tables.Add(CreateUsersTable());
        _tables.Add(CreateProductsTable());
        _tables.Add(new TableViewModel(Tables.TableDefinitions.StatsTable));
    }

    private void BuildNavigation()
    {
        NavView.MenuItems.Clear();

        foreach (var table in _tables)
        {
            NavView.MenuItems.Add(new NavigationViewItem
            {
                Content = table.Definition.Name,
                Tag = table   // store the ViewModel here
            });
        }
    }

    private void OnNavigationSelectionChanged(
        NavigationView sender,
        NavigationViewSelectionChangedEventArgs args)
    {
        if (args.SelectedItem is NavigationViewItem item &&
            item.Tag is TableViewModel vm)
        {
            ContentFrame.Navigate(typeof(TablePage), vm);
        }
    }

    // -----------------------------
    // Example table builders
    // -----------------------------

    private TableViewModel CreateUsersTable()
    {
        var def = new TableDefinition(
            "Users",
            new Models.ColumnDefinition("Id", typeof(int), isPrimaryKey: true),
            new Models.ColumnDefinition("Name", typeof(string), isRequired: true),
            new Models.ColumnDefinition("IsAdmin", typeof(bool))
        );

        var vm = new TableViewModel(def);

        vm.Rows.Add(new TableRow
        {
            Values =
            {
                ["Id"] = 1,
                ["Name"] = "Alice",
                ["IsAdmin"] = true
            }
        });

        return vm;
    }

    private TableViewModel CreateProductsTable()
    {
        var def = new TableDefinition(
            "Products",
            new Models.ColumnDefinition("Sku", typeof(string), isPrimaryKey: true),
            new Models.ColumnDefinition("Price", typeof(double)),
            new Models.ColumnDefinition("InStock", typeof(bool))
        );

        var vm = new TableViewModel(def);

        vm.Rows.Add(new TableRow
        {
            Values =
            {
                ["Sku"] = "ABC-123",
                ["Price"] = 19.99,
                ["InStock"] = true
            }
        });

        return vm;
    }
}
