using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ShowingAccessoryUIController : UIControllerBase
{
	[AutoBind("./CommonItemIconUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	private CommonItemIconUIController m_itemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollItemBaseUIController m_scrollItem;

	[AutoBind("./CommonItemIconUIPrefab/Detail/OnBoardGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_isInFormation;

	public int ItemIndex => m_scrollItem.ItemIndex;

	public InstanceBagItem InsItem { get; private set; }

	public void InitCtrl(Action<UIControllerBase> p1, Action<UIControllerBase> p2)
	{
		m_scrollItem.Init(this);
		m_scrollItem.EventOnUIItemNeedFill = p2;
		m_itemCtrl.Init();
		m_itemCtrl.RegisterItemClickEvent(p1);
	}

	public void SetItem(InstanceBagItem p1, CareerType p2, bool p3, bool p4)
	{
		InsItem = p1;
		m_itemCtrl.SetActiveSafely(p2: true);
		m_itemCtrl.SetItemInfo(p1, BattleHelper._0024EVb(), p3: false);
		bool flag = SelectAccessoriesUIController.CanAccessoryBeEquipped(p1.m_itemId, p2);
		m_itemCtrl.SetDark(!flag);
		m_isInFormation.SetActiveSafely(p3);
		SetCheckFrame(p4);
	}

	public void SetEmpty()
	{
		InsItem = null;
		m_itemCtrl.SetActiveSafely(p2: false);
		SetCheckFrame(p1: false);
	}

	public void SetCheckFrame(bool p1)
	{
		m_itemCtrl.ShowCheckFrame(p1);
	}
}
