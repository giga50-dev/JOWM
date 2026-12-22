using System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.Storage.Pickers;
using Windows.Storage;
using Windows.Storage.Streams;
using System.IO;
using System.Threading.Tasks;

namespace JOWM
{
    public sealed partial class MainPage : Page
    {
        public MainPage()
        {
            InitializeComponent();
            Loaded += async (s, e) =>
            {
                var index = await StorageFile.GetFileFromApplicationUriAsync(new Uri("ms-appx-web:///Assets/J2meJS/java/index.html"));
                RuntimeView.Navigate(new Uri(index.Path));
                StatusText.Text = "Выбери Java ME файл .jar. Поддержка зависит от возможностей приложения.";
            };
        }

        private async void InstallButton_Click(object sender, RoutedEventArgs e)
        {
            var picker = new FileOpenPicker();
            picker.SuggestedStartLocation = PickerLocationId.Downloads;
            picker.FileTypeFilter.Add(".jar");
            picker.FileTypeFilter.Add(".jad");
            var file = await picker.PickSingleFileAsync();
            if (file == null) return;
            try
            {
                var buffer = await FileIO.ReadBufferAsync(file);
                var base64 = Windows.Security.Cryptography.CryptographicBuffer.EncodeToBase64String(buffer);
                var safeName = file.Name.Replace("\\", "\\\\").Replace("'", "\\'");
                await RuntimeView.InvokeScriptAsync("eval", new[] { "(function(){var s='" + base64 + "';var b=atob(s);var a=new Uint8Array(b.length);for(var i=0;i<b.length;i++)a[i]=b.charCodeAt(i);var f=new File([a],'" + safeName + "',{type:'application/java-archive'});if(window.JARStore&&JARStore.installJAR){JARStore.installJAR(f);return 'Файл передан эмулятору';}return 'В этой версии J2meJS не найден API установки';})()" });
                StatusText.Text = "Файл выбран: " + file.Name + ". Проверь, появился ли он в списке эмулятора.";
            }
            catch (Exception ex) { StatusText.Text = "Не удалось открыть файл: " + ex.Message; }
        }

        private async void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            try { await RuntimeView.InvokeScriptAsync("eval", new[] { "location.reload()" }); }
            catch { StatusText.Text = "Сначала дождись загрузки Java ME runtime."; }
        }
    }
}
