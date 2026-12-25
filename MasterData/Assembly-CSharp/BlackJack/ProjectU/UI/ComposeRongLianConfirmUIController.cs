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

public class ComposeRongLianConfirmUIController : UIControllerBase
{
	public Action EventOnClose;

	public Action EventOnConfirmAction;

	private List<BagItem> m_finalItems = new List<BagItem>();

	private Dictionary<BagItem, int> m_selectBagItems = new Dictionary<BagItem, int>();

	private GameObjectPool<ComposeRongLianConfirmItemUICtrl> m_selItemPools = new GameObjectPool<ComposeRongLianConfirmItemUICtrl>();

	private GameObjectPool<ComposeRongLianConfirmItemUICtrl> m_pool = new GameObjectPool<ComposeRongLianConfirmItemUICtrl>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackBGButton;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_confirmButton;

	[AutoBind("./Detail/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_cancelButton;

	[AutoBind("./Detail/CountGorup/CountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_countText;

	[AutoBind("./Detail/TopGroup/ItemListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Detail/TopGroup/ItemListScrollView/Viewport/Content/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemDummy;

	[AutoBind("./Detail/UnderGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_getItemGroup;

	[AutoBind("./Detail/UnderGroup/ItemGroup/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_getItemDummy;

	public void ShowView(Dictionary<BagItem, int> p1)
	{
		m_selectBagItems = p1;
		m_stateCtrl.SetToUIStateExtra("Show");
		ShowList();
	}

	public void Hide()
	{
		gameObject.SetActiveSafely(p2: false);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_cancelButton.onClick.AddListener(OnClose);
		m_confirmButton.onClick.AddListener(OnConfirm);
		m_selItemPools.Setup(m_itemDummy.gameObject, m_content);
		m_pool.Setup(m_getItemDummy.gameObject, m_getItemGroup);
		m_itemDummy.SetActiveSafely(p2: false);
		m_getItemDummy.SetActiveSafely(p2: false);
	}

	private void ShowList()
	{
		int p = 0;
		m_finalItems.Clear();
		ComposeUtils.GetComposeItems(m_selectBagItems, m_finalItems, ref p, ref p);
		ShowReward();
		m_countText.text = m_selectBagItems.Count + "/" + ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_DeComposeMaxNum);
	}

	private void ShowReward()
	{
		m_pool.Deactive();
		foreach (BagItem finalItem in m_finalItems)
		{
			bool p = false;
			m_pool.Allocate(out p).SetItemInfo(finalItem);
		}
		m_selItemPools.Deactive();
		foreach (KeyValuePair<BagItem, int> selectBagItem in m_selectBagItems)
		{
			bool p2 = false;
			m_selItemPools.Allocate(out p2).SetItemInfo(selectBagItem.Key, p2: false);
		}
	}

	private void OnClose()
	{
		Hide();
		if (EventOnClose != null)
		{
			EventOnClose();
		}
	}

	private void OnConfirm()
	{
		Hide();
		if (EventOnConfirmAction != null)
		{
			EventOnConfirmAction();
		}
	}
}
