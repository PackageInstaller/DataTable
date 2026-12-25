using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class HuanShouCrystalBagPlateSlotUIController : UIControllerBase
{
	public Action<HuanShouCrystalBagPlateSlotUIController> EventOnSlotClick;

	private int m_index;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_slotBtn;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectObj;

	public int index => m_index;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_slotBtn", OnSlotClick);
		EventOnSlotClick = null;
	}

	public override void Clear()
	{
		base.Clear();
	}

	public void Refresh(int p1, bool p2)
	{
		m_index = p1;
		SetSelect(p2);
	}

	public void SetSelect(bool p1)
	{
		m_selectObj.SetActiveSafely(p1);
	}

	private void OnSlotClick(UIControllerBase p1)
	{
		if (EventOnSlotClick != null)
		{
			EventOnSlotClick(this);
		}
	}
}
