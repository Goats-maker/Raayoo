using System;
using Avalonia.Media;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Rayo.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private const double Duracion = 10.0;
    private readonly DispatcherTimer _reloj;
    private enum Modo { Cuenta, Juego }
    private Modo _modo = Modo.Cuenta;
    private double _acumulado;

    [ObservableProperty] private int _fase;
    public bool EsInicio => Fase == 0;
    public bool EsCuenta => Fase == 1;
    public bool EsJugando => Fase == 2;
    public bool EsFin => Fase == 3;

    [ObservableProperty] private int _toques;
    [ObservableProperty] private double _tiempoRestante = Duracion;
    [ObservableProperty] private int _cuenta = 3;
    [ObservableProperty] private int _mejor;
    [ObservableProperty] private bool _nuevoRecord;
    [ObservableProperty] private string _tps = "";
    [ObservableProperty] private string _rango = "";
    [ObservableProperty] private string _rangoEmoji = "";
    public bool TieneRecord => Mejor > 0;

    [ObservableProperty] private IBrush _colorObjetivo = new SolidColorBrush(Color.Parse("#3B82F6"));
    [ObservableProperty] private IBrush _colorTiempo = Brushes.LimeGreen;
    [ObservableProperty] private BoxShadows _sombra;

    public MainViewModel()
    {
        _reloj = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(50) };
        _reloj.Tick += Latido;
        ActualizarColor();
    }

    partial void OnFaseChanged(int value)
    {
        OnPropertyChanged(nameof(EsInicio));
        OnPropertyChanged(nameof(EsCuenta));
        OnPropertyChanged(nameof(EsJugando));
        OnPropertyChanged(nameof(EsFin));
    }
    partial void OnMejorChanged(int value) => OnPropertyChanged(nameof(TieneRecord));

    public void Empezar()
    {
        Cuenta = 3;
        _acumulado = 0;
        _modo = Modo.Cuenta;
        NuevoRecord = false;
        Fase = 1;
        _reloj.Start();
    }

    public void Tocar()
    {
        if (Fase != 2) return;
        Toques++;
        ActualizarColor();
    }

    public void OtraVez() => Empezar();

    private void Latido(object? sender, EventArgs e)
    {
        if (_modo == Modo.Cuenta)
        {
            _acumulado += 0.05;
            if (_acumulado >= 0.8)
            {
                _acumulado = 0;
                Cuenta--;
                if (Cuenta <= 0) IniciarJuego();
            }
        }
        else
        {
            TiempoRestante -= 0.05;
            ColorTiempo = TiempoRestante > 5 ? Brushes.LimeGreen
                        : TiempoRestante > 2 ? Brushes.Gold
                        : Brushes.OrangeRed;
            if (TiempoRestante <= 0)
            {
                TiempoRestante = 0;
                Terminar();
            }
        }
    }

    private void IniciarJuego()
    {
        Toques = 0;
        TiempoRestante = Duracion;
        ColorTiempo = Brushes.LimeGreen;
        ActualizarColor();
        _modo = Modo.Juego;
        Fase = 2;
    }

    private void Terminar()
    {
        _reloj.Stop();
        Tps = $"{Toques / Duracion:0.0} toques por segundo";
        NuevoRecord = Toques > Mejor;
        if (Toques > Mejor) Mejor = Toques;

        (RangoEmoji, Rango) =
              Toques >= 66 ? ("\U0001F525", "\u00A1SOBREHUMANO!")
            : Toques >= 51 ? ("\U0001F329", "\u00A1Rel\u00E1mpago!")
            : Toques >= 36 ? ("\u26A1", "\u00A1Muy r\u00E1pido!")
            : Toques >= 21 ? ("\U0001F44D", "\u00A1Vas bien!")
            : ("\U0001F422", "A calentar motores");
        Fase = 3;
    }

    private void ActualizarColor()
    {
        var c = new HsvColor(1.0, (Toques * 8) % 360, 0.85, 1.0).ToRgb();
        ColorObjetivo = new SolidColorBrush(c);
        Sombra = new BoxShadows(new BoxShadow
        {
            OffsetX = 0,
            OffsetY = 0,
            Blur = 55,
            Spread = 6,
            Color = Color.FromArgb(150, c.R, c.G, c.B)
        });
    }
}