using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.UI;

public class CellActShareRewardPrev : UIModule
{
	protected const string ICON_NAME = "iconName";

	protected const string TXT_ITEM_NUM = "txt_ItemNum";

	protected LImageBinderWrap<string> m_iconName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtItemNum;

	public override void BindComponent()
	{
		base.BindComponent();
		m_iconName = new LImageBinderWrap<string>("iconName", bind);
		m_txtItemNum = new LTextMeshProUGUIBinderWrap<string>("txt_ItemNum", bind);
	}

	public override void Created()
	{
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public void SetContent(RewardData data)
	{
		string icon = AzurWorld.ItemMgr.getItemConfig(data.itemType, data.itemId).icon;
		m_iconName.Value = icon;
		m_txtItemNum.Value = "x" + data.itemNum;
	}
}
