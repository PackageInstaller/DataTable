using Azur.Gameplay.UI;
using Lens.Gameplay.UI;

namespace Gameplay.UI.Page.Map.BigMap.Module;

public class CellIconPetDuelReward : UIModule
{
	private const string ACTIVE_IMG_RECEIVE = "active_img_receive";

	private const string MODULE_CELL_ICON = "module_cellIcon";

	private GameObjectBinderWrapBool m_activeImgReceive;

	private UIBindingBinderWrap<CellBasicItem> m_moduleCellIcon;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeImgReceive = new GameObjectBinderWrapBool("active_img_receive", bind);
		m_moduleCellIcon = new UIBindingBinderWrap<CellBasicItem>("module_cellIcon", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleCellIcon.Dispose();
	}

	public override void Created()
	{
	}

	public void SetDataContent(CellIconPetDuelRewardData data, int index)
	{
		m_activeImgReceive.Value = StoreManager.GetStore<KiBoDuelStore>().GetIsSuccess(data.selectLevelId);
		m_moduleCellIcon.Value?.SetDataContent(new CellBasicItemParams
		{
			itemType = data.itemType,
			itemId = data.itemId,
			itemNum = data.itemNum,
			noReddot = true,
			qualityLineActive = true
		}, index);
	}

	public void setDataContent(CellIconPetDuelRewardData data, int index)
	{
		SetDataContent(data, index);
	}
}
