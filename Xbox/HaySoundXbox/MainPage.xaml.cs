using System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace HaySoundXbox {
 public sealed partial class MainPage : Page {
  // Tela vem do GitHub Pages: editar Xbox/haysound.html no repo
  // Haypper/HaySound muda o app ao reabrir, sem reinstalar.
  private const string UrlRemota =
   "https://haypper.github.io/HaySound/Xbox/haysound.html";
  private bool tentouLocal = false;

  public MainPage() {
   InitializeComponent();
   Navegador.Navigate(new Uri(UrlRemota));
  }

  private void Inicio_Click(object sender, RoutedEventArgs e) {
   tentouLocal = false;
   Status.Text = "  Carregando do GitHub...";
   Navegador.Navigate(new Uri(UrlRemota));
  }

  private void Voltar_Click(object sender, RoutedEventArgs e) {
   if (Navegador.CanGoBack) Navegador.GoBack();
  }

  private void YouTube_Click(object sender, RoutedEventArgs e) {
   // Conta vinculada: login fica salvo nos cookies do WebView.
   Navegador.Navigate(new Uri("https://www.youtube.com/feed/playlists"));
  }

  private void Navegador_NewWindowRequested(
   WebView sender, WebViewNewWindowRequestedEventArgs args) {
   args.Handled = true;
   Navegador.Navigate(args.Uri);
  }

  private void Navegador_NavigationCompleted(
   WebView sender, WebViewNavigationCompletedEventArgs args) {
   if (args.IsSuccess) {
    Status.Text = "  © H4YZ1N · @XzFelipeZs";
    return;
   }
   if (!tentouLocal) {
    tentouLocal = true;
    Status.Text = "  Sem GitHub agora, abrindo cópia local...";
    Navegador.Navigate(new Uri("ms-appx-web:///haysound.html"));
   }
  }
 }
}
