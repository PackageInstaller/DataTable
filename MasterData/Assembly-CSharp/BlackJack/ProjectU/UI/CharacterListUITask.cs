using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CharacterListUITask(string _1) : UITask(typeof(CharacterListUITask).Name)
{
	private enum PipeLineStateMaskType
	{
		ChangeClickHero,
		ChangeSkills,
		CharacterCompose,
		CharacterStarUp,
		CharacterStarUpBack,
		EquiptUpgrade,
		WeaponEnhance,
		WeaponSlotOpen,
		WeaponUpgrade,
		InnerPower,
		LearnOrResetSkill
	}

	private enum LayerIndex
	{
		listIndex,
		SelectSkillIndex
	}

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[3]
	{
		new LayerDesc
		{
			m_layerName = "CharacterListUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/HeroListUIPrefabNew.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "CharacterSelectSkillUILayer",
			m_layerResPath = ConstDefine.m_selectSkillResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "GmHeroUILayer",
			m_layerResPath = ConstDefine.m_gmHeroUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[4]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CharacterListUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterListUIController"),
			m_ctrlName = "CharacterListUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CharacterListUILayer",
			m_attachPath = "./Margin/HeroDetailPanel/StatePanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterDetailUIController"),
			m_ctrlName = "CharacterDetailUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CharacterSelectSkillUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterSelectSkillUIController"),
			m_ctrlName = "CharacterSelectSkillUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "GmHeroUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GmHeroUIController"),
			m_ctrlName = "GmHeroUIController"
		}
	};

	private CharacterListUIController m_mainCtrl;

	private int m_curLayerIndex;

	public int m_isAscend = 1;

	private CharacterSortType m_characterSortType;

	private CharacterDetailUIController m_characterDetailCtrl;

	private UISceneLayer m_characterSelectSkillUILayer;

	private CharacterSelectSkillUIController m_characterSelectSkillUICtrl;

	private UISceneLayer m_gmHeroUILayer;

	private GmHeroUIController m_gmHeroUIController;

	private List<CharacterShowInfo> m_unlockedList = new List<CharacterShowInfo>();

	private List<CharacterShowInfo> m_lockedList = new List<CharacterShowInfo>();

	private List<CharacterShowInfo> m_unLockedHeroListOfSearch = new List<CharacterShowInfo>();

	private List<CharacterShowInfo> m_lockedHeroListOfSearch = new List<CharacterShowInfo>();

	private List<CharacterShowInfo> m_curCharacterList = new List<CharacterShowInfo>();

	private int m_clickCharacterId;

	private CharacterListMode m_curMode = CharacterListMode.ListMode;

	private CharacterListMode m_lastMode;

	private CharacterMode m_characterMode;

	private List<PropertyShow> m_tmPropertyShows = new List<PropertyShow>();

	private List<int> m_weaponSlotOpenListIndex = new List<int>();

	private CharFiltrateInfo m_filtrateInfo = new CharFiltrateInfo(GameFunctionType.GameFunctionType_CharacterLevelUp);

	public static CharacterListUITask s_Instance;

	private const string EquiptInfoKey = "EquiptInfoKey";

	private const string WeaponInfoSlotIndex = "WeaponSlotIndex";

	public const string ParamCharacterCharId = "CharacterCharID";

	private const string ParamCharacterListMode = "CharacterListMode";

	private const string ParamCharacterMode = "CharacterCharMode";

	private const string ParamCharacterShowList = "CharacterShowList ";

	private CharacterAddExpUIController m_characterAddExpCtrl_;

	private CharacterEquipmentUIController m_characterEquipCtrl_;

	private CharacterWeaponUIController m_characterWeaponCtrl_;

	private CharacterLifeController m_characterLiftCtrl_;

	private CharacterStarCrystalUIController m_characterCrystalCtrl_;

	public List<CharacterShowInfo> CurShowList => m_unlockedList;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	private CharacterAddExpUIController m_characterAddExpCtrl
	{
		get
		{
			if (null == m_characterAddExpCtrl_)
			{
				GameObject gameObject = m_mainCtrl.transform.Find("LevelUpPanel").gameObject;
				m_characterAddExpCtrl_ = GameObjectUtility.AddControllerToGameObject<CharacterAddExpUIController>(gameObject);
				if ((bool)m_characterAddExpCtrl_)
				{
					m_characterAddExpCtrl_.EventOnReturn += CharacterAddExpUIController_OnReturn;
					m_characterAddExpCtrl_.EventOnHeroAddExp += CharacterAddExpUIController_OnHeroAddExp;
					m_characterAddExpCtrl_.EventOnHeroBatchAddExp += CharacterAddExpUIController_OnHeroBatchAddExp;
					m_characterAddExpCtrl_.EventOnShowItem += Character_OnPathCb;
				}
			}
			return m_characterAddExpCtrl_;
		}
	}

	private CharacterEquipmentUIController m_characterEquipCtrl
	{
		get
		{
			if (null == m_characterEquipCtrl_)
			{
				GameObject gameObject = m_mainCtrl.transform.Find("Margin/HeroDetailPanel/EquipPanel").gameObject;
				m_characterEquipCtrl_ = GameObjectUtility.AddControllerToGameObject<CharacterEquipmentUIController>(gameObject);
				if ((bool)m_characterEquipCtrl_)
				{
					m_characterEquipCtrl_.EventOnItemCb += CharacterEquipmentUIController_OnItemCb;
					m_characterEquipCtrl_.EventOnEquiptEchantingCb += CharacterEquipmentUIController_OnEquiptEchantingCb;
					m_characterEquipCtrl_.SetButtonClickListener("m_recommandButton", CharacterEquipmentUIController_OnOpenEnchantmentSet);
				}
			}
			return m_characterEquipCtrl_;
		}
	}

	private CharacterWeaponUIController m_characterWeaponCtrl
	{
		get
		{
			if (null == m_characterWeaponCtrl_)
			{
				GameObject gameObject = m_mainCtrl.transform.Find("Margin/HeroDetailPanel/WeaponPanel").gameObject;
				m_characterWeaponCtrl_ = GameObjectUtility.AddControllerToGameObject<CharacterWeaponUIController>(gameObject);
				if ((bool)m_characterWeaponCtrl_)
				{
					m_characterWeaponCtrl_.OnEventShowOpenSlot += CharacterWeaponUICOntroller_ShowWeaponSlot;
					m_characterWeaponCtrl_.OnEventWeaponLevelUp += CharacterWeaponUIController_OnEnhance;
					m_characterWeaponCtrl_.OnEventWeaponShowSpectrum += CharacterWeaponUICOntroller_OnShowSpectrum;
					m_characterWeaponCtrl_.OnEventWeaponShowMat += Character_OnPathCb;
					m_characterWeaponCtrl_.OnEventOnGotoInner += CharacterWeaponUICOntroller_OnGotoInner;
					m_characterWeaponCtrl_.OnEventSoulSetPlan += CharacterWeaponUICOntroller_OnSoulSetPlan;
					m_characterWeaponCtrl_.OnEventArtifact += CharacterWeaponUIController_OnShowArtifact;
					m_characterWeaponCtrl_.OnEventQuest += CharacterWeaponUIController_OnShowQuest;
					m_characterWeaponCtrl_.OnEventOneClick += CharacterWeaponUIController_onClickCb;
					m_characterWeaponCtrl_.OnEventUseFabaoClick += CharacterWeaponUIController_OnUseFaBao;
					m_characterWeaponCtrl_.OnEventChangeFaBaoClick += CharacterWeaponUIController_OnChangeFaBao;
				}
			}
			return m_characterWeaponCtrl_;
		}
	}

	private CharacterLifeController m_characterLiftCtrl
	{
		get
		{
			if (null == m_characterLiftCtrl_)
			{
				GameObject gameObject = m_mainCtrl.gameObject;
				m_characterLiftCtrl_ = GameObjectUtility.AddControllerToGameObject<CharacterLifeController>(gameObject);
				if ((bool)m_characterLiftCtrl_)
				{
					m_characterLiftCtrl_.EventOnVoiceClick += CharacterLife_LifeItemClick;
				}
			}
			return m_characterLiftCtrl_;
		}
	}

	private CharacterUniqueSkillUIController m_characterUniqueSkillCtrl => null;

	private CharacterStarCrystalUIController m_characterCrystalCtrl
	{
		get
		{
			if (null == m_characterCrystalCtrl_)
			{
				GameObject gameObject = m_mainCtrl.transform.Find("Margin/HeroDetailPanel/GodWeaponPanel").gameObject;
				m_characterCrystalCtrl_ = GameObjectUtility.AddControllerToGameObject<CharacterStarCrystalUIController>(gameObject);
				if ((bool)m_characterCrystalCtrl_)
				{
					m_characterCrystalCtrl_.EventOnCenterClick += CharacterStarCrystal_CenterClick;
					m_characterCrystalCtrl_.EventItemClick += CharacterStarCrystal_ItemClick;
				}
			}
			return m_characterCrystalCtrl_;
		}
	}

	public static void ShowCharacterTaskWithFade(UIIntent _1, int _1 = 0, CharacterListMode _1 = CharacterListMode.None)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			StartTask(_1, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(CharacterListUITask));
			}, _1, _1);
		});
	}

	public static CharacterListUITask StartTask(UIIntent _1, Action _1 = null, int _1 = 0, CharacterListMode _1 = CharacterListMode.ListMode)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(CharacterListUITask).Name);
		uIIntentReturnable.SetParam("CharacterCharID", _1);
		uIIntentReturnable.SetParam("CharacterListMode", _1);
		uIIntentReturnable.SetParam("CharacterCharMode", CharacterMode.MyCharacter);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is CharacterListUITask result))
		{
			Debug.LogError("start CharacterListUITask error! ");
			return null;
		}
		return result;
	}

	public static CharacterListUITask StartTask(UIIntent _1, List<int> _1, int _1 = 0, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(CharacterListUITask).Name);
		uIIntentReturnable.SetParam("CharacterCharID", _1);
		uIIntentReturnable.SetParam("CharacterListMode", CharacterListMode.DetailInfoMode);
		uIIntentReturnable.SetParam("CharacterCharMode", CharacterMode.ShowOther);
		uIIntentReturnable.SetParam("CharacterShowList ", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is CharacterListUITask result))
		{
			Debug.LogError("start CharacterListUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		s_Instance = this;
		InitFromIntent(_1);
		Singleton<EventManager>.Instance._0024sNb(EventID.CharacterListPanelOpened, m_curMode);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		s_Instance = null;
		ClearAllSpine();
		base.OnStop();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitFromIntent(_1);
		Singleton<EventManager>.Instance._0024sNb(EventID.CharacterListPanelOpened, m_curMode);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	protected override void OnPause()
	{
		SaveIntent(m_clickCharacterId);
		base.OnPause();
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		return base.OnNewIntent(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		InitHeroListInfo(m_currIntent);
		return null;
	}

	private void CollectHeroCommon(List<string> _1)
	{
		_1.Add(ConstDefine.m_selectSkillResPath);
		_1.Add(ConstDefine.m_equiptItemResPath);
		_1.Add(ConstDefine.m_skillDescResPath);
		_1.Add(ConstDefine.m_skillItemResPath);
		_1.Add(ConstDefine.m_characterItemResPath);
		if (m_curMode == CharacterListMode.EquiptInfoMode)
		{
			_1.Add(ConstDefine.m_selectSkillResPath);
		}
	}

	private void CollectHeroCardData(List<string> _1)
	{
		if (m_unlockedList.Count > 0)
		{
			foreach (CharacterShowInfo unlocked in m_unlockedList)
			{
				_1.Add(unlocked.m_confInfo.GetCharacterHeadIconPath());
			}
		}
		if (m_lockedList.Count <= 0)
		{
			return;
		}
		foreach (CharacterShowInfo locked in m_lockedList)
		{
			_1.Add(locked.m_confInfo.GetCharacterHeadIconPath());
		}
	}

	private void CollectCurHeroInfo(List<string> _1)
	{
		CharacterShowInfo curClickCharacterInfo = GetCurClickCharacterInfo();
		if (curClickCharacterInfo == null)
		{
			return;
		}
		StaticActor info = curClickCharacterInfo.m_info;
		if (info == null)
		{
			return;
		}
		if (info._0024ckC() != 0)
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataPassiveSkillInfo(info._0024ckC());
			if (configDataPassiveSkillInfo != null)
			{
				_1.Add(configDataPassiveSkillInfo.Icon);
			}
		}
		if (info._0024rCC() != null)
		{
			foreach (int item in info._0024rCC())
			{
				ConfigDataSkillInfo configDataSkillInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataSkillInfo(item);
				if (configDataSkillInfo != null)
				{
					_1.Add(configDataSkillInfo.Icon);
				}
			}
		}
		if (info._0024vCC() == null)
		{
			return;
		}
		foreach (int item2 in info._0024vCC())
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo2 = ConfigDataHelper.ConfigDataLoader.GetConfigDataPassiveSkillInfo(item2);
			if (configDataPassiveSkillInfo2 != null)
			{
				_1.Add(configDataPassiveSkillInfo2.Icon);
			}
		}
	}

	private void CollectCurEquiptInfo(List<string> _1)
	{
		CharacterShowInfo curClickCharacterInfo = GetCurClickCharacterInfo();
		if (curClickCharacterInfo.m_info == null)
		{
			return;
		}
		foreach (CharacterEquipInfo item in curClickCharacterInfo.m_info._0024Bhd())
		{
			ConfigDataCharacterEquipRarityInfo confEquipRarityInfo = CharacterUtil.GetConfEquipRarityInfo(item);
			if (confEquipRarityInfo != null)
			{
				_1.Add(confEquipRarityInfo.Icon);
			}
			ConfigDataCharacterEquipRarityInfo confEquipRarityInfoByIdAndType = CharacterUtil.GetConfEquipRarityInfoByIdAndType(item.CharId, item.EquipType, item.Section + 1);
			if (confEquipRarityInfoByIdAndType != null)
			{
				_1.Add(confEquipRarityInfoByIdAndType.Icon);
			}
			ConfigDataCharacterEquipEnhanceInfo confEquipEnhanceInfo = CharacterUtil.GetConfEquipEnhanceInfo(item);
			if (confEquipEnhanceInfo == null)
			{
				continue;
			}
			foreach (ItemInfo needItem in confEquipEnhanceInfo.NeedItems)
			{
				string itemIcon = UIUtility.GetItemIcon(needItem.ItemId, needItem.ItemType);
				_1.Add(itemIcon);
			}
		}
		_1.Add(ConstDefine.m_characterEnchantingDescUResPath);
	}

	private void CollectCurWeaponInfo(List<string> _1)
	{
		if (m_curMode != CharacterListMode.CharacterWeapon)
		{
			return;
		}
		CharacterShowInfo curClickCharacterInfo = GetCurClickCharacterInfo();
		if (curClickCharacterInfo == null || curClickCharacterInfo.m_info == null || curClickCharacterInfo.m_info._0024fid() == null)
		{
			return;
		}
		long[] soulStoneInstanceIds = curClickCharacterInfo.m_info._0024fid().SoulStoneInstanceIds;
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		long[] array = soulStoneInstanceIds;
		foreach (long num in array)
		{
			BagItem bagItem = playerContext.GamePlayer._0024lcD<BagItem>(num);
			if (bagItem != null)
			{
				string itemIcon = UIUtility.GetItemIcon(bagItem.m_itemId, bagItem.m_type);
				_1.Add(itemIcon);
			}
		}
	}

	private void CollectCurInnerInfo(List<string> _1)
	{
		if (m_curMode == CharacterListMode.CharacterInner)
		{
			CharacterShowInfo curClickCharacterInfo = GetCurClickCharacterInfo();
			if (curClickCharacterInfo != null && curClickCharacterInfo.m_info != null && curClickCharacterInfo.m_info._0024fid() != null)
			{
				_1.Add("Assets/GameProject/RuntimeAssets/FX/CommonFX/CommonUIFX_ABS/UIFx/Prefab/PlayEFx_ui_Fire01.prefab");
				_1.Add("Assets/GameProject/RuntimeAssets/FX/CommonFX/CommonUIFX_ABS/UIFx/Prefab/PlayEFx_ui_Fire02.prefab");
				_1.Add("Assets/GameProject/RuntimeAssets/FX/CommonFX/CommonUIFX_ABS/UIFx/Prefab/PlayEFx_ui_Fire03.prefab");
				_1.Add("Assets/GameProject/RuntimeAssets/FX/CommonFX/CommonUIFX_ABS/UIFx/Prefab/PlayEFx_ui_Fire04.prefab");
			}
		}
	}

	private void CollectCurUniqueSkillInfo(List<string> _1)
	{
		if (m_curMode == CharacterListMode.CharacterUniqueSkill)
		{
			CharacterShowInfo curClickCharacterInfo = GetCurClickCharacterInfo();
			if (curClickCharacterInfo != null && curClickCharacterInfo.m_info != null && curClickCharacterInfo.m_info._0024fid() != null)
			{
				_ = curClickCharacterInfo.m_info;
			}
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		UnRegisterAction();
	}

	private void AutomationInitUIControllers()
	{
		int num = 0;
		m_mainCtrl = m_uiCtrlArray[num] as CharacterListUIController;
		num++;
		if (m_mainCtrl != null)
		{
			Singleton<FunctionOpenManager>.Instance.AddTaskToOpenManager(m_mainCtrl.gameObject);
		}
		m_characterDetailCtrl = m_uiCtrlArray[num] as CharacterDetailUIController;
		num++;
		m_characterSelectSkillUICtrl = m_uiCtrlArray[num] as CharacterSelectSkillUIController;
		if (m_layerArray.Length > 1 && m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
		{
			m_characterSelectSkillUILayer = m_layerArray[1] as UISceneLayer;
		}
		num++;
		if (m_layerArray.Length > 2 && m_layerArray[2].State != SceneLayerBase.LayerState.InStack)
		{
			m_gmHeroUILayer = m_layerArray[2] as UISceneLayer;
		}
		m_gmHeroUIController = m_uiCtrlArray[num++] as GmHeroUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_quitBtn", OnQuitCb);
			m_mainCtrl.SetButtonClickListener("m_ordertBtn", OnOrderCb);
			m_mainCtrl.SetButtonClickListener("m_listBtn", OnListCb);
			m_mainCtrl.SetButtonClickListener("m_infoBtn", OnInfoCb);
			m_mainCtrl.SetButtonClickListener("m_magnifierButton", OnOverViewCb);
			m_mainCtrl.SetButtonClickListener("m_collectButton", OnCollectHeroButtonCb);
			m_mainCtrl.SetButtonClickListener("m_breakAndSummyBtn", OnUpgradeCb);
			m_mainCtrl.SetButtonClickListener("m_addButton", OnAddPieceButtonClick);
			m_mainCtrl.SetButtonClickListener("m_filtrateBtnBlue", OnFiltrateButtonCb);
			m_mainCtrl.SetButtonClickListener("m_filtrateBtnOrange", OnFiltrateButtonCb);
			m_mainCtrl.SetToggleValueChangedListener("m_stateToggle", OnToggeCharacterCb);
			m_mainCtrl.SetToggleValueChangedListener("m_weaponToggle", OnToggleWeaponCb);
			m_mainCtrl.SetToggleValueChangedListener("m_equiptToggle", OnToggeEquipCb);
			m_mainCtrl.SetToggleValueChangedListener("m_lifeToggle", OnToggleLifeCb);
			m_mainCtrl.SetToggleValueChangedListener("m_godWeaponToggle", OnToggleGodWeaponCb);
			m_mainCtrl.SetButtonClickListener("m_starUpQuitButton", OnStarUpQuitCb);
			m_mainCtrl.SetButtonClickListener("m_forwardButton", OnForwardButtonCb);
			m_mainCtrl.SetButtonClickListener("m_reviewButton", OnReviewButtonCb);
			m_mainCtrl.SetButtonClickListener("m_wuNeiButton", OnWuNeiButtonCb);
			m_mainCtrl.SetButtonClickListener("m_sortBtn", OnSortBtnCb);
			m_mainCtrl.SetToggleValueChangedListener("m_lvSortToggleEx", OnlvSortToggleCb);
			m_mainCtrl.SetToggleValueChangedListener("m_starSortToggleEx", OnStarLvSortToggleCb);
			m_mainCtrl.SetToggleValueChangedListener("m_raritySortToggleEx", OnRaritySortToggleCb);
			m_mainCtrl.SetToggleValueChangedListener("m_powerSortToggleEx", OnPowerSortToggleCb);
			m_mainCtrl.SetToggleValueChangedListener("m_professionSortToggleEx", OnProfessionSortToggleCb);
			m_mainCtrl.SetToggleValueChangedListener("m_propertySortToggleEx", OnPropertySortToggleCb);
			m_mainCtrl.SetButtonClickListener("m_weaponGradeSuccessBtn", OnWeaponGradeSuccessBtnCb);
			m_mainCtrl.SetButtonClickListener("m_weaponOpenSlotSuccessCloseBtn", OnWeaponOpenSlotSuccessCloseBtnCb);
			m_mainCtrl.SetButtonClickListener("m_skinChangeButton", OnSkinChangeCb);
			m_mainCtrl.SetButtonClickListener("m_rankBtn", OnRankBtnCb);
			m_mainCtrl.SetButtonClickListener("m_strategyBtn", OnStrategyBtnCb);
			m_mainCtrl.SetButtonClickListener("m_setUpButton", OnSetUpBtnCb);
			m_mainCtrl.SetButtonClickListener("m_rateBtn", OnRateBtnCb);
			m_mainCtrl.SetButtonClickListener("m_strarryButton", OnFootPrintButtonCb);
			m_mainCtrl.SetButtonClickListener("m_mainButton", OnQuickCb);
			m_mainCtrl.SetButtonClickListener("m_splinterButton", OnSplinterCb);
			m_mainCtrl.SetButtonClickListener("m_itemButton", OnItemBtnCb);
			m_mainCtrl.SetButtonClickListener("m_materialBtn", OnMaterialBtnCb);
			m_mainCtrl.SetButtonClickListener("m_collectionButton", OnCollectCb);
			m_mainCtrl.SetButtonClickListener("m_fastUpgradeBtn", CharacterFastUpgradeUIController_OnClick);
		}
		RegisterAction();
	}

	private void RegisterAction()
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.EventOnUpdateViewInListAndDetail += UpdateViewOnCharacterChanged;
			m_mainCtrl.EventOnUpdateGMStatus += OnUpdateGMStatus;
			m_mainCtrl.EventOnSearchFilterUpdate += OnSearchFilterUpdate;
			m_mainCtrl.EventOnSearchFilterClose += OnSearchFilterClose;
			m_mainCtrl.EventOnSearchFilterOpen += OnSearchFilterOpen;
		}
		if ((bool)m_characterDetailCtrl)
		{
			m_characterDetailCtrl.EventOnAddExp += CharacterList_OnAddExpCb;
			m_characterDetailCtrl.EventOnSelectSkill += CharacterList_OnSelectSkillCb;
			m_characterDetailCtrl.EventOnShowSkillDesc += CharacterList_OnShowSkillDesc;
			m_characterDetailCtrl.EventOnBufLinkCb += CharacterList_OnShowBufDesc;
			m_characterDetailCtrl.EventOnHunLianSlotClick += CharacterList_OnHunLianClickCb;
			m_characterDetailCtrl.EventOnJobButtonClick += CharacterList_OnJobClick;
		}
		if ((bool)m_characterSelectSkillUICtrl)
		{
			m_characterSelectSkillUICtrl.EventOnClose += CharacterSelectSkill_OnReturn;
			m_characterSelectSkillUICtrl.EventOnHeroSkillsSelect += CharacterSelectSkill_OnSkillSelcet;
		}
		Singleton<EventManager>.Instance._0024NNb<int, int>(EventID.CharcaterOneClickWeaponEnhance, OnCharcaterOneClickWeaponEnhance);
		Singleton<EventManager>.Instance._0024MNb(EventID.Bag_ItemChange, OnItemChangeCb);
		Singleton<EventManager>.Instance._0024MNb(EventID.CommonMat_Use, OnItemChangeCb);
		Singleton<EventManager>.Instance._0024MNb(EventID.DivineWeapon_Quest_Complete, OnDivineQuestComplete);
		Singleton<EventManager>.Instance._0024MNb(EventID.JewelryPlanAppliedToChar, OnPlayerEnchantmentChanged);
		Singleton<EventManager>.Instance._0024MNb(EventID.FaBao_WeaponFuMoChanged, OnEventCharacterWeaponFaBaoFuMoChanged);
		GameStaticVar.playerContext.EventOnPlayerInfoInitEnd += OnPlayerInitEnd;
		GameStaticVar.playerContext.EventOnCharacterStarCrystalReforgeAck += OnCharacterStarCrystalReforgeAck;
	}

	private void UnRegisterAction()
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.EventOnUpdateViewInListAndDetail -= UpdateViewOnCharacterChanged;
			m_mainCtrl.EventOnUpdateGMStatus -= OnUpdateGMStatus;
			m_mainCtrl.EventOnSearchFilterUpdate -= OnSearchFilterUpdate;
			m_mainCtrl.EventOnSearchFilterClose -= OnSearchFilterClose;
			m_mainCtrl.EventOnSearchFilterOpen -= OnSearchFilterOpen;
			Singleton<FunctionOpenManager>.Instance.DelTaskFromOpenManager(m_mainCtrl.gameObject);
		}
		if ((bool)m_characterDetailCtrl)
		{
			m_characterDetailCtrl.EventOnAddExp -= CharacterList_OnAddExpCb;
			m_characterDetailCtrl.EventOnSelectSkill -= CharacterList_OnSelectSkillCb;
			m_characterDetailCtrl.EventOnShowSkillDesc -= CharacterList_OnShowSkillDesc;
			m_characterDetailCtrl.EventOnBufLinkCb -= CharacterList_OnShowBufDesc;
			m_characterDetailCtrl.EventOnJobButtonClick -= CharacterList_OnJobClick;
		}
		if ((bool)m_characterAddExpCtrl)
		{
			m_characterAddExpCtrl.EventOnReturn -= CharacterAddExpUIController_OnReturn;
			m_characterAddExpCtrl.EventOnHeroAddExp -= CharacterAddExpUIController_OnHeroAddExp;
			m_characterAddExpCtrl.EventOnHeroBatchAddExp -= CharacterAddExpUIController_OnHeroBatchAddExp;
			m_characterAddExpCtrl.EventOnShowItem -= Character_OnPathCb;
		}
		if ((bool)m_characterSelectSkillUICtrl)
		{
			m_characterSelectSkillUICtrl.EventOnClose -= CharacterSelectSkill_OnReturn;
			m_characterSelectSkillUICtrl.EventOnHeroSkillsSelect -= CharacterSelectSkill_OnSkillSelcet;
		}
		if ((bool)m_characterEquipCtrl)
		{
			m_characterEquipCtrl.EventOnItemCb -= CharacterEquipmentUIController_OnItemCb;
		}
		if ((bool)m_characterWeaponCtrl)
		{
			m_characterWeaponCtrl.OnEventShowOpenSlot -= CharacterWeaponUICOntroller_ShowWeaponSlot;
			m_characterWeaponCtrl.OnEventWeaponLevelUp -= CharacterWeaponUIController_OnEnhance;
			m_characterWeaponCtrl.OnEventWeaponShowSpectrum -= CharacterWeaponUICOntroller_OnShowSpectrum;
			m_characterWeaponCtrl.OnEventWeaponShowMat -= Character_OnPathCb;
			m_characterWeaponCtrl.OnEventOnGotoInner -= CharacterWeaponUICOntroller_OnGotoInner;
			m_characterWeaponCtrl.OnEventSoulSetPlan -= CharacterWeaponUICOntroller_OnSoulSetPlan;
			m_characterWeaponCtrl.OnEventArtifact -= CharacterWeaponUIController_OnShowArtifact;
			m_characterWeaponCtrl.OnEventQuest -= CharacterWeaponUIController_OnShowQuest;
			m_characterWeaponCtrl.OnEventOneClick -= CharacterWeaponUIController_onClickCb;
			m_characterWeaponCtrl.OnEventUseFabaoClick -= CharacterWeaponUIController_OnUseFaBao;
			m_characterWeaponCtrl.OnEventChangeFaBaoClick -= CharacterWeaponUIController_OnChangeFaBao;
		}
		if ((bool)m_characterLiftCtrl)
		{
			m_characterLiftCtrl.EventOnVoiceClick -= CharacterLife_LifeItemClick;
		}
		Singleton<EventManager>.Instance._0024qNb<int, int>(EventID.CharcaterOneClickWeaponEnhance, OnCharcaterOneClickWeaponEnhance);
		Singleton<EventManager>.Instance._0024pNb(EventID.Bag_ItemChange, OnItemChangeCb);
		Singleton<EventManager>.Instance._0024pNb(EventID.CommonMat_Use, OnItemChangeCb);
		Singleton<EventManager>.Instance._0024pNb(EventID.DivineWeapon_Quest_Complete, OnDivineQuestComplete);
		Singleton<EventManager>.Instance._0024pNb(EventID.JewelryPlanAppliedToChar, OnPlayerEnchantmentChanged);
		Singleton<EventManager>.Instance._0024pNb(EventID.FaBao_WeaponFuMoChanged, OnEventCharacterWeaponFaBaoFuMoChanged);
		GameStaticVar.playerContext.EventOnPlayerInfoInitEnd -= OnPlayerInitEnd;
		GameStaticVar.playerContext.EventOnCharacterStarCrystalReforgeAck -= OnCharacterStarCrystalReforgeAck;
	}

	protected override void UpdateView()
	{
		if (!(m_currIntent is UIIntentCustom))
		{
			return;
		}
		PushLayerByCurState();
		m_mainCtrl.UpdateHeroList(m_unlockedList, m_lockedList, m_curMode, m_characterMode, m_characterSortType, m_clickCharacterId, m_filtrateInfo);
		m_mainCtrl.m_isAscend = m_isAscend;
		CharacterShowInfo curHeroInfo = m_mainCtrl.GetCurHeroInfo();
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			if (m_curMode != CharacterListMode.ListMode)
			{
				PlayUIProcess(m_mainCtrl.CreateShowPanelState("StartDetail"), _1: true, delegate
				{
					m_mainCtrl.UpdateStausByCharaterMode();
				});
			}
			else
			{
				PlayUIProcess(m_mainCtrl.CreateShowPanelState("Show"), _1: true, delegate
				{
					m_mainCtrl.UpdateStausByCharaterMode();
				});
			}
			m_mainCtrl.InitStatus();
			if (m_curCharacterList.Count > 0 && m_clickCharacterId == m_curCharacterList.get_Item(0).m_confInfo.ID)
			{
				m_mainCtrl.ResetScrollViewToTop();
			}
			if (m_curMode != CharacterListMode.ListMode)
			{
				m_mainCtrl.UpdateView(_1: false);
			}
		}
		if (m_curMode == CharacterListMode.ListMode)
		{
			m_mainCtrl.UpdateView();
			m_characterLiftCtrl.CloseDesc();
		}
		else if (m_curMode == CharacterListMode.DetailInfoMode)
		{
			m_mainCtrl.SetToggleToInfo();
			m_mainCtrl.UpdateView(_1: false);
			m_mainCtrl.m_curMode = m_curMode;
			m_characterDetailCtrl.UpdateCharacterStatusInfo(curHeroInfo, m_characterMode);
		}
		m_mainCtrl.UpdateStausByCharaterMode();
		m_mainCtrl.UpdateRedPointComponent();
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ChangeClickHero))
		{
			m_mainCtrl.UpdateView(_1: false);
		}
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ChangeSkills))
		{
			m_characterDetailCtrl.UpdateCharacterStatusInfo(curHeroInfo, m_characterMode);
		}
		if (m_curMode == CharacterListMode.DetailAddExpMode)
		{
			m_characterAddExpCtrl.UpdateAddExpView(curHeroInfo);
		}
		if (m_curMode == CharacterListMode.DetailSelectSkill || IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ChangeSkills))
		{
			m_characterSelectSkillUICtrl.UpdateCharacterView(curHeroInfo);
		}
		if (m_curMode == CharacterListMode.EquiptInfoMode)
		{
			m_mainCtrl.SetToggleToEquip();
			m_characterEquipCtrl.UpdateView(curHeroInfo, m_characterMode);
		}
		if (m_curMode == CharacterListMode.CharacterWeapon)
		{
			if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.WeaponSlotOpen))
			{
				PlayUIProcess(m_characterWeaponCtrl.ShowSucessProcess());
				CharacterWeaponLvUpUIcontroller_OnReturn();
				m_characterWeaponCtrl.UpdateViweWithOutSlot(curHeroInfo);
			}
			else if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.WeaponEnhance))
			{
				PlayUIProcess(m_characterWeaponCtrl.ShowSucessProcess(), false);
				m_characterWeaponCtrl.UpdateViweWithOutSlot(curHeroInfo);
			}
			else
			{
				m_mainCtrl.SetToggleToWeapon();
				m_characterWeaponCtrl.UpdateView(curHeroInfo, m_characterMode);
			}
		}
		if (m_curMode == CharacterListMode.CharacterUniqueSkill)
		{
			m_characterUniqueSkillCtrl.UpdateView(curHeroInfo.m_info);
		}
		if (m_curMode == CharacterListMode.CharacterLife)
		{
			m_characterLiftCtrl.UpdateView(curHeroInfo);
		}
		if (m_curMode == CharacterListMode.StarCrystal)
		{
			m_mainCtrl.SetToggleStarCry();
			m_characterCrystalCtrl.UpdateView(curHeroInfo, m_characterMode);
		}
		Singleton<EventManager>.Instance._0024sNb(EventID.CharacterListPanelChangeMode, m_curMode);
		if (m_curMode != CharacterListMode.ListMode)
		{
			m_lastMode = m_curMode;
		}
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void UpdateViewAftAddExp(int _1, bool _1 = true)
	{
		CharacterShowInfo curHeroInfo = m_mainCtrl.GetCurHeroInfo();
		m_characterDetailCtrl.UpdateCharacterStatusInfo(curHeroInfo, m_characterMode);
		m_mainCtrl.UpdateListGroup();
		m_mainCtrl.UpdateBattlePower();
		m_mainCtrl.UpdateRedPointComponent();
		m_characterAddExpCtrl.UpdateAftExpAdd(curHeroInfo, _1);
		CheckInnerPowerPointAdd(curHeroInfo, _1);
	}

	private void CheckInnerPowerPointAdd(CharacterShowInfo _1, int _1)
	{
		int num = _1.m_info._0024fbC();
		ConfigDataCharacterLevelInfo configDataCharacterLevelInfo = ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(num);
		ConfigDataCharacterLevelInfo configDataCharacterLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(_1);
		if (configDataCharacterLevelInfo == null || configDataCharacterLevelInfo2 == null)
		{
			Debug.LogError("in CheckInnerPowerPointAdd , conf is null");
		}
		else if (configDataCharacterLevelInfo.InnerPowerPoint - configDataCharacterLevelInfo2.InnerPowerPoint != 0)
		{
			CommonUITask.Instance.ShowCharacterInnerPower(_1.m_confInfo, configDataCharacterLevelInfo.InnerPowerPoint - configDataCharacterLevelInfo2.InnerPowerPoint);
		}
	}

	private bool IsClickCharacterInList(List<CharacterShowInfo> _1)
	{
		if (m_clickCharacterId != 0)
		{
			return _1.Exists((CharacterShowInfo characterShowInfo) => characterShowInfo.m_confInfo.ID == m_clickCharacterId);
		}
		return true;
	}

	private void InitHeroListInfo(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = _1 as UIIntentReturnable;
		if (m_characterMode == CharacterMode.ShowOther)
		{
			ClearSearchFilterData(_1: false);
			if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
			{
				return;
			}
			m_unlockedList.Clear();
			m_lockedList.Clear();
			m_curCharacterList.Clear();
			if (uIIntentReturnable == null)
			{
				return;
			}
			foreach (int item3 in uIIntentReturnable.GetClassParam<List<int>>("CharacterShowList "))
			{
				CharacterShowInfo item = new CharacterShowInfo(StaticActor.Builder._0024SnB(item3) as StaticActor, _1: true);
				m_unlockedList.Add(item);
			}
			m_curCharacterList.AddRange(m_unlockedList);
			if (m_clickCharacterId == 0)
			{
				m_clickCharacterId = ((m_curCharacterList.Count > 0) ? m_curCharacterList.get_Item(0).m_confInfo.ID : 0);
			}
		}
		else if (m_curCharacterList.Count == 0 || m_curMode == CharacterListMode.ListMode || !IsClickCharacterInList(m_curCharacterList))
		{
			if (Singleton<GuideManager>.Instance.isGuiding)
			{
				ClearSearchFilterData(_1: false);
				m_filtrateInfo.ClearValue();
			}
			bool num = null != m_mainCtrl && null != m_mainCtrl.SearchFilterCtrl && m_mainCtrl.SearchFilterCtrl.IsShowingUI;
			List<CharacterShowInfo> list = new List<CharacterShowInfo>();
			List<CharacterShowInfo> list2 = new List<CharacterShowInfo>();
			m_unlockedList.Clear();
			m_lockedList.Clear();
			m_curCharacterList.Clear();
			if (num)
			{
				if (m_mainCtrl.SearchFilterCtrl.IsValidSearchKey)
				{
					List<CharacterShowInfo> _2 = null;
					List<CharacterShowInfo> _3 = null;
					m_mainCtrl.SearchFilterCtrl.FilterCharacters(ref _2, ref _3);
					if (_2.Count > 0 || _3.Count > 0)
					{
						m_unLockedHeroListOfSearch.Clear();
						m_unLockedHeroListOfSearch.AddRange(_2);
						m_lockedHeroListOfSearch.Clear();
						m_lockedHeroListOfSearch.AddRange(_3);
					}
				}
				if (!IsClickCharacterInList(m_unLockedHeroListOfSearch) && !IsClickCharacterInList(m_lockedHeroListOfSearch))
				{
					ClearSearchFilterData(_1: false);
				}
			}
			if (num && (m_unLockedHeroListOfSearch.Count > 0 || m_lockedHeroListOfSearch.Count > 0))
			{
				m_unlockedList.AddRange(m_unLockedHeroListOfSearch);
				m_lockedList.AddRange(m_lockedHeroListOfSearch);
			}
			else
			{
				foreach (IStaticActor item4 in (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024AhD())
				{
					ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(item4._0024QeC());
					if (configDataCharacterInfo != null && !UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_CharacterLock, configDataCharacterInfo.ID, false))
					{
						CharacterShowInfo characterShowInfo = new CharacterShowInfo(item4 as StaticActor);
						list.Add(characterShowInfo);
						if (m_filtrateInfo.FiltrateChar(characterShowInfo))
						{
							m_unlockedList.Add(characterShowInfo);
						}
					}
				}
				foreach (KeyValuePair<int, ConfigDataCharacterStarGrowInfo> item2 in ConfigDataHelper.ConfigDataLoader.GetAllConfigDataCharacterStarGrowInfo())
				{
					if (m_unlockedList.Find((CharacterShowInfo characterShowInfo3) => characterShowInfo3.m_confInfo.ID == item2.Key) != null)
					{
						continue;
					}
					ConfigDataCharacterStarGrowInfo value = item2.Value;
					BagItem bagItem = m_playerContext.GamePlayer._0024KcD<BagItem>(ItemType.ItemType_CharacterFragment, value.ComposeAndUpStarItemId);
					if (bagItem != null && bagItem.m_count > 0 && !UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_CharacterLock, item2.Value.ID, false))
					{
						CharacterShowInfo characterShowInfo2 = new CharacterShowInfo(item2.Value);
						list2.Add(characterShowInfo2);
						if (m_filtrateInfo.FiltrateChar(characterShowInfo2))
						{
							m_lockedList.Add(characterShowInfo2);
						}
					}
				}
			}
			if (m_lockedList.Count == 0 && m_unlockedList.Count == 0)
			{
				m_clickCharacterId = 0;
				m_filtrateInfo.ClearValue();
				m_unlockedList.Clear();
				m_lockedList.Clear();
				m_unlockedList.AddRange(list);
				m_lockedList.AddRange(list2);
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CharacterFiltrateFailTip);
			}
			else if (!IsClickCharacterInList(m_lockedList) && !IsClickCharacterInList(m_unlockedList))
			{
				m_filtrateInfo.ClearValue();
				m_unlockedList.Clear();
				m_lockedList.Clear();
				m_unlockedList.AddRange(list);
				m_lockedList.AddRange(list2);
			}
			m_unlockedList.Sort(HeroListItemCompare);
			m_lockedList.Sort(HeroListItemCompare);
			m_curCharacterList.AddRange(m_unlockedList);
			m_curCharacterList.AddRange(m_lockedList);
			if (m_clickCharacterId == 0 || !IsClickCharacterInList(m_curCharacterList))
			{
				m_clickCharacterId = ((m_curCharacterList.Count > 0) ? m_curCharacterList.get_Item(0).m_confInfo.ID : 0);
			}
		}
		m_filtrateInfo.SaveToLocal(GameFunctionType.GameFunctionType_CharacterLevelUp);
	}

	private CharacterShowInfo GetCurClickCharacterInfo()
	{
		if (m_clickCharacterId == 0 && m_curCharacterList.Count > 0)
		{
			return m_curCharacterList.get_Item(0);
		}
		foreach (CharacterShowInfo curCharacter in m_curCharacterList)
		{
			if (curCharacter.m_confInfo.ID == m_clickCharacterId)
			{
				return curCharacter;
			}
		}
		return null;
	}

	private int HeroListItemCompare(CharacterShowInfo _1, CharacterShowInfo _1)
	{
		if (Singleton<GuideManager>.Instance.isGuiding)
		{
			bool flag = Singleton<GuideManager>.Instance.NeedSortActorId(_1.m_confInfo.ID);
			bool flag2 = Singleton<GuideManager>.Instance.NeedSortActorId(_1.m_confInfo.ID);
			if (flag != flag2)
			{
				return flag2.CompareTo(flag);
			}
		}
		IEnumerable<int> source = GameStaticVar.gamePlayer._0024WhD();
		if (source.Contains(_1.m_confInfo.ID) && !source.Contains(_1.m_confInfo.ID))
		{
			return -1;
		}
		if (source.Contains(_1.m_confInfo.ID) && !source.Contains(_1.m_confInfo.ID))
		{
			return 1;
		}
		int num = 0;
		int num2 = (_1.m_confInfo.InitStar - _1.m_confInfo.InitStar) * m_isAscend;
		int num3 = 0;
		int num4 = CharacterUtil.GetProessionSort(_1.m_confInfo.Career) - CharacterUtil.GetProessionSort(_1.m_confInfo.Career);
		num4 *= m_isAscend;
		int num5 = CharacterUtil.GetPropertySort(_1.m_confInfo.ActorSign) - CharacterUtil.GetPropertySort(_1.m_confInfo.ActorSign);
		num5 *= m_isAscend;
		int num6 = (int)_1.m_confInfo.Rarity;
		int num7 = (int)_1.m_confInfo.Rarity;
		if (CharacterUtil.IsURLCollectionChr(_1.m_confInfo.ID))
		{
			num6++;
		}
		if (CharacterUtil.IsURLCollectionChr(_1.m_confInfo.ID))
		{
			num7++;
		}
		int num8 = num7 - num6;
		num8 *= m_isAscend;
		int num9 = _1.m_confInfo.ID - _1.m_confInfo.ID;
		num9 *= m_isAscend;
		if (_1.m_info != null && _1.m_info != null)
		{
			num = _1.m_info._0024fbC() - _1.m_info._0024fbC();
			num *= m_isAscend;
			num2 = _1.m_info._0024FbC() - _1.m_info._0024FbC();
			num2 *= m_isAscend;
			StaticActor info = _1.m_info;
			StaticActor info2 = _1.m_info;
			num3 = (info2._0024GfC() - info._0024GfC()) * m_isAscend;
			num6 = (int)info._0024IbC();
			num7 = (int)info2._0024IbC();
			if (CharacterUtil.IsURLCollectionChr(info._0024QeC()))
			{
				num6++;
			}
			if (CharacterUtil.IsURLCollectionChr(info2._0024QeC()))
			{
				num7++;
			}
			num8 = num7 - num6;
			num8 *= m_isAscend;
		}
		switch (m_characterSortType)
		{
		case CharacterSortType.Lv:
			if (num != 0)
			{
				return num;
			}
			if (num2 != 0)
			{
				return num2;
			}
			if (num8 != 0)
			{
				return num8;
			}
			if (num3 != 0)
			{
				return num3;
			}
			if (num9 != 0)
			{
				return num9;
			}
			break;
		case CharacterSortType.StarLv:
			if (num2 != 0)
			{
				return num2;
			}
			if (num != 0)
			{
				return num;
			}
			if (num8 != 0)
			{
				return num8;
			}
			if (num3 != 0)
			{
				return num3;
			}
			if (num9 != 0)
			{
				return num9;
			}
			break;
		case CharacterSortType.Rarity:
			if (num8 != 0)
			{
				return num8;
			}
			if (num != 0)
			{
				return num;
			}
			if (num2 != 0)
			{
				return num2;
			}
			if (num3 != 0)
			{
				return num3;
			}
			if (num9 != 0)
			{
				return num9;
			}
			break;
		case CharacterSortType.Power:
			if (num3 != 0)
			{
				return num3;
			}
			if (num != 0)
			{
				return num;
			}
			if (num2 != 0)
			{
				return num2;
			}
			if (num8 != 0)
			{
				return num8;
			}
			if (num9 != 0)
			{
				return num9;
			}
			break;
		case CharacterSortType.Professsion:
			if (num4 != 0)
			{
				return num4;
			}
			if (num != 0)
			{
				return num;
			}
			if (num2 != 0)
			{
				return num2;
			}
			if (num8 != 0)
			{
				return num8;
			}
			if (num3 != 0)
			{
				return num3;
			}
			if (num9 != 0)
			{
				return num9;
			}
			break;
		case CharacterSortType.Property:
			if (num5 != 0)
			{
				return num5;
			}
			if (num != 0)
			{
				return num;
			}
			if (num2 != 0)
			{
				return num2;
			}
			if (num8 != 0)
			{
				return num8;
			}
			if (num3 != 0)
			{
				return num3;
			}
			if (num9 != 0)
			{
				return num9;
			}
			break;
		}
		if (num != 0)
		{
			return num;
		}
		if (num2 != 0)
		{
			return num2;
		}
		if (num8 != 0)
		{
			return num8;
		}
		return _1.m_confInfo.ID - _1.m_confInfo.ID;
	}

	private void PushLayerByCurState()
	{
		UISceneLayer uISceneLayer = null;
		if (m_curMode == CharacterListMode.ListMode)
		{
			PushLayerByIndex(0);
			PushGMLayer();
		}
		else if (m_curMode != CharacterListMode.DetailAddExpMode && m_curMode == CharacterListMode.DetailSelectSkill)
		{
			uISceneLayer = m_characterSelectSkillUILayer;
			m_curLayerIndex = 1;
		}
		if (null != m_mainCtrl && null != m_mainCtrl.SearchFilterCtrl && m_mainCtrl.SearchFilterCtrl.IsShowingUI)
		{
			PopGMLayer(_1: false);
		}
		if (uISceneLayer != null && uISceneLayer.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(uISceneLayer);
		}
	}

	private void PushLayerByIndex(int _1)
	{
		SceneLayerBase sceneLayerBase = m_layerArray[_1];
		if (sceneLayerBase.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(sceneLayerBase);
		}
		m_curLayerIndex = _1;
	}

	private void InitTmpProperty(BlackJack.ProjectU.Common.CharacterInfo _1)
	{
		m_tmPropertyShows.Clear();
		if (_1 != null)
		{
			IStaticActor staticActor = m_playerContext.GamePlayer._0024ahD(_1.CharId);
			if (staticActor != null)
			{
				CharacterUtil.GetCharacterShowProperty(staticActor, ref m_tmPropertyShows);
			}
		}
	}

	private void ClearCache()
	{
		m_mainCtrl.ResetActorBattlePower();
		m_curMode = CharacterListMode.ListMode;
		m_lastMode = CharacterListMode.None;
		m_characterMode = CharacterMode.MyCharacter;
		ClearSearchFilterData();
		m_lockedList.Clear();
		m_unlockedList.Clear();
		m_curCharacterList.Clear();
		m_clickCharacterId = 0;
		SaveIntent(0);
		m_weaponSlotOpenListIndex.Clear();
	}

	public void SaveHeroIntent(int _1)
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			if (_1 != m_clickCharacterId)
			{
				m_mainCtrl.ResetActorBattlePower();
			}
			uIIntentCustom.SetParam("CharacterCharID", _1);
			uIIntentCustom.SetParam("CharacterListMode", m_curMode);
		}
	}

	public void SaveIntent(int _1)
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam("CharacterCharID", _1);
			uIIntentCustom.SetParam("CharacterListMode", m_curMode);
		}
	}

	private void InitFromIntent(UIIntent _1)
	{
		if (!(_1 is UIIntentReturnable uIIntentReturnable))
		{
			return;
		}
		int structParam = uIIntentReturnable.GetStructParam<int>("CharacterCharID");
		if (structParam != 0)
		{
			if (structParam != m_clickCharacterId && m_mainCtrl != null)
			{
				m_mainCtrl.ResetActorBattlePower();
			}
			m_clickCharacterId = structParam;
		}
		CharacterListMode structParam2 = uIIntentReturnable.GetStructParam<CharacterListMode>("CharacterListMode");
		if (structParam2 != CharacterListMode.None)
		{
			m_curMode = structParam2;
		}
		if (m_curMode == CharacterListMode.StarCrystal && m_clickCharacterId > 0)
		{
			IStaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(m_clickCharacterId);
			if (staticActor != null && (!staticActor._0024TGd() || !ArtifactUtils.IsStaryCryOpen(staticActor as StaticActor)))
			{
				m_curMode = CharacterListMode.DetailInfoMode;
			}
		}
		m_characterMode = uIIntentReturnable.GetStructParam<CharacterMode>("CharacterCharMode");
		if (LocalUserConfig.Instance.Data.m_characterSortType > 0)
		{
			m_characterSortType = (CharacterSortType)LocalUserConfig.Instance.Data.m_characterSortType;
			m_isAscend = LocalUserConfig.Instance.Data.m_isAscend;
		}
	}

	private void SaveSortType()
	{
		LocalUserConfig.Instance.Data.m_isAscend = m_isAscend;
		LocalUserConfig.Instance.Data.m_characterSortType = (int)m_characterSortType;
		LocalUserConfig.Instance.Save();
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		if (m_characterMode == CharacterMode.MyCharacter)
		{
			AudioPlayUtility.PlayBackGroundMusic("BGM_Character_0");
		}
		else if (m_characterMode == CharacterMode.ShowOther)
		{
			AudioPlayUtility.PlayBackGroundMusic(ConfigDataUtils._0024LGb(ConfigableConstId.ConfigableConstId_SelectCardBGM));
		}
	}

	private bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	private void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)_1);
	}

	public GameObject GetHeroIconObj(int _1)
	{
		if (m_mainCtrl != null)
		{
			return m_mainCtrl.GetHeroIconObj(_1);
		}
		return null;
	}

	private void OnQuitCb(UIControllerBase _1)
	{
		CharacterList_OnReturn();
	}

	private void OnOrderCb(UIControllerBase _1)
	{
		m_isAscend = -m_isAscend;
		m_mainCtrl.CloseSortTypesPanel();
		SaveSortType();
		StartUpdatePipeLine();
	}

	private void OnInfoCb(UIControllerBase _1)
	{
		m_curMode = ((m_lastMode == CharacterListMode.None) ? CharacterListMode.DetailInfoMode : m_lastMode);
		CharacterShowInfo curHeroInfo = m_mainCtrl.GetCurHeroInfo();
		CheckCryStarMode(curHeroInfo);
		UIProcess uIProcess = m_mainCtrl.CreateShowPanelState("ListToDetail");
		PlayUIProcess(uIProcess, _1: true, delegate
		{
		});
		m_mainCtrl.InitDialog();
		StartUpdatePipeLine();
		PopGMLayer();
	}

	private void PopGMLayer(bool _1 = true)
	{
		if (CommonUITask.Instance.m_mainCtrl.IsOpenDebugGUI)
		{
			GMManager.Instance._0024bob(_1: false);
			if (_1 && m_gmHeroUILayer != null && m_gmHeroUILayer.State == SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PopLayer(m_gmHeroUILayer);
			}
		}
	}

	private void PushGMLayer()
	{
		if (CommonUITask.Instance.m_mainCtrl.IsOpenDebugGUI)
		{
			if (m_gmHeroUILayer != null && m_gmHeroUILayer.State != SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PushLayer(m_gmHeroUILayer);
			}
			GMManager.Instance._0024bob();
		}
	}

	private void OnListCb(UIControllerBase _1)
	{
		if (m_characterMode == CharacterMode.ShowOther)
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				CharacterList_OnReturn();
			});
		}
		else
		{
			m_curMode = CharacterListMode.ListMode;
			m_mainCtrl.m_curMode = CharacterListMode.ListMode;
			UIProcess uIProcess = m_mainCtrl.CreateShowPanelState("DetailToList");
			PlayUIProcess(uIProcess);
			StartUpdatePipeLine();
		}
	}

	private void OnOverViewCb(UIControllerBase _1)
	{
		CharacterShowInfo curClickCharacterInfo = GetCurClickCharacterInfo();
		if (curClickCharacterInfo == null)
		{
			Debug.LogError("in OnOverViewCb, get info error !");
			return;
		}
		CharacterOverViewUITask.SetHeroOverViewUITaskParams(m_mainCtrl.GetBgImageSizeDelta(), m_mainCtrl.GetBgImageScale());
		CharacterOverViewUITask.StartUITask(curClickCharacterInfo, m_curMode == CharacterListMode.ListMode);
	}

	private void OnSkinChangeCb(UIControllerBase _1)
	{
		CharacterShowInfo info = GetCurClickCharacterInfo();
		if (info == null)
		{
			Debug.LogError("in OnOverViewCb, get info error !");
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			CharacterSkinUITask.StartTask(info, m_currIntent, m_characterMode);
			PauseCharacterUITask();
		});
	}

	private void OnRankBtnCb(UIControllerBase _1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_RankList))
		{
			return;
		}
		CharacterShowInfo info = GetCurClickCharacterInfo();
		if (info != null)
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				CharacterRankUITask.StartTask(info, m_currIntent);
				PauseCharacterUITask();
			});
		}
	}

	private void OnStrategyBtnCb(UIControllerBase _1)
	{
		CharacterShowInfo curClickCharacterInfo = GetCurClickCharacterInfo();
		if (curClickCharacterInfo != null)
		{
			WindowJumpIntent windowJumpIntent = new WindowJumpIntent();
			windowJumpIntent.PushParam("userInfo");
			windowJumpIntent.PushParam(curClickCharacterInfo.m_confInfo.GetCharacterShowInfo().NamePingYing);
			windowJumpIntent.PushParam("hero");
			WindowJump.JumpTo(WindowJump.JumpType.WebAction, windowJumpIntent);
		}
	}

	private void OnSetUpBtnCb(UIControllerBase _1)
	{
		CharacterShowInfo curClickCharacterInfo = GetCurClickCharacterInfo();
		if (curClickCharacterInfo != null && UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_CharacterGrowSetUp))
		{
			CharacterGrowSetUpUITask.StartTask(curClickCharacterInfo.m_info, m_currIntent, UpdateView);
		}
	}

	public void OnRateBtnCb(UIControllerBase _1)
	{
		CharacterShowInfo curClickCharacterInfo = GetCurClickCharacterInfo();
		if (curClickCharacterInfo != null && UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_CharacterEvaluate))
		{
			Action action = ((m_characterMode == CharacterMode.MyCharacter && CharacterFastUpgradeUtil.CanShowFastUpgradeBtn(curClickCharacterInfo.m_info._0024QeC())) ? ((Action)(() =>
			{
				UIManager.Instance.PauseUITask(typeof(CharacterEvaluateTipUITask).Name);
				CharacterFastUpgradeUIController_OnClick(null);
			})) : null);
			CharacterEvaluateTipUITask.StartTask(m_currIntent, curClickCharacterInfo.m_info._0024QeC(), action);
		}
	}

	private void OnToggeCharacterCb(UIControllerBase _1, bool _1)
	{
		if (m_mainCtrl.m_stateToggle.isOn)
		{
			m_curMode = CharacterListMode.DetailInfoMode;
			StartUpdatePipeLine();
		}
	}

	private void OnToggleWeaponCb(UIControllerBase _1, bool _1)
	{
		if (m_mainCtrl.m_weaponToggle.isOn)
		{
			m_curMode = CharacterListMode.CharacterWeapon;
			StartUpdatePipeLine();
		}
	}

	private void OnToggleLifeCb(UIControllerBase _1, bool _1)
	{
		if (m_mainCtrl.m_lifeToggle.isOn)
		{
			m_curMode = CharacterListMode.CharacterLife;
			StartUpdatePipeLine();
		}
	}

	private void OnToggeEquipCb(UIControllerBase _1, bool _1)
	{
		if (m_mainCtrl.m_equiptToggle.isOn)
		{
			m_curMode = CharacterListMode.EquiptInfoMode;
			StartUpdatePipeLine();
		}
	}

	private void OnToggleGodWeaponCb(UIControllerBase _1, bool _1)
	{
		if (m_mainCtrl.m_godWeaponToggle.isOn)
		{
			if (m_mainCtrl.GetCurHeroInfo().m_info._0024RGd() == null)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_DivineWeaponTip4);
				return;
			}
			m_curMode = CharacterListMode.StarCrystal;
			StartUpdatePipeLine();
		}
	}

	private void OnUpgradeCb(UIControllerBase _1)
	{
		Debug.Log("CharacterList OnUpgradeCb");
		CharacterShowInfo curInfo = m_mainCtrl.GetCurHeroInfo();
		if (curInfo.m_info == null)
		{
			CharacterList_OnCompose(curInfo.m_confInfo.ID);
			return;
		}
		if (curInfo.m_info._0024dGd())
		{
			if (WindowJump.JumpToStore(StoreId.StoreId_Memory, 0, m_currIntent))
			{
				HeroPieceExchangeUITask.StartUITask();
			}
			return;
		}
		int _2 = 0;
		int _3 = 0;
		int _4 = 0;
		CharacterUtil.GetCharFragCount(curInfo.m_info, ref _2, ref _3, ref _4);
		if (_2 < _3 && _2 + _4 >= _3 && CharacterUtil.CanUserCommonFrag(curInfo.m_info))
		{
			MessageBox.Show(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_CommonCharFragTip1), (_3 - _2).ToString()), () =>
			{
				CharacterList_OnStarUp(curInfo.m_confInfo.ID);
			}, null);
		}
		else
		{
			CharacterList_OnStarUp(curInfo.m_confInfo.ID);
		}
	}

	private void OnAddPieceButtonClick(UIControllerBase _1)
	{
		int composeAndUpStarItemId = m_mainCtrl.GetCurHeroInfo().m_growInfo.ComposeAndUpStarItemId;
		Character_OnPathCb(ItemType.ItemType_CharacterFragment, composeAndUpStarItemId, 0);
	}

	private void OnStarUpQuitCb(UIControllerBase _1)
	{
		EnablePipelineStateMask(PipeLineStateMaskType.CharacterStarUpBack);
		StartUpdatePipeLine();
	}

	private void OnForwardButtonCb(UIControllerBase _1)
	{
		CharacterShowInfo characterShowInfo = null;
		characterShowInfo = ((m_mainCtrl.CurHeroIndex >= m_unlockedList.Count - 1) ? m_unlockedList.get_Item(0) : m_unlockedList.get_Item(m_mainCtrl.CurHeroIndex + 1));
		CheckCryStarMode(characterShowInfo);
		EnablePipelineStateMask(PipeLineStateMaskType.ChangeClickHero);
		UpdateViewOnCharacterChanged(characterShowInfo.m_info._0024QeC());
		if ((!characterShowInfo.m_info._0024TGd() || !ArtifactUtils.IsStaryCryOpen(characterShowInfo.m_info)) && m_curMode == CharacterListMode.StarCrystal)
		{
			m_curMode = CharacterListMode.DetailInfoMode;
		}
		StartUpdatePipeLine();
	}

	private void OnReviewButtonCb(UIControllerBase _1)
	{
		CharacterShowInfo characterShowInfo = null;
		characterShowInfo = ((m_mainCtrl.CurHeroIndex <= 0) ? m_unlockedList.get_Item(m_unlockedList.Count - 1) : m_unlockedList.get_Item(m_mainCtrl.CurHeroIndex - 1));
		CheckCryStarMode(characterShowInfo);
		EnablePipelineStateMask(PipeLineStateMaskType.ChangeClickHero);
		UpdateViewOnCharacterChanged(characterShowInfo.m_info._0024QeC());
		StartUpdatePipeLine();
	}

	private void CheckCryStarMode(CharacterShowInfo _1)
	{
		if ((!_1.m_info._0024TGd() || !ArtifactUtils.IsStaryCryOpen(_1.m_info)) && m_curMode == CharacterListMode.StarCrystal)
		{
			m_curMode = CharacterListMode.DetailInfoMode;
		}
	}

	private void OnWuNeiButtonCb(UIControllerBase _1)
	{
		int _2 = 0;
		if (!m_playerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_InnerPower, out _2))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_InnerPower);
			return;
		}
		AudioPlayUtility.PlaySoundIndependently("Play_ui_system01_yingling_wunei_click_01wunei");
		if (m_characterMode == CharacterMode.MyCharacter)
		{
			InnerUpgradeUITask.StartTask(m_clickCharacterId, m_currIntent, InnerPowerBranch.InnerPowerBranch_Unknow, null, () =>
			{
				PauseCharacterUITask();
			});
		}
		else
		{
			InnerUpgradeUITask.StartTask(m_mainCtrl.GetCurHeroInfo().m_info, m_currIntent, InnerPowerBranch.InnerPowerBranch_Unknow, () =>
			{
				PauseCharacterUITask();
			});
		}
		CharacterInnerUIUtil.ShowInnerPropertiesInEditor(m_clickCharacterId);
	}

	private void CharacterWeaponUICOntroller_OnGotoInner(WeaponInfo _1)
	{
		AudioPlayUtility.PlaySoundIndependently("Play_ui_system01_yingling_wunei_click_01wunei");
		ConfigDataInnerPowerUnitInfo innerPowerUnitInfoByWeaponLevel = CharacterInnerUIUtil.GetInnerPowerUnitInfoByWeaponLevel(m_clickCharacterId, _1.EnhanceLevel + 1);
		InnerPowerBranch innerPowerBranch = CharacterInnerUIUtil.GetInnerPowerBranch(m_clickCharacterId, innerPowerUnitInfoByWeaponLevel);
		InnerUpgradeUITask.StartTask(m_clickCharacterId, m_currIntent, innerPowerBranch, innerPowerUnitInfoByWeaponLevel, () =>
		{
			PauseCharacterUITask();
		});
	}

	public void CharacterWeaponUICOntroller_OnSoulSetPlan(WeaponInfo _1)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SoulSetChange) || !UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SoulSetChange))
		{
			return;
		}
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = m_playerContext.GamePlayer._0024ahD(_1.CharacterId)._0024Did();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Key == WeaponSlotStatus.CantUnlock || array[i].Key == WeaponSlotStatus.CanUnlock)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulSetTip1);
				return;
			}
		}
		SoulPackSetUITask.StartTask(_1, m_currIntent, CharacterDetailDataType.Normal, EquipSeparatorType.EquipSeparatorType_Unknow, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnCharacterStarCrystalReforgeAck(int _1, int _1, int _1, int _1)
	{
		if (_1 == 0 && State == TaskState.Running && m_characterMode == CharacterMode.MyCharacter && _1 == m_clickCharacterId)
		{
			m_mainCtrl.ResetActorBattlePower();
			UpdateView();
		}
	}

	private void OnItemChangeCb()
	{
		if (State == TaskState.Running)
		{
			UpdateView();
		}
	}

	private void OnCharcaterOneClickWeaponEnhance(int _1, int _1)
	{
		if (!(m_currIntent is UIIntentCustom uIIntentCustom))
		{
			return;
		}
		if (_1 >= 0)
		{
			for (int i = _1 + 1; i <= _1; i++)
			{
				m_weaponSlotOpenListIndex.Add(i);
			}
			uIIntentCustom.SetParam("WeaponSlotIndex", _1);
			m_characterWeaponCtrl.SetQuenchBtnUp();
			EnablePipelineStateMask(PipeLineStateMaskType.WeaponSlotOpen);
			StartUpdatePipeLine(null, true);
		}
		else
		{
			EnablePipelineStateMask(PipeLineStateMaskType.WeaponEnhance);
			m_currPipeLineCtx.m_blockGlobalUIInput = false;
			StartUpdatePipeLine(null, true);
		}
	}

	public void PauseCharacterUITask()
	{
		SaveIntent(m_clickCharacterId);
		Pause();
	}

	private void OnSortBtnCb(UIControllerBase _1)
	{
		m_mainCtrl.ShowSortGroupPanel();
		PopGMLayer();
	}

	private void OnlvSortToggleCb(UIControllerBase _1, bool _1)
	{
		if (_1 && m_characterSortType != CharacterSortType.Lv)
		{
			m_characterSortType = CharacterSortType.Lv;
			m_mainCtrl.m_characterSortType = CharacterSortType.Lv;
			SaveSortType();
			m_mainCtrl.CloseSortTypesPanel();
			StartUpdatePipeLine();
		}
	}

	private void OnStarLvSortToggleCb(UIControllerBase _1, bool _1)
	{
		if (_1 && m_mainCtrl.m_characterSortType != CharacterSortType.StarLv)
		{
			m_characterSortType = CharacterSortType.StarLv;
			SaveSortType();
			m_mainCtrl.CloseSortTypesPanel();
			StartUpdatePipeLine();
		}
	}

	private void OnRaritySortToggleCb(UIControllerBase _1, bool _1)
	{
		if (_1 && m_mainCtrl.m_characterSortType != CharacterSortType.Rarity)
		{
			m_characterSortType = CharacterSortType.Rarity;
			SaveSortType();
			m_mainCtrl.CloseSortTypesPanel();
			StartUpdatePipeLine();
		}
	}

	private void OnPowerSortToggleCb(UIControllerBase _1, bool _1)
	{
		if (_1 && m_mainCtrl.m_characterSortType != CharacterSortType.Power)
		{
			m_characterSortType = CharacterSortType.Power;
			SaveSortType();
			m_mainCtrl.CloseSortTypesPanel();
			StartUpdatePipeLine();
		}
	}

	private void OnProfessionSortToggleCb(UIControllerBase _1, bool _1)
	{
		if (_1 && m_mainCtrl.m_characterSortType != CharacterSortType.Professsion)
		{
			m_characterSortType = CharacterSortType.Professsion;
			SaveSortType();
			m_mainCtrl.CloseSortTypesPanel();
			StartUpdatePipeLine();
		}
	}

	private void OnPropertySortToggleCb(UIControllerBase _1, bool _1)
	{
		if (_1 && m_mainCtrl.m_characterSortType != CharacterSortType.Property)
		{
			m_characterSortType = CharacterSortType.Property;
			SaveSortType();
			m_mainCtrl.CloseSortTypesPanel();
			StartUpdatePipeLine();
		}
	}

	private void OnWeaponGradeSuccessBtnCb(UIControllerBase _1)
	{
		m_mainCtrl.m_weaponGradeSuccessState.SetActiveSafely(_1: false);
	}

	private void OnWeaponOpenSlotSuccessCloseBtnCb(UIControllerBase _1)
	{
		m_mainCtrl.m_weaponOpenSlotSuccessState.SetActiveSafely(_1: false);
	}

	private void CharacterList_OnReturn()
	{
		ClearCache();
		ClearAllSpine();
		Pause();
		ReturnPrevUITask();
		CommonUtility.FireWorldMapEnterEnd(m_currIntent);
	}

	private void ClearAllSpine()
	{
		if (m_mainCtrl != null && m_mainCtrl.m_heroWrap != null)
		{
			m_mainCtrl.m_heroWrap.ClearCachedRes();
		}
		MonoSingleton<CharacterPrefabPoolManager>.Instance.CleanUnusedPool(CharResType.Spine, _1: true);
	}

	private void CharacterList_OnAddExpCb()
	{
		if (m_characterMode != CharacterMode.ShowOther)
		{
			m_curMode = CharacterListMode.DetailAddExpMode;
			StartUpdatePipeLine();
		}
	}

	private void CharacterList_OnHunLianClickCb(int _1, int _1)
	{
		if (m_characterMode != CharacterMode.ShowOther)
		{
			GodDemonChangeJoinUITask.StartTask(GameStaticVar.gamePlayer._0024ahD(_1) as StaticActor, m_currIntent, new GodDemonChangeJoinIntentData(_1), delegate
			{
				Pause();
			});
		}
	}

	private void CharacterList_OnSelectSkillCb()
	{
		if (!m_playerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_ChangeSkillInUI, out var _))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_ChangeSkillInUI);
			return;
		}
		m_curMode = CharacterListMode.DetailSelectSkill;
		StartUpdatePipeLine();
	}

	private void CharacterList_OnJobClick(CareerType _1, GameObject _1)
	{
		CareerDescUITask.StartUITask(_1, new Vector2(0.3f, 1.1f), _1, null);
	}

	private void UpdateViewOnCharacterChanged(int _1)
	{
		m_clickCharacterId = _1;
		m_mainCtrl.ResetActorBattlePower();
	}

	private void OnUpdateGMStatus(bool _1)
	{
		if (_1)
		{
			PushGMLayer();
		}
		else
		{
			PopGMLayer();
		}
	}

	private void Character_OnPathCb(ItemType _1, int _1, int _1)
	{
		SaveIntent(m_clickCharacterId);
		ItemGetApproachUITask.StartUITask(_1, _1, m_currIntent, _1);
	}

	private void CharacterList_OnShowSkillDesc(int _1, SkillTypeEnum _1)
	{
		m_mainCtrl.ShowSkillDesc(_1, _1);
	}

	private void CharacterList_OnShowBufDesc(int _1)
	{
		m_mainCtrl.ShowBuf(_1);
	}

	private void CharacterList_OnCompose(int _1)
	{
		int _2 = 0;
		if (!m_playerContext.GamePlayer._0024VhD(_1, out _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		ComposeCharacterNetTask composeCharacterNetTask = new ComposeCharacterNetTask(_1);
		composeCharacterNetTask.EventOnStop += (Task task) =>
		{
			if (task is ComposeCharacterNetTask { IsNetworkError: false } composeCharacterNetTask2)
			{
				if (composeCharacterNetTask2.Result == 0)
				{
					m_clickCharacterId = _1;
					EnablePipelineStateMask(PipeLineStateMaskType.CharacterCompose);
					m_mainCtrl.m_summonEffect.SetActiveSafely(_1: true);
					EnableUIInput(false, false);
					PostDelayTimeExecuteAction(() =>
					{
						EnableUIInput(true, true);
						m_mainCtrl.m_summonEffect.SetActiveSafely(_1: false);
						StartUpdatePipeLine();
						CharacterNewUITask.StartTask(_1, m_currIntent);
					}, 1.1f);
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(composeCharacterNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("CharacterList_OnCompose is null or error !");
			}
		};
		composeCharacterNetTask.Start();
	}

	private void CharacterList_OnStarUp(int _1)
	{
		int _2 = 0;
		if (!m_playerContext.GamePlayer._0024dhD(_1, out _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		BlackJack.ProjectU.Common.CharacterInfo characterInfo = m_playerContext.GamePlayer._0024yGD(_1);
		int talentSkillId = characterInfo.TalentSkillId;
		InitTmpProperty(characterInfo);
		IStaticActor staticActor = m_playerContext.GamePlayer._0024ahD(characterInfo.CharId);
		Rarity preRarity = staticActor._0024IbC();
		StarUpCharacterNetTask starUpCharacterNetTask = new StarUpCharacterNetTask(_1);
		starUpCharacterNetTask.EventOnStop += (Task task) =>
		{
			if (task is StarUpCharacterNetTask { IsNetworkError: false } starUpCharacterNetTask2)
			{
				if (starUpCharacterNetTask2.Result == 0)
				{
					m_clickCharacterId = _1;
					EnablePipelineStateMask(PipeLineStateMaskType.CharacterStarUp);
					StartUpdatePipeLine();
					CharacterBreakUITask.StartTask(m_currIntent, characterInfo, talentSkillId, m_tmPropertyShows, preRarity);
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(starUpCharacterNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("CharacterList_OnStarUp is null or error !");
			}
		};
		starUpCharacterNetTask.Start();
	}

	private void CharacterAddExpUIController_OnReturn()
	{
		m_curMode = CharacterListMode.DetailInfoMode;
		m_lastMode = CharacterListMode.DetailInfoMode;
		StartUpdatePipeLine();
	}

	private void CharacterAddExpUIController_OnHeroAddExp(int _1, BagItem _1, int _1, Action _1)
	{
		ItemType type = _1.m_type;
		int itemId = _1.m_itemId;
		List<int> list = new List<int> { _1 };
		CharacterShowInfo curHeroInfo = m_mainCtrl.GetCurHeroInfo();
		int preLevel = curHeroInfo.m_info._0024fbC();
		ItemUseNetTask itemUseNetTask = new ItemUseNetTask(itemId, type, _1, 0, list);
		itemUseNetTask.SetBlockUI(_1: false);
		itemUseNetTask.SetAutoRetry(_1: false);
		if (Singleton<GuideManager>.Instance.isGuiding)
		{
			itemUseNetTask.SetAutoRetry(_1: true);
		}
		itemUseNetTask.EventOnStop += (Task task) =>
		{
			if (_1 != null)
			{
				_1();
			}
			if (task is ItemUseNetTask { IsNetworkError: false } itemUseNetTask2)
			{
				if (itemUseNetTask2.Result == 0)
				{
					UpdateViewAftAddExp(preLevel);
				}
				else
				{
					m_characterAddExpCtrl.SetCurBagItemCtrlUp();
					CommonUtility.ShowErrorCodeStringInfo(itemUseNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("CharacterAddExpUIController_OnHeroAddExp is null or error !");
			}
		};
		itemUseNetTask.Start();
	}

	private void CharacterAddExpUIController_OnHeroBatchAddExp(int _1, List<BagItem> _1, Action _1 = null)
	{
		if (_1.Count == 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(3233);
			return;
		}
		CharacterBatchExpNetTask characterBatchExpNetTask = new CharacterBatchExpNetTask(_1, _1);
		CharacterShowInfo curHeroInfo = m_mainCtrl.GetCurHeroInfo();
		int preLevel = curHeroInfo.m_info._0024fbC();
		characterBatchExpNetTask.SetAutoRetry(_1: false);
		if (Singleton<GuideManager>.Instance.isGuiding)
		{
			characterBatchExpNetTask.SetAutoRetry(_1: true);
		}
		characterBatchExpNetTask.EventOnStop += (Task task) =>
		{
			if (_1 != null)
			{
				_1();
			}
			if (task is CharacterBatchExpNetTask { IsNetworkError: false } characterBatchExpNetTask2)
			{
				if (characterBatchExpNetTask2.Result == 0)
				{
					UpdateViewAftAddExp(preLevel);
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(characterBatchExpNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("CharacterAddExpUIController_OnHeroBatchAddExp is null or error !");
			}
		};
		characterBatchExpNetTask.Start();
	}

	private void CharacterSelectSkill_OnReturn()
	{
		if (m_characterSelectSkillUILayer.State == SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PopLayer(m_characterSelectSkillUILayer);
		}
		m_curMode = CharacterListMode.DetailInfoMode;
		m_lastMode = CharacterListMode.DetailInfoMode;
	}

	private void CharacterSelectSkill_OnSkillSelcet(int _1, int _1, bool _1, bool _1, string _1)
	{
		EnablePipelineStateMask(PipeLineStateMaskType.ChangeSkills);
		StartUpdatePipeLine();
	}

	private void CharacterEquipmentUIController_OnItemCb(CharacterEquipInfo _1, CharacterEquipForgeUITask.ForgePanelMode _1 = CharacterEquipForgeUITask.ForgePanelMode.Upgrade)
	{
		if (m_characterMode != CharacterMode.ShowOther && UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_EquipEnhance) && (_1 != CharacterEquipForgeUITask.ForgePanelMode.Enchante || UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_EquipEnhantment)))
		{
			PauseCharacterUITask();
			CharacterEquipForgeUITask.StartTask(_1.CharId, _1, m_currIntent, _1);
		}
	}

	private void CharacterEquipmentUIController_OnEquiptEchantingCb(CharacterEquipInfo _1)
	{
		if (m_characterMode != CharacterMode.ShowOther && UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_EquipEnhance))
		{
			if (_1.ScrollInstanceId > 0)
			{
				EnchantmentTipUITask.StartUITask(_1, EnchantmentTipMode.EnchantmentMode, null, CharacterEquipmentUIController_OnEquiptGoAction, CharacterEquipmentUIController_OnEquiptUnLoadCb, GetCurClickCharacterInfo().m_info);
			}
			else
			{
				CharacterEquipmentUIController_OnItemCb(_1, CharacterEquipForgeUITask.ForgePanelMode.Enchante);
			}
		}
	}

	private void CharacterEquipmentUIController_OnEquiptGoAction(CharacterEquipInfo _1)
	{
		CharacterEquipmentUIController_OnItemCb(_1, CharacterEquipForgeUITask.ForgePanelMode.Enchante);
	}

	private void CharacterEquipmentUIController_OnEquiptUnLoadCb(CharacterEquipInfo _1, UITask _1)
	{
		InstanceBagItem instanceBagItem = m_playerContext.GamePlayer._0024lcD<InstanceBagItem>(_1.ScrollInstanceId);
		if (instanceBagItem == null)
		{
			return;
		}
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(instanceBagItem.m_itemId);
		if (configDataEnchantmentScrollInfo == null)
		{
			Debug.LogError("Missing scroll cfg " + instanceBagItem.m_itemId);
			return;
		}
		string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_ScrollUnLoad);
		GetCurClickCharacterInfo().m_info._0024Ghd(instanceBagItem.m_itemId, out var _2);
		if (_2)
		{
			format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_ScrollUnLoad2);
		}
		MessageBox.Show(string.Format(format, ConfigDataUtils._0024kGb(configDataEnchantmentScrollInfo.NameStrKey)), () =>
		{
			CharacterEquipEnchantUnLoadNetTask characterEquipEnchantUnLoadNetTask = new CharacterEquipEnchantUnLoadNetTask(_1.CharId, _1.EquipType);
			characterEquipEnchantUnLoadNetTask.EventOnStop += (Task task) =>
			{
				CharacterEquipEnchantUnLoadNetTask characterEquipEnchantUnLoadNetTask2 = task as CharacterEquipEnchantUnLoadNetTask;
				if (characterEquipEnchantUnLoadNetTask2.Result != 0)
				{
					TipWindowUITask.ShowTipWindow(characterEquipEnchantUnLoadNetTask2.Result, TipWindowUITask.TipType.Normal);
				}
				else
				{
					if (_1 != null)
					{
						_1.Pause();
					}
					StartUpdatePipeLine();
				}
			};
			characterEquipEnchantUnLoadNetTask.Start();
		}, () =>
		{
		});
	}

	private void CharacterEquipmentUIController_OnOpenEnchantmentSet(UIControllerBase _1)
	{
		EnchantmentSetUITask.StartUITask((_1 as CharacterEquipmentUIController).m_characterShowInfo.m_confInfo.ID);
	}

	private void OnPlayerEnchantmentChanged()
	{
		if (State == TaskState.Running)
		{
			m_curMode = CharacterListMode.EquiptInfoMode;
			StartUpdatePipeLine();
		}
	}

	private void OnPlayerInitEnd()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void CharacterWeaponUICOntroller_ShowWeaponSlot(WeaponInfo _1, int _1, string _1)
	{
		if (m_characterMode == CharacterMode.ShowOther)
		{
			if (_1 == "Opened" || _1 == "Opening")
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_EventReviewTip2));
			}
			return;
		}
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_JingHunSlot_Click");
		switch (_1)
		{
		case "Opened":
		case "Opening":
			PauseCharacterUITask();
			SoulInsertUITask.StartTask(_1, _1, m_currIntent);
			break;
		case "Lock":
		{
			int num = 0;
			ConfigDataCharacterWeaponInfo config = _1.Config;
			if (config.OpenSlotEnhanceLevels.Count > _1)
			{
				num = config.OpenSlotEnhanceLevels.get_Item(_1);
			}
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SoulSlotNotOpen), num));
			break;
		}
		case "Insetted":
			m_mainCtrl.m_soulDesCtrl.ShowSoulView(_1, _1);
			break;
		}
	}

	private void CharacterWeaponUICOntroller_OnShowSpectrum(WeaponInfo _1, bool _1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			PauseCharacterUITask();
			if (_1)
			{
				WeaponRefineUITask.StartTask(_1, m_currIntent);
			}
			else
			{
				WeaponManualUITask.StartTask(_1, m_currIntent);
			}
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		});
	}

	private void CharacterWeaponUIController_OnShowArtifact(WeaponInfo _1)
	{
		PauseCharacterUITask();
		CharacterShowInfo curHeroInfo = m_mainCtrl.GetCurHeroInfo();
		ArtifactUITask.StartUITask(m_currIntent, curHeroInfo.m_info, m_characterMode);
	}

	private void CharacterWeaponUIController_OnShowQuest(WeaponInfo _1)
	{
		ArtifactQuestUITask.StartUITask(m_currIntent, _1.CharacterId);
	}

	public void CharacterWeaponLvUpUIcontroller_OnReturn()
	{
		CharacterShowInfo curHeroInfo = m_mainCtrl.GetCurHeroInfo();
		if (m_weaponSlotOpenListIndex.Count > 0)
		{
			UIProcess uIProcess = m_characterWeaponCtrl.CreateSlotOpeningProcess(m_weaponSlotOpenListIndex.get_Item(0));
			LockUITask.ShowLockUI(LockUIType.GameLock);
			for (int i = 1; i < m_weaponSlotOpenListIndex.Count; i++)
			{
				UIProcess uIProcess2 = m_characterWeaponCtrl.CreateSlotOpeningProcess(m_weaponSlotOpenListIndex.get_Item(i));
				uIProcess.AddChild(uIProcess2);
			}
			PlayUIProcess(uIProcess, _1: true, delegate
			{
				LockUITask.HideLockUI();
			});
			m_weaponSlotOpenListIndex.Clear();
		}
		else
		{
			m_characterWeaponCtrl.UpdateView(curHeroInfo, m_characterMode);
		}
	}

	private void CharacterWeaponUIController_OnEnhance(WeaponInfo _1)
	{
		UIIntentCustom intent = m_currIntent as UIIntentCustom;
		if (intent == null)
		{
			return;
		}
		int characterId = _1.CharacterId;
		int num = _1.EnhanceLevel + 1;
		CharacterWeaponEnhanceNetTask characterWeaponEnhanceNetTask = new CharacterWeaponEnhanceNetTask(characterId, num);
		characterWeaponEnhanceNetTask.SetBlockUI(_1: false);
		if (Singleton<GuideManager>.Instance.isGuiding)
		{
			characterWeaponEnhanceNetTask.SetAutoRetry(_1: true);
		}
		characterWeaponEnhanceNetTask.EventOnStop += (Task task) =>
		{
			CharacterWeaponEnhanceNetTask characterWeaponEnhanceNetTask2 = task as CharacterWeaponEnhanceNetTask;
			if (characterWeaponEnhanceNetTask2.Result == 0)
			{
				int openSlotIndex = characterWeaponEnhanceNetTask2.m_openSlotIndex;
				if (openSlotIndex >= 0)
				{
					intent.SetParam("WeaponSlotIndex", openSlotIndex);
					m_weaponSlotOpenListIndex.Add(openSlotIndex);
					m_characterWeaponCtrl.SetQuenchBtnUp();
					EnablePipelineStateMask(PipeLineStateMaskType.WeaponSlotOpen);
					StartUpdatePipeLine(null, true);
				}
				else
				{
					EnablePipelineStateMask(PipeLineStateMaskType.WeaponEnhance);
					m_currPipeLineCtx.m_blockGlobalUIInput = false;
					StartUpdatePipeLine(null, true);
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(characterWeaponEnhanceNetTask2.Result);
				m_characterWeaponCtrl.SetQuenchBtnUp();
			}
		};
		characterWeaponEnhanceNetTask.Start();
	}

	private void CharacterFastUpgradeUIController_OnClick(UIControllerBase _1)
	{
		int num = m_mainCtrl.GetCurHeroInfo().m_info._0024QeC();
		CharacterFastUpgradeUITask.StartUITask(m_currIntent, num);
	}

	private void CharacterWeaponUIController_onClickCb()
	{
		CharacterShowInfo curHeroInfo = m_mainCtrl.GetCurHeroInfo();
		OneGradePanelUITask.StartUITask(OneGradePanelUITask.CharOneGradePanelType.Weapon, curHeroInfo.m_info._0024QeC());
	}

	private void CharacterWeaponUIController_OnUseFaBao(CharacterShowInfo _1)
	{
		if (_1 != null && _1.m_confInfo != null)
		{
			CharacterWeaponUseFaBaoUITask.StartTask(CurrentIntent, _1.m_confInfo.ID);
		}
	}

	private void CharacterWeaponUIController_OnChangeFaBao(CharacterShowInfo _1)
	{
		if (_1 != null && _1.m_confInfo != null)
		{
			CharacterWeaponUseFaBaoUITask.StartTask(CurrentIntent, _1.m_confInfo.ID);
		}
	}

	private void OnEventCharacterWeaponFaBaoFuMoChanged()
	{
		if (State == TaskState.Running && m_curMode == CharacterListMode.CharacterWeapon)
		{
			StartUpdatePipeLine(null, true);
		}
	}

	private void CharacterLife_LifeItemClick(ConfigDataCharacterPerformanceInfo _1)
	{
		m_mainCtrl.m_dialogUICtrl.IsRight = false;
		m_mainCtrl.m_dialogUICtrl.PlayOnePerformance(_1);
	}

	private void OnFootPrintButtonCb(UIControllerBase _1)
	{
		CharacterShowInfo info = GetCurClickCharacterInfo();
		if (info == null)
		{
			Debug.LogError("in OnOverViewCb, get info error !");
		}
		else if (!UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_CharacterListStarLock, info.m_confInfo.ID))
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				DestinyUISkillTask.StartUITask(m_currIntent, info.m_confInfo.ID);
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				PauseCharacterUITask();
			});
		}
	}

	private void CharacterStarCrystal_CenterClick(CharacterDivineWeaponEnhanceUnitInfo _1)
	{
		CharacterShowInfo curHeroInfo = m_mainCtrl.GetCurHeroInfo();
		if (curHeroInfo == null)
		{
			Debug.LogError("CharacterStarCrystal_CenterClick, curInfo is null !");
		}
		else
		{
			ArtifactSkillUITask.StartUITask(m_currIntent, curHeroInfo.m_info._0024QeC(), _1.Config);
		}
	}

	private void CharacterStarCrystal_ItemClick(CharacterStarCrystalItemUIController _1)
	{
		CharacterShowInfo curHeroInfo = m_mainCtrl.GetCurHeroInfo();
		if (_1.ItemStatus == CharacterStarCrystalItemUIController.StarCrystalItemStatus.Locked)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_DivineWeaponTip2));
			return;
		}
		if (_1.StarCryId != 0)
		{
			StarCrystalTipUITask.StartUITask(m_currIntent, curHeroInfo.m_info._0024QeC(), _1.UnitInfoId, _1.StarCryId);
			return;
		}
		PauseCharacterUITask();
		StarCrystalUITask.StartUITask(m_currIntent, curHeroInfo.m_info._0024QeC(), _1.UnitInfoId);
	}

	private void OnDivineQuestComplete()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void OnQuickCb(UIControllerBase _1)
	{
		QuickEnterUITask.SetBelongUITask(this, _1: true, () =>
		{
			ClearSearchFilterData();
		});
	}

	private void OnSplinterCb(UIControllerBase _1)
	{
		ConfigDataItemInfo value = ConfigDataLoader.Instance.GetAllConfigDataItemInfo().First((KeyValuePair<int, ConfigDataItemInfo> keyValuePair) => keyValuePair.Value.ItemType == ItemType.ItemType_CommonCharacterFrag).Value;
		if (value != null)
		{
			Character_OnPathCb(value.ItemType, value.ID, 0);
		}
	}

	private void OnItemBtnCb(UIControllerBase _1)
	{
		CharacterShowInfo curHeroInfo = m_mainCtrl.GetCurHeroInfo();
		ImmediateChooseUITask.StartTask(m_currIntent, curHeroInfo.m_confInfo.ID);
	}

	private void OnMaterialBtnCb(UIControllerBase _1)
	{
		SpecificResourceExchangeUITask.StartUITask(m_clickCharacterId, CurrentIntent);
	}

	private void OnCollectCb(UIControllerBase _1)
	{
		int num = GameStaticVar.gamePlayer._0024HYd(m_clickCharacterId);
		if (num == 0)
		{
			return;
		}
		ULRBoxInfo info = ULRCollectUtils.GetBoxInfoById(num);
		if (info == null)
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			ULRCollectMainUITask.StartUITask(info, m_currIntent, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(ULRCollectMainUITask));
				PauseCharacterUITask();
			});
		});
	}

	private void OnCollectHeroButtonCb(UIControllerBase _1)
	{
		IEnumerable<int> source = GameStaticVar.gamePlayer._0024WhD();
		bool isCancel = source.Contains(m_clickCharacterId);
		CharacterCollectNetTask characterCollectNetTask = new CharacterCollectNetTask(m_clickCharacterId, isCancel);
		characterCollectNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is CharacterCollectNetTask characterCollectNetTask2))
			{
				Debug.LogError($"CharacterCollectNetTask networkError {task.GetType().Name}");
			}
			else if (characterCollectNetTask2.Result == 0)
			{
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_clickCharacterId);
				TipWindowUITask.ShowTipWindow(string.Format(isCancel ? ConfigDataUtils._0024KGb(StringTableId.StringTableId_CanelCollectHeroTip) : ConfigDataUtils._0024KGb(StringTableId.StringTableId_CollectHeroTip), ConfigDataUtils._0024kGb(configDataCharacterInfo.NameStrKey)));
				CharacterUtil.CharCollectSuccByServer(m_clickCharacterId, !isCancel);
				StartUpdatePipeLine();
			}
		};
		characterCollectNetTask.Start();
	}

	private void OnFiltrateButtonCb(UIControllerBase _1)
	{
		List<Type> list = new List<Type>
		{
			typeof(Rarity),
			typeof(ActorSign),
			typeof(CareerType),
			typeof(BasicCultivateCharFiltrateType),
			typeof(DivineWeaponCharFiltrateType),
			typeof(InnerForceCharFiltrateType),
			typeof(ArcaneSkillCharFiltrateType),
			typeof(ReinforceCharFiltrateType),
			typeof(OtherCharFiltrateType)
		};
		CharFiltrateInfo filtrateInfo = new CharFiltrateInfo();
		filtrateInfo.Copy(m_filtrateInfo);
		CharacterFiltrateUITask.StartUITask(m_currIntent, filtrateInfo, list, () =>
		{
			List<CharacterShowInfo> list2 = new List<CharacterShowInfo>();
			foreach (IStaticActor item in (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024AhD())
			{
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(item._0024QeC());
				if (configDataCharacterInfo != null && !UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_CharacterLock, configDataCharacterInfo.ID, false))
				{
					CharacterShowInfo characterShowInfo = new CharacterShowInfo(item as StaticActor);
					if (filtrateInfo.FiltrateChar(characterShowInfo))
					{
						list2.Add(characterShowInfo);
					}
				}
			}
			if (list2.Count == 0)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CharacterFiltrateFailTip);
			}
			else
			{
				m_clickCharacterId = 0;
				m_filtrateInfo.Copy(filtrateInfo);
				if (m_curMode != CharacterListMode.ListMode)
				{
					OnListCb(null);
				}
			}
		});
	}

	private void OnSearchFilterUpdate()
	{
		m_clickCharacterId = 0;
		StartUpdatePipeLine();
	}

	private void OnSearchFilterClose()
	{
		ClearSearchFilterData();
		StartUpdatePipeLine();
	}

	private void OnSearchFilterOpen()
	{
		m_clickCharacterId = 0;
		PopGMLayer(_1: false);
	}

	private void ClearSearchFilterData(bool _1 = true)
	{
		if (_1)
		{
			m_clickCharacterId = 0;
		}
		m_unLockedHeroListOfSearch.Clear();
		m_lockedHeroListOfSearch.Clear();
		if (null != m_mainCtrl && null != m_mainCtrl.SearchFilterCtrl)
		{
			m_mainCtrl.SearchFilterCtrl.Close();
		}
	}
}
