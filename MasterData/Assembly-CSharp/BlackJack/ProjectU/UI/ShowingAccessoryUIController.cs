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

	public void InitCtrl(Action<UIControllerBase> _1, Action<UIControllerBase> _1)
	{
		m_scrollItem.Init(this);
		m_scrollItem.EventOnUIItemNeedFill = _1;
		m_itemCtrl.Init();
		m_itemCtrl.RegisterItemClickEvent(_1);
	}

	public void SetItem(InstanceBagItem _1, CareerType _1, bool _1, bool _1)
	{
		InsItem = _1;
		m_itemCtrl.SetActiveSafely(_1: true);
		m_itemCtrl.SetItemInfo(_1, BattleHelper._0024xUb(), _1: false);
		bool flag = SelectAccessoriesUIController.CanAccessoryBeEquipped(_1.m_itemId, _1);
		m_itemCtrl.SetDark(!flag);
		m_isInFormation.SetActiveSafely(_1);
		SetCheckFrame(_1);
	}

	public void SetEmpty()
	{
		InsItem = null;
		m_itemCtrl.SetActiveSafely(_1: false);
		SetCheckFrame(_1: false);
	}

	public void SetCheckFrame(bool _1)
	{
		m_itemCtrl.ShowCheckFrame(_1);
	}
}
