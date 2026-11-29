using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace PhoneBackup;

/// پنجره‌ی انتخاب اینکه موقع بکاپ‌گیری چه چیزهایی شامل شود. برنامه‌ها همیشه از همان لیست
/// تیک‌دارِ صفحه‌ی اصلی خوانده می‌شوند (اینجا فقط می‌گوید چند تا تیک خورده)؛ عکس/فیلم/موزیک
/// با انتخاب پوشه، و مخاطبین/پیامک با یک تیک ساده مشخص می‌شوند.
public partial class BackupWindow : Window
{
    readonly MainWindow owner;
    readonly ObservableCollection<AppItem> apps;
    readonly ObservableCollection<PickItem> folders;

    public bool DoApps { get; private set; }
    public bool DoMedia { get; private set; }
    public bool DoContacts { get; private set; }
    public bool DoSms { get; private set; }

    static string T(string key, params object[] a) => Loc.T(key, a);

    public BackupWindow(MainWindow owner, ObservableCollection<AppItem> apps, ObservableCollection<PickItem> folders,
        bool forTransfer = false)
    {
        InitializeComponent();
        this.owner = owner;
        this.apps = apps;
        this.folders = folders;

        FlowDirection = Loc.Persian ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        Title = forTransfer ? T("transfer_dlg_title") : T("backup_dlg_title");
        HeaderText.Text = forTransfer
            ? T("transfer_dlg_header", owner.DeviceDesc ?? "")
            : T("backup_dlg_header", owner.DeviceDesc ?? "");

        AppsChk.Content = T("chk_apps");
        AppsSummaryText.Text = T("apps_selected_hint", apps.Count(a => a.IsSelected), apps.Count);
        AppsChk.IsChecked = apps.Any(a => a.IsSelected);

        MediaChk.Content = T("chk_media");
        ContactsChk.Content = T("chk_contacts");
        SmsChk.Content = T("chk_sms");
        RefreshFoldersBtn.Content = T("btn_refresh_folders");
        StartBtn.Content = forTransfer ? T("btn_start_transfer") : T("btn_start_backup");
        CancelBtn.Content = T("btn_cancel_dialog");

        FolderList.ItemsSource = folders;
    }

    void MediaChk_Changed(object sender, RoutedEventArgs e) =>
        MediaPanel.Visibility = MediaChk.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;

    async void RefreshFolders_Click(object sender, RoutedEventArgs e)
    {
        RefreshFoldersBtn.IsEnabled = false;
        try { await owner.LoadMediaFolders(); }
        catch (System.Exception ex) { owner.Log(T("error", ex.Message)); }
        finally { RefreshFoldersBtn.IsEnabled = true; }
    }

    void Start_Click(object sender, RoutedEventArgs e)
    {
        DoApps = AppsChk.IsChecked == true;
        DoMedia = MediaChk.IsChecked == true;
        DoContacts = ContactsChk.IsChecked == true;
        DoSms = SmsChk.IsChecked == true;
        if (!(DoApps || DoMedia || DoContacts || DoSms))
        {
            MessageBox.Show(T("select_one"), Title, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK,
                Loc.Persian ? MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign : MessageBoxOptions.None);
            return;
        }
        DialogResult = true;
    }
}
