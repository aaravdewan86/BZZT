using System.Collections;
using UnityEngine;
using BZZT.Game;
using BZZT.Input;

namespace BZZT.Haptics
{
    public class HapticMetronomePrototype : MonoBehaviour
    {
        private const long TickDurationMs = 20;
        private const int TickAmplitude = 45;

        private const long StrongShortMs = 80;
        private const long StrongLongMs = 220;
        private const long GameOverMs = 500;
        private const int GameOverAmplitude = 180;
        private const int StrongAmplitude = 255;

        private const float MetronomeSuppressSeconds = 0.15f;

        public float SecondsPerBeat => 60f / _bpm;
        public float SilentUntil => _metronomeMutedUntil;

#if UNITY_ANDROID && !UNITY_EDITOR
        private AndroidJavaObject _vibrator;
#endif

        private Coroutine _metronomeRoutine;
        private float _metronomeMutedUntil;
        private float _gridOrigin;
        private float _nextBeat;
        private float _bpm = 100f;
        private bool _metronomeOn;

        private void Awake()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
            {
                _vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
            }
#endif
        }

        private void OnEnable()
        {
            if (VolumeInputManager.Instance != null)
            {
                VolumeInputManager.Instance.OnLightPulse += HandleLightPulse;
                VolumeInputManager.Instance.OnHeavyPulse += HandleHeavyPulse;
            }

            _gridOrigin = _nextBeat = Time.unscaledTime;
            _metronomeRoutine = StartCoroutine(MetronomeLoop());
        }

        private void OnDisable()
        {
            if (VolumeInputManager.Instance != null)
            {
                VolumeInputManager.Instance.OnLightPulse -= HandleLightPulse;
                VolumeInputManager.Instance.OnHeavyPulse -= HandleHeavyPulse;
            }

            if (_metronomeRoutine != null)
            {
                StopCoroutine(_metronomeRoutine);
                _metronomeRoutine = null;
            }
        }

        public float NextBeatTime(float atOrAfter) =>
            _gridOrigin + Mathf.Ceil((atOrAfter - _gridOrigin) / SecondsPerBeat - 0.001f) * SecondsPerBeat;

        public void StartMetronome()
        {
            _gridOrigin = _nextBeat = Time.unscaledTime;
            _metronomeOn = true;
        }

        public void StopMetronome() => _metronomeOn = false;

        public void PlayStrong(PulseType type) =>
            VibrateManual(type == PulseType.StrongShort ? StrongShortMs : StrongLongMs, StrongAmplitude);

        public void PlayGameOver() => VibrateManual(GameOverMs, GameOverAmplitude);

        // Rebasing the grid on the upcoming beat keeps the tempo change phase-continuous.
        public void SetBpm(float bpm)
        {
            _gridOrigin = _nextBeat;
            _bpm = bpm;
        }

        private IEnumerator MetronomeLoop()
        {
            while (true)
            {
                if (!_metronomeOn)
                {
                    _nextBeat = Time.unscaledTime;
                    yield return null;
                    continue;
                }

                while (Time.unscaledTime < _nextBeat)
                {
                    yield return null;
                }

                if (Time.unscaledTime >= _metronomeMutedUntil)
                {
                    Vibrate(TickDurationMs, TickAmplitude);
                }

                _nextBeat += SecondsPerBeat;
            }
        }

        private void HandleLightPulse() => PlayStrong(PulseType.StrongShort);

        private void HandleHeavyPulse() => PlayStrong(PulseType.StrongLong);

        private void VibrateManual(long durationMs, int amplitude)
        {
            _metronomeMutedUntil = Time.unscaledTime + Mathf.Max(MetronomeSuppressSeconds, durationMs / 1000f + 0.05f);
            Vibrate(durationMs, amplitude);
        }

        private void Vibrate(long durationMs, int amplitude)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (_vibrator == null)
            {
                return;
            }

            using (var effectClass = new AndroidJavaClass("android.os.VibrationEffect"))
            using (var effect = effectClass.CallStatic<AndroidJavaObject>(
                       "createOneShot", durationMs, amplitude))
            {
                _vibrator.Call("vibrate", effect);
            }
#else
            Debug.Log($"[HapticMetronomePrototype] Vibrate({durationMs}ms, amplitude={amplitude})");
#endif
        }
    }
}
