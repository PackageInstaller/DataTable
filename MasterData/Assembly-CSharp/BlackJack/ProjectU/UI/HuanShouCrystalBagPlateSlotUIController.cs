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

	public void Refresh(int _1, bool _1)
	{
		m_index = _1;
		SetSelect(_1);
	}

	public void SetSelect(bool _1)
	{
		m_selectObj.SetActiveSafely(_1);
	}

	private void OnSlotClick(UIControllerBase _1)
	{
		if (EventOnSlotClick != null)
		{
			EventOnSlotClick(this);
		}
	}
}
