using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class UIRCollectSoundVoiceItemUIController : RollScrollItem
{
	private int m_voiceId;

	private int m_index;

	[AutoBind("./ShuText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_indexText;

	[AutoBind("./CommonText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./SelectedText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText2;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl;

	[AutoBind("./TypeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_typeStateCtrl;

	[AutoBind("./SelectedTime", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	[AutoBind("./CommonTime", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText2;

	public int VoiceId => m_voiceId;

	public event Action<int> EventOnVoiceItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Init()
	{
		m_button.OnClick.RemoveListener(OnButtonClick);
		m_button.OnClick.AddListener(OnButtonClick);
	}

	public override void SetSelectState(bool _1)
	{
		base.SetSelectState(_1);
	}

	public void UpdateItem(int _1, int _1)
	{
		m_voiceId = _1;
		m_index = _1;
		m_indexText.SetTextSafely(_1 + 1);
		ConfigDataULRBoxCDVoiceInfo configDataULRBoxCDVoiceInfo = ConfigDataLoader.Instance.GetConfigDataULRBoxCDVoiceInfo(m_voiceId);
		m_titleText.SetTextSafely(configDataULRBoxCDVoiceInfo.Title);
		m_titleText2.SetTextSafely(configDataULRBoxCDVoiceInfo.Title);
		m_typeStateCtrl.SetToUIStateExtra((configDataULRBoxCDVoiceInfo.VoiceType == ULRBoxCDVoiceType.ULRBoxCDVoiceType_Music) ? "Music" : "Voice");
		int voiceLength = UIRCollectSoundUtils.GetVoiceLength(_1);
		TimeSpan timeSpan = new TimeSpan(0, 0, voiceLength);
		m_timeText.SetTextSafely($"{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}");
		m_timeText2.SetTextSafely($"{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}");
	}

	public void RefreshItem(int _1)
	{
		m_selectStateCtrl.SetToUIStateExtra((_1 == m_voiceId) ? "Selected" : "Common");
	}

	private void OnButtonClick()
	{
		if (EventOnVoiceItemClick != null)
		{
			EventOnVoiceItemClick(m_voiceId);
		}
	}
}
