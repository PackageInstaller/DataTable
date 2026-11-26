using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.UI.Util;
using SoftMasking;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.ShopContent;

public class CellShopRecommendReward : UIModule
{
	protected const string IMG_ICON = "img_icon";

	protected const string BTN_CLICK = "btn_click";

	protected LImageBinderWrap<string> m_imgIcon;

	protected LButtonBinderWrap<UnityAction> m_btnClick;

	protected const string ACTIVE_SOFT_MASK = "active_softMask";

	protected SoftMask m_activeSoftMask;

	private RewardData m_rewardData;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeSoftMask = bind.GetComponent<SoftMask>("active_softMask");
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_btnClick = new LButtonBinderWrap<UnityAction>("btn_click", bind);
	}

	public override void Created()
	{
		m_btnClick.Add = OnBtnClick;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RefreshCell();
	}

	private void OnBtnClick()
	{
		if (m_rewardData.itemId != 0)
		{
			LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", m_rewardData.itemType, m_rewardData.itemId);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		m_btnClick.Remove = OnBtnClick;
	}

	public void SetCellData(RewardData data)
	{
		m_rewardData = data;
		RefreshCell();
	}

	private void RefreshCell()
	{
		if (bind != null && m_rewardData.itemId != 0)
		{
			string rewardIcon = RewardUtil.GetRewardIcon(m_rewardData);
			m_imgIcon.Value = rewardIcon;
			m_activeSoftMask.enabled = m_rewardData.itemType == 39;
		}
	}
}
