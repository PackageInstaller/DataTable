using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ComposeLianHuaMultiSuccessUIController : UIControllerBase
{
	private List<ComposeLianHuaMultiSuccessItemUIController> m_itemCtrlList = new List<ComposeLianHuaMultiSuccessItemUIController>();

	private Action m_weaponSueecssEndAction;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_composeSuccessStateCtrl;

	[AutoBind("./MainGroup/AllItem", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_composeSuccessItemsRoot;

	[AutoBind("./ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_composeSuccessCloseButton;

	public void ShowComposeSuccess(List<BagItem> _1)
	{
		if (_1.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < m_itemCtrlList.Count; i++)
		{
			if (i < _1.Count)
			{
				m_itemCtrlList.get_Item(i).SetItemInfo(_1.get_Item(i));
				m_itemCtrlList.get_Item(i).SetActiveSafely(_1: true);
			}
			else
			{
				m_itemCtrlList.get_Item(i).SetActiveSafely(_1: false);
			}
		}
		m_composeSuccessStateCtrl.SetToUIStateExtra("Show");
	}

	public void ShowWeaponSuccess(StaticActor _1, Action _1 = null)
	{
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _1._0024WDC();
		m_weaponSueecssEndAction = _1;
		for (int i = 0; i < m_itemCtrlList.Count; i++)
		{
			if (i == 0)
			{
				m_itemCtrlList.get_Item(i).SetItemInfo(null, configDataWeaponGradeInfo);
			}
			else
			{
				m_itemCtrlList.get_Item(i).SetActiveSafely(_1: false);
			}
		}
		m_composeSuccessStateCtrl.SetToUIStateExtra("Show");
	}

	private void OnComposeSuccessCloseCb()
	{
		m_composeSuccessStateCtrl.SetToUIStateExtra("Close");
		if (m_weaponSueecssEndAction != null)
		{
			m_weaponSueecssEndAction();
		}
		m_weaponSueecssEndAction = null;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_composeSuccessCloseButton.onClick.AddListener(OnComposeSuccessCloseCb);
		for (int i = 0; i < m_composeSuccessItemsRoot.transform.childCount; i++)
		{
			ComposeLianHuaMultiSuccessItemUIController item = m_composeSuccessItemsRoot.GetChild(i).gameObject.AddPrefabController<ComposeLianHuaMultiSuccessItemUIController>();
			m_itemCtrlList.Add(item);
		}
	}
}
