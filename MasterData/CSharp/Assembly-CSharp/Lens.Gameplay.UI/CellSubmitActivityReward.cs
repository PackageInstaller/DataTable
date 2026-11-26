using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class CellSubmitActivityReward : UIModule
{
	private const string IMG_ITEM = "img_item";

	private const string GO_FINISH = "go_finish";

	private const string TXT_ITEM_NUM = "txt_itemNum";

	private const string IMG_BG = "img_bg";

	private const string BTN_CLICK = "btn_click";

	private LImageBinderWrap<string> m_imgItem;

	private GameObjectBinderWrapBool m_goFinish;

	private LTextMeshProUGUIBinderWrap<string> m_txtItemNum;

	private LImageBinderWrap<string> m_imgBg;

	private LButtonBinderWrap<UnityAction> m_btnClick;

	private uint _itemId;

	private uint _itemType;

	private int _itemNum;

	private LuaTable itemManager;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgItem = new LImageBinderWrap<string>("img_item", bind);
		m_goFinish = new GameObjectBinderWrapBool("go_finish", bind);
		m_txtItemNum = new LTextMeshProUGUIBinderWrap<string>("txt_itemNum", bind);
		m_imgBg = new LImageBinderWrap<string>("img_bg", bind);
		m_btnClick = new LButtonBinderWrap<UnityAction>("btn_click", bind);
		m_btnClick.Add = OnClick;
	}

	public override void Created()
	{
		itemManager = LuaShitManager.L_ItemTplManager;
	}

	public override void OnPreOpen()
	{
	}

	public void Refresh(uint itemId, uint itemType, int num, bool gain)
	{
		LuaTable luaTable = itemManager.DoFunc<int, int, LuaTable>("getItemConfig", (int)itemType, (int)itemId);
		int quality = luaTable.Get<int>("quality");
		m_imgItem.Value = luaTable.Get<string>("icon");
		_itemType = itemType;
		_itemId = itemId;
		m_txtItemNum.Value = string.Format($"X{num}");
		m_imgBg.Value = GetBGImg(quality);
		m_goFinish.Value = gain;
	}

	private void OnClick()
	{
		LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", _itemType, _itemId);
	}

	private string GetBGImg(int quality)
	{
		return string.Format($"ActivityCommit/tex_game_events_subitem_bth_rarity_{quality}.png");
	}
}
