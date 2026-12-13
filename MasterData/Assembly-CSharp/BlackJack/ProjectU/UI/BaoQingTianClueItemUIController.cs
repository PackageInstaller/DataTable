using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BaoQingTianClueItemUIController : UIControllerBase
{
	private BaoQingTianClueItemParam m_param;

	public CommonUIStateController m_mainStateCtrl;

	private const string m_showState = "Show";

	private const string m_lockState = "Lock";

	public ButtonEx m_buttonEx;

	public Button m_button;

	public int ConfigId => m_param.ClueConfigId;

	public int CaseId => ConfigDataLoader.Instance.GetConfigDataBaoQingTianNoteInfo(ConfigId)?.CaseId ?? 0;

	private int DialogueId
	{
		get
		{
			ConfigDataBaoQingTianNoteInfo configDataBaoQingTianNoteInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianNoteInfo(ConfigId);
			if (configDataBaoQingTianNoteInfo == null)
			{
				return 0;
			}
			if (!IsUnlock)
			{
				return configDataBaoQingTianNoteInfo.LockDialogueId;
			}
			return configDataBaoQingTianNoteInfo.UnlockDialogueId;
		}
	}

	public int PageIndex => m_param.PageIndex;

	private bool IsUnlock
	{
		get
		{
			if (BaoQTUtilty.GetCaseInfo(CaseId) == null)
			{
				return false;
			}
			return BaoQTUtilty.GetCaseNoteIdList(CaseId).Contains(ConfigId);
		}
	}

	private event Action<int> EventOnButtonClick;

	public void Init(BaoQingTianClueItemParam _1, Action<int> _1)
	{
		m_param = _1;
		EventOnButtonClick = null;
		EventOnButtonClick += _1;
		m_mainStateCtrl = gameObject.GetComponent<CommonUIStateController>();
		m_buttonEx = gameObject.GetComponent<ButtonEx>();
		if (m_buttonEx == null)
		{
			gameObject.AddComponent<EmptyImage>();
			m_button = gameObject.AddComponent<Button>();
			m_button.onClick.RemoveAllListeners();
			m_button.onClick.AddListener(OnButtonClick);
		}
		else
		{
			m_buttonEx.onClick.RemoveAllListeners();
			m_buttonEx.onClick.AddListener(OnButtonClick);
		}
		if (m_mainStateCtrl != null)
		{
			UIStateDesc uIStateDescByName = m_mainStateCtrl.GetUIStateDescByName("Show");
			UIStateDesc uIStateDescByName2 = m_mainStateCtrl.GetUIStateDescByName("Lock");
			if (uIStateDescByName == null)
			{
				m_mainStateCtrl.UIStateDescList.Add(new UIStateDesc
				{
					StateName = "Show",
					SetToShowGameObjectList = new List<GameObject> { gameObject }
				});
			}
			if (uIStateDescByName2 == null)
			{
				m_mainStateCtrl.UIStateDescList.Add(new UIStateDesc
				{
					StateName = "Lock"
				});
			}
		}
	}

	public void UpdateItem(int _1, int _1)
	{
		ConfigDataBaoQingTianNoteInfo configDataBaoQingTianNoteInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianNoteInfo(ConfigId);
		if (configDataBaoQingTianNoteInfo == null || _1 != configDataBaoQingTianNoteInfo.CaseId || _1 != PageIndex)
		{
			gameObject.SetActiveSafely(_1: false);
		}
		else if (m_mainStateCtrl != null)
		{
			gameObject.SetActiveSafely(_1: true);
			m_mainStateCtrl.SetToUIStateExtra((!IsUnlock) ? "Lock" : "Show", !IsNeedPlayUnlockAni(_1, _1));
		}
		else
		{
			gameObject.SetActiveSafely(IsUnlock);
		}
	}

	public void PlayUnlockAni()
	{
		if (m_mainStateCtrl != null)
		{
			m_mainStateCtrl.SetToUIStateExtra("Show");
		}
		else
		{
			gameObject.SetActiveSafely(_1: true);
		}
	}

	public bool IsNeedPlayUnlockAni(int _1, int _1)
	{
		if (!BaoQTUtilty.GetClueReadList().Contains(ConfigId) && IsUnlock && _1 == PageIndex)
		{
			return _1 == CaseId;
		}
		return false;
	}

	public void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(DialogueId);
		}
	}
}
