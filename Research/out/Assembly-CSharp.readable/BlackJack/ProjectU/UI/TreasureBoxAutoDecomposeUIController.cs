using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TreasureBoxAutoDecomposeUIController : UIControllerBase
{
	private GameObjectPool<TreasureBoxUIController> m_treasureBoxPool = new GameObjectPool<TreasureBoxUIController>();

	private GameObjectPool<TreasureBoxDecomposedItemUIController> m_treasureBoxdeComposedItemPool = new GameObjectPool<TreasureBoxDecomposedItemUIController>();

	public Action<bool> ActionOnAutoDecomposeConfirm;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./Detail/RecoveryGroup/UseButtonGroup/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cancelBtn;

	[AutoBind("./Detail/RecoveryGroup/UseButtonGroup/UseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmBtn;

	[AutoBind("./Detail/RecoveryGroup/BGImage/ItemScrollView/Viewport/Content/ItemDummy", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_treasureBoxItemProto;

	[AutoBind("./Detail/RecoveryGroup/BGImage/ItemScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_treasureBoxItemRoot;

	[AutoBind("./Detail/RecoveryGroup/ItemGroup/Item", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_decomposedItemProto;

	[AutoBind("./Detail/RecoveryGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_decomposedItemRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_treasureBoxPool.Setup(m_treasureBoxItemProto, m_treasureBoxItemRoot);
		m_treasureBoxdeComposedItemPool.Setup(m_decomposedItemProto, m_decomposedItemRoot);
		m_confirmBtn.AddClickListener(() =>
		{
			OnConfirmOrCancelBtnClick(p1: true);
		});
		m_cancelBtn.AddClickListener(() =>
		{
			OnConfirmOrCancelBtnClick(p1: false);
		});
	}

	public void ShowUI(List<BagItem> p1, List<ItemInfo> p2)
	{
		m_treasureBoxPool.Deactive();
		foreach (BagItem item in p1)
		{
			m_treasureBoxPool.Allocate().FillInfo(item);
		}
		m_treasureBoxdeComposedItemPool.Deactive();
		foreach (ItemInfo item2 in p2)
		{
			m_treasureBoxdeComposedItemPool.Allocate().FillInfo(item2);
		}
		m_mainState.SetToUIStateExtra("Show");
	}

	public void CloseUI(Action p1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
	}

	private void OnConfirmOrCancelBtnClick(bool p1)
	{
		if (ActionOnAutoDecomposeConfirm != null)
		{
			ActionOnAutoDecomposeConfirm(p1);
		}
	}
}
