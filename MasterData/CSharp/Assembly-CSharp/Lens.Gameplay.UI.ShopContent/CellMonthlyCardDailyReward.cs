using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.UI.Util;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI.ShopContent;

public class CellMonthlyCardDailyReward : UIModule
{
	protected const string IMG_ICON = "img_icon";

	protected const string TXT_CONTENT = "txt_content";

	protected const string GO_LIMIT_TIME = "go_limitTime";

	protected const string ONCLICK_ITEM = "onclick_item";

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtContent;

	protected GameObjectBinderWrapBool m_goLimitTime;

	protected LButtonBinderWrap<UnityAction> m_onclickItem;

	private int _itemType;

	private int _itemId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtContent = new LTextMeshProUGUIBinderWrap<string>("txt_content", bind);
		m_goLimitTime = new GameObjectBinderWrapBool("go_limitTime", bind);
		m_onclickItem = new LButtonBinderWrap<UnityAction>("onclick_item", bind);
	}

	public override void Created()
	{
		m_onclickItem.Add = OnClickItem;
	}

	public override void OnClose()
	{
	}

	public void SetGeneralContent(int type, int id, int num)
	{
		LuaTable luaTable = LuaShitManager.L_ItemTplManager.DoFunc<int, int, LuaTable>("getItemConfig", type, id);
		string text = luaTable.Get<string, string>("icon");
		m_imgIcon.Value = text ?? string.Empty;
		luaTable.Get<string, string>("name");
		m_txtContent.Value = $"×{num}";
	}

	public void SetGeneralContent(RewardData reward)
	{
		LuaTable luaTable = LuaShitManager.L_ItemTplManager.DoFunc<int, int, LuaTable>("getItemConfig", reward.itemType, reward.itemId);
		_itemType = reward.itemType;
		_itemId = reward.itemId;
		string text = luaTable.Get<string, string>("icon");
		m_imgIcon.Value = text ?? string.Empty;
		luaTable.Get<string, string>("name");
		m_txtContent.Value = $"×{reward.itemNum}";
		m_goLimitTime.Value = TDCommonTimelimitItemTable.IsExpiredItem(reward.itemId);
	}

	private void OnClickItem()
	{
		LuaShitManager.L_ItemTplManager.DoAction<int, int, object, object, bool>("showInfoTip", _itemType, _itemId, null, null, t5: false);
	}

	private void OnClickClaim()
	{
	}
}
