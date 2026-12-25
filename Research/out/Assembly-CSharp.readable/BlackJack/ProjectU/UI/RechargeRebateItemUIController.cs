using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RechargeRebateItemUIController : UIControllerBase
{
	public Action<RechargeRebateItemUIController> ActionOnRewardSelect;

	private CommonItemIconUIController m_itemCtrl;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_rewardDummy;

	[AutoBind("./Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardPreviewBtn;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rewardTitleText;

	public BagItem RewardBagItem
	{
		get
		{
			if (!(m_itemCtrl != null))
			{
				return null;
			}
			return m_itemCtrl.BagItem;
		}
	}

	public bool CanSelect { get; private set; }

	public int DropId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rewardPreviewBtn.AddClickListener(OnPreviewBtnClick);
	}

	public void FillInfo(int p1, string p2)
	{
		DropId = p1;
		CommonLogicUtil.ConvertDropIdToBagItemBase(p1, out var p3);
		m_itemCtrl = m_rewardDummy.GetComponentInChildren<CommonItemIconUIController>();
		if (m_itemCtrl == null && p3 != null && p3.Count > 0)
		{
			m_itemCtrl = CommonItemIconUIController.CreateItemIcon(m_rewardDummy, p3.get_Item(0));
			m_itemCtrl.Init();
			m_itemCtrl.CustomData = p1;
			m_itemCtrl.RegisterItemClickEvent(OnItemClicked);
		}
		m_rewardTitleText.SetTextSafely(p2);
	}

	public void UpdateSelectedState(bool p1, bool p2 = true)
	{
		CanSelect = p2;
		if (!(m_itemCtrl == null))
		{
			if (!CanSelect)
			{
				m_itemCtrl.ShowGreyState();
			}
			else
			{
				m_itemCtrl.ShowNorState();
			}
			m_itemCtrl.ShowFrame(CanSelect & p1);
		}
	}

	private void OnPreviewBtnClick()
	{
		if (!(m_itemCtrl == null))
		{
			m_itemCtrl.OnDefaultItemIconClickEvent(this);
		}
	}

	private void OnItemClicked(UIControllerBase p1)
	{
		ActionOnRewardSelect?.Invoke(this);
	}
}
