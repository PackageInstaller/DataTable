using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulSuItemCtrl : UIControllerBase
{
	public Action<SoulItemInfo> EventOnDeleteBtnClick;

	public Action<CommonItemIconUIController> EventOnItemTipClick;

	private CommonItemIconUIController m_itemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./SoulDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy;

	[AutoBind("./DeteleButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_deteleButton;

	public SoulItemInfo Info { get; private set; }

	public void ShowView(SoulItemInfo _1, List<int> _1, List<int> _1)
	{
		Info = _1;
		m_stateCtrl.SetToUIStateExtra((Info == null) ? "Empty" : "Normal");
		if (Info != null)
		{
			if (null == m_itemCtrl)
			{
				m_itemCtrl = UIUtility.AttachCommonItemIconCtrl(m_itemDummy, _1: true, _1: false, OnItemClick);
			}
			m_itemCtrl.SetItemInfo(Info, false);
			PropertySuHunCtrl.SuHunItemFillPropGroup(m_itemCtrl, _1, _1);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_deteleButton.onClick.AddListener(OnDeleteBtnClick);
	}

	private void OnItemClick(UIControllerBase _1)
	{
		if (EventOnItemTipClick != null)
		{
			EventOnItemTipClick(m_itemCtrl);
		}
	}

	private void OnDeleteBtnClick()
	{
		if (EventOnDeleteBtnClick != null)
		{
			EventOnDeleteBtnClick(Info);
		}
	}
}
