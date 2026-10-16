using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BZZT.Haptics;
using BZZT.Input;

namespace BZZT.Game
{
    public enum PulseType { StrongShort, StrongLong }

    public class SequenceManager : MonoBehaviour
    {
        private const int CountdownBeats = 3;
        private const int BeatsPerStep = 2;
        private const float StartBpm = 100f;
        private const float BpmStep = 3f;
        private const int BreatherBeats = 4;
        private const float MaxBpm = 160f;
        private const float GameOverEchoDelay = 0.15f;

        public enum State { Idle, Countdown, Playback, Player, GameOver }

        public int Score { get; private set; }
        public State CurrentState { get; private set; }

        private readonly List<PulseType> _sequence = new List<PulseType>();
        private HapticMetronomePrototype _haptics;
        private int _inputIndex;
        private float _bpm;

        private void Start()
        {
            _haptics = FindFirstObjectByType<HapticMetronomePrototype>();
            VolumeInputManager.Instance.OnLightPulse += HandleLight;
            VolumeInputManager.Instance.OnHeavyPulse += HandleHeavy;
            CurrentState = State.Idle;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            Screen.orientation = ScreenOrientation.Portrait;
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                Interrupt();
            }
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
            {
                Interrupt();
            }
        }

        private void Interrupt()
        {
            if (CurrentState == State.Idle || CurrentState == State.GameOver || _haptics == null)
            {
                return;
            }

            StopAllCoroutines();
            _haptics.StopMetronome();
            CurrentState = State.Idle;
        }

        private void OnDestroy()
        {
            if (VolumeInputManager.Instance != null)
            {
                VolumeInputManager.Instance.OnLightPulse -= HandleLight;
                VolumeInputManager.Instance.OnHeavyPulse -= HandleHeavy;
            }
        }

        private void StartRun()
        {
            StopAllCoroutines();
            Score = 0;
            _bpm = StartBpm;
            _haptics.SetBpm(_bpm);
            _sequence.Clear();
            _sequence.Add(PulseType.StrongShort);
            StartCoroutine(Countdown());
        }

        private void AddRandomPulse() => _sequence.Add((PulseType)Random.Range(0, 2));

        private IEnumerator Countdown()
        {
            CurrentState = State.Countdown;
            yield return null;
            float t = _haptics.NextBeatTime(Mathf.Max(Time.unscaledTime, _haptics.SilentUntil)) + _haptics.SecondsPerBeat * CountdownBeats;

            while (Time.unscaledTime < t)
            {
                yield return null;
            }

            yield return Playback(t);
        }

        private IEnumerator Playback(float t)
        {
            CurrentState = State.Playback;
            float step = _haptics.SecondsPerBeat * BeatsPerStep;

            foreach (var pulse in _sequence)
            {
                while (Time.unscaledTime < t)
                {
                    yield return null;
                }

                _haptics.PlayStrong(pulse);
                t += step;
            }

            while (Time.unscaledTime < t - _haptics.SecondsPerBeat)
            {
                yield return null;
            }

            _inputIndex = 0;
            CurrentState = State.Player;
        }

        private void HandleLight() => HandleInput(PulseType.StrongShort);

        private void HandleHeavy() => HandleInput(PulseType.StrongLong);

        private void HandleInput(PulseType input)
        {
            switch (CurrentState)
            {
                case State.Idle:
                case State.GameOver:
                    _haptics.StartMetronome();
                    StartRun();
                    break;
                case State.Player:
                    if (input != _sequence[_inputIndex])
                    {
                        StartCoroutine(GameOver());
                    }
                    else if (++_inputIndex == _sequence.Count)
                    {
                        Score++;
                        _haptics.SetBpm(_bpm = Mathf.Min(_bpm + BpmStep, MaxBpm));
                        AddRandomPulse();
                        StartCoroutine(Playback(_haptics.NextBeatTime(Time.unscaledTime) + _haptics.SecondsPerBeat * BreatherBeats));
                    }

                    break;
            }
        }

        private IEnumerator GameOver()
        {
            CurrentState = State.GameOver;
            _haptics.StopMetronome();
            yield return new WaitForSecondsRealtime(GameOverEchoDelay);
            _haptics.PlayGameOver();
        }
    }
}
