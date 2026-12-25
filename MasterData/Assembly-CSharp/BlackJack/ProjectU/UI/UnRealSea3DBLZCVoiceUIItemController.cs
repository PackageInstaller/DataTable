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

	public void UpdateInfo(int p1, int p2, ConfigDataUnrealSeaAnniversaryVoiceInfo p3)
	{
		m_voiceCnf = p3;
		ConfigDataCharacterPerformanceInfo configDataCharacterPerformanceInfo = ((p3 == null) ? null : ConfigDataLoader.Instance.GetConfigDataCharacterPerformanceInfo(p3.PerformanceId));
		if (configDataCharacterPerformanceInfo != null)
		{
			bool flag = GameStaticVar.gamePlayer._0024BAe(p3.ID);
			m_numberText.text = UIUtility.GetChineseNumbers(p2 + 1);
			m_descStateCtrl.SetToUIStateExtra(flag ? "Normal" : "Lock");
			m_nameText.text = configDataCharacterPerformanceInfo.Name;
			m_contentText.text = configDataCharacterPerformanceInfo.Word;
			m_unlockText.text = configDataCharacterPerformanceInfo.UnlockDesc;
			bool p4 = flag && !CharacterLifeRedMarkUtil.HaveReaded(configDataCharacterPerformanceInfo);
			m_redMark.SetActiveSafely(p4);
		}
	}

	private void OnItemClick()
	{
		m_redMark.SetActiveSafely(p2: false);
		if (EventOnVoiceItemClick != null)
		{
			EventOnVoiceItemClick(m_voiceCnf);
		}
	}
}
