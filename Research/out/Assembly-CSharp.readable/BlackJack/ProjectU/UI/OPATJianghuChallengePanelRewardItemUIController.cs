using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATJianghuChallengePanelRewardItemUIController : UIControllerBase
{
	private CommonItemIconUIController m_itemIconCtrl;

	protected int m_challengeId;

	protected int m_index;

	protected int m_process;

	protected int m_dropId;

	protected bool m_isGot;

	protected bool m_canGet;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_rect;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./ItemRoot", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_itemIconRoot;

	[AutoBind("./Image01/Text01", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_achieveCountText;

	[AutoBind("./ProfTagImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redMask;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	public int Index => m_index;

	public bool CanGetOrGot
	{
		get
		{
			if (!m_isGot)
			{
				return m_canGet;
			}
			return true;
		}
	}

	public event Action<UIControllerBase> EventOnButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_itemIconRoot != null)
		{
			CommonItemIconUIController.CreateItemIcon(m_itemIconRoot.transform, null);
		}
	}

	public void Init()
	{
		m_itemIconCtrl = null;
		if (m_itemIconRoot != null)
		{
			m_itemIconCtrl = m_itemIconRoot.GetComponentInChildren<CommonItemIconUIController>(m_itemIconRoot);
		}
		if (m_itemIconCtrl != null)
		{
			m_itemIconCtrl.Init();
			m_itemIconCtrl.RegisterItemClickEvent(OnItemIconClick);
		}
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
		EventOnButtonClick = null;
	}

	public void UpdateItem(int p1, int p2, int p3, int p4)
	{
		m_challengeId = p1;
		m_process = p3;
		m_index = p2;
		m_dropId = p4;
		m_isGot = false;
		m_canGet = CanGetReward();
		m_stateCtrl.SetToUIStateExtra(m_isGot ? "Got" : "Normal");
		m_achieveCountText.SetTextSafely(p3);
		List<ItemInfo> list = new List<ItemInfo>();
		UIUtility.AddItemInfoToListByDropGroup(p4, list);
		if (list != null && list.Count > 0 && m_itemIconRoot != null)
		{
			m_itemIconCtrl.SetItemInfo(list.get_Item(0));
		}
		m_redMask.SetActiveSafely(m_canGet);
	}

	public void RefreshItem()
	{
		UpdateItem(m_challengeId, m_index, m_process, m_dropId);
	}

	public void UpdatePos(float p1)
	{
		float x = (m_rect.parent as RectTransform).rect.width * p1;
		Vector2 anchoredPosition = m_rect.anchoredPosition;
		anchoredPosition.x = x;
		m_rect.anchoredPosition = anchoredPosition;
	}

	protected virtual bool CanGetReward()
	{
		int p = 0;
		bool result = GameStaticVar.gamePlayer._0024tPD(m_challengeId, m_index + 1, out p);
		m_isGot = p == 12240;
		return result;
	}

	private void OnItemIconClick(UIControllerBase p1)
	{
		OnButtonClick();
	}

	private void OnButtonClick()
	{
		if (!m_canGet)
		{
			List<ItemInfo> list = new List<ItemInfo>();
			UIUtility.AddItemInfoToListByDropGroup(m_dropId, list);
			if (list.Count == 0)
			{
				return;
			}
			if (list.Count == 1)
			{
				CommonUITask.Instance.ShowItemDescView(list.get_Item(0).ItemType, list.get_Item(0).ItemId, gameObject);
				return;
			}
			List<BagItem> list2 = new List<BagItem>();
			foreach (ItemInfo item in list)
			{
				list2.Add(new BagItem(item.ItemType, item.ItemId, item.Count));
			}
			PreviewRewardUITask.StartUITask(null, list2);
		}
		else if (EventOnButtonClick != null)
		{
			EventOnButtonClick(this);
		}
	}
}
