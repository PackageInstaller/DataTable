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

	public void UpdateView(CharacterShowInfo _1, ConfigDataCharacterLifeData _1)
	{
		if (_1 != null && _1 != null)
		{
			lifeData = _1;
			bool flag = CharacterLifeRedMarkUtil.HaveReaded(_1);
			UpdateInfo(ConfigDataUtils._0024kGb(_1.TitleStrKey), ConfigDataUtils._0024kGb(_1.SmallTitleStrKey), flag, _1.UnlockValue);
		}
	}

	public void UpdateView(CharacterShowInfo _1, ConfigDataCharacterPerformanceInfo _1, int _1)
	{
		if (_1 != null && _1 != null)
		{
			voiceData = _1;
			bool flag = CharacterLifeRedMarkUtil.HaveReaded(_1);
			string text = ConfigDataUtils._0024kGb(_1.NameStrKey);
			UpdateInfo(text, string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_CharacterLifeVoiceItem), UIUtility.GetChineseNumbers(_1 + 1)), flag, voiceData.UnlockValue);
		}
	}

	private void UpdateInfo(string _1, string _1, bool _1, List<ConditionInfo> _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return;
		}
		isUnlock = projectUPlayerContext.GamePlayer._0024kkD(_1, out var _);
		m_descStateCtrl.SetToUIStateExtra(isUnlock ? "Normal" : "Lock");
		if (!isUnlock)
		{
			foreach (ConditionInfo item in _1)
			{
				int _3 = 0;
				if (!projectUPlayerContext.GamePlayer._0024JkD(item, out _3))
				{
					string text = ((voiceData != null) ? voiceData.UnlockDesc : string.Empty);
					if (item.CondType != ConditionType.ConditionType_UnrealSeaAnniseraryActionCompleted)
					{
						text = ConditionDescribe.GetStringFromCondition(item, _3);
					}
					m_lockText.text = text;
					break;
				}
			}
		}
		bool flag = isUnlock && !_1;
		m_redMark.SetActiveSafely(flag);
		m_nameText.text = _1;
		m_numberText.text = _1;
	}

	private void OnItemClick()
	{
		m_redMark.SetActiveSafely(_1: false);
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
