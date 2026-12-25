#if ANDROID
using Android.Media;
#endif

namespace CarnaticTala;

public partial class MainPage : ContentPage
{
	private readonly IDispatcherTimer _timer;
	private bool _isRupaka;
	private bool _useThreeCountRupaka = true;
	private bool _soundEnabled = true;
	private int _currentBeat;
#if ANDROID
	private ToneGenerator? _toneGenerator;
#endif

	private int BeatCount => _isRupaka ? (_useThreeCountRupaka ? 3 : 6) : 8;

	public MainPage()
	{
		_timer = Dispatcher.CreateTimer();
		InitializeComponent();

		_timer.Interval = GetBeatInterval();
		_timer.Tick += OnTimerTick;

		RupakaModePicker.Items.Add("3-count cycle");
		RupakaModePicker.Items.Add("6 aksharas (2 + 4)");
		RupakaModePicker.SelectedIndex = 0;
		TempoSlider.Value = 80;
		UpdateTalaSelection();
	}

	private void OnAdiSelected(object? sender, EventArgs e)
	{
		_isRupaka = false;
		UpdateTalaSelection();
	}

	private void OnRupakaSelected(object? sender, EventArgs e)
	{
		_isRupaka = true;
		UpdateTalaSelection();
	}

	private void OnRupakaModeChanged(object? sender, EventArgs e)
	{
		_useThreeCountRupaka = RupakaModePicker.SelectedIndex != 1;
		if (_isRupaka)
		{
			UpdateTalaSelection();
		}
	}

	private void OnTempoChanged(object? sender, ValueChangedEventArgs e)
	{
		int tempo = (int)Math.Round(e.NewValue);
		TempoLabel.Text = $"{tempo} BPM";
		_timer.Interval = TimeSpan.FromMinutes(1.0 / tempo);
	}

	private void OnDecreaseTempoClicked(object? sender, EventArgs e)
	{
		TempoSlider.Value = Math.Max(TempoSlider.Minimum, Math.Round(TempoSlider.Value) - 1);
	}

	private void OnIncreaseTempoClicked(object? sender, EventArgs e)
	{
		TempoSlider.Value = Math.Min(TempoSlider.Maximum, Math.Round(TempoSlider.Value) + 1);
	}

	private void OnStartStopClicked(object? sender, EventArgs e)
	{
		if (_timer.IsRunning)
		{
			_timer.Stop();
			StartButton.Text = "Resume";
			return;
		}

		AdvanceBeat();
		_timer.Start();
		StartButton.Text = "Pause";
	}

	private void OnResetClicked(object? sender, EventArgs e)
	{
		_timer.Stop();
		StartButton.Text = "Start";
		_currentBeat = 0;
		UpdateBeatDisplay();
	}

	private void OnSoundToggled(object? sender, ToggledEventArgs e)
	{
		_soundEnabled = e.Value;
	}

	private void OnTimerTick(object? sender, EventArgs e)
	{
		AdvanceBeat();
	}

	private void AdvanceBeat()
	{
		_currentBeat = _currentBeat % BeatCount + 1;
		UpdateBeatDisplay();
		PlayBeatSound();
	}

	private void UpdateTalaSelection()
	{
		_timer.Stop();
		StartButton.Text = "Start";
		_currentBeat = 0;

		AdiButton.BackgroundColor = _isRupaka ? Color.FromArgb("#E1E8E3") : Color.FromArgb("#246B5A");
		AdiButton.TextColor = _isRupaka ? Color.FromArgb("#173B35") : Colors.White;
		RupakaButton.BackgroundColor = _isRupaka ? Color.FromArgb("#246B5A") : Color.FromArgb("#E1E8E3");
		RupakaButton.TextColor = _isRupaka ? Colors.White : Color.FromArgb("#173B35");
		RupakaModePicker.IsVisible = _isRupaka;
		TalaDescriptionLabel.Text = _isRupaka
			? (_useThreeCountRupaka ? "Rupaka tala · 3-count presentation" : "Rupaka tala · 6 aksharas: dhrutam + laghu (2 + 4)")
			: "Adi tala · Chatusra-jati Triputa: laghu + dhrutam + dhrutam (4 + 2 + 2)";

		UpdateBeatDisplay();
	}

	private void UpdateBeatDisplay()
	{
		BeatNumberLabel.Text = _currentBeat.ToString();
		if (_currentBeat == 0)
		{
			BeatDetailLabel.Text = "Press Start to begin";
		}
		else if (!_isRupaka)
		{
			BeatDetailLabel.Text = _currentBeat <= 4 ? "Laghu" : _currentBeat <= 6 ? "Dhrutam 1" : "Dhrutam 2";
		}
		else if (!_useThreeCountRupaka)
		{
			BeatDetailLabel.Text = _currentBeat <= 2 ? "Dhrutam" : "Laghu";
		}
		else
		{
			BeatDetailLabel.Text = "Rupaka count";
		}

		CycleLabel.Text = _currentBeat == 0
			? $"{BeatCount} counts per cycle"
			: $"Count {_currentBeat} of {BeatCount}";
	}

	private TimeSpan GetBeatInterval() => TimeSpan.FromMinutes(1.0 / Math.Round(TempoSlider.Value));

	private void PlayBeatSound()
	{
#if ANDROID
		if (_soundEnabled)
		{
			_toneGenerator ??= new ToneGenerator(Android.Media.Stream.Music, 80);
			_toneGenerator.StartTone(Tone.PropBeep, 70);
		}
#endif
	}

	protected override void OnDisappearing()
	{
		_timer.Stop();
#if ANDROID
		_toneGenerator?.Dispose();
		_toneGenerator = null;
#endif
		base.OnDisappearing();
	}
}
