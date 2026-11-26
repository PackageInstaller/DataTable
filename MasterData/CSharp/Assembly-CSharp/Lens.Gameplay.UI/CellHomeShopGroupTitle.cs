using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellHomeShopGroupTitle : UIModule
{
	protected const string TXT_GROUP_NAME = "txt_group_name";

	protected const string IMG_ICON = "img_icon";

	protected LTextMeshProUGUIBinderWrap<string> m_txtGroupName;

	protected LImageBinderWrap<string> m_imgIcon;

	private int m_groupId;

	private int m_shopId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtGroupName = new LTextMeshProUGUIBinderWrap<string>("txt_group_name", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
	}

	public override void Created()
	{
	}

	public void SetCellData(int groupId, int shopId)
	{
		m_groupId = groupId;
		m_shopId = shopId;
		TDShop data = TDBaseTable<TDShopTable, TDShop, int>.GetData(m_shopId, showErrorTips: false);
		TDCommonTab data2 = TDBaseTable<TDCommonTabTable, TDCommonTab, int>.GetData(data.commonTabId);
		string value = ((data2.icon != null && data2.icon.Length != 0) ? data2.icon[0] : string.Empty);
		m_imgIcon.Value = value;
		SetGroupText(data.shopName.value);
	}

	public void SetGroupText(string text)
	{
		if (bind != null)
		{
			m_txtGroupName.Value = text;
		}
	}
}
