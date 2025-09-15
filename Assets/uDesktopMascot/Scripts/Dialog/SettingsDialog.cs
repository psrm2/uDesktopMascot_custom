using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace uDesktopMascot
{
    /// <summary>
    /// アプリケーション設定をGUIから変更するダイアログ
    /// </summary>
    public class SettingsDialog : DialogBase
    {
        [SerializeField] private Slider voiceVolumeSlider;
        [SerializeField] private TMP_InputField pushToTalkKeyField;
        [SerializeField] private Button applyButton;

        private protected override void OnEnable()
        {
            base.OnEnable();
            applyButton.onClick.AddListener(ApplySettings);
        }

        private protected override void OnDisable()
        {
            base.OnDisable();
            applyButton.onClick.RemoveListener(ApplySettings);
        }

        /// <summary>
        /// ダイアログ初期化時に現在の設定値をUIへ反映
        /// </summary>
        public override void Initialize()
        {
            base.Initialize();
            voiceVolumeSlider.value = ApplicationSettings.Instance.Sound.VoiceVolume;
            pushToTalkKeyField.text = ApplicationSettings.Instance.Chat.PushToTalkKey;
        }

        /// <summary>
        /// 入力された設定を適用し保存
        /// </summary>
        private void ApplySettings()
        {
            ApplicationSettings.Instance.Sound.VoiceVolume = voiceVolumeSlider.value;
            ApplicationSettings.Instance.Chat.PushToTalkKey = pushToTalkKeyField.text;
            ApplicationSettings.Instance.SaveSettings();
        }
    }
}
