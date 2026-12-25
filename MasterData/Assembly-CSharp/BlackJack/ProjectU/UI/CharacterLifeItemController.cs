using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CharacterLifeItemController : MonoBehaviour
{
	public CommonUIStateController m_descStateCtrl;

	public ButtonEx m_button;

	public GameObject m_redMark;

	public Text m_numberText;

	public Text m_nameText;

	public Text m_lockText;

	public ConfigDataCharacterLifeData lifeData { get; private set; }

	public ConfigDataCharacterPerformanceInfo voiceData { get; private set; }

	public bool isUnlock { get; private set; }

	public event Action<ConfigDataCharacterLifeData> EventOnTextItemClick;

	public event Action<ConfigDataCharacterPerformanceInfo> EventOnVoiceItemClick;

	private void Awake()
	{
		m_descStateCtrl = transform.GetComponent<CommonUIStateController>();
		m_button = transform.GetComponent<ButtonEx>();
		m_redMark = transform.Find("RedMark").gameObject;
		m_numberText = transform.Find("NameGroup/SignImage/NumberText").GetComponent<Text>();
		m_nameText = transform.Find("NameGroup/NameText").GetComponent<Text>();
		m_lockText = transform.Find("LockGroup/Text").GetComponent<Text>();
		m_button.onClick.AddListener(OnItemClick);
	}

	public void UpdateView(CharacterShowInfo p1, ConfigDataCharacterLifeData p2)
	{
		if (p2 != null && p1 != null)
		{
			lifeData = p2;
			bool p3 = CharacterLifeRedMarkUtil.HaveReaded(p2);
			UpdateInfo(ConfigDataUtils._0024Shb(p2.TitleStrKey), ConfigDataUtils._0024Shb(p2.SmallTitleStrKey), p3, p2.UnlockValue);
		}
	}

	public void UpdateView(CharacterShowInfo p1, ConfigDataCharacterPerformanceInfo p2, int p3)
	{
		if (p2 != null && p1 != null)
		{
			voiceData = p2;
			bool p4 = CharacterLifeRedMarkUtil.HaveReaded(p2);
			string p5 = ConfigDataUtils._0024Shb(p2.NameStrKey);
			UpdateInfo(p5, string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_CharacterLifeVoiceItem), UIUtility.GetChineseNumbers(p3 + 1)), p4, voiceData.UnlockValue);
		}
	}

	private void UpdateInfo(string p1, string p2, bool p3, List<ConditionInfo> p4)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return;
		}
		isUnlock = projectUPlayerContext.GamePlayer._0024cQD(p4, out var _);
		m_descStateCtrl.SetToUIStateExtra(isUnlock ? "Normal" : "Lock");
		if (!isUnlock)
		{
			foreach (ConditionInfo item in p4)
			{
				int p6 = 0;
				if (!projectUPlayerContext.GamePlayer._0024BQD(item, out p6))
				{
					string text = ((voiceData != null) ? voiceData.UnlockDesc : string.Empty);
					if (item.CondType != ConditionType.ConditionType_UnrealSeaAnniseraryActionCompleted)
					{
						text = ConditionDescribe.GetStringFromCondition(item, p6);
					}
					m_lockText.text = text;
					break;
				}
			}
		}
		bool p7 = isUnlock && !p3;
		m_redMark.SetActiveSafely(p7);
		m_nameText.text = p1;
		m_numberText.text = p2;
	}

	private void OnItemClick()
	{
		m_redMark.SetActiveSafely(p2: false);
		if (lifeData != null && EventOnTextItemClick != null)
		{
			EventOnTextItemClick(lifeData);
		}
		if (voiceData != null && EventOnVoiceItemClick != null)
		{
			EventOnVoiceItemClick(voiceData);
		}
	}
}
