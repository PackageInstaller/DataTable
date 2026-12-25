using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class HuanShouCrystalEditGroupUIController : UIControllerBase
{
	private int m_currPlateIndex;

	private int m_currPlateSlotIndex;

	private HuanShouCrystalBagPlateSlotUIController[] m_slotCtrls = new HuanShouCrystalBagPlateSlotUIController[5];

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./Root/LeftTopGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./Root/LeftTopGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slotObj1;

	[AutoBind("./Root/LeftTopGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slotObj2;

	[AutoBind("./Root/LeftTopGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slotObj3;

	[AutoBind("./Root/LeftTopGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slotObj4;

	[AutoBind("./Root/LeftTopGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slotObj5;

	public int currPlateIndex => m_currPlateIndex;

	public int currPlateSlotIndex => m_currPlateSlotIndex;

	public event Action<int, int> EventOnSelectPlateSlotIndex;

	public event Action<int> EventOnSelectPlateCrystal;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_skillChangeBtn", OnLeftArrowBtnClick);
		SetButtonClickListener("m_skillChangeBtn", OnRightArrowBtnClick);
		m_slotCtrls[0] = InitSlotCtrl(m_slotObj1);
		m_slotCtrls[1] = InitSlotCtrl(m_slotObj2);
		m_slotCtrls[2] = InitSlotCtrl(m_slotObj3);
		m_slotCtrls[3] = InitSlotCtrl(m_slotObj4);
		m_slotCtrls[4] = InitSlotCtrl(m_slotObj5);
	}

	public override void Clear()
	{
		base.Clear();
		EventOnSelectPlateSlotIndex = null;
		for (int i = 0; i < m_slotCtrls.Length; i++)
		{
			if (m_slotCtrls[i] != null)
			{
				m_slotCtrls[i].Clear();
			}
		}
	}

	public UIProcess GetUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(int p1, int p2)
	{
		m_currPlateIndex = p1;
		m_currPlateSlotIndex = p2;
		RefreshPlate();
		RefreshProperty();
		RefreshSign();
		RefreshAbility();
	}

	private void RefreshPlate()
	{
		for (int i = 0; i < m_slotCtrls.Length; i++)
		{
			if (!(m_slotCtrls[i] == null))
			{
				m_slotCtrls[i].Refresh(i, i == m_currPlateIndex);
			}
		}
	}

	private void RefreshProperty()
	{
	}

	private void RefreshSign()
	{
	}

	private void RefreshAbility()
	{
	}

	private void OnLeftArrowBtnClick(UIControllerBase p1)
	{
		m_currPlateIndex--;
		RefreshView(m_currPlateIndex, m_currPlateSlotIndex);
	}

	private void OnRightArrowBtnClick(UIControllerBase p1)
	{
		m_currPlateIndex++;
		RefreshView(m_currPlateIndex, m_currPlateSlotIndex);
	}

	private void OnEventSlotClick(HuanShouCrystalBagPlateSlotUIController p1)
	{
	}

	private HuanShouCrystalBagPlateSlotUIController InitSlotCtrl(GameObject p1)
	{
		HuanShouCrystalBagPlateSlotUIController huanShouCrystalBagPlateSlotUIController = GameObjectUtility.AddControllerToGameObject<HuanShouCrystalBagPlateSlotUIController>(p1);
		huanShouCrystalBagPlateSlotUIController.EventOnSlotClick = (Action<HuanShouCrystalBagPlateSlotUIController>)Delegate.Combine(huanShouCrystalBagPlateSlotUIController.EventOnSlotClick, new Action<HuanShouCrystalBagPlateSlotUIController>(OnEventSlotClick));
		return huanShouCrystalBagPlateSlotUIController;
	}
}
