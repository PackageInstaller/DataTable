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

	public void FillInfo(int _1, string _1)
	{
		DropId = _1;
		CommonLogicUtil.ConvertDropIdToBagItemBase(_1, out var _2);
		m_itemCtrl = m_rewardDummy.GetComponentInChildren<CommonItemIconUIController>();
		if (m_itemCtrl == null && _2 != null && _2.Count > 0)
		{
			m_itemCtrl = CommonItemIconUIController.CreateItemIcon(m_rewardDummy, _2.get_Item(0));
			m_itemCtrl.Init();
			m_itemCtrl.CustomData = _1;
			m_itemCtrl.RegisterItemClickEvent(OnItemClicked);
		}
		m_rewardTitleText.SetTextSafely(_1);
	}

	public void UpdateSelectedState(bool _1, bool _1 = true)
	{
		CanSelect = _1;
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
			m_itemCtrl.ShowFrame(CanSelect & _1);
		}
	}

	private void OnPreviewBtnClick()
	{
		if (!(m_itemCtrl == null))
		{
			m_itemCtrl.OnDefaultItemIconClickEvent(this);
		}
	}

	private void OnItemClicked(UIControllerBase _1)
	{
		ActionOnRewardSelect?.Invoke(this);
	}
}
