using System.Collections.ObjectModel;
using DataTableEditor.Services;
using DataTableEditor.Views;

namespace DataTableEditor;



public sealed partial class MainPage : Page
{
    private ITableIoService _tableService;

    private ObservableCollection<object> tableTabs;
    public ObservableCollection<object> TableTabs { get { return tableTabs; } }

    private readonly List<TableViewModel> _tables = [];
    public MainPage()
    {
        this.InitializeComponent();
        tableTabs = [];
        this.DataContext = this; 
    
        _tableService = new TableCsvIoService();

        LoadAsync();

    }

    private async void LoadAsync()
    {
        await _tableService.LoadAllTablesAsync("G:\\DataTableEditor\\data",  [Tables.TableDefinitions.StatsTable, Tables.TableDefinitions.StatStetsTable, Tables.TableDefinitions.PassivesTable]);

        NavView.MenuItems.Clear();

        foreach (var table in _tableService.Tables)
        {
            NavView.MenuItems.Add(new NavigationViewItem
            {
                Content = table.Definition.Name,
                Tag = table
            });
        }

        NavView.SelectedItem = NavView.MenuItems.FirstOrDefault();
    }

    private void OnNavigationSelectionChanged(
        NavigationView sender,
        NavigationViewSelectionChangedEventArgs args)
    {
        if (args.SelectedItem is NavigationViewItem item &&
            item.Tag is TableViewModel vm)
        {
            // ContentFrame.Navigate(typeof(TablePage), vm);
            tableTabs.Add(vm);
        }
    }
}
