using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.UI.Util;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.ShopContent;

public class CellShopRecommendFurniture : UIModule
{
	protected const string BTN_CLICK = "btn_click";

	protected const string IMG_ICON = "img_icon";

	protected const string TXT_NAME = "txt_name";

	protected LButtonBinderWrap<UnityAction> m_btnClick;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	private RewardData m_rewardData;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnClick = new LButtonBinderWrap<UnityAction>("btn_click", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
	}

	public override void Created()
	{
		m_btnClick.Add = OnBtnClick;
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	private void OnBtnClick()
	{
		if (m_rewardData.itemId != 0)
		{
			LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", m_rewardData.itemType, m_rewardData.itemId);
		}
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
		}
	}
}
