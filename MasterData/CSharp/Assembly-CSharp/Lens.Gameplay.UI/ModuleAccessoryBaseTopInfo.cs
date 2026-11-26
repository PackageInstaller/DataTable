using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleAccessoryBaseTopInfo : UIModule
{
	protected const string ACTIVE_OWNER = "active_owner";

	protected const string IMG_OWNER = "img_owner";

	protected const string CELL_ACCESSORY_PROFESSION = "cell_accessory_profession";

	protected const string CELL_ACCESSORY_QUALITY = "cell_accessory_quality";

	protected const string LIST_STAR = "list_star";

	protected GameObjectBinderWrapBool m_activeOwner;

	protected LImageBinderWrap<string> m_imgOwner;

	protected UIBindingBinderWrap<CellAccessoryProfession> m_cellAccessoryProfession;

	protected UIBindingBinderWrap<CellAccessoryQuality> m_cellAccessoryQuality;

	protected LListBinderModuleWrap<cellStarContainer> m_listStar;

	protected const string RECT_IMG_OWNER = "rect_img_owner";

	protected RectTransform m_rectImgOwner;

	private int m_itemId;

	private int m_guid;

	private ulong m_selectHeroGuid;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectImgOwner = bind.GetComponent<RectTransform>("rect_img_owner");
		m_activeOwner = new GameObjectBinderWrapBool("active_owner", bind);
		m_imgOwner = new LImageBinderWrap<string>("img_owner", bind);
		m_cellAccessoryProfession = new UIBindingBinderWrap<CellAccessoryProfession>("cell_accessory_profession", bind, this);
		m_cellAccessoryQuality = new UIBindingBinderWrap<CellAccessoryQuality>("cell_accessory_quality", bind, this);
		m_listStar = new LListBinderModuleWrap<cellStarContainer>("list_star", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_cellAccessoryProfession.Dispose();
		m_cellAccessoryQuality.Dispose();
		m_listStar.Dispose();
	}

	public override void Created()
	{
		m_listStar.SetOnAddAction(_OnListStarAddCell);
	}

	public override void OnClose()
	{
		base.OnClose();
		m_listStar.SetOnAddAction(null);
	}

	public void InitData(int itemId, int guid, ulong selectHeroGuid)
	{
		m_itemId = itemId;
		m_guid = guid;
		m_selectHeroGuid = selectHeroGuid;
		_RefreshModule();
	}

	private void _RefreshModule()
	{
		TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(m_itemId);
		AccessoryManager.AccessoryItem accessory = AzurWorld.AccessoryMgr.getAccessory(m_guid);
		_RefreshOwner(accessory.wearHero);
		bool isMatch = TDBaseTable<TDHeroTable, TDHero, int>.GetData(AzurWorld.heroMgr.GetHero(m_selectHeroGuid).configId).position == data.position;
		m_cellAccessoryProfession.Value.SetData(data.position, isMatch);
		m_cellAccessoryQuality.Value.Refresh((int)accessory.quality);
		AccessoryManager.AccessoryUpgradeData accessoryUpgradeConfig = AzurWorld.AccessoryMgr.getAccessoryUpgradeConfig(data.rarity, (int)accessory.grade);
		m_listStar.Count = accessoryUpgradeConfig.maxGrade;
	}

	private void _RefreshOwner(ulong heroGuid)
	{
		if (heroGuid != 0)
		{
			HeroData hero = AzurWorld.heroMgr.GetHero(heroGuid);
			LuaTable luaTable = LuaTableExtension.DoFunc<int, LuaTable>(t1: hero.configId, tab: LuaShitManager.GetTable("L_ItemTplManager"), key: "getHeroItem");
			m_activeOwner.Value = true;
			string text = luaTable.Get<string>("icon_small");
			int num = 1;
			LuaTable table = LuaShitManager.GetTable("L_PhotoManager");
			if (hero.type == num)
			{
				LuaShitManager.PhotoManager.DoAction<object, GameObject, object, int>("fillMainHead", this, m_rectImgOwner.gameObject, null, 3);
				return;
			}
			table.DoAction("releaseHead", (object)this, LuaCallMode.Self);
			m_imgOwner.Value = text ?? "";
		}
		else
		{
			m_activeOwner.Value = false;
		}
	}

	private void _OnListStarAddCell(GameObject go, int index, bool isAnim, cellStarContainer cell)
	{
		if (cell != null)
		{
			AccessoryManager.AccessoryItem accessory = AzurWorld.AccessoryMgr.getAccessory(m_guid);
			cell.Refresh(1, accessory.grade > index);
		}
	}
}
