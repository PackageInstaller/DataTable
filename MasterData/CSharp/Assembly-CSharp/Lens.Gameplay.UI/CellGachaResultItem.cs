using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class CellGachaResultItem : UIModule
{
	protected const string GO_MAIN_ITEM = "go_mainItem";

	protected const string GO_TRANSFORM = "go_transform";

	protected const string TXT_NAME = "txt_name";

	protected const string TXT_RARITY = "txt_rarity";

	protected const string LIST_TRANSFORM = "list_transform";

	protected const string LIST_STAR = "list_star";

	protected const string GO_NAME = "go_name";

	protected const string IMG_BG = "img_bg";

	protected const string IMG_BG1 = "img_bg1";

	protected const string IMG_LOGO = "img_logo";

	protected const string IMG_LINE = "img_line";

	protected const string IMG_ICON = "img_icon";

	protected const string IMG_GEM = "img_gem";

	protected const string GO_BG = "go_bg";

	protected const string GO_ICON = "go_icon";

	protected const string IMG_ROLE4 = "img_role4";

	protected const string IMG_ROLE5 = "img_role5";

	protected const string GO_BLACK_HERO = "go_blackHero";

	protected const string GO_BALCK_SOUL = "go_balckSoul";

	protected const string GO_HERO_PURPLE = "go_heroPurple";

	protected const string GO_HERO_GOLD = "go_heroGold";

	protected const string GO_SOUL_BLUE = "go_soulBlue";

	protected const string GO_SOUL_PURPLE = "go_soulPurple";

	protected const string GO_SOUL_GOLD = "go_soulGold";

	protected const string IMG_ROLE = "img_role";

	protected const string IMG_NAME = "img_Name";

	protected const string BTN_DETAIL = "btn_detail";

	protected const string GO_NEW = "go_new";

	protected const string GO_TRANSFORM_TIPS = "go_transformTips";

	protected const string IMG_ROLE_BG = "img_roleBg";

	protected const string IMG_ROLE_BLACK = "img_roleBlack";

	protected GameObjectBinderWrapBool m_goMainItem;

	protected GameObjectBinderWrapBool m_goTransform;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRarity;

	protected LListBinderModuleWrap<CellIconBag> m_listTransform;

	protected LListBinderModuleWrap<CellIconUnitStar> m_listStar;

	protected GameObjectBinderWrapBool m_goName;

	protected LImageBinderWrap<string> m_imgBg;

	protected LImageBinderWrap<string> m_imgBg1;

	protected LImageBinderWrap<string> m_imgLogo;

	protected LImageBinderWrap<string> m_imgLine;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LImageBinderWrap<string> m_imgGem;

	protected GameObjectBinderWrapBool m_goBg;

	protected GameObjectBinderWrapBool m_goIcon;

	protected LImageBinderWrap<string> m_imgRole4;

	protected LImageBinderWrap<string> m_imgRole5;

	protected GameObjectBinderWrapBool m_goBlackHero;

	protected GameObjectBinderWrapBool m_goBalckSoul;

	protected GameObjectBinderWrapBool m_goHeroPurple;

	protected GameObjectBinderWrapBool m_goHeroGold;

	protected GameObjectBinderWrapBool m_goSoulBlue;

	protected GameObjectBinderWrapBool m_goSoulPurple;

	protected GameObjectBinderWrapBool m_goSoulGold;

	protected LImageBinderWrap<string> m_imgRole;

	protected LImageBinderWrap<string> m_imgName;

	protected LButtonBinderWrap<UnityAction> m_btnDetail;

	protected GameObjectBinderWrapBool m_goNew;

	protected GameObjectBinderWrapBool m_goTransformTips;

	protected LImageBinderWrap<string> m_imgRoleBg;

	protected LImageBinderWrap<string> m_imgRoleBlack;

	protected const string STATE_TRANSFORM_TIPS = "state_transformTips";

	protected LUIStateController m_stateTransformTips;

	private GachaResult gachaResult;

	private List<RewardItemInfo> m_gradeUpExtras = new List<RewardItemInfo>();

	private const string imgFolder = "UI/Page/GachaResult/";

	private const string gachaResultTextureFolder = "Assets/ResourcesAssets/UI/Texture/Gacha/";

	public override void BindComponent()
	{
		base.BindComponent();
		m_stateTransformTips = bind.GetComponent<LUIStateController>("state_transformTips");
		m_goMainItem = new GameObjectBinderWrapBool("go_mainItem", bind);
		m_goTransform = new GameObjectBinderWrapBool("go_transform", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtRarity = new LTextMeshProUGUIBinderWrap<string>("txt_rarity", bind);
		m_listTransform = new LListBinderModuleWrap<CellIconBag>("list_transform", bind, this);
		m_listStar = new LListBinderModuleWrap<CellIconUnitStar>("list_star", bind, this);
		m_goName = new GameObjectBinderWrapBool("go_name", bind);
		m_imgBg = new LImageBinderWrap<string>("img_bg", bind);
		m_imgBg1 = new LImageBinderWrap<string>("img_bg1", bind);
		m_imgLogo = new LImageBinderWrap<string>("img_logo", bind);
		m_imgLine = new LImageBinderWrap<string>("img_line", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_imgGem = new LImageBinderWrap<string>("img_gem", bind);
		m_goBg = new GameObjectBinderWrapBool("go_bg", bind);
		m_goIcon = new GameObjectBinderWrapBool("go_icon", bind);
		m_imgRole4 = new LImageBinderWrap<string>("img_role4", bind);
		m_imgRole5 = new LImageBinderWrap<string>("img_role5", bind);
		m_goBlackHero = new GameObjectBinderWrapBool("go_blackHero", bind);
		m_goBalckSoul = new GameObjectBinderWrapBool("go_balckSoul", bind);
		m_goHeroPurple = new GameObjectBinderWrapBool("go_heroPurple", bind);
		m_goHeroGold = new GameObjectBinderWrapBool("go_heroGold", bind);
		m_goSoulBlue = new GameObjectBinderWrapBool("go_soulBlue", bind);
		m_goSoulPurple = new GameObjectBinderWrapBool("go_soulPurple", bind);
		m_goSoulGold = new GameObjectBinderWrapBool("go_soulGold", bind);
		m_imgRole = new LImageBinderWrap<string>("img_role", bind);
		m_imgName = new LImageBinderWrap<string>("img_Name", bind);
		m_btnDetail = new LButtonBinderWrap<UnityAction>("btn_detail", bind);
		m_goNew = new GameObjectBinderWrapBool("go_new", bind);
		m_goTransformTips = new GameObjectBinderWrapBool("go_transformTips", bind);
		m_imgRoleBg = new LImageBinderWrap<string>("img_roleBg", bind);
		m_imgRoleBlack = new LImageBinderWrap<string>("img_roleBlack", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listTransform.Dispose();
		m_listStar.Dispose();
	}

	public override void Created()
	{
		m_listTransform.SetOnAddAction(OnCellTransformAdd);
		m_btnDetail.Add = OnClickDetail;
	}

	public override void Destroy()
	{
		base.Destroy();
		m_btnDetail.Remove = OnClickDetail;
	}

	public override void OnClose()
	{
	}

	public void SetData(GachaResult data)
	{
		gachaResult = data;
		string value = "";
		int num = 0;
		m_goName.Value = data.mainItem.itemType == 1;
		(m_imgName.bindData.obj as Component).gameObject.SetActive(data.mainItem.itemType == 9);
		m_goNew.Value = data.mainItem.firstGet;
		switch (data.mainItem.itemType)
		{
		case 1u:
		{
			m_goBlackHero.Value = true;
			m_goBalckSoul.Value = false;
			TDHero data3 = TDBaseTable<TDHeroTable, TDHero, int>.GetData((int)data.mainItem.itemId);
			value = data3.englishNamewithBreak.Replace("\\n", "\n");
			num = data3.rarity;
			TDHeroClothing heroClothingData = TDHeroClothingTable.GetHeroClothingData(data3.id);
			m_goHeroGold.Value = num == 4;
			m_goHeroPurple.Value = num == 3;
			if (heroClothingData.rowOffset != 0 && heroClothingData.avatarTexture.Length > 9)
			{
				m_imgRole.Value = heroClothingData.avatarTexture[9];
			}
			if (heroClothingData.rowOffset != 0 && heroClothingData.avatarTexture.Length > 5)
			{
				switch (num)
				{
				case 4:
					m_imgRole5.Value = heroClothingData.avatarTexture[5];
					break;
				case 3:
					m_imgRole4.Value = heroClothingData.avatarTexture[5];
					break;
				}
			}
			break;
		}
		case 9u:
		{
			m_goBlackHero.Value = false;
			m_goBalckSoul.Value = true;
			TDSoulessence data2 = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData((int)data.mainItem.itemId);
			value = data2.name.value;
			num = data2.rarity;
			if (data2.icon.Length > 3)
			{
				m_imgRole.Value = data2.icon[3];
			}
			m_goSoulGold.Value = num == 4;
			m_goSoulPurple.Value = num == 3;
			m_goSoulBlue.Value = num == 2;
			m_imgName.Value = "Assets/ResourcesAssets/UI/Texture/SoulEssence/tex_gacha_soulessence_sign_" + (num + 1) + ".png";
			break;
		}
		}
		m_imgRoleBg.Value = "Assets/ResourcesAssets/UI/Texture/Gacha/tex_bg_gacha_" + (num + 1) + ".png";
		bool flag = data.mainItem.itemType == 1 && (num == 3 || num == 4);
		if (flag)
		{
			m_imgRoleBlack.Value = "Assets/ResourcesAssets/UI/Texture/Gacha/tex_mask_gacha_" + (num + 1) + ".png";
		}
		(m_imgRoleBlack.bindData.obj as Component).gameObject.SetActive(flag);
		if (num > 2)
		{
			m_imgBg.Value = "UI/Page/GachaResult/tex_gacha_dec_light_role_" + num;
		}
		m_goBg.Value = num > 2;
		m_imgBg1.Value = "UI/Page/GachaResult/tex_gacha_bg_baseplate" + num;
		m_imgLogo.Value = "UI/Page/GachaResult/tex_gacha_dec_baseplate_logo" + num;
		m_imgLine.Value = "UI/Page/GachaResult/tex_gacha_dec_light_baseplate_line" + num;
		bool flag2 = data.mainItem.itemType != 1 || num > 2;
		if (flag2)
		{
			m_imgIcon.Value = "UI/Page/GachaResult/" + ((data.mainItem.itemType == 1) ? "tex_gacha_icon_role" : "tex_gacha_icon_lingzi") + num;
		}
		m_goIcon.Value = flag2;
		m_imgGem.Value = "UI/Page/GachaResult/tex_gacha_icon_gem" + num;
		if (!string.IsNullOrEmpty(value))
		{
			m_txtName.Value = value;
		}
		m_txtRarity.Value = num.ToString();
		m_listStar.Count = num + 1;
		m_gradeUpExtras.Clear();
		m_goTransformTips.Value = false;
		if (data.mainItem.itemType == 1)
		{
			m_stateTransformTips.SetToUIState(num + 1 + "star");
			m_goTransformTips.Value = !data.mainItem.firstGet;
			if (data.transformItem != null)
			{
				m_gradeUpExtras.Add(data.transformItem);
			}
		}
		m_listTransform.Count = m_gradeUpExtras.Count;
	}

	private void OnCellTransformAdd(GameObject go, int index, bool isNew, CellIconBag item)
	{
		if (index < m_gradeUpExtras.Count)
		{
			RewardItemInfo rewardItemInfo = m_gradeUpExtras.get_Item(index);
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set("itemNum", rewardItemInfo.itemNum);
			item.scriptObject.DoAction("setDataContent", (int)rewardItemInfo.itemType, 0, (int)rewardItemInfo.itemId, luaTable);
		}
	}

	private void OnClickDetail()
	{
		if (gachaResult == null)
		{
			return;
		}
		switch (gachaResult.mainItem.itemType)
		{
		case 1u:
		{
			LuaUIOptions luaOptions2 = UIManager.luaMiddleware.GetLuaOptions();
			using LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set(1, (int)gachaResult.mainItem.itemId);
			luaOptions2.table.Set("heroIdList", luaTable);
			luaOptions2.table.Set("pageType", 2);
			UIManager.Open("pageHero", luaOptions2);
			break;
		}
		case 9u:
		{
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.table.Set("heroGuid", (int)gachaResult.mainItem.itemId);
			luaOptions.table.Set("soulEssenceGuid", (int)gachaResult.mainItem.itemId);
			luaOptions.table.Set("pageType", 4);
			UIManager.Open("pageSoulEssencePreview", luaOptions);
			break;
		}
		}
	}
}
