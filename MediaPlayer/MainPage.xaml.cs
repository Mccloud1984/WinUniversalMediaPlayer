using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

using Windows.Media;
using Windows.Storage.Streams;
using Windows.Storage;
using Windows.Storage.Pickers;

// The Blank Page item template is documented at http://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x409

namespace App5
{
    


    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        MediaFile selectedFile = null;

        public MainPage()
        {
            this.InitializeComponent();

        }

        private void lstVw_MediaFile_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ListView lstVw = (ListView)sender;
            selectedFile = (MediaFile)lstVw.SelectedItem;
        }

        private void button_Click(object sender, RoutedEventArgs e)
        {
            PlayMusic();
            
        }

        private async void PlayMusic()
        {
            if (selectedFile == null)
                return;

            
            //StorageFile sf = await StorageFile.GetFileFromPathAsync(fle);
            //StorageFolder folder = KnownFolders.MusicLibrary;
            //StorageFolder folder = await StorageFolder.GetFolderFromPathAsync(@"C:\Users\mcclo\Documents\Backups\Samsung\Documents\Music\");
            //StorageFile sf = await folder.GetFileAsync("Always-Saliva.mp3");
            StorageFile sf = await StorageFile.GetFileFromPathAsync(selectedFile.Path);
            IRandomAccessStream strm = await sf.OpenAsync(FileAccessMode.Read);
            ////mediaElement.Source = new Uri(fle, UriKind.RelativeOrAbsolute);
            mediaElement.SetSource(strm, sf.ContentType);
            mediaElement.Play();
        }

        private void mediaElement_MediaFailed(object sender, ExceptionRoutedEventArgs e)
        {
            Debug.Write(e.ErrorMessage);
        }

        private void btnChooseLibrary_Click(object sender, RoutedEventArgs e)
        {
            PickLibrary();
        }

        private async void PickLibrary()
        {
            FolderPicker pkr = new FolderPicker()
            {
                CommitButtonText = "Select Folder",
                SuggestedStartLocation = PickerLocationId.MusicLibrary,
                ViewMode = PickerViewMode.List
            };

            for (int i = 0; i < Variables.Extensions.Count(); i++)
            {
                pkr.FileTypeFilter.Add(Variables.Extensions.ElementAt(i));
            } 
            StorageFolder fld = await pkr.PickSingleFolderAsync();
            Variables.MediaLibrary = await MediaLibraryCollection.CreateCollection(new string[] { fld.Path });
            lstVw_MediaLibrary.ItemsSource = Variables.MediaLibrary;
        }

        private int PreviousIndex;
        private void ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ListView lv = sender as ListView;

            if (PreviousIndex >= 0)
            {
                ListViewItem prevItem = (lv.ContainerFromIndex(PreviousIndex)) as ListViewItem;
                if(prevItem != null)
                    prevItem.ContentTemplate = Resources["NoSelectDataTemplate"] as DataTemplate;
            }

            ListViewItem item = (lv.ContainerFromIndex(lv.SelectedIndex)) as ListViewItem;
            if(item != null)
                item.ContentTemplate = Resources["SelectDataTemplate"] as DataTemplate;

            PreviousIndex = lv.SelectedIndex;
        }

    }
}
