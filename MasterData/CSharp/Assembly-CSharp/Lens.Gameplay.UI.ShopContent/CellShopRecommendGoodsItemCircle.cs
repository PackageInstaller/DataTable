using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.UI.Util;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.ShopContent;

public class CellShopRecommendGoodsItemCircle : UIModule
{
	protected const string IMG_BG = "img_bg";

	protected const string IMG_ICON = "img_icon";

	protected const string TXT_NUM = "txt_num";

	protected const string BTN_CLICK = "btn_click";

	protected LImageBinderWrap<string> m_imgBg;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNum;

	protected LButtonBinderWrap<UnityAction> m_btnClick;

	private RewardData m_rewardData;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgBg = new LImageBinderWrap<string>("img_bg", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txt_num", bind);
		m_btnClick = new LButtonBinderWrap<UnityAction>("btn_click", bind);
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
		m_btnClick.Remove = OnBtnClick;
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
			m_txtNum.Value = m_rewardData.itemNum.ToString();
		}
	}
}
