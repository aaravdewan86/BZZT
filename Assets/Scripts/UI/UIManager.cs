using UnityEngine;
using BZZT.Game;

namespace BZZT.UI
{
    public class UIManager : MonoBehaviour
    {
        private const string HighKey = "HighScore";
        private const string LastKey = "LastRunScore";
        private const int TitleSize = 80;
        private const int ScoreSize = 45;
        private const int PromptSize = 35;
        private const int ButtonSize = 35;
        private const int HandbookSize = 30;
        private const float RefWidth = 1080f;
        private const float RefHeight = 2340f;
        private const string HandbookText =
            "How To Play\n\n" +
            "The Metronome: A Constant, Faint Background Pulse Means The Game Is Active.\n\n" +
            "The Sequence: The Game Will Play A Pattern Of Strong Pulses On The Beat.\n\n" +
            "Your Turn: Wait For The Sequence To Finish, Then Echo The Pattern Exactly.\n\n" +
            "Controls: Volume Up = Short Pulse | Volume Down = Long Pulse.\n\n" +
            "Match the sequence to score. Wrong input means loss.";
        private const float PeekSeconds = 2f;
        private const float PeekFadeSeconds = 0.5f;
        private const float TripleTapWindow = 0.8f;

        private SequenceManager _game;
        private SequenceManager.State _lastState;
        private GUIStyle _style;
        private GUIStyle _wrapStyle;
        private int _high;
        private int _last;
        private float _peekUntil;
        private float _lastTitleTap;
        private int _titleTaps;
        private bool _handbook;
        private float _w;
        private float _h;

        private void Start()
        {
            var cam = Camera.main;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;

            _game = FindFirstObjectByType<SequenceManager>();
            _high = PlayerPrefs.GetInt(HighKey);
            _last = PlayerPrefs.GetInt(LastKey);
            _lastState = _game.CurrentState;
        }

        private void Update()
        {
            var state = _game.CurrentState;
            if (state != _lastState)
            {
                if (state == SequenceManager.State.GameOver)
                {
                    SaveScore();
                }

                if (state != SequenceManager.State.Idle)
                {
                    _handbook = false;
                }

                _lastState = state;
            }

            if (IsActivePlay(state) && UnityEngine.Input.GetMouseButtonDown(0))
            {
                _peekUntil = Time.unscaledTime + PeekSeconds;
            }
        }

        private static bool IsActivePlay(SequenceManager.State state) =>
            state != SequenceManager.State.Idle && state != SequenceManager.State.GameOver;

        private void SaveScore()
        {
            _last = _game.Score;
            _high = Mathf.Max(_high, _last);
            PlayerPrefs.SetInt(LastKey, _last);
            PlayerPrefs.SetInt(HighKey, _high);
            PlayerPrefs.Save();
        }

        private void OnGUI()
        {
            if (_game == null)
            {
                return;
            }

            if (_style == null)
            {
                _style = new GUIStyle { alignment = TextAnchor.MiddleCenter };
                _style.normal.textColor = _style.hover.textColor = _style.active.textColor = _style.focused.textColor = Color.white;
                _wrapStyle = new GUIStyle(_style) { alignment = TextAnchor.MiddleCenter, wordWrap = true, fontSize = HandbookSize };
            }

            float scale = Mathf.Min(Screen.width / RefWidth, Screen.height / RefHeight);
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            _w = Screen.width / scale;
            _h = Screen.height / scale;

            float pulse = 0.35f + 0.65f * (Mathf.Sin(Time.unscaledTime * 3f) * 0.5f + 0.5f);
            var state = _game.CurrentState;

            if (state == SequenceManager.State.Idle)
            {
                if (_handbook)
                {
                    GUI.Label(new Rect(_w * 0.08f, _h * 0.1f, _w * 0.84f, _h * 0.8f), HandbookText, _wrapStyle);
                }
                else
                {
                    Line("BZZT", 0.4f, TitleSize);
                    TitleTripleTap();
                    Line($"HIGH: {_high}", 0.51f, ScoreSize);
                    Line($"LAST: {_last}", 0.55f, ScoreSize);
                    Line("Press any volume button to start", 0.92f, PromptSize, pulse);
                }

                _style.fontSize = ButtonSize;
                if (GUI.Button(new Rect(_w - 220f, 60f, 180f, ButtonSize * 1.5f), "[ ? ]", _style))
                {
                    _handbook = !_handbook;
                }
            }
            else if (state == SequenceManager.State.GameOver)
            {
                Line($"SCORE: {_game.Score}", 0.47f, ScoreSize);
                Line($"HIGH: {_high}", 0.51f, ScoreSize);
                Line("Press any button to retry", 0.65f, PromptSize, pulse);
            }
            else
            {
                float alpha = Mathf.Clamp01((_peekUntil + PeekFadeSeconds - Time.unscaledTime) / PeekFadeSeconds);
                if (alpha > 0f)
                {
                    Line($"SCORE: {_game.Score}", 0.47f, ScoreSize, alpha);
                    Line($"HIGH: {Mathf.Max(_high, _game.Score)}", 0.51f, ScoreSize, alpha);
                }
            }
        }

        private void TitleTripleTap()
        {
            var e = Event.current;
            if (e.type != EventType.MouseDown || !new Rect(_w * 0.25f, _h * 0.4f, _w * 0.5f, TitleSize * 1.5f).Contains(e.mousePosition))
            {
                return;
            }

            _titleTaps = Time.unscaledTime - _lastTitleTap > TripleTapWindow ? 1 : _titleTaps + 1;
            _lastTitleTap = Time.unscaledTime;
            if (_titleTaps >= 3)
            {
                _titleTaps = 0;
                _high = _last = 0;
                PlayerPrefs.SetInt(HighKey, 0);
                PlayerPrefs.SetInt(LastKey, 0);
                PlayerPrefs.Save();
            }
        }

        private void Line(string text, float y, float size, float alpha = 1f)
        {
            _style.fontSize = Mathf.RoundToInt(size);
            GUI.color = new Color(1f, 1f, 1f, alpha);
            GUI.Label(new Rect(0f, _h * y, _w, size * 1.5f), text, _style);
            GUI.color = Color.white;
        }
    }
}
