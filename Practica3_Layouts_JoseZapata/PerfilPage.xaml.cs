namespace Practica3_Layouts_JoseZapata;

public partial class PerfilPage : ContentPage
{
    public PerfilPage()
    {
        InitializeComponent();

        // Animación de entrada para las barras de progreso
        AnimarProgreso();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Animación cuando aparece la página
        this.FadeTo(1, 500);
    }

    private async void AnimarProgreso()
    {
        // Esperar un poco para que se vea el efecto
        await Task.Delay(300);

        // Animar las barras de progreso desde 0
        progressCS.ProgressTo(0.9, 1000, Easing.CubicOut);
        await Task.Delay(200);
        progressXAML.ProgressTo(0.85, 1000, Easing.CubicOut);
        await Task.Delay(200);
        progressMAUI.ProgressTo(0.8, 1000, Easing.CubicOut);
        await Task.Delay(200);
        progressGit.ProgressTo(0.75, 1000, Easing.CubicOut);
    }

    private async void OnVerProgresoClicked(object sender, EventArgs e)
    {
        // Animación del botón
        var button = (Button)sender;
        await button.ScaleTo(0.95, 50);
        await button.ScaleTo(1, 50);

        // Mostrar información
        await DisplayAlert(
            "📊 Mi Progreso",
            "✅ 12 Proyectos completados\n" +
            "⏱️ 487 horas de práctica\n" +
            "📈 95.8% promedio general\n" +
            "🎯 6 logros desbloqueados\n\n" +
            "¡Sigue así, vas excelente!",
            "Genial");
    }

    private async void OnMisCursosClicked(object sender, EventArgs e)
    {
        // Animación del botón
        var button = (Button)sender;
        await button.ScaleTo(0.95, 50);
        await button.ScaleTo(1, 50);

        // Mostrar cursos
        await DisplayAlert(
            "🎓 Mis Cursos Actuales",
            "📱 Desarrollo Móvil con .NET MAUI\n" +
            "💻 Programación Avanzada en C#\n" +
            "🎨 Diseño de Interfaces (XAML)\n" +
            "🔧 Git y Control de Versiones\n" +
            "☁️ Azure Cloud Services\n\n" +
            "Total: 5 cursos activos",
            "Entendido");
    }
}