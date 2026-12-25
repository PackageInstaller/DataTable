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

	public void Init(BaoQingTianClueItemParam p1, Action<int> p2)
	{
		m_param = p1;
		EventOnButtonClick = null;
		EventOnButtonClick += p2;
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

	public void UpdateItem(int p1, int p2)
	{
		ConfigDataBaoQingTianNoteInfo configDataBaoQingTianNoteInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianNoteInfo(ConfigId);
		if (configDataBaoQingTianNoteInfo == null || p1 != configDataBaoQingTianNoteInfo.CaseId || p2 != PageIndex)
		{
			gameObject.SetActiveSafely(p2: false);
		}
		else if (m_mainStateCtrl != null)
		{
			gameObject.SetActiveSafely(p2: true);
			m_mainStateCtrl.SetToUIStateExtra((!IsUnlock) ? "Lock" : "Show", !IsNeedPlayUnlockAni(p1, p2));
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
			gameObject.SetActiveSafely(p2: true);
		}
	}

	public bool IsNeedPlayUnlockAni(int p1, int p2)
	{
		if (!BaoQTUtilty.GetClueReadList().Contains(ConfigId) && IsUnlock && p2 == PageIndex)
		{
			return p1 == CaseId;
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
