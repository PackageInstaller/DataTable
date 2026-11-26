using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleItemTip : UIModule
{
	protected const string TXT_FUNC_BTN = "txt_funcBtn";

	protected const string TXT_NAME = "txt_name";

	protected const string LIST_TAG = "list_tag";

	protected const string TXT_NUM = "txt_num";

	protected const string LIST_ACCESS = "list_access";

	protected const string IMG_ICON = "img_icon";

	protected const string LIST_STAR = "list_star";

	protected const string IMG_ICON_FILTER = "img_iconFilter";

	protected const string ACTIVE_DESC_MAIN = "active_descMain";

	protected const string TXT_DESC_MAIN = "txt_descMain";

	protected const string ACTIVE_DESC_SUB = "active_descSub";

	protected const string TXT_DESC_SUB = "txt_descSub";

	protected const string ACTIVE_TAG = "active_tag";

	protected const string ACTIVE_ACCESS = "active_access";

	protected const string ACTIVE_STAR = "active_star";

	protected const string ACTIVE_OWNER = "active_owner";

	protected const string ACTIVE_LOCK = "active_lock";

	protected const string LOCK_ON = "lock_on";

	protected const string ACTIVE_LIMIT = "active_limit";

	protected const string ACTIVE_FUNC_BTN = "active_funcBtn";

	protected const string IMG_QUALITY = "img_quality";

	protected const string ACTIVE_CONTENT_TOGGLE_MODULE = "active_contentToggleModule";

	protected const string CONTENT_TOGGLE_MODULE = "content_ToggleModule";

	protected const string ACTIVE_NUM = "active_num";

	protected const string CLICK_FUNC_BTN = "click_funcBtn";

	protected const string CLICK_LOCK = "click_lock";

	protected const string ACTIVE_SOUL_ESSENCE_LV = "active_soulEssenceLv";

	protected const string TXT_SOUL_ESSENCE_LV = "txt_soulEssenceLv";

	protected const string ACTIVE_ACC_QUALITY = "active_accQuality";

	protected const string MODULE_ACC_QUALITY = "module_accQuality";

	protected const string ACTIVE_ACC_PROFESSION = "active_accProfession";

	protected const string MODULE_ACC_PROFESSION = "module_accProfession";

	protected const string MODULE_LIMIT = "module_limit";

	protected const string MODULE_OWNER = "module_owner";

	protected const string IMG_EXCHANGE_ITEM_NODE = "img_exchangeItemNode";

	protected const string TXT_PRICE = "txt_price";

	protected const string IMG_PRICE_RISE = "img_priceRise";

	protected const string IMG_PRICE_FALL = "img_priceFall";

	protected const string GO_ACCESSORY_LINE = "go_accessoryLine";

	protected LTextMeshProUGUIBinderWrap<string> m_txtFuncBtn;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LListBinderModuleWrap<CellBagTag> m_listTag;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNum;

	protected LListBinderModuleWrap<CellItemAccess> m_listAccess;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LListBinderModuleWrap<cellStarContainer> m_listStar;

	protected LImageBinderWrap<string> m_imgIconFilter;

	protected GameObjectBinderWrapBool m_activeDescMain;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDescMain;

	protected GameObjectBinderWrapBool m_activeDescSub;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDescSub;

	protected GameObjectBinderWrapBool m_activeTag;

	protected GameObjectBinderWrapBool m_activeAccess;

	protected GameObjectBinderWrapBool m_activeStar;

	protected GameObjectBinderWrapBool m_activeOwner;

	protected GameObjectBinderWrapBool m_activeLock;

	protected LToggleBinderWrapBool m_lockOn;

	protected GameObjectBinderWrapBool m_activeLimit;

	protected GameObjectBinderWrapBool m_activeFuncBtn;

	protected LImageBinderWrap<string> m_imgQuality;

	protected GameObjectBinderWrapBool m_activeContentToggleModule;

	protected GameObjectBinderWrapBool m_activeNum;

	protected LButtonBinderWrap<UnityAction> m_clickFuncBtn;

	protected LButtonBinderWrap<UnityAction> m_clickLock;

	protected GameObjectBinderWrapBool m_activeSoulEssenceLv;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSoulEssenceLv;

	protected GameObjectBinderWrapBool m_activeAccQuality;

	protected UIBindingBinderWrap<CellAccessoryQuality> m_moduleAccQuality;

	protected GameObjectBinderWrapBool m_activeAccProfession;

	protected UIBindingBinderWrap<CellAccessoryProfession> m_moduleAccProfession;

	protected UIBindingBinderWrap<moduleLimitTime> m_moduleLimit;

	protected UIBindingBinderWrap<cellOwner> m_moduleOwner;

	protected GameObjectBinderWrapBool m_imgExchangeItemNode;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPrice;

	protected GameObjectBinderWrapBool m_imgPriceRise;

	protected GameObjectBinderWrapBool m_imgPriceFall;

	protected GameObjectBinderWrapBool m_goAccessoryLine;

	protected const string NAMELAYOUT = "namelayout";

	protected const string NAME_TMP = "nameTmp";

	protected const string SOUL_ESSENCE_STORY_RED = "soulEssenceStoryRed";

	protected const string SCROLL_VIEW_CONTENT = "scrollView_content";

	protected const string ANI_MODULE_BAG_TIP = "ani_moduleBagTip";

	protected RectTransform m_namelayout;

	protected LTextMeshProUGUI m_nameTmp;

	protected RectTransform m_soulEssenceStoryRed;

	protected LScrollView m_scrollViewContent;

	protected Animation m_aniModuleBagTip;

	private const string KEY_MODULE_FOOD_TIP = "ModuleFoodTipEle";

	private const string KEY_MODULE_SOUL_ESSENCE_TIP = "ModuleSoulEssenceTipEle";

	private const string KEY_MODULE_ACCESSORY_TIP = "ModuleAccessoryTipEle";

	private const string KEY_MODULE_PET_EGG_TIP = "ModulePetEggTipEle";

	private const string TIMER_LIMIT = "limitTimer";

	private const string IMG_LIMIT_PATH = "Assets/Arts/UI/Page/Common/icon/tex_common_icon_countdown_02.png";

	private const string PATH_MODULE_FOOD_TIP = "UI/CommonModules/CommonTip/ModuleFoodTipEle";

	private const string PATH_MODULE_SOUL_ESSENCE_TIP = "UI/CommonModules/CommonTip/ModuleSoulEssenceTipEle";

	private const string PATH_MODULE_ACCESSORY_TIP = "UI/CommonModules/CommonTip/ModuleAccessoryTipEle";

	private const string PATH_MODULE_PET_EGG_TIP = "UI/CommonModules/CommonTip/ModulePetEggTipEle";

	private ModuleItemTipParams m_data;

	private bool m_systemLock;

	private LDynamicModule m_contentDynamic;

	private const string KiboTraceWordsKey = "ui_common_jump_kibo_item_text_01";

	private readonly List<int> m_accessJumpIds = new List<int>();

	private readonly List<string> m_accessTexts = new List<string>();

	private readonly List<int> m_accessPetIds = new List<int>();

	private readonly List<int> m_kiboPetIds = new List<int>();

	private readonly List<string> m_tagTexts = new List<string>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_namelayout = bind.GetComponent<RectTransform>("namelayout");
		m_nameTmp = bind.GetComponent<LTextMeshProUGUI>("nameTmp");
		m_soulEssenceStoryRed = bind.GetComponent<RectTransform>("soulEssenceStoryRed");
		m_scrollViewContent = bind.GetComponent<LScrollView>("scrollView_content");
		m_aniModuleBagTip = bind.GetComponent<Animation>("ani_moduleBagTip");
		m_txtFuncBtn = new LTextMeshProUGUIBinderWrap<string>("txt_funcBtn", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_listTag = new LListBinderModuleWrap<CellBagTag>("list_tag", bind, this);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txt_num", bind);
		m_listAccess = new LListBinderModuleWrap<CellItemAccess>("list_access", bind, this);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_listStar = new LListBinderModuleWrap<cellStarContainer>("list_star", bind, this);
		m_imgIconFilter = new LImageBinderWrap<string>("img_iconFilter", bind);
		m_activeDescMain = new GameObjectBinderWrapBool("active_descMain", bind);
		m_txtDescMain = new LTextMeshProUGUIBinderWrap<string>("txt_descMain", bind);
		m_activeDescSub = new GameObjectBinderWrapBool("active_descSub", bind);
		m_txtDescSub = new LTextMeshProUGUIBinderWrap<string>("txt_descSub", bind);
		m_activeTag = new GameObjectBinderWrapBool("active_tag", bind);
		m_activeAccess = new GameObjectBinderWrapBool("active_access", bind);
		m_activeStar = new GameObjectBinderWrapBool("active_star", bind);
		m_activeOwner = new GameObjectBinderWrapBool("active_owner", bind);
		m_activeLock = new GameObjectBinderWrapBool("active_lock", bind);
		m_lockOn = new LToggleBinderWrapBool("lock_on", bind);
		m_activeLimit = new GameObjectBinderWrapBool("active_limit", bind);
		m_activeFuncBtn = new GameObjectBinderWrapBool("active_funcBtn", bind);
		m_imgQuality = new LImageBinderWrap<string>("img_quality", bind);
		m_activeContentToggleModule = new GameObjectBinderWrapBool("active_contentToggleModule", bind);
		m_activeNum = new GameObjectBinderWrapBool("active_num", bind);
		m_clickFuncBtn = new LButtonBinderWrap<UnityAction>("click_funcBtn", bind);
		m_clickLock = new LButtonBinderWrap<UnityAction>("click_lock", bind);
		m_activeSoulEssenceLv = new GameObjectBinderWrapBool("active_soulEssenceLv", bind);
		m_txtSoulEssenceLv = new LTextMeshProUGUIBinderWrap<string>("txt_soulEssenceLv", bind);
		m_activeAccQuality = new GameObjectBinderWrapBool("active_accQuality", bind);
		m_moduleAccQuality = new UIBindingBinderWrap<CellAccessoryQuality>("module_accQuality", bind, this);
		m_activeAccProfession = new GameObjectBinderWrapBool("active_accProfession", bind);
		m_moduleAccProfession = new UIBindingBinderWrap<CellAccessoryProfession>("module_accProfession", bind, this);
		m_moduleLimit = new UIBindingBinderWrap<moduleLimitTime>("module_limit", bind, this);
		m_moduleOwner = new UIBindingBinderWrap<cellOwner>("module_owner", bind, this);
		m_imgExchangeItemNode = new GameObjectBinderWrapBool("img_exchangeItemNode", bind);
		m_txtPrice = new LTextMeshProUGUIBinderWrap<string>("txt_price", bind);
		m_imgPriceRise = new GameObjectBinderWrapBool("img_priceRise", bind);
		m_imgPriceFall = new GameObjectBinderWrapBool("img_priceFall", bind);
		m_goAccessoryLine = new GameObjectBinderWrapBool("go_accessoryLine", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listTag.Dispose();
		m_listAccess.Dispose();
		m_listStar.Dispose();
		m_moduleAccQuality.Dispose();
		m_moduleAccProfession.Dispose();
		m_moduleLimit.Dispose();
		m_moduleOwner.Dispose();
	}

	public override void Created()
	{
		m_contentDynamic = bind.Get<LDynamicModule>("content_ToggleModule");
		m_contentDynamic.AddToggleModuleDef("ModuleFoodTipEle", "UI/CommonModules/CommonTip/ModuleFoodTipEle");
		m_contentDynamic.AddToggleModuleDef("ModuleSoulEssenceTipEle", "UI/CommonModules/CommonTip/ModuleSoulEssenceTipEle");
		m_contentDynamic.AddToggleModuleDef("ModuleAccessoryTipEle", "UI/CommonModules/CommonTip/ModuleAccessoryTipEle");
		m_contentDynamic.AddToggleModuleDef("ModulePetEggTipEle", "UI/CommonModules/CommonTip/ModulePetEggTipEle");
		m_listStar.SetOnAddAction(OnList_AddStar);
		m_listAccess.SetOnAddAction(OnAccessListCellAdd);
		m_listTag.SetOnAddAction(OnList_AddTag);
		m_clickLock.Add = OnClickLock;
		m_clickFuncBtn.Add = OnClickFuncBtn;
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.AccessoryLockChange, onEvent_AccessoryLockChange);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.SoulEssenceLockStatusChange, onEvent_SoulEssenceLockChange);
	}

	public override void OnClose()
	{
		m_listStar.SetOnAddAction(null);
		m_listAccess.SetOnAddAction(null);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.AccessoryLockChange, onEvent_AccessoryLockChange);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.SoulEssenceLockStatusChange, onEvent_SoulEssenceLockChange);
		base.OnClose();
	}

	public override void Destroy()
	{
		if (m_data != null)
		{
			ClassManager.Free(m_data);
			m_data = null;
		}
		LuaTable table = LuaShitManager.GetTable("L_PhotoManager");
		if (table != null)
		{
			table.DoAction("releaseHead", (object)this, LuaCallMode.Self);
		}
		base.Destroy();
	}

	private void ClearContentSubModule()
	{
		m_activeContentToggleModule.Value = false;
		m_contentDynamic?.SetCurrentModule(null);
	}

	public void OnClickLock()
	{
		if (m_data.itemType == 15)
		{
			AzurWorld.AccessoryMgr.req_setLockAccessory((int)m_data.guid, !m_lockOn.Value);
		}
		else if (m_data.itemType == 9)
		{
			AzurWorld.SoulEssenceMgr.req_lockSoulEssence((uint)m_data.guid, !m_lockOn.Value);
		}
	}

	public void OnClickFuncBtn()
	{
		m_data?.setUseCallBack?.Invoke();
		if (m_data.itemType == 15)
		{
			if (UIManager.GetPageStatus("pageReward") == EUIStatus.Showed)
			{
				UIManager.OpenCutin("pageAccessoryStrength", 1, () =>
				{
					UIManager.BackToRoot((bool _) =>
					{
						LuaUIOptions luaOptions2 = UIManager.luaMiddleware.GetLuaOptions();
						luaOptions2.table.Set("accessoryId", m_data.guid);
						UIManager.Open("pageAccessoryStrength", luaOptions2, (bool b) =>
						{
							UIManager.CloseCutin();
						});
					});
				}, autoClose: false);
			}
			else
			{
				LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
				luaOptions.table.Set("accessoryId", m_data.guid);
				UIManager.Open("pageAccessoryStrength", luaOptions);
			}
		}
		else if (m_data.itemType == 9)
		{
			if (UIManager.GetPageStatus("pageReward") == EUIStatus.Showed)
			{
				UIManager.OpenCutin("pageSoulEssenceUpgrade", 1, () =>
				{
					UIManager.BackToRoot((bool _) =>
					{
						pageSoulEssenceUpgradeOptions pageSoulEssenceUpgradeOptions3 = ClassManager.Get<pageSoulEssenceUpgradeOptions>();
						pageSoulEssenceUpgradeOptions3.soulEssenceGuid = (int)m_data.guid;
						UIManager.Open("pageSoulEssenceUpgrade", pageSoulEssenceUpgradeOptions3, (bool b) =>
						{
							UIManager.CloseCutin();
						});
					});
				}, autoClose: false);
			}
			else
			{
				pageSoulEssenceUpgradeOptions pageSoulEssenceUpgradeOptions2 = ClassManager.Get<pageSoulEssenceUpgradeOptions>();
				pageSoulEssenceUpgradeOptions2.soulEssenceGuid = (int)m_data.guid;
				UIManager.Open("pageSoulEssenceUpgrade", pageSoulEssenceUpgradeOptions2);
			}
		}
		else if (m_data.itemType == 14)
		{
			UIManager.Open<PagePetEggInfoTip>(new PagePetEggInfoTipOption
			{
				petEggId = m_data.itemId
			});
		}
		else
		{
			AzurWorld.BagMgr.UseBagItem(m_data.itemId, m_data.guid);
		}
	}

	public void InitModule(ModuleItemTipParams data)
	{
		if (m_data != null)
		{
			ClassManager.Free(m_data);
		}
		m_data = data;
		m_goAccessoryLine.Value = false;
		RefreshMainByItemType();
		SetShowExchangeView(data.showExchangeView);
		if (m_data.itemType == 9)
		{
			m_activeContentToggleModule.Value = true;
			m_contentDynamic.SetCurrentModuleByKey(this, "ModuleSoulEssenceTipEle", ELPrefabLoadType.ForceSync, (ModuleSoulEssenceTipEle module) =>
			{
				module?.InitModule(m_data.itemType, m_data.itemId, (int)m_data.guid, m_data.heroGuid);
			});
			return;
		}
		if (m_data.itemType == 15)
		{
			m_goAccessoryLine.Value = true;
			TDAccessory data2 = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(m_data.itemId);
			AccessoryManager.AccessoryItem accessory = AzurWorld.AccessoryMgr.getAccessory((int)m_data.guid);
			bool match = false;
			if (data2.position > 0)
			{
				m_activeAccProfession.Value = true;
				if (accessory.wearHero != 0L)
				{
					int position = TDBaseTable<TDHeroTable, TDHero, int>.GetData(AzurWorld.heroMgr.GetHero(accessory.wearHero).configId).position;
					match = data2.position == position;
				}
			}
			m_activeContentToggleModule.Value = true;
			m_contentDynamic.SetCurrentModuleByKey(this, "ModuleAccessoryTipEle", ELPrefabLoadType.ForceSync, (ModuleAccessoryTipEle module) =>
			{
				module?.InitModule(m_data.itemType, m_data.itemId, (int)m_data.guid, match, 0uL);
			});
			return;
		}
		if (m_data.itemType == 14)
		{
			m_activeContentToggleModule.Value = true;
			m_contentDynamic.SetCurrentModuleByKey(this, "ModulePetEggTipEle", ELPrefabLoadType.ForceSync, (ModulePetEggTipEle module) =>
			{
				module?.InitModule((int)m_data.guid);
			});
			return;
		}
		if (m_data.itemType == 3)
		{
			TDCommonItem data3 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(m_data.itemId);
			if (data3.id != 0 && data3.type == 355)
			{
				m_activeContentToggleModule.Value = true;
				m_contentDynamic.SetCurrentModuleByKey(this, "ModuleFoodTipEle", ELPrefabLoadType.ForceSync, (ModuleFoodTipEle module) =>
				{
					module?.InitModule(m_data.itemType, m_data.itemId);
				});
				return;
			}
		}
		ClearContentSubModule();
	}

	public void PlayTipInAnim()
	{
		if (!(m_aniModuleBagTip == null))
		{
			m_aniModuleBagTip.Stop();
			m_aniModuleBagTip.Play("anim_Nbag_tips_in");
			ResetTipScrollPosition();
		}
	}

	public void PlayTipChangeAnim()
	{
		if (!(m_aniModuleBagTip == null))
		{
			m_aniModuleBagTip.Stop();
			m_aniModuleBagTip.Play("anim_Nbag_tips_change");
			ResetTipScrollPosition();
		}
	}

	private void ResetTipScrollPosition()
	{
		if (m_scrollViewContent != null)
		{
			m_scrollViewContent.verticalNormalizedPosition = 1f;
		}
	}

	private void RefreshMainByItemType()
	{
		if (m_data != null)
		{
			m_accessJumpIds.Clear();
			m_accessTexts.Clear();
			m_accessPetIds.Clear();
			m_listAccess.Count = 0;
			m_activeAccess.Value = false;
			m_activeAccQuality.Value = false;
			m_activeAccProfession.Value = false;
			m_activeLimit.Value = false;
			if (m_soulEssenceStoryRed != null)
			{
				m_soulEssenceStoryRed.gameObject.SetActive(value: false);
			}
			switch (m_data.itemType)
			{
			case 15:
				setAccessoryData();
				break;
			case 9:
				setSoulEssenceData();
				break;
			case 3:
				setCommonItemData();
				break;
			case 20:
				setTaskPropData();
				break;
			case 14:
				setPetEggData();
				break;
			case 24:
				setCollectionTool();
				break;
			}
			setStar();
		}
	}

	public void setAccessoryData()
	{
		m_activeDescMain.Value = false;
		m_imgIconFilter.Value = string.Empty;
		m_activeNum.Value = false;
		m_activeTag.Value = false;
		m_activeSoulEssenceLv.Value = false;
		m_activeFuncBtn.Value = !m_data.bHideFuncBtn;
		TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(m_data.itemId);
		m_imgQuality.Value = GetQualityBgName(data.rarity);
		m_activeDescSub.Value = true;
		m_txtDescSub.Value = data.desc.value;
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(71))
		{
			List<int> wayList = data.GetWayList();
			List<LangString> wayDescList = data.GetWayDescList();
			if (wayList != null && wayList.Count > 0)
			{
				m_activeAccess.Value = true;
				FillAccessList(wayList, wayDescList, m_data.itemId);
				m_listAccess.Count = m_accessJumpIds.Count;
			}
		}
		if (m_data.guid == 0L)
		{
			m_activeLock.Value = false;
			m_activeOwner.Value = false;
			formatName(data.name.value);
			if (data.texture != null && data.texture.Length != 0)
			{
				m_imgIcon.Value = data.texture[0];
			}
			if (data.position > 0)
			{
				m_activeAccProfession.Value = true;
				m_moduleAccProfession.Value.SetData(data.position);
			}
			return;
		}
		AccessoryManager.AccessoryItem accessory = AzurWorld.AccessoryMgr.getAccessory((int)m_data.guid);
		formatName($"{data.name.value}+{accessory.level}");
		m_txtFuncBtn.Value = TDBaseTable<TDCommonItemUseTypeTable, TDCommonItemUseType, int>.GetData(12).name.value;
		m_activeLock.Value = true;
		m_lockOn.Value = accessory.bLock;
		string text = data.texture[0];
		if (accessory.quality == 5)
		{
			text = text.Substring(0, text.Length - 4) + "_G.png";
		}
		m_imgIcon.Value = text;
		setOwnInfo(accessory.wearHero);
		if (accessory.quality != 0)
		{
			m_activeAccQuality.Value = true;
			m_moduleAccQuality.Value.Refresh((int)accessory.quality);
		}
		if (data.position > 0)
		{
			m_activeAccProfession.Value = true;
			bool isMatch = false;
			if (accessory.wearHero != 0L)
			{
				int position = TDBaseTable<TDHeroTable, TDHero, int>.GetData(AzurWorld.heroMgr.GetHero(accessory.wearHero).configId).position;
				isMatch = data.position == position;
			}
			m_moduleAccProfession.Value.SetData(data.position, isMatch);
		}
	}

	public void setSoulEssenceData()
	{
		TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(m_data.itemId);
		m_activeDescMain.Value = false;
		m_activeDescSub.Value = true;
		m_txtDescSub.Value = data.desc.value;
		m_activeTag.Value = false;
		m_activeNum.Value = false;
		m_activeFuncBtn.Value = !m_data.bHideFuncBtn;
		if (m_data.guid == 0L)
		{
			formatName(data.name.value);
			m_imgQuality.Value = GetQualityBgName(data.rarity);
			if (data.icon != null && data.icon.Length != 0)
			{
				m_imgIcon.Value = data.icon[0];
			}
			m_soulEssenceStoryRed.gameObject.SetActive(value: false);
			m_activeLock.Value = false;
			m_activeOwner.Value = false;
			return;
		}
		SoulEssenceManager.SoulessenceItem soulessenceItem = AzurWorld.SoulEssenceMgr.getsoulessenceItem((int)m_data.guid);
		formatName(data.name.value);
		m_txtFuncBtn.Value = TDBaseTable<TDCommonItemUseTypeTable, TDCommonItemUseType, int>.GetData(11).name.value;
		m_imgQuality.Value = GetQualityBgName(data.rarity);
		m_activeLock.Value = true;
		m_lockOn.Value = soulessenceItem.bLock;
		if (data.icon != null && data.icon.Length != 0)
		{
			m_imgIcon.Value = data.icon[0];
		}
		AzurWorld.RedDotMgr.BindRedDotRenderer($"SoulEssenceBagTipStory_{m_data.itemId}", m_soulEssenceStoryRed.gameObject);
		setOwnInfo(soulessenceItem.wearHero);
		m_activeSoulEssenceLv.Value = true;
		string text = GameUtil.FillColor("/" + AzurWorld.SoulEssenceMgr.getMaxLevelByUnlockedRank(m_data.itemId), "#aaaaaa");
		m_txtSoulEssenceLv.Value = soulessenceItem.level + text;
	}

	public void setTaskPropData()
	{
		m_activeOwner.Value = false;
		m_activeLock.Value = false;
		m_activeNum.Value = false;
		m_activeSoulEssenceLv.Value = false;
		TDTaskItem data = TDBaseTable<TDTaskItemTable, TDTaskItem, int>.GetData(m_data.itemId);
		int rarity = data.rarity;
		formatName(data.name.value);
		m_imgQuality.Value = GetQualityBgName(rarity);
		if (data.icon != null && data.icon.Length != 0)
		{
			m_imgIcon.Value = data.icon[0];
		}
		m_imgIconFilter.Value = string.Empty;
		m_activeNum.Value = true;
		m_txtNum.Value = AzurWorld.TaskMgr.GetTaskUIModule().GetTaskPropNum(m_data.itemId).ToString();
		setTag(data.tag);
		m_activeDescMain.Value = true;
		m_txtDescMain.Value = data.desc.value;
		m_activeDescSub.Value = true;
		m_txtDescSub.Value = data.specialDesc.value;
		m_activeAccess.Value = false;
		TDCommonItemUseType data2 = TDBaseTable<TDCommonItemUseTypeTable, TDCommonItemUseType, int>.GetData(data.useType);
		if (data2 != null)
		{
			m_activeFuncBtn.Value = data2.useType != AzurWorld.BagMgr.ForbiddenUse;
			if (data2.useType != AzurWorld.BagMgr.ForbiddenUse)
			{
				m_txtFuncBtn.Value = data2.name.value;
			}
		}
		setStar();
	}

	public void setPetEggData()
	{
		m_activeOwner.Value = false;
		m_activeLock.Value = false;
		m_activeNum.Value = false;
		m_activeSoulEssenceLv.Value = false;
		TDPetEgg data = TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetData((int)StoreManager.GetStore<PetStore>().GetEggData((uint)m_data.guid).configId);
		int rarity = data.rarity;
		formatName(data.name.value);
		m_imgQuality.Value = GetQualityBgName(rarity);
		if (data.eggImg != null && data.eggImg.Length != 0)
		{
			m_imgIcon.Value = data.eggImg[0];
		}
		m_imgIconFilter.Value = string.Empty;
		setTag(data.tag);
		m_activeDescMain.Value = true;
		m_txtDescMain.Value = data.desc.value;
		m_activeDescSub.Value = true;
		m_txtDescSub.Value = data.specialDesc.value;
		m_activeAccess.Value = false;
		TDCommonItemUseType data2 = TDBaseTable<TDCommonItemUseTypeTable, TDCommonItemUseType, int>.GetData(data.useType);
		if (data2 != null)
		{
			m_activeFuncBtn.Value = data2.useType != AzurWorld.BagMgr.ForbiddenUse;
		}
		else
		{
			m_activeFuncBtn.Value = false;
		}
		m_txtFuncBtn.Value = TDWordsTable.GetValue("ui_bag_egg_details");
		setStar();
	}

	public void setCollectionTool()
	{
		m_activeOwner.Value = false;
		m_activeLock.Value = false;
		m_activeSoulEssenceLv.Value = false;
		TDCollectionTool data = TDBaseTable<TDCollectionToolTable, TDCollectionTool, int>.GetData(m_data.itemId);
		int rarity = data.rarity;
		formatName(data.name.value);
		m_imgQuality.Value = GetQualityBgName(rarity);
		if (data.icon != null && data.icon.Length != 0)
		{
			m_imgIcon.Value = data.icon[0];
		}
		m_imgIconFilter.Value = string.Empty;
		setTag(data.tag);
		m_activeDescMain.Value = true;
		m_txtDescMain.Value = data.desc.value;
		m_activeDescSub.Value = true;
		m_txtDescSub.Value = data.specialDesc.value;
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(71))
		{
			List<int> wayList = data.GetWayList();
			List<LangString> wayDescList = data.GetWayDescList();
			if (wayList != null && wayList.Count > 0)
			{
				m_activeAccess.Value = true;
				FillAccessList(wayList, wayDescList, m_data.itemId);
				m_listAccess.Count = m_accessJumpIds.Count;
			}
		}
		setStar();
	}

	public void setCommonItemData()
	{
		m_activeOwner.Value = false;
		m_activeLock.Value = false;
		m_activeSoulEssenceLv.Value = false;
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(m_data.itemId);
		formatName(data.name.value);
		m_imgQuality.Value = GetQualityBgName(data.rarity);
		if (data.icon != null && data.icon.Length != 0)
		{
			m_imgIcon.Value = data.icon[0];
		}
		if (data.filterIcon != null && data.filterIcon.Length != 0)
		{
			m_imgIconFilter.Value = data.filterIcon[0];
		}
		else
		{
			m_imgIconFilter.Value = string.Empty;
		}
		m_activeNum.Value = true;
		BagManager.BagItemData itemByGuid = AzurWorld.BagMgr.getItemByGuid(m_data.guid);
		m_txtNum.Value = ((m_data.guid == 0L) ? AzurWorld.BagMgr.getItemNumByItemId(m_data.itemId) : (itemByGuid?.itemNum ?? 0)).ToString();
		setTag(data.tag);
		setStar();
		m_activeDescMain.Value = data.desc.value != null && data.desc.value.Length > 0;
		m_txtDescMain.Value = data.desc.value;
		m_activeDescSub.Value = data.specialDesc.value != null && data.specialDesc.value.Length > 0;
		m_txtDescSub.Value = data.specialDesc.value;
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(71))
		{
			List<int> wayList = data.GetWayList();
			List<LangString> wayDescList = data.GetWayDescList();
			if (wayList != null && wayList.Count > 0)
			{
				m_activeAccess.Value = true;
				FillAccessList(wayList, wayDescList, m_data.itemId);
				m_listAccess.Count = m_accessJumpIds.Count;
			}
		}
		TDCommonItemUseType data2 = TDBaseTable<TDCommonItemUseTypeTable, TDCommonItemUseType, int>.GetData(data.useType);
		if (data2 != null)
		{
			m_activeFuncBtn.Value = data2.useType != AzurWorld.BagMgr.ForbiddenUse;
			if (data2.useType != AzurWorld.BagMgr.ForbiddenUse)
			{
				if (data2.useType == 19)
				{
					m_txtFuncBtn.Value = (AzurWorld.BagMgr.checkScanUsingItem(m_data.itemId) ? TDWordsTable.GetValue("ui_pageQui_ckEditRoulette_04") : data2.name.value);
				}
				else
				{
					m_txtFuncBtn.Value = data2.name.value;
				}
			}
		}
		else
		{
			m_activeFuncBtn.Value = false;
		}
		int deadTime = itemByGuid?.deadTime ?? 0;
		RefreshLimitTime(deadTime);
	}

	private void RefreshLimitTime(int deadTime)
	{
		if (deadTime <= 0 || (double)deadTime <= TimeUtility.Now)
		{
			m_activeLimit.Value = false;
			return;
		}
		m_activeLimit.Value = true;
		moduleLimitTimeOptions moduleLimitTimeOptions2 = ClassManager.Get<moduleLimitTimeOptions>();
		moduleLimitTimeOptions2.bShowLimitTxt = true;
		moduleLimitTimeOptions2.guid = m_data.guid;
		moduleLimitTimeOptions2.itemId = m_data.itemId;
		moduleLimitTimeOptions2.deadTime = deadTime;
		m_moduleLimit.Value.refreshView(moduleLimitTimeOptions2);
	}

	public void setTag(List<LangString> data)
	{
		m_tagTexts.Clear();
		if (data != null)
		{
			for (int i = 0; i < data.Count; i++)
			{
				m_tagTexts.Add(data.get_Item(i).value);
			}
		}
		m_activeTag.Value = m_tagTexts.Count > 0;
		m_listTag.Count = m_tagTexts.Count;
	}

	private void OnList_AddTag(GameObject go, int index, bool isAnim, CellBagTag cell)
	{
		if (cell != null && index >= 0 && index < m_tagTexts.Count)
		{
			cell.Refresh(m_tagTexts.get_Item(index));
		}
	}

	public void setStar()
	{
		if (m_data == null)
		{
			return;
		}
		int itemShowStarNum = AzurWorld.ItemMgr.GetItemShowStarNum(m_data.itemType, m_data.itemId);
		if (m_data.itemType == 9)
		{
			SoulEssenceManager.SoulessenceItem soulessenceItem = AzurWorld.SoulEssenceMgr.getsoulessenceItem((int)m_data.guid);
			if (soulessenceItem != null)
			{
				m_listStar.Count = Math.Max(0, soulessenceItem.star - 1);
			}
			else
			{
				m_listStar.Count = 0;
			}
		}
		else if (m_data.itemType == 15)
		{
			int key = m_data.itemId;
			if (m_data.guid != 0L)
			{
				AccessoryManager.AccessoryItem accessory = AzurWorld.AccessoryMgr.getAccessory((int)m_data.guid);
				if (accessory != null)
				{
					key = accessory.accessoryId;
				}
			}
			List<TDAccessoryUpgrade> tplsByRarity = TDAccessoryUpgradeTable.GetTplsByRarity(TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(key).rarity);
			m_listStar.Count = tplsByRarity.get_Item(tplsByRarity.Count - 1).grade;
		}
		else
		{
			m_listStar.Count = itemShowStarNum;
		}
		m_activeStar.Value = m_listStar.Count > 0;
	}

	private void FillAccessList(List<int> wayList, List<LangString> wayDescList, int itemId)
	{
		for (int i = 0; i < wayList.Count; i++)
		{
			string desc = string.Empty;
			if (wayDescList != null && i < wayDescList.Count)
			{
				desc = wayDescList.get_Item(i).value ?? string.Empty;
			}
			AppendAccessWay(wayList.get_Item(i), desc, itemId);
		}
	}

	private void AppendAccessWay(int jumpId, string desc, int itemId)
	{
		TDCommonJump data = TDBaseTable<TDCommonJumpTable, TDCommonJump, int>.GetData(jumpId, showErrorTips: false);
		if (data.id == jumpId && data.type == 97)
		{
			TDPetTable.CopyPetIdsByIconographyDrop(itemId, m_kiboPetIds);
			for (int i = 0; i < m_kiboPetIds.Count; i++)
			{
				int num = m_kiboPetIds.get_Item(i);
				if (TDExploreTable.ContainsCommonPetKibo(num))
				{
					TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(num);
					m_accessJumpIds.Add(jumpId);
					m_accessTexts.Add(TDWordsTable.Get("ui_common_jump_kibo_item_text_01", data2.name.value));
					m_accessPetIds.Add(num);
				}
			}
		}
		else
		{
			m_accessJumpIds.Add(jumpId);
			m_accessTexts.Add(desc);
			m_accessPetIds.Add(0);
		}
	}

	private void OnAccessListCellAdd(GameObject go, int index, bool isAnim, CellItemAccess cell)
	{
		if (cell == null || index < 0 || index >= m_accessJumpIds.Count || index >= m_accessPetIds.Count || m_data == null)
		{
			return;
		}
		int num = m_data.itemId;
		if (m_data.guid != 0L)
		{
			AccessoryManager.AccessoryItem accessory = AzurWorld.AccessoryMgr.getAccessory((int)m_data.guid);
			if (accessory != null)
			{
				num = accessory.accessoryId;
			}
		}
		cell.Refresh(m_accessJumpIds.get_Item(index), m_accessTexts.get_Item(index), (uint)num, 0, m_data.itemType, m_accessPetIds.get_Item(index));
	}

	private void OnList_AddStar(GameObject go, int index, bool isAnim, cellStarContainer cell)
	{
		if (m_data.itemType == 9)
		{
			cell.Refresh(2, bActive: true);
		}
		else if (m_data.itemType == 15)
		{
			if (m_data.guid != 0L && (int)m_data.guid != m_data.itemId)
			{
				AccessoryManager.AccessoryItem accessory = AzurWorld.AccessoryMgr.getAccessory((int)m_data.guid);
				cell.Refresh(1, index < accessory.grade);
			}
			else
			{
				cell.Refresh(1, bActive: false);
			}
		}
		else
		{
			cell.Refresh(1, bActive: true);
		}
	}

	public void setOwnInfo(ulong heroGuid)
	{
		if (heroGuid != 0L)
		{
			m_activeOwner.Value = true;
			m_moduleOwner.Value.Refresh(m_data.itemType, heroGuid);
		}
		else
		{
			m_activeOwner.Value = false;
		}
	}

	public void formatName(string name)
	{
		bool flag = AzurWorld.ItemMgr.GetNameLength(name) > 24;
		m_nameTmp.enableAutoSizing = flag;
		if (!flag)
		{
			m_nameTmp.fontSize = 32f;
		}
		string splitName = AzurWorld.ItemMgr.GetSplitName(name, 35);
		m_txtName.Value = splitName;
	}

	private static string GetQualityBgName(int quality)
	{
		return $"UI/Texture/Bag/tex_bag_rarity_tips_bg_{quality}.png";
	}

	private void onEvent_AccessoryLockChange(EBagEvent events, VarList varList)
	{
		int num = varList.GetInt(0);
		bool value = varList.GetBool(1);
		if (m_data.itemType == 15 && (int)m_data.guid == num)
		{
			m_lockOn.Value = value;
		}
	}

	private void onEvent_SoulEssenceLockChange(EBagEvent events, VarList varList)
	{
		int num = varList.GetInt(0);
		bool value = varList.GetBool(1);
		if (m_data.itemType == 9 && (int)m_data.guid == num)
		{
			m_lockOn.Value = value;
		}
	}

	public void SetShowExchangeView(bool isShow)
	{
		if (isShow && m_data != null)
		{
			ShowExchangeView(m_data.itemId, m_data.itemType);
		}
		else
		{
			m_imgExchangeItemNode.Value = false;
		}
	}

	private void ShowExchangeView(int itemId, int itemResType)
	{
		if (!StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(1301))
		{
			return;
		}
		int priceAndStateByItemId = StoreManager.GetStore<HomeStore>().ExchangeModule.GetPriceAndStateByItemId(itemId, itemResType, out var priceState);
		if (priceAndStateByItemId < 0)
		{
			m_imgExchangeItemNode.Value = false;
			return;
		}
		m_imgExchangeItemNode.Value = true;
		m_txtPrice.Value = priceAndStateByItemId.ToString();
		switch (priceState)
		{
		case HomeStoreModule_Exchange.EExchangePriceState.Lower:
			m_imgPriceRise.Value = false;
			m_imgPriceFall.Value = true;
			break;
		case HomeStoreModule_Exchange.EExchangePriceState.Upper:
			m_imgPriceRise.Value = true;
			m_imgPriceFall.Value = false;
			break;
		default:
			m_imgPriceRise.Value = false;
			m_imgPriceFall.Value = false;
			break;
		}
	}
}
