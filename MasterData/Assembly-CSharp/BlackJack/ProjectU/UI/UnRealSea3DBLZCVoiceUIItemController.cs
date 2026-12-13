using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class UnRealSea3DBLZCVoiceUIItemController : UIControllerBase
{
	public ConfigDataUnrealSeaAnniversaryVoiceInfo m_voiceCnf;

	public Action<ConfigDataUnrealSeaAnniversaryVoiceInfo> EventOnVoiceItemClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_descStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./SignImage/NameText (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numberText;

	[AutoBind("./TextName", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./NameGroup/TextContent", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_contentText;

	[AutoBind("./NameGroupGray/TextContent", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlockText;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_redMark;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button.onClick.AddListener(OnItemClick);
	}

	public void UpdateInfo(int _1, int _1, ConfigDataUnrealSeaAnniversaryVoiceInfo _1)
	{
		m_voiceCnf = _1;
		ConfigDataCharacterPerformanceInfo configDataCharacterPerformanceInfo = ((_1 == null) ? null : ConfigDataLoader.Instance.GetConfigDataCharacterPerformanceInfo(_1.PerformanceId));
		if (configDataCharacterPerformanceInfo != null)
		{
			bool flag = GameStaticVar.gamePlayer._0024iuD(_1.ID);
			m_numberText.text = UIUtility.GetChineseNumbers(_1 + 1);
			m_descStateCtrl.SetToUIStateExtra(flag ? "Normal" : "Lock");
			m_nameText.text = configDataCharacterPerformanceInfo.Name;
			m_contentText.text = configDataCharacterPerformanceInfo.Word;
			m_unlockText.text = configDataCharacterPerformanceInfo.UnlockDesc;
			bool flag2 = flag && !CharacterLifeRedMarkUtil.HaveReaded(configDataCharacterPerformanceInfo);
			m_redMark.SetActiveSafely(flag2);
		}
	}

	private void OnItemClick()
	{
		m_redMark.SetActiveSafely(_1: false);
		if (EventOnVoiceItemClick != null)
		{
			EventOnVoiceItemClick(m_voiceCnf);
		}
	}
}
