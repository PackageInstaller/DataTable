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

public class FaBaoMainLockCtrl : UIControllerBase
{
	private ConfigDataFaBaoInfo m_conf;

	private GameObjectPool<FaBaoMainItemLockCtrl> m_itemsCtrls = new GameObjectPool<FaBaoMainItemLockCtrl>();

	private List<GameObject> m_objLst = new List<GameObject>();

	public Action<int> EventOnUnlock;

	[AutoBind("./LockMag/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy1;

	[AutoBind("./LockMag/ItemDummy1/ItemLittle (1)", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemLittle;

	[AutoBind("./LockMag/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy2;

	[AutoBind("./LockMag/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy3;

	[AutoBind("./LockMag/ItemDummy4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy4;

	[AutoBind("./LockMag/ItemDummy5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy5;

	[AutoBind("./LockMag/ItemDummy5/ItemLock", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemLock;

	[AutoBind("./LockMag/ItemDummy5/ItemLock", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_redCmp;

	[AutoBind("./ImageBG", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_imageBG;

	public event Action<ItemType, int, int> EventWeaponShowMat;

	public void ShowView(ConfigDataFaBaoInfo p1, bool p2)
	{
		m_conf = p1;
		if (p1.UnlockNeedItems == null || p1.UnlockNeedItems.Count == 0)
		{
			gameObject.SetActiveSafely(p2: false);
			return;
		}
		gameObject.SetActiveSafely(p2: true);
		ShowInternal();
		m_redCmp._0024oPb(0, p1.ID.ToString());
		m_redCmp._0024nPb();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemsCtrls.Setup(m_itemLittle.gameObject, m_itemDummy1);
		m_itemLock.onClick.AddListener(OnUnLockCb);
		m_objLst.Add(m_itemDummy1);
		m_objLst.Add(m_itemDummy2);
		m_objLst.Add(m_itemDummy3);
		m_objLst.Add(m_itemDummy4);
		m_itemLittle.SetActiveSafely(p2: false);
	}

	private void ShowInternal()
	{
		m_itemsCtrls.Deactive();
		foreach (GameObject item in m_objLst)
		{
			item.SetActiveSafely(p2: false);
		}
		for (int i = 0; i < m_objLst.Count && i < m_conf.UnlockNeedItems.Count; i++)
		{
			bool p = false;
			FaBaoMainItemLockCtrl faBaoMainItemLockCtrl = m_itemsCtrls.Allocate(out p, m_objLst.get_Item(i));
			if (p)
			{
				faBaoMainItemLockCtrl.EventOnUnClick += OnEventOnUnClick;
			}
			faBaoMainItemLockCtrl.ShowView(m_conf.UnlockNeedItems.get_Item(i));
			m_objLst.get_Item(i).SetActiveSafely(p2: true);
		}
	}

	private void OnEventOnUnClick(ItemInfo p1)
	{
		if (EventWeaponShowMat != null)
		{
			EventWeaponShowMat(p1.ItemType, p1.ItemId, p1.Count);
		}
	}

	private void OnUnLockCb()
	{
		if (EventOnUnlock != null && m_conf != null)
		{
			EventOnUnlock(m_conf.ID);
		}
	}
}
