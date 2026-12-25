using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TianDiZhanJiMissionCompleteUIController : UIControllerBase
{
	private ILBGamePlayerProcessingMissionBase m_missionData;

	private List<BagItem> m_items = new List<BagItem>(3);

	private CommonItemIconUIController[] m_itemCtrls = new CommonItemIconUIController[3];

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blackBgBtn;

	[AutoBind("./ShowEndButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_endBtn;

	[AutoBind("./Detail/GroupCompleted/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemGroup;

	[AutoBind("./Detail/GroupCompleted/ItemGroup/Dummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy1;

	[AutoBind("./Detail/GroupCompleted/ItemGroup/Dummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy2;

	[AutoBind("./Detail/GroupCompleted/ItemGroup/Dummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy3;

	public event Action<ILBGamePlayerProcessingMissionBase> EventOnCloseBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_blackBgBtn", OnCloseBtnClick);
		SetButtonClickListener("m_endBtn", OnCloseBtnClick);
		m_itemCtrls[0] = UIUtility.AttachCommonItemIconCtrl(m_itemDummy1.transform, p2: true, p3: false);
		m_itemCtrls[1] = UIUtility.AttachCommonItemIconCtrl(m_itemDummy2.transform, p2: true, p3: false);
		m_itemCtrls[2] = UIUtility.AttachCommonItemIconCtrl(m_itemDummy3.transform, p2: true, p3: false);
	}

	public override void Clear()
	{
		base.Clear();
	}

	public void RefreshView(ILBGamePlayerProcessingMissionBase p1)
	{
		m_missionData = p1;
		if (p1 == null)
		{
			return;
		}
		m_items.Clear();
		CommonLogicUtil.ConvertDropIdToBagItemBaseImp(p1._0024hje(), m_items);
		for (int i = 0; i < m_itemCtrls.Length; i++)
		{
			m_itemCtrls[i].SetActiveSafely(i < m_items.Count);
			if (i < m_items.Count)
			{
				m_itemCtrls[i].SetItemInfo(m_items.get_Item(i));
				m_itemCtrls[i].RegisterDefaultItemClick();
			}
		}
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		if (EventOnCloseBtnClick != null)
		{
			EventOnCloseBtnClick(m_missionData);
		}
	}
}
