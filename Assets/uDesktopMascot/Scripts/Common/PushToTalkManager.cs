using UnityEngine;
using UnityEngine.InputSystem;

namespace uDesktopMascot
{
    /// <summary>
    /// プッシュトゥートークキーを監視し ChatDialog を制御する
    /// </summary>
    public class PushToTalkManager : MonoBehaviour
    {
        [SerializeField] private ChatDialog chatDialog;
        private Key _currentKey = Key.Space;
        private string _lastKeyString;

        private void Start()
        {
            if (chatDialog == null)
            {
                chatDialog = FindObjectOfType<ChatDialog>(true);
            }
            _lastKeyString = string.Empty;
        }

        private void Update()
        {
            if (chatDialog == null) return;

            UpdateKey();
            var keyboard = Keyboard.current;
            if (keyboard == null) return;

            var keyControl = keyboard[_currentKey];
            if (keyControl.wasPressedThisFrame)
            {
                chatDialog.StartPushToTalk();
            }
            if (keyControl.wasReleasedThisFrame)
            {
                chatDialog.StopPushToTalk();
            }
        }

        private void UpdateKey()
        {
            var keyStr = ApplicationSettings.Instance.Chat.PushToTalkKey;
            if (keyStr != _lastKeyString)
            {
                if (!System.Enum.TryParse(keyStr, true, out _currentKey))
                {
                    _currentKey = Key.Space;
                }
                _lastKeyString = keyStr;
            }
        }
    }
}
