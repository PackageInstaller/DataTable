using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.UI.Page.Common;
using Lens.Framework.Managers;
using Lens.Framework.Tools.Stats;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class CellBasicItem : UIModule
{
	protected const string ON_CLICK = "onClick";

	protected const string IMG_QUALITY_BG = "img_qualityBg";

	protected const string IMG_QUALITY_LINE = "img_qualityLine";

	protected const string TXT_NUM = "txt_num";

	protected const string LIST_STAR = "list_star";

	protected const string ON_LONG_CLICK = "onLongClick";

	protected const string ACTIVE_CONTENT = "active_content";

	protected const string ACTIVE_QUALITY_LINE = "active_qualityLine";

	protected const string ACTIVE_EMPTY = "active_empty";

	protected const string ACTIVE_SEL = "active_sel";

	protected const string TXT_TOP_TOGGLE_NAME = "txt_topToggleName";

	protected const string TXT_BOTTOM_TOGGLE_NAME = "txt_bottomToggleName";

	protected const string ACTIVE_RECEIVED = "active_received";

	protected const string ON_LONG_PRESS = "onLongPress";

	protected const string ON_BTN_UP = "onBtnUp";

	protected const string ACTIVE_PET_ICON = "active_petIcon";

	protected const string ACTIVE_SOULESSENCE_ICON = "active_soulessenceIcon";

	protected const string ACTIVE_NORMAL_ICON = "active_normalIcon";

	protected const string IMG_NORMAL_ICON = "img_normalIcon";

	protected const string IMG_FILTER_ICON = "img_filterIcon";

	protected const string IMG_SOUL_ESSENCE_ICON = "img_soulEssenceIcon";

	protected const string IMG_PET_ICON = "img_petIcon";

	protected const string COLOR_PET_ICON = "color_petIcon";

	protected const string COLOR_SOUL_ICON = "color_soulIcon";

	protected const string COLOR_NORMAL_ICON = "color_normalIcon";

	protected const string TXT_WEAPON_TOGGLE_NAME = "txt_weaponToggleName";

	protected const string IMG_HERO_ICON = "img_heroIcon";

	protected const string ACTIVE_HERO_ICON = "active_heroIcon";

	protected const string ON_SELECT = "OnSelect";

	protected const string ON_DESELECT = "OnDeselect";

	protected const string TXT_PET_TOGGLE_NAME = "txt_petToggleName";

	protected const string CELLCON_PET_CARD_EFFECTS = "cellconPetCardEffects";

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected LImageBinderWrap<string> m_imgQualityBg;

	protected LImageBinderWrap<string> m_imgQualityLine;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNum;

	protected LListBinderModuleWrap<cellStarContainer> m_listStar;

	protected LButtonBinderWrap<UnityAction> m_onLongClick;

	protected GameObjectBinderWrapBool m_activeContent;

	protected GameObjectBinderWrapBool m_activeQualityLine;

	protected GameObjectBinderWrapBool m_activeEmpty;

	protected GameObjectBinderWrapBool m_activeSel;

	protected GameObjectBinderWrapBool m_activeReceived;

	protected LButtonBinderWrap<UnityAction> m_onLongPress;

	protected LButtonBinderWrap<UnityAction> m_onBtnUp;

	protected GameObjectBinderWrapBool m_activePetIcon;

	protected GameObjectBinderWrapBool m_activeSoulessenceIcon;

	protected GameObjectBinderWrapBool m_activeNormalIcon;

	protected LImageBinderWrap<string> m_imgNormalIcon;

	protected LImageBinderWrap<string> m_imgFilterIcon;

	protected LImageBinderWrap<string> m_imgSoulEssenceIcon;

	protected LImageBinderWrap<string> m_imgPetIcon;

	protected LImageBinderWrapColor m_colorPetIcon;

	protected LImageBinderWrapColor m_colorSoulIcon;

	protected LImageBinderWrapColor m_colorNormalIcon;

	protected LImageBinderWrap<string> m_imgHeroIcon;

	protected GameObjectBinderWrapBool m_activeHeroIcon;

	protected LButtonBinderWrap<UnityAction> m_onSelect;

	protected LButtonBinderWrap<UnityAction> m_onDeselect;

	protected LDynamicModuleBinderWrap<string> m_txtPetToggleName;

	protected UIBindingBinderWrap<CellconPetCardEffects> m_cellconPetCardEffects;

	protected const string REDDOT_NORMAL = "reddotNormal";

	protected const string ANI_CELL_ICON_BAG = "ani_cellIconBag";

	protected const string BTN_IMG_QUALITY_BG = "btn_img_qualityBg";

	protected RectTransform m_reddotNormal;

	protected Animation m_aniCellIconBag;

	protected LButton m_btnImgQualityBg;

	private static string QUALITY_BG_FORMAT = "UI/Atlas/CellIcon/tex_icon_raritybsqrtd_{0}.png";

	private static string QUALITY_LINE_FORMAT = "UI/Atlas/CellIcon/tex_icon_raritybsqrt_{0}.png";

	private static Dictionary<int, string> s_qualityBgDic;

	private static Dictionary<int, string> s_qualityLineDic;

	private CellBasicItemParams m_data;

	public int m_index;

	public ulong m_guid;

	public int m_itemId;

	private string m_ReddotKey;

	private LDynamicModule m_petToggleModule;

	private LDynamicModule m_topToggleModule;

	private LDynamicModule m_bottomToggleModule;

	private LDynamicModule m_weaponToggleModule;

	public CellBasicItemParams data => m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_reddotNormal = bind.GetComponent<RectTransform>("reddotNormal");
		m_aniCellIconBag = bind.GetComponent<Animation>("ani_cellIconBag");
		m_btnImgQualityBg = bind.GetComponent<LButton>("btn_img_qualityBg");
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_imgQualityBg = new LImageBinderWrap<string>("img_qualityBg", bind);
		m_imgQualityLine = new LImageBinderWrap<string>("img_qualityLine", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txt_num", bind);
		m_listStar = new LListBinderModuleWrap<cellStarContainer>("list_star", bind, this);
		m_onLongClick = new LButtonBinderWrap<UnityAction>("onLongClick", bind);
		m_activeContent = new GameObjectBinderWrapBool("active_content", bind);
		m_activeQualityLine = new GameObjectBinderWrapBool("active_qualityLine", bind);
		m_activeEmpty = new GameObjectBinderWrapBool("active_empty", bind);
		m_activeSel = new GameObjectBinderWrapBool("active_sel", bind);
		m_activeReceived = new GameObjectBinderWrapBool("active_received", bind);
		m_onLongPress = new LButtonBinderWrap<UnityAction>("onLongPress", bind);
		m_onBtnUp = new LButtonBinderWrap<UnityAction>("onBtnUp", bind);
		m_activePetIcon = new GameObjectBinderWrapBool("active_petIcon", bind);
		m_activeSoulessenceIcon = new GameObjectBinderWrapBool("active_soulessenceIcon", bind);
		m_activeNormalIcon = new GameObjectBinderWrapBool("active_normalIcon", bind);
		m_imgNormalIcon = new LImageBinderWrap<string>("img_normalIcon", bind);
		m_imgFilterIcon = new LImageBinderWrap<string>("img_filterIcon", bind);
		m_imgSoulEssenceIcon = new LImageBinderWrap<string>("img_soulEssenceIcon", bind);
		m_imgPetIcon = new LImageBinderWrap<string>("img_petIcon", bind);
		m_colorPetIcon = new LImageBinderWrapColor("color_petIcon", bind);
		m_colorSoulIcon = new LImageBinderWrapColor("color_soulIcon", bind);
		m_colorNormalIcon = new LImageBinderWrapColor("color_normalIcon", bind);
		m_imgHeroIcon = new LImageBinderWrap<string>("img_heroIcon", bind);
		m_activeHeroIcon = new GameObjectBinderWrapBool("active_heroIcon", bind);
		m_onSelect = new LButtonBinderWrap<UnityAction>("OnSelect", bind);
		m_onDeselect = new LButtonBinderWrap<UnityAction>("OnDeselect", bind);
		m_txtPetToggleName = new LDynamicModuleBinderWrap<string>("txt_petToggleName", bind);
		m_cellconPetCardEffects = new UIBindingBinderWrap<CellconPetCardEffects>("cellconPetCardEffects", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listStar.Dispose();
		m_cellconPetCardEffects.Dispose();
	}

	private static string _GetQualityBg(int quality)
	{
		if (s_qualityBgDic == null)
		{
			s_qualityBgDic = new Dictionary<int, string>();
		}
		if (!s_qualityBgDic.TryGetValue(quality, out var value))
		{
			value = StringTool.Format(QUALITY_BG_FORMAT, quality);
			s_qualityBgDic.Add(quality, value);
		}
		return value;
	}

	private static string _GetQualityLine(int quality)
	{
		if (s_qualityLineDic == null)
		{
			s_qualityLineDic = new Dictionary<int, string>();
		}
		if (!s_qualityLineDic.TryGetValue(quality, out var value))
		{
			value = StringTool.Format(QUALITY_LINE_FORMAT, quality);
			s_qualityLineDic.Add(quality, value);
		}
		return value;
	}

	public override void Created()
	{
		m_listStar.SetOnAddAction(OnList_AddStar);
		m_onClick.Add = OnBtnClick;
		m_onLongClick.Add = OnBtnLongClick;
		m_onLongPress.Add = OnBtnLongPress;
		m_onBtnUp.Add = OnBtnUp;
		m_petToggleModule = bind.Get<LDynamicModule>("txt_petToggleName");
		m_petToggleModule.AddToggleModuleDef("modulePetContent", "UI/CommonModules/modulePetContent");
		m_topToggleModule = bind.Get<LDynamicModule>("txt_topToggleName");
		m_bottomToggleModule = bind.Get<LDynamicModule>("txt_bottomToggleName");
		m_topToggleModule.AddToggleModuleDef("moduleTopContent", "UI/CommonModules/moduleTopContent");
		m_bottomToggleModule.AddToggleModuleDef("moduleBottomContent", "UI/CommonModules/moduleBottomContent");
		m_weaponToggleModule = bind.Get<LDynamicModule>("txt_weaponToggleName");
		m_weaponToggleModule.AddToggleModuleDef("moduleWeaponContent", "UI/CommonModules/moduleWeaponContent");
		if (m_onSelect.bindData.obj != null)
		{
			m_onSelect.Add = OnBtnSelect;
			m_onDeselect.Add = OnBtnDeselect;
		}
	}

	public override void OnClose()
	{
		SetReddotActive(active: false);
		m_ReddotKey = null;
	}

	public void SetDataContent(CellBasicItemParams data, int index)
	{
		m_data = null;
		m_guid = 0uL;
		m_itemId = 0;
		m_ReddotKey = null;
		m_index = index;
		RefreshPetCardEffects(data);
		if (data == null || data.itemType == 0 || data.itemId == 0)
		{
			SetContentActive(active: false);
			return;
		}
		m_data = data;
		m_guid = data.guid;
		m_itemId = data.itemId;
		SetContentActive(active: true);
		bool flag = false;
		if (data.itemType == 15)
		{
			AccessoryManager.AccessoryItem accessory = AzurWorld.AccessoryMgr.getAccessory((int)data.guid);
			if (accessory != null)
			{
				flag = accessory.quality == 5;
			}
		}
		if (data.itemType == 9 || data.itemType == 15 || data.itemType == 33 || data.itemType == 1)
		{
			m_weaponToggleModule.SetCurrentModuleByKey(this, "moduleWeaponContent", ELPrefabLoadType.ForceSync, (moduleWeaponContent module) =>
			{
				refreshWeaponModule(m_data);
			});
		}
		else
		{
			m_weaponToggleModule.SetCurrentModule(null);
		}
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(data.itemType, data.itemId);
		string text = ((!string.IsNullOrEmpty(data.customIcon)) ? data.customIcon : itemConfig.icon);
		if (data.itemType == 30 && string.IsNullOrEmpty(data.customIcon))
		{
			TDPetCustomized value = TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetData(data.itemId);
			if (value != null)
			{
				TDPet value2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(value.petId);
				if (value2 != null && value2.petIcon != null && value2.petIcon.Length != 0)
				{
					text = value2.petIcon[0];
				}
			}
		}
		if (flag && !string.IsNullOrEmpty(text) && text.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(0, text.Length - 4) + "_G.png";
		}
		if (data.itemType == 5 || data.itemType == 30)
		{
			m_petToggleModule.HideNonCurrentModules();
		}
		else
		{
			m_petToggleModule.SetCurrentModule(null);
		}
		if (m_data.itemType == 1)
		{
			m_activeSoulessenceIcon.Value = false;
			m_activeNormalIcon.Value = false;
			m_activePetIcon.Value = false;
			m_activeHeroIcon.Value = true;
			TDHeroClothing heroClothingData = TDHeroClothingTable.GetHeroClothingData(m_data.itemId);
			if (heroClothingData.rowOffset != 0 && heroClothingData.avatarTexture.Length > 3)
			{
				text = heroClothingData.avatarTexture[3];
			}
			m_imgHeroIcon.Value = text;
		}
		else if (data.itemType == 9)
		{
			m_activeSoulessenceIcon.Value = true;
			m_activeNormalIcon.Value = false;
			m_activePetIcon.Value = false;
			m_activeHeroIcon.Value = false;
			m_imgSoulEssenceIcon.Value = text;
		}
		else if (data.itemType == 14)
		{
			m_activeSoulessenceIcon.Value = false;
			m_activeNormalIcon.Value = false;
			m_activeHeroIcon.Value = false;
			m_activePetIcon.Value = true;
			m_imgPetIcon.Value = text;
		}
		else if (data.itemType == 5 || data.itemType == 30)
		{
			m_activeSoulessenceIcon.Value = false;
			m_activePetIcon.Value = false;
			m_activeNormalIcon.Value = false;
			m_activeHeroIcon.Value = false;
			m_petToggleModule.SetCurrentModuleByKey<modulePetContent>(this, "modulePetContent");
			if (m_petToggleModule.GetCurrentUIModule() is modulePetContent modulePetContent2)
			{
				modulePetContent2.RefreshView(data.itemType, data.itemId);
			}
		}
		else
		{
			m_activeSoulessenceIcon.Value = false;
			m_activeNormalIcon.Value = true;
			m_activePetIcon.Value = false;
			m_activeHeroIcon.Value = false;
			m_imgNormalIcon.Value = text;
			m_imgFilterIcon.Value = itemConfig.filterIcon;
		}
		int quality = itemConfig.quality;
		if (data.itemType == 5 || data.itemType == 30)
		{
			quality = 4;
		}
		m_imgQualityBg.Value = _GetQualityBg(quality);
		bool value3 = data.qualityLineActive;
		if (data.itemType == 5 || data.itemType == 30)
		{
			value3 = false;
		}
		m_activeQualityLine.Value = value3;
		m_imgQualityLine.Value = _GetQualityLine(quality);
		if (data.itemType != 5 && data.itemType != 30)
		{
			SetStars(data);
		}
		using (zstring.Block())
		{
			if (data.itemType == 5 || data.itemType == 30)
			{
				m_txtNum.Value = GetPetName(data);
			}
			else
			{
				m_txtNum.Value = FormatItemNumText(data).Intern();
			}
		}
		string foodBuff = AzurWorld.BagMgr.GetFoodBuff(data.itemId);
		if (!string.IsNullOrEmpty(foodBuff) && m_aniCellIconBag != null)
		{
			m_aniCellIconBag.Stop();
		}
		if (m_data.itemType == 14)
		{
			PetStore store = StoreManager.GetStore<PetStore>();
			data.eggAffix = store.GetEggFirstAffix((uint)data.guid);
		}
		bool flag2 = data.limitType == 2 && data.itemType == 3;
		if ((((!data.bIgnoreFoodBuff && !string.IsNullOrEmpty(foodBuff)) || data.eggAffix != 0 || !string.IsNullOrEmpty(data.img_rarity) || data.elementEffect != 0) | flag2) || data.isExtraGot)
		{
			m_topToggleModule.SetCurrentModuleByKey(this, "moduleTopContent", ELPrefabLoadType.ForceSync, (moduleTopContent module) =>
			{
				refreshTopModule(data);
			});
		}
		else
		{
			m_topToggleModule.SetCurrentModule(null);
		}
		bool flag3 = data.limitType == 1 && data.itemType == 3;
		if (data.bUsing | flag3)
		{
			m_bottomToggleModule.SetCurrentModuleByKey(this, "moduleBottomContent", ELPrefabLoadType.ForceSync, (moduleBottomContent bottomContentModule) =>
			{
				bottomContentModule?.refreshView(new moduleBottomContent.moduleBottomContentOptions
				{
					deadTime = data.deadTime,
					bUsing = data.bUsing
				});
			});
		}
		else
		{
			m_bottomToggleModule.SetCurrentModule(null);
		}
		if (data.guid != 0L && (int)data.guid != data.itemId && !data.noReddot && (!string.IsNullOrEmpty(data.reddotKey) || data.itemType == 9 || data.itemType == 15))
		{
			RefreshReddot(data);
		}
		else
		{
			SetReddotActive(active: false);
			m_ReddotKey = null;
		}
		setSel(data.bSel);
		m_activeReceived.Value = data.hasGet;
	}

	private void RefreshPetCardEffects(CellBasicItemParams data)
	{
		if (data != null && data.itemType == 5 && data.itemId != 0 && data.guid != 0L)
		{
			m_cellconPetCardEffects.Value.SetGuid(data.guid);
		}
		else
		{
			m_cellconPetCardEffects.Value.SetEffects(isFlash: false, isStarColor: false);
		}
	}

	public void ReloadDataContent()
	{
		SetDataContent(m_data, m_index);
	}

	private void RefreshReddot(CellBasicItemParams data)
	{
		if (!string.IsNullOrEmpty(data.reddotKey))
		{
			m_ReddotKey = data.reddotKey;
		}
		else
		{
			uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
			m_ReddotKey = ((data.itemType == 9) ? string.Format("{0}_{1}_{2}", "SoulEssence", myPlayerId, data.guid) : string.Format("{0}_{1}_{2}", "Accessory", myPlayerId, data.guid));
		}
		AzurWorld.RedDotMgr.BindRedDotRenderer(m_ReddotKey, m_reddotNormal.gameObject);
	}

	private void SetReddotActive(bool active)
	{
		if (m_reddotNormal != null && m_reddotNormal.gameObject != null)
		{
			m_reddotNormal.gameObject.SetActive(active);
		}
	}

	private void ClearNew()
	{
		if (m_data == null || m_data.guid == 0L)
		{
			return;
		}
		string text = null;
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		if (m_data.itemType == 9)
		{
			text = string.Format("{0}_{1}_{2}", "SoulEssence", myPlayerId, m_data.guid);
		}
		else if (m_data.itemType == 15)
		{
			text = string.Format("{0}_{1}_{2}", "Accessory", myPlayerId, m_data.guid);
		}
		else if (!string.IsNullOrEmpty(m_ReddotKey))
		{
			text = m_ReddotKey;
		}
		if (text != null)
		{
			if (!PlayerPrefsUtility.HasKey(text))
			{
				PlayerPrefsUtility.SetString(text, "1");
				AzurWorld.RedDotMgr.RefreshRedDot(text);
			}
			if (m_data.itemType == 15 && !string.IsNullOrEmpty(m_data.reddotKey))
			{
				AzurWorld.AccessoryMgr.MarkAccessoryStarUpSessionCleared((int)m_data.guid);
			}
			if (!string.IsNullOrEmpty(m_ReddotKey) && m_ReddotKey != text)
			{
				AzurWorld.RedDotMgr.RefreshRedDot(m_ReddotKey);
			}
		}
	}

	private zstring FormatItemNumText(CellBasicItemParams data)
	{
		zstring result = string.Empty;
		if (data.itemNum > 0 && data.itemType != 1)
		{
			result = data.itemNum.ToString();
		}
		else if (data.itemType == 15)
		{
			AccessoryManager.AccessoryItem accessory = AzurWorld.AccessoryMgr.getAccessory((int)data.guid);
			if (accessory != null)
			{
				result = (zstring)"+" + (zstring)accessory.level;
			}
		}
		else if (data.itemType == 9)
		{
			SoulEssenceManager.SoulessenceItem soulessenceItem = AzurWorld.SoulEssenceMgr.getsoulessenceItem((int)data.guid);
			if (soulessenceItem != null)
			{
				result = (zstring)"LV" + (zstring)soulessenceItem.level;
			}
		}
		else if (data.itemType == 1)
		{
			result = TDBaseTable<TDHeroTable, TDHero, int>.GetData(data.itemId).name.ToString();
		}
		else if (data.itemType == 14)
		{
			result = "1";
		}
		else if (data.itemType == 20)
		{
			result = AzurWorld.TaskMgr.GetTaskUIModule().GetTaskPropNum(data.itemId).ToString();
		}
		else if (data.itemType == 37)
		{
			result = (StoreManager.GetStore<PetStore>().HasPetSkin(data.itemId) ? ((zstring)"1") : ((zstring)"0"));
		}
		else if (data.itemType == 40)
		{
			result = "1";
		}
		else if (data.itemType == 22)
		{
			result = "1";
		}
		else if (data.itemType == 3)
		{
			result = ((data.guid != 0L) ? ((zstring)AzurWorld.BagMgr.GetItemNumByGuid(data.guid).ToString()) : ((zstring)AzurWorld.BagMgr.getItemNumByItemId(data.itemId).ToString()));
		}
		else if (data.bShowNumZero)
		{
			result = "0";
		}
		return result;
	}

	private string GetPetName(CellBasicItemParams data)
	{
		if (m_petToggleModule.GetCurrentUIModule() is modulePetContent modulePetContent2)
		{
			TDPet tDPet = TDBaseTable<TDPetTable, TDPet, int>.GetData(modulePetContent2.PetConfigId);
			if (modulePetContent2.IsSpecial > 0 && tDPet.rowOffset != 0)
			{
				return tDPet.GetName(modulePetContent2.IsSpecial);
			}
			if (modulePetContent2.IsStarColor > 0 && tDPet.rowOffset != 0)
			{
				return tDPet.petColorName.ToString() ?? "";
			}
			ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(data.itemType, data.itemId);
			if (itemConfig == null)
			{
				return "";
			}
			return itemConfig.name;
		}
		return "";
	}

	private void OnList_AddStar(GameObject go, int index, bool isAnim, cellStarContainer cell)
	{
		if (m_data.itemType == 9)
		{
			cell.Refresh(2, bActive: true);
		}
		else
		{
			cell.Refresh(1, bActive: true);
		}
	}

	private void checkBottomModuleIsAdd()
	{
		m_bottomToggleModule.SetCurrentModuleByKey<moduleBottomContent>(this, "moduleBottomContent");
	}

	private void checkTopModuleIsAdd()
	{
		m_topToggleModule.SetCurrentModuleByKey(this, "moduleTopContent", ELPrefabLoadType.ForceSync, (moduleTopContent _) =>
		{
			refreshTopModule(m_data);
		});
	}

	private void refreshTopModule(CellBasicItemParams data)
	{
		if (data == null || m_topToggleModule == null || !(m_topToggleModule.GetCurrentUIModule() is moduleTopContent moduleTopContent2))
		{
			return;
		}
		string foodBuff = AzurWorld.BagMgr.GetFoodBuff(data.itemId);
		string img_eggAffix = string.Empty;
		string txt_eggAffix = string.Empty;
		if (data.eggAffix > 0)
		{
			TDEggAffix tDEggAffix = TDBaseTable<TDEggAffixTable, TDEggAffix, int>.GetData(data.eggAffix);
			txt_eggAffix = tDEggAffix.affixname.value;
			string[] affixicon = tDEggAffix.affixicon;
			if (affixicon != null && affixicon.Length > 0)
			{
				img_eggAffix = tDEggAffix.affixicon[0];
			}
		}
		moduleTopContent.moduleTopContentOptions moduleTopContentOptions = new moduleTopContent.moduleTopContentOptions();
		moduleTopContentOptions.guid = data.guid;
		moduleTopContentOptions.itemId = data.itemId;
		moduleTopContentOptions.img_foodBuff = foodBuff;
		moduleTopContentOptions.img_eggAffix = img_eggAffix;
		moduleTopContentOptions.txt_eggAffix = txt_eggAffix;
		moduleTopContentOptions.img_rarity = data.img_rarity;
		moduleTopContentOptions.elementEffect = data.elementEffect;
		moduleTopContentOptions.isExtraGot = data.isExtraGot;
		moduleTopContentOptions.deadTime = data.deadTime;
		moduleTopContent2.refreshView(moduleTopContentOptions);
	}

	private void refreshWeaponModule(CellBasicItemParams data)
	{
		if (data != null && !(m_weaponToggleModule == null) && m_weaponToggleModule.GetCurrentUIModule() is moduleWeaponContent moduleWeaponContent2)
		{
			moduleWeaponContent2.RefreshUI(m_data);
		}
	}

	public void setLockState(bool bLock)
	{
		if (m_weaponToggleModule != null && m_weaponToggleModule.GetCurrentUIModule() is moduleWeaponContent moduleWeaponContent2)
		{
			moduleWeaponContent2.refreshLock(bLock);
		}
	}

	public void SetBuffActive(int intensifyType)
	{
		checkTopModuleIsAdd();
	}

	public void setScanUsingState(bool bUsing)
	{
		if (!(m_bottomToggleModule == null) && m_data != null)
		{
			checkBottomModuleIsAdd();
			bool bUsing2 = bUsing;
			if (m_bottomToggleModule.GetCurrentUIModule() is moduleBottomContent moduleBottomContent2)
			{
				moduleBottomContent2.refreshUsing(bUsing2);
			}
		}
	}

	public void setSel(bool active)
	{
		m_activeSel.Value = active;
		if (active)
		{
			ClearNew();
		}
	}

	public void SetContentActive(bool active)
	{
		m_activeContent.Value = active;
		m_activeEmpty.Value = !active;
	}

	public void SetQualityLineActive(bool active)
	{
		m_activeQualityLine.Value = active;
	}

	public void SetReceived(bool received)
	{
		m_activeReceived.Value = received;
		if (m_data != null)
		{
			m_data.hasGet = received;
		}
	}

	public void SetNumInfo(string itemNum)
	{
		m_txtNum.Value = itemNum;
	}

	private void SetStars(CellBasicItemParams data)
	{
		int itemShowStarNum = AzurWorld.ItemMgr.GetItemShowStarNum(data.itemType, data.itemId);
		if (data.itemType == 9)
		{
			SoulEssenceManager.SoulessenceItem soulessenceItem = AzurWorld.SoulEssenceMgr.getsoulessenceItem((int)data.guid);
			if (soulessenceItem != null)
			{
				m_listStar.Count = soulessenceItem.star - 1;
			}
			else
			{
				m_listStar.Count = 0;
			}
		}
		else if (data.itemType == 15)
		{
			AccessoryManager.AccessoryItem accessory = AzurWorld.AccessoryMgr.getAccessory((int)data.guid);
			if (accessory != null)
			{
				m_listStar.Count = (int)accessory.grade;
			}
			else
			{
				m_listStar.Count = 0;
			}
		}
		else if (data.itemType == 33)
		{
			m_listStar.Count = 0;
		}
		else if (data.itemType == 1)
		{
			m_listStar.Count = TDBaseTable<TDHeroTable, TDHero, int>.GetData(data.itemId).rarity + 1;
		}
		else
		{
			m_listStar.Count = itemShowStarNum;
		}
	}

	public void PlayFx(string name)
	{
		if (!(m_aniCellIconBag == null))
		{
			m_aniCellIconBag.Stop();
			m_aniCellIconBag.Play(name);
		}
	}

	public void SetMainIconColor(Color color)
	{
		if (m_data.itemType == 14)
		{
			m_colorPetIcon.Value = color;
		}
		else if (m_data.itemType == 9)
		{
			m_colorSoulIcon.Value = color;
		}
		else
		{
			m_colorNormalIcon.Value = color;
		}
	}

	private void OnBtnClick()
	{
		ClearNew();
		if (m_data != null && m_data.callback != null)
		{
			m_data.callback(m_data);
		}
		if (m_data != null && m_data.callback == null && !m_data.noTip)
		{
			if (m_data.itemType == 1)
			{
				LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
				luaOptions.table.Set("heroIdList", BuildLuaArray(m_data.itemId));
				luaOptions.table.Set("pageType", 2);
				UIManager.Open("pageHero", luaOptions);
			}
			else if (m_data.itemType == 15)
			{
				UIManager.Open("pageAccessoryInfoTipLarge", new PageAccessoryInfoTipLargeParams
				{
					guid = (int)m_data.guid,
					itemId = m_data.itemId,
					scrollToAccess = false
				});
			}
			else
			{
				bool t = ((parent?.parent?.parent as PageCommonRewardsTip)?.options as LuaUIOptions)?.Get<bool>("notShowAccess") ?? false;
				LuaShitManager.L_ItemTplManager.DoAction<int, int, ulong, LuaTable, bool, int>("showInfoTip", m_data.itemType, m_data.itemId, m_data.guid, null, t, m_data.needItemNum);
			}
		}
	}

	private static LuaTable BuildLuaArray(int value)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set(1, value);
		return luaTable;
	}

	private void OnBtnLongClick()
	{
		if (m_data != null && m_data.longClickCallback != null)
		{
			m_data.longClickCallback(m_data);
		}
	}

	private void OnBtnLongPress()
	{
		if (m_data != null && m_data.longPressCallback != null)
		{
			m_data.longPressCallback(m_data);
		}
	}

	private void OnBtnUp()
	{
		if (m_data != null && m_data.upCallback != null)
		{
			m_data.upCallback(m_data);
		}
	}

	public int GetCellItemId()
	{
		return m_itemId;
	}

	public ulong GetCellGuid()
	{
		return m_guid;
	}

	public GameObject GetRaycastGo()
	{
		if (!(m_btnImgQualityBg != null))
		{
			return null;
		}
		return m_btnImgQualityBg.gameObject;
	}

	public bool CheckIsSelected()
	{
		GameObject gameObject = EventSystem.current?.currentSelectedGameObject;
		GameObject raycastGo = GetRaycastGo();
		if (gameObject != null && raycastGo != null)
		{
			return gameObject == raycastGo;
		}
		return false;
	}

	public void SetAlpha(float value)
	{
		CanvasGroup canvasGroup = gameObject.GetComponent<CanvasGroup>();
		if (canvasGroup == null)
		{
			canvasGroup = gameObject.AddComponent<CanvasGroup>();
		}
		canvasGroup.alpha = value;
	}

	private void OnBtnSelect()
	{
		m_data?.selectCallback?.Invoke();
	}

	private void OnBtnDeselect()
	{
		m_data?.deselectCallback?.Invoke();
	}

	public void SetQualityBtnBeNav(bool isManaged)
	{
		if (m_btnImgQualityBg != null)
		{
			m_btnImgQualityBg.SetShouldBeManaged(isManaged);
		}
	}
}
