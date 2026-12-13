using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterSkinUITask(string _1) : UITask("CharacterSkinUITask")
{
	public struct SkillEffectData
	{
		public int ConfigId;

		public bool HasOwned;
	}

	private enum PipeLineStateMaskType
	{
		ChangeSkin,
		ChangeChar
	}

	private CharacterSkinUIController m_mainCtrl;

	private PlayerCurrencyUIController m_playerResourceCtrl;

	private CharacterSkin3DController m_playerSkin3DCtrl;

	private CharacterKillEffectUIController m_killEffectUI;

	private KillEffectUI3DMonsterUIController m_killEffect3DUI;

	private CharacterSkinToggleUI m_toggleUI;

	private BattleEffect3DShowUICtrl m_battleEffectShowUI;

	public List<SkillEffectData> m_totalSkillEffectIdList;

	private CharacterSkinShowMode m_showMode;

	private CharacterMode m_characterMode;

	private CharacterShowInfo m_characterShowInfo;

	private ConfigDataCharacterSkinInfo m_skinConfInfo;

	private Func<ConfigDataCharacterSkinInfo, bool> m_buyAction;

	private CharacterChooseUIController m_charChooseUICtrl;

	private bool m_isChangedShowMode;

	private bool m_showStateGroup = true;

	private int m_storeShowKillEffectId;

	private const string Param_CharacterSkinShowMode = "0";

	private const string Param_CharacterShowInfo = "1";

	private const string Param_CharacterMode = "2";

	private const string Param_ConfigDataCharacterSkinInfo = "3";

	private const string Param_ActionBuy = "4";

	private const string Param_StoreShowKillEffectId = "5";

	private const string Param_ShowStateGroup = "6";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[6]
	{
		new LayerDesc
		{
			m_layerName = "CharacterSkinUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/HeroSkinUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "CharacterSkin3DInfoLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/Hero3DPrefab.prefab",
			m_isUILayer = false
		},
		new LayerDesc
		{
			m_layerName = "CharacterKillEffect3DLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/Monster3DPrefab.prefab",
			m_isUILayer = false
		},
		new LayerDesc
		{
			m_layerName = "CharacterSkin_CharacterChooseUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Fetters_ABS/HeroOverviewUIPrefab.prefab",
			m_isUILayer = true,
			m_isReserve = true
		},
		new LayerDesc
		{
			m_layerName = "CharacterSkin_ToggleUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/HeroSkinTogglePanel.prefab",
			m_isUILayer = true,
			m_isReserve = true
		},
		new LayerDesc
		{
			m_layerName = "CharacterBattleEffect3DLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/SkillShow3DPrefab.prefab",
			m_isUILayer = false
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[8]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CharacterSkinUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterSkinUIController"),
			m_ctrlName = "CharacterSkinUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CharacterSkinUILayer",
			m_attachPath = "./PlayerCurrencyPanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PlayerCurrencyUIController"),
			m_ctrlName = "PlayerCurrencyUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CharacterSkin3DInfoLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterSkin3DController"),
			m_ctrlName = "CharacterSkin3DController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CharacterSkinUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterKillEffectUIController"),
			m_ctrlName = "CharacterKillEffectUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CharacterKillEffect3DLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.KillEffectUI3DMonsterUIController"),
			m_ctrlName = "KillEffectUI3DMonsterUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CharacterSkin_CharacterChooseUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterChooseUIController"),
			m_ctrlName = "CharacterChooseUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CharacterSkin_ToggleUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterSkinToggleUI"),
			m_ctrlName = "CharacterSkinToggleUI"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CharacterBattleEffect3DLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleEffect3DShowUICtrl"),
			m_ctrlName = "BattleEffect3DShowUICtrl"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CharacterSkinUITask StartTask(CharacterShowInfo _1, UIIntent _1, CharacterMode _1 = CharacterMode.MyCharacter, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "CharacterSkinUITask");
		uIIntentReturnable.SetParam("1", _1);
		uIIntentReturnable.SetParam("0", CharacterSkinShowMode.CharcterShow);
		uIIntentReturnable.SetParam("2", _1);
		uIIntentReturnable.SetParam("6", true);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is CharacterSkinUITask result))
		{
			Debug.LogError("start CharacterSkinUITask error! ");
			return null;
		}
		return result;
	}

	public static CharacterSkinUITask StartTask(ConfigDataCharacterSkinInfo _1, UIIntent _1, Func<ConfigDataCharacterSkinInfo, bool> _1, CharacterSkinShowMode _1 = CharacterSkinShowMode.StoreBuy, Action _1 = null, bool _1 = true)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "CharacterSkinUITask");
		uIIntentReturnable.SetParam("3", _1);
		uIIntentReturnable.SetParam("4", _1);
		uIIntentReturnable.SetParam("0", _1);
		uIIntentReturnable.SetParam("6", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is CharacterSkinUITask result))
		{
			Debug.LogError("start CharacterSkinUITask error! ");
			return null;
		}
		return result;
	}

	public static CharacterSkinUITask StartTaskForKillEffectPreview(int _1, UIIntent _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "CharacterSkinUITask");
		uIIntentReturnable.SetParam("0", CharacterSkinShowMode.StoreKillEffectShow);
		uIIntentReturnable.SetParam("5", _1);
		uIIntentReturnable.SetParam("6", true);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is CharacterSkinUITask result))
		{
			Debug.LogError("start CharacterSkinUITask error! ");
			return null;
		}
		return result;
	}

	public static CharacterSkinUITask StartTaskForBattleEffectPreview(int _1, UIIntent _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "CharacterSkinUITask");
		uIIntentReturnable.SetParam("0", CharacterSkinShowMode.CheckBattleEffectShow);
		uIIntentReturnable.SetParam("5", _1);
		uIIntentReturnable.SetParam("6", true);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is CharacterSkinUITask result))
		{
			Debug.LogError("start CharacterSkinUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		m_mainCtrl.CleanCache();
		m_killEffectUI.ClearCache();
		m_killEffect3DUI.ClearCache();
		if (m_battleEffectShowUI != null)
		{
			m_battleEffectShowUI.Clear();
		}
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		return base.OnNewIntent(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ChangeChar);
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_totalSkillEffectIdList == null)
		{
			m_totalSkillEffectIdList = new List<SkillEffectData>();
		}
		m_totalSkillEffectIdList.Clear();
		if (m_showMode == CharacterSkinShowMode.CheckBattleEffectShow)
		{
			m_totalSkillEffectIdList.Add(new SkillEffectData
			{
				ConfigId = m_storeShowKillEffectId,
				HasOwned = false
			});
		}
		else
		{
			if (m_characterShowInfo == null || m_characterShowInfo.m_confInfo == null)
			{
				return;
			}
			Dictionary<int, ConfigDataCharacterSkillEffectInfo> allConfigDataCharacterSkillEffectInfo = ConfigDataLoader.Instance.GetAllConfigDataCharacterSkillEffectInfo();
			HashSet<int> hashSet = GameStaticVar.gamePlayer._0024kMD(m_characterShowInfo.m_confInfo.ID);
			foreach (KeyValuePair<int, ConfigDataCharacterSkillEffectInfo> item in allConfigDataCharacterSkillEffectInfo)
			{
				if (item.Value.CharId == m_characterShowInfo.m_confInfo.ID)
				{
					m_totalSkillEffectIdList.Add(new SkillEffectData
					{
						ConfigId = item.Key,
						HasOwned = hashSet.Contains(item.Key)
					});
				}
			}
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		m_assets.Add(ConstDefine.m_characterSkinItemResPath);
		return m_assets;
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

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as CharacterSkinUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnClose += CharacterSkinUIController_OnClose;
			m_mainCtrl.EventOnBuy += CharacterSkinUIController_OnBuy;
			m_mainCtrl.EventOnCurrency += CharacterSkinUIController_OnCurrency;
			m_mainCtrl.EventOnPutOn += CharacterSkinUIController_OnPutOnSkin;
			m_mainCtrl.EventOnChangeSkin += CharacterSkinUIController_Change;
			m_mainCtrl.EventOnOffset += CharacterSkinUIController_Offset;
			m_mainCtrl.SetButtonClickListener("m_unlockButton", OnUnLockCb);
		}
		m_playerResourceCtrl = m_uiCtrlArray[1] as PlayerCurrencyUIController;
		if (m_playerResourceCtrl != null)
		{
			m_playerResourceCtrl.InitCurrencyInfo(ShowCurrencyType.SkinTicket, ShowCurrencyType.PVPSkinTicket, ShowCurrencyType.QiNianSkinTicket);
			m_playerResourceCtrl.m_belongTask = this;
		}
		m_playerSkin3DCtrl = m_uiCtrlArray[2] as CharacterSkin3DController;
		m_killEffectUI = m_uiCtrlArray[3] as CharacterKillEffectUIController;
		if (m_killEffectUI != null)
		{
			m_killEffectUI.SetButtonClickListener("m_changeCharButton", OnChangeCharBtnClick);
			m_killEffectUI.SetButtonClickListener("m_equipBtn", OnEquipKillEffectBtnClick);
			m_killEffectUI.SetButtonClickListener("m_getBtn", OnGetKillEffectBtnClick);
			m_killEffectUI.EventOnKillEffectItemClick += OnKillEffectItemClick;
			m_killEffectUI.SetButtonClickListener("m_skillEquipBtn", OnEquipSkillEffectBtnClick);
			m_killEffectUI.SetButtonClickListener("m_skillUninstallBtn", OnEquipSkillEffectBtnClick);
			m_killEffectUI.SetButtonClickListener("m_previewBtn", OnSkillEffectPreviewClick);
			m_killEffectUI.SetButtonClickListener("m_previewBtn2", OnSkillEffectPreviewClick);
		}
		m_killEffect3DUI = m_uiCtrlArray[4] as KillEffectUI3DMonsterUIController;
		m_charChooseUICtrl = m_uiCtrlArray[5] as CharacterChooseUIController;
		if ((bool)m_charChooseUICtrl)
		{
			m_charChooseUICtrl.SetButtonClickListener("m_closeButton", OnClickCloseChooseChar);
			m_charChooseUICtrl.EventOnUpdateViewInListAndDetail += OnCharChange;
		}
		m_toggleUI = m_uiCtrlArray[6] as CharacterSkinToggleUI;
		if (m_toggleUI != null)
		{
			m_toggleUI.SetButtonClickListener("m_skinButton", OnSkinToggleClick);
			m_toggleUI.SetButtonClickListener("m_effectButton", OnKillEffectToggleClick);
			m_toggleUI.SetButtonClickListener("m_battleEffectBtn", OnBattleEffectToggleClick);
		}
		m_battleEffectShowUI = m_uiCtrlArray[7] as BattleEffect3DShowUICtrl;
		switch (m_showMode)
		{
		case CharacterSkinShowMode.SkinShow:
			UIUtility.SetLayerProperty(MainLayer, 150);
			UIUtility.SetLayerProperty(m_layerArray[1], 150);
			UIUtility.SetLayerProperty(m_layerArray[2], 150);
			UIUtility.SetLayerProperty(m_layerArray[3], 150);
			break;
		case CharacterSkinShowMode.StoreKillEffectShow:
			UIUtility.SetLayerProperty(MainLayer, 200);
			UIUtility.SetLayerProperty(m_layerArray[1], 200);
			UIUtility.SetLayerProperty(m_layerArray[2], 200);
			UIUtility.SetLayerProperty(m_layerArray[3], 200);
			break;
		case CharacterSkinShowMode.BattleEffectShow:
			UIUtility.SetLayerProperty(MainLayer, 150);
			UIUtility.SetLayerProperty(m_layerArray[1], 150);
			UIUtility.SetLayerProperty(m_layerArray[3], 150);
			UIUtility.SetLayerProperty(m_layerArray[5], 150);
			break;
		case CharacterSkinShowMode.CheckBattleEffectShow:
			UIUtility.SetLayerProperty(MainLayer, 200);
			UIUtility.SetLayerProperty(m_layerArray[1], 200);
			UIUtility.SetLayerProperty(m_layerArray[3], 200);
			UIUtility.SetLayerProperty(m_layerArray[5], 200);
			break;
		default:
			UIUtility.SetLayerProperty(MainLayer, 100);
			UIUtility.SetLayerProperty(m_layerArray[1], 100);
			UIUtility.SetLayerProperty(m_layerArray[2], 100);
			break;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnClose -= CharacterSkinUIController_OnClose;
			m_mainCtrl.EventOnBuy -= CharacterSkinUIController_OnBuy;
			m_mainCtrl.EventOnPutOn -= CharacterSkinUIController_OnPutOnSkin;
			m_mainCtrl.EventOnChangeSkin -= CharacterSkinUIController_Change;
			m_mainCtrl.EventOnOffset -= CharacterSkinUIController_Offset;
		}
		if (m_battleEffectShowUI != null)
		{
			m_battleEffectShowUI.Clear();
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateShowPanelState(m_showMode));
		}
		else if (m_isChangedShowMode)
		{
			PlayUIProcess(m_mainCtrl.CreateShowPanelState(m_showMode));
			m_isChangedShowMode = false;
		}
		switch (m_showMode)
		{
		case CharacterSkinShowMode.KillEffectShow:
		{
			bool flag2 = IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ChangeChar);
			UIUtility.SetLayerProperty(m_layerArray[2], MainLayer.GetLayerPriority() - 1);
			UIUtility.SetLayerProperty(m_layerArray[3], MainLayer.GetLayerPriority() + 1);
			ShowOrHideLayer(_1: false, m_layerArray[1]);
			ShowOrHideLayer(_1: true, m_layerArray[2]);
			ShowOrHideLayer(_1: false, m_layerArray[3]);
			ShowOrHideLayer(_1: false, m_layerArray[5]);
			m_killEffectUI.ReloadAndRefreshEffectListUI(m_characterShowInfo, !flag2);
			m_killEffectUI.SetSelectedChar(m_characterShowInfo, !flag2);
			m_killEffect3DUI.PlayKillEffect(m_killEffectUI.m_selectedKillEffectId, _1: true);
			m_playerResourceCtrl.SetActiveSafely(_1: false);
			m_mainCtrl.m_panelTitle.SetToUIStateExtra("Effect", true, false);
			m_mainCtrl.m_videoCtrl.TryEnd();
			m_mainCtrl.m_dialogUICtrl.StopPerformace();
			m_mainCtrl.m_changeSkin.SetActiveSafely(_1: false);
			break;
		}
		case CharacterSkinShowMode.StoreKillEffectShow:
			UIUtility.SetLayerProperty(MainLayer, 200);
			ShowOrHideLayer(_1: false, m_layerArray[1]);
			ShowOrHideLayer(_1: true, m_layerArray[2]);
			ShowOrHideLayer(_1: false, m_layerArray[3]);
			ShowOrHideLayer(_1: false, m_layerArray[5]);
			UIUtility.SetLayerProperty(m_layerArray[2], MainLayer.GetLayerPriority() - 1);
			UIUtility.SetLayerProperty(m_layerArray[3], MainLayer.GetLayerPriority() + 1);
			m_killEffectUI.RefreshUIOnStorePreview(m_storeShowKillEffectId);
			m_killEffect3DUI.PlayKillEffect(m_storeShowKillEffectId, _1: true);
			m_playerResourceCtrl.SetActiveSafely(_1: false);
			m_mainCtrl.m_videoCtrl.TryEnd();
			m_mainCtrl.m_dialogUICtrl.StopPerformace();
			m_mainCtrl.m_panelTitle.SetToUIStateExtra("Effect", true, false);
			m_mainCtrl.m_changeSkin.SetActiveSafely(_1: false);
			break;
		case CharacterSkinShowMode.BattleEffectShow:
		{
			bool flag = IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ChangeChar);
			UIUtility.SetLayerProperty(m_layerArray[5], MainLayer.GetLayerPriority() - 1);
			UIUtility.SetLayerProperty(m_layerArray[3], MainLayer.GetLayerPriority() + 1);
			ShowOrHideLayer(_1: false, m_layerArray[1]);
			ShowOrHideLayer(_1: false, m_layerArray[2]);
			ShowOrHideLayer(_1: true, m_layerArray[5]);
			ShowOrHideLayer(_1: false, m_layerArray[3]);
			m_killEffectUI.ReloadAndRefreshEffectListUI4SkillEffect(m_characterShowInfo, !flag, m_totalSkillEffectIdList);
			m_killEffectUI.SetSelectedChar4SkillEffect(m_characterShowInfo, !flag);
			if (m_killEffectUI.m_selectedSkillEffectData.HasValue)
			{
				m_battleEffectShowUI.UpdateView(m_killEffectUI.m_selectedSkillEffectData.Value.ConfigId);
			}
			m_playerResourceCtrl.SetActiveSafely(_1: false);
			m_mainCtrl.m_panelTitle.SetToUIStateExtra("Effect", true, false);
			m_mainCtrl.m_videoCtrl.TryEnd();
			m_mainCtrl.m_dialogUICtrl.StopPerformace();
			m_mainCtrl.m_changeSkin.SetActiveSafely(_1: false);
			break;
		}
		case CharacterSkinShowMode.CheckBattleEffectShow:
			UIUtility.SetLayerProperty(MainLayer, 200);
			ShowOrHideLayer(_1: false, m_layerArray[1]);
			ShowOrHideLayer(_1: false, m_layerArray[2]);
			ShowOrHideLayer(_1: true, m_layerArray[5]);
			ShowOrHideLayer(_1: false, m_layerArray[3]);
			UIUtility.SetLayerProperty(m_layerArray[5], MainLayer.GetLayerPriority() - 1);
			m_killEffectUI.RefreshUIOnStorePreview4SkillEffect(m_storeShowKillEffectId, m_totalSkillEffectIdList);
			m_killEffectUI.SetSelectedChar4SkillEffect(m_characterShowInfo, _1: true);
			m_battleEffectShowUI.UpdateView(m_storeShowKillEffectId);
			m_playerResourceCtrl.SetActiveSafely(_1: false);
			m_mainCtrl.m_panelTitle.SetToUIStateExtra("Effect", true, false);
			m_mainCtrl.m_videoCtrl.TryEnd();
			m_mainCtrl.m_dialogUICtrl.StopPerformace();
			m_mainCtrl.m_changeSkin.SetActiveSafely(_1: false);
			break;
		default:
		{
			ShowOrHideLayer(_1: true, m_layerArray[1]);
			ShowOrHideLayer(_1: false, m_layerArray[2]);
			ShowOrHideLayer(_1: false, m_layerArray[3]);
			ShowOrHideLayer(_1: false, m_layerArray[5]);
			m_playerResourceCtrl.SetActiveSafely(m_showMode != CharacterSkinShowMode.SkinShow);
			m_mainCtrl.m_stateGroup.SetActiveSafely(_1: true);
			m_mainCtrl.UpdateView(m_characterShowInfo, m_skinConfInfo, m_showMode, m_characterMode);
			if (!m_showStateGroup)
			{
				m_mainCtrl.m_stateGroup.SetActiveSafely(_1: false);
			}
			ConfigDataCharacterSkinInfo curSelSkinConf = m_mainCtrl.CurSelSkinConf;
			if (curSelSkinConf != null)
			{
				m_playerSkin3DCtrl.UpdateChracters(curSelSkinConf, m_mainCtrl.StaticActor);
				m_playerSkin3DCtrl.AdjustActorPos(m_mainCtrl.m_modelShowImage.gameObject);
			}
			m_mainCtrl.m_panelTitle.SetToUIStateExtra("Skin", true, false);
			break;
		}
		}
		UIUtility.SetLayerProperty(m_layerArray[4], MainLayer.GetLayerPriority() + 1);
		ShowOrHideLayer(_1: true, m_layerArray[4]);
		m_toggleUI.UpdateToggleUI(m_showMode, m_characterMode, !m_totalSkillEffectIdList.IsNullOrEmpty());
	}

	private void InitDataFromUIIntent(UIIntent _1)
	{
		m_showStateGroup = true;
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_characterShowInfo = uIIntentCustom.GetClassParam<CharacterShowInfo>("1");
			m_showMode = uIIntentCustom.GetStructParam<CharacterSkinShowMode>("0");
			m_characterMode = uIIntentCustom.GetStructParam<CharacterMode>("2");
			m_skinConfInfo = uIIntentCustom.GetClassParam<ConfigDataCharacterSkinInfo>("3");
			m_buyAction = uIIntentCustom.GetClassParam<Func<ConfigDataCharacterSkinInfo, bool>>("4");
			m_storeShowKillEffectId = uIIntentCustom.GetStructParam<int>("5");
			if (uIIntentCustom.TryGetParam("6", out var _2) && _2 is bool)
			{
				m_showStateGroup = (bool)_2;
			}
		}
	}

	private void OnGetKillEffectBtnClick(UIControllerBase _1)
	{
		int selectedKillEffectId = m_killEffectUI.m_selectedKillEffectId;
		if (selectedKillEffectId == 0)
		{
			return;
		}
		ConfigDataCharacterKillEffectInfo configDataCharacterKillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterKillEffectInfo(selectedKillEffectId);
		if (configDataCharacterKillEffectInfo.IsStoreOpen())
		{
			GiftInfo giftInfo = configDataCharacterKillEffectInfo.FirstJumpStoreInfo();
			if (giftInfo != null)
			{
				WindowJump.JumpToStore(giftInfo.GiftStoreId, giftInfo.GiftItemId, m_currIntent);
			}
		}
	}

	private void OnEquipKillEffectBtnClick(UIControllerBase _1)
	{
		int killEffect = m_killEffectUI.m_selectedKillEffectId;
		if (killEffect == 0)
		{
			return;
		}
		int selectedSlotIndex = m_killEffectUI.m_selectedSlotIndex;
		if (m_killEffectUI.m_charEquipedSlotIndex >= 0)
		{
			MessageBox.Show(StringTableId.StringTableId_EffectKillTip2.GetString(), () =>
			{
				EquipKillEffectInternal(killEffect, _1: false, 0);
			}, null);
			return;
		}
		if (m_killEffectUI.m_slotList.get_Item(selectedSlotIndex) == 0)
		{
			EquipKillEffectInternal(killEffect, _1: true, 0);
			return;
		}
		int equipedCharId = m_killEffectUI.m_slotList.get_Item(selectedSlotIndex);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(equipedCharId);
		MessageBox.Show(string.Format(StringTableId.StringTableId_EffectKillTip1.GetString(), configDataCharacterInfo.Name), () =>
		{
			EquipKillEffectInternal(killEffect, _1: true, equipedCharId);
		}, null);
	}

	private void EquipKillEffectInternal(int _1, bool _1, int _1)
	{
		new KillEffectEquipNetTask(m_characterShowInfo.m_info._0024MIC(), _1, _1, _1).Send((KillEffectEquipNetTask killEffectEquipNetTask) =>
		{
			if (killEffectEquipNetTask.Result == 0)
			{
				OnKillEffectItemClick(_1);
				m_killEffectUI.RefreshEffectListUI();
				m_killEffectUI.RefreshBottomUI(_1: true);
			}
		});
	}

	private void OnCharChange(int _1)
	{
		ShowOrHideLayer(_1: false, m_layerArray[3]);
		StaticActor staticActor = GameStaticVar.gamePlayer._0024qmD(_1) as StaticActor;
		m_characterShowInfo._0024YSb(staticActor);
		EnablePipelineStateMask(PipeLineStateMaskType.ChangeChar);
		StartUpdatePipeLine();
	}

	private void OnClickCloseChooseChar(UIControllerBase _1)
	{
		PlayUIProcess(m_charChooseUICtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			ShowOrHideLayer(_1: false, m_layerArray[3]);
		});
	}

	private void OnKillEffectItemClick(int _1)
	{
		CharacterSkinShowMode showMode = m_showMode;
		if ((uint)(showMode - 5) <= 1u)
		{
			m_killEffectUI.SetSelectEffect4SkillEffect(_1, _1: false);
			return;
		}
		m_killEffectUI.SetSelectEffect(_1, _1: false);
		m_killEffect3DUI.PlayKillEffect(_1, _1: false);
	}

	private void OnChangeCharBtnClick(UIControllerBase _1)
	{
		ShowOrHideLayer(_1: true, m_layerArray[3]);
		PlayUIProcess(m_charChooseUICtrl.CreateUIProcess(_1: true));
		m_charChooseUICtrl.InitStatus(CharacterChooseUIFilterType.Normal);
		m_charChooseUICtrl.UpdateView(m_characterShowInfo.m_info._0024MIC());
	}

	private void OnSkinToggleClick(UIControllerBase _1)
	{
		m_battleEffectShowUI?.StopDrama();
		m_toggleUI.ToggleKillEffect(CharacterSkinShowMode.CharcterShow);
		m_isChangedShowMode = m_showMode != CharacterSkinShowMode.CharcterShow;
		m_showMode = CharacterSkinShowMode.CharcterShow;
		m_mainCtrl.CleanCache();
		StartUpdatePipeLine();
	}

	private void OnKillEffectToggleClick(UIControllerBase _1)
	{
		m_battleEffectShowUI?.StopDrama();
		m_toggleUI.ToggleKillEffect(CharacterSkinShowMode.KillEffectShow);
		m_isChangedShowMode = m_showMode != CharacterSkinShowMode.KillEffectShow;
		m_showMode = CharacterSkinShowMode.KillEffectShow;
		m_mainCtrl.CleanCache();
		StartUpdatePipeLine();
	}

	private void OnBattleEffectToggleClick(UIControllerBase _1)
	{
		if (m_showMode != CharacterSkinShowMode.BattleEffectShow)
		{
			m_toggleUI.ToggleKillEffect(CharacterSkinShowMode.BattleEffectShow);
			m_isChangedShowMode = m_showMode != CharacterSkinShowMode.BattleEffectShow;
			m_showMode = CharacterSkinShowMode.BattleEffectShow;
			m_mainCtrl.CleanCache();
			StartUpdatePipeLine();
		}
	}

	private void CharacterSkinUIController_OnClose()
	{
		Stop();
		if (!(m_currIntent is UIIntentReturnable { PrevTaskIntent: not null } uIIntentReturnable))
		{
			return;
		}
		if (uIIntentReturnable.PrevTaskIntent.TargetTaskName != typeof(CharacterListUITask).Name)
		{
			ReturnPrevUITask();
			return;
		}
		if (uIIntentReturnable.PrevTaskIntent is UIIntentReturnable uIIntentReturnable2)
		{
			uIIntentReturnable2.SetParam("CharacterCharID", m_characterShowInfo.m_info._0024MIC());
		}
		ReturnPrevUITask();
	}

	private void CharacterSkinUIController_OnCurrency(ConfigDataCharacterSkinInfo _1, CurrencyType _1)
	{
		MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SkinTicketNotEnoughToPay), () =>
		{
			GiftInfo giftInfo = null;
			ConfigDataCurrencyInfo configDataCurrencyInfo = ConfigDataLoader.Instance.GetConfigDataCurrencyInfo((int)_1);
			if (configDataCurrencyInfo != null)
			{
				giftInfo = configDataCurrencyInfo.SellInGiftInfos.FirstOrDefault((GiftInfo giftInfo2) => GameStaticVar.gamePlayer._0024LzD(giftInfo2.GiftItemId, out var _));
			}
			if (giftInfo != null)
			{
				StoreUITask.StartUITask(giftInfo.GiftStoreId, giftInfo.GiftItemId, null, m_currIntent);
			}
			else
			{
				StoreUITask.StartUITask(StoreId.StoreId_SpGift, null, m_currIntent);
			}
		}, () =>
		{
		});
	}

	private void CharacterSkinUIController_OnBuy(ConfigDataCharacterSkinInfo _1)
	{
		MessageBox.Show(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_BuyAsk), ConfigDataUtils._0024MGb(_1.NameStrKey)), () =>
		{
			CharacterSkinUIController_BuyAction(_1);
		}, () =>
		{
		});
	}

	private void CharacterSkinUIController_BuyAction(ConfigDataCharacterSkinInfo _1)
	{
		if (m_showMode == CharacterSkinShowMode.StoreBuy)
		{
			if (m_buyAction != null && m_buyAction(_1))
			{
				CharacterSkinUIController_OnClose();
			}
			return;
		}
		FixedStoreItem charSkinStoreItem = GetCharSkinStoreItem(_1);
		if (charSkinStoreItem == null)
		{
			Debug.LogError("in CharacterSkinUIController_BuyAction, fixItem is null !");
		}
		else
		{
			OnBuySkinGoods(charSkinStoreItem, CharacterSkinUIController_BuyResult);
		}
	}

	private void CharacterSkinUIController_BuyResult(int _1, int _1, int _1, List<BagItem> _1)
	{
		if (_1 != 0)
		{
			StoreUITask.HandleNetError(_1, _1, _1);
			return;
		}
		ShowRewardUITask.StartUITask(_1, false, null, false);
		UpdateView();
	}

	private void OnEquipSkillEffectBtnClick(UIControllerBase _1)
	{
		SkillEffectData? selectedSkillEffectData = m_killEffectUI.m_selectedSkillEffectData;
		if (selectedSkillEffectData.HasValue)
		{
			bool flag = false;
			if (m_characterShowInfo != null && m_characterShowInfo.m_info != null)
			{
				flag = m_characterShowInfo.m_info._0024OIC() == selectedSkillEffectData.Value.ConfigId;
			}
			if (flag)
			{
				EquipSkillEffectInternal(0);
			}
			else
			{
				EquipSkillEffectInternal(selectedSkillEffectData.Value.ConfigId);
			}
		}
	}

	private void EquipSkillEffectInternal(int _1)
	{
		new SkillEffectEquipNetTask(m_characterShowInfo.m_info._0024MIC(), _1).Send((SkillEffectEquipNetTask skillEffectEquipNetTask) =>
		{
			if (skillEffectEquipNetTask.Result == 0)
			{
				TipWindowUITask.ShowTipWindow((_1 == 0) ? StringTableId.StringTableId_SkillEffectUnequipped : StringTableId.StringTableId_SkillEffectEquipped);
				m_killEffectUI.RefreshBottomUI4SkillEffect(_1: true);
			}
		});
	}

	private void OnSkillEffectPreviewClick(UIControllerBase _1)
	{
		BattleStaticVar.PreIntent = m_currIntent;
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam("0", m_showMode);
		}
		int num = 0;
		num = ((m_showMode != CharacterSkinShowMode.CheckBattleEffectShow) ? m_characterShowInfo.m_confInfo.ID : ConfigDataLoader.Instance.GetConfigDataCharacterSkillEffectInfo(m_storeShowKillEffectId).CharId);
		int num2 = 26899100;
		int skillEffectPreviewCharId = GetSkillEffectPreviewCharId(num2, num);
		BattleType battleType = BattleType.BattleType_SkillEffectPreview;
		GameStaticVar.gamePlayer._0024JJd(battleType, skillEffectPreviewCharId);
		Singleton<BattleManager>.Instance.StartBattleLocal(battleType, num2);
	}

	private int GetSkillEffectPreviewCharId(int _1, int _1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
		if (configDataBattleSceneInfo == null)
		{
			return _1;
		}
		ConfigDataStaticActorPoolInfo configDataStaticActorPoolInfo = ConfigDataLoader.Instance.GetConfigDataStaticActorPoolInfo(configDataBattleSceneInfo.AttackStaticActorPoolId);
		if (configDataStaticActorPoolInfo == null)
		{
			return _1;
		}
		foreach (int filterParam in configDataStaticActorPoolInfo.FilterParams)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(filterParam);
			if (configDataCharacterInfo != null && configDataCharacterInfo.RelationalBasicCharacterId == _1)
			{
				return filterParam;
			}
		}
		return _1;
	}

	public FixedStoreItem GetCharSkinStoreItem(ConfigDataCharacterSkinInfo _1)
	{
		m_playerContext.GamePlayer._0024NTd();
		FixedStore fixedStore = m_playerContext.GamePlayer._0024duD(5);
		if (fixedStore == null)
		{
			return null;
		}
		foreach (FixedStoreItem item in fixedStore._0024kib())
		{
			if (!item._0024Gib())
			{
				continue;
			}
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item._0024MHb().ItemId);
			if (configDataItemInfo != null && configDataItemInfo.FunType == ItemFunType.ItemFunType_AddCharacterSkin && configDataItemInfo.FunParams.Count > 0)
			{
				int num = configDataItemInfo.FunParams.get_Item(0);
				if (ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(num) == _1 && item.ShowEndTime >= GameStaticVar.playerContext.GetCurrServerTime() && item.ShowStartTime <= GameStaticVar.playerContext.GetCurrServerTime())
				{
					return item;
				}
			}
		}
		return null;
	}

	public bool OnBuySkinGoods(FixedStoreItem _1, Action<int, int, int, List<BagItem>> _1)
	{
		int num = 5;
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(num);
		if (configDataStoreInfo == null)
		{
			Debug.Log("Miss Store: StoreId_SkinHero");
			return false;
		}
		if (configDataStoreInfo.Type == StoreType.StoreType_Fixed)
		{
			FixedStore fixedStore = GameStaticVar.gamePlayer._0024duD(num);
			if (fixedStore == null)
			{
				Debug.Log("Miss FixedStore:" + num);
				return false;
			}
			int num2 = _1._0024mHb();
			FixedStoreItem fixedStoreItem = fixedStore._0024lib(_1._0024mHb());
			if (fixedStoreItem == null)
			{
				Debug.Log("in OnBuySkinGoods, Miss StoreItem:" + num2);
				return false;
			}
			if (fixedStoreItem._0024wHb())
			{
				Debug.Log("in OnBuySkinGoods, SelOut StoreItem:" + num2);
				return false;
			}
			fixedStoreItem._0024MHb();
			int _2 = int.MinValue;
			if (GameStaticVar.gamePlayer._0024ywd(fixedStore, fixedStoreItem, 1, out _2))
			{
				StoreBuyFixItemNetTask storeBuyFixItemNetTask = new StoreBuyFixItemNetTask(num, num2, -1, 1);
				storeBuyFixItemNetTask.OnAck = _1;
				storeBuyFixItemNetTask.Start();
				return true;
			}
			OnStoreError(_2, fixedStoreItem);
		}
		return false;
	}

	public void OnStoreError(int _1, FixedStoreItem _1)
	{
		switch (_1)
		{
		case 2006:
		case 3001:
			CommonUtility.ShowErrorCodeStringInfo(_1);
			break;
		case 5002:
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo((int)_1._0024nHb());
			if (configDataItemInfo != null)
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_NotEnough), ConfigDataUtils._0024MGb(configDataItemInfo.ItemNameStrKey)));
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(_1);
			}
			break;
		}
		default:
			CommonUtility.ShowErrorCodeStringInfo(_1);
			break;
		}
	}

	private void CharacterSkinUIController_OnPutOnSkin(ConfigDataCharacterSkinInfo _1)
	{
		CharacterSkinChangeNetTask netTask = new CharacterSkinChangeNetTask(m_characterShowInfo.m_confInfo.ID, _1.ID);
		netTask.EventOnStop += (Task task) =>
		{
			if ((task as CharacterSkinChangeNetTask).Result == 0)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ChangeSkinSuccess));
				EnablePipelineStateMask(PipeLineStateMaskType.ChangeSkin);
				StartUpdatePipeLine();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(netTask.Result);
			}
		};
		netTask.Start();
	}

	private void CharacterSkinUIController_Change()
	{
		StartUpdatePipeLine();
	}

	private void CharacterSkinUIController_Offset(Vector3 _1)
	{
		m_playerSkin3DCtrl.UpdateRaoation(_1);
	}

	private void OnUnLockCb(UIControllerBase _1)
	{
		ConfigDataCharacterSkinInfo curSelSkinConf = m_mainCtrl.CurSelSkinConf;
		if (curSelSkinConf.UnlockItemId > 0)
		{
			if (!GameStaticVar.gamePlayer._0024DMD(curSelSkinConf.OwnCharShowInfo.OwnerCharId, curSelSkinConf.ID, out var _2))
			{
				TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
				return;
			}
			new CharacterSkinUnlockNetTask(curSelSkinConf.OwnCharShowInfo.OwnerCharId, curSelSkinConf.ID).Send((CharacterSkinUnlockNetTask characterSkinUnlockNetTask) =>
			{
				if (characterSkinUnlockNetTask.Result != 0)
				{
					TipWindowUITask.ShowTipWindow(characterSkinUnlockNetTask.Result, TipWindowUITask.TipType.Normal);
				}
				else
				{
					CharacterSkinUnLockUITask.StartTask(m_mainCtrl.CurSelSkinConf);
					UpdateView();
				}
			});
			return;
		}
		int missionId = curSelSkinConf.MissionId;
		if (missionId == 0)
		{
			Debug.LogError("OnUnLockCb curSkinId is zero !!!");
			return;
		}
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = GameStaticVar.gamePlayer._0024mxD(missionId);
		if (iLBGamePlayerProcessingMissionBase != null && iLBGamePlayerProcessingMissionBase._0024tHe())
		{
			MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(missionId);
			missionCompletedConfirmReqNetTask.EventOnStop += OnMissionCompletedConfirmAck;
			missionCompletedConfirmReqNetTask.Start();
		}
	}

	private void OnMissionCompletedConfirmAck(Task _1)
	{
		if (!(_1 is MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask))
		{
			Debug.LogError("MissionCompletedConfirmReqNetTask == null");
		}
		else if (missionCompletedConfirmReqNetTask.IsNetworkError)
		{
			Debug.LogError("MissionCompletedConfirmReqNetTask.IsNetworkError");
		}
		else if (missionCompletedConfirmReqNetTask.Result == 0)
		{
			CharacterSkinUnLockUITask.StartTask(m_mainCtrl.CurSelSkinConf);
			UpdateView();
		}
	}

	public new void ShowOrHideLayer(bool _1, SceneLayerBase _1)
	{
		if (_1 == null || _1 == null)
		{
			return;
		}
		if (_1)
		{
			if (_1.State != SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PushLayer(_1);
			}
		}
		else if (_1.State == SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PopLayer(_1);
		}
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		if (m_showMode == CharacterSkinShowMode.CharcterShow)
		{
			switch (m_characterMode)
			{
			case CharacterMode.ShowOther:
				AudioPlayUtility.PlayBackGroundMusic(ConfigDataUtils._0024oGb(ConfigableConstId.ConfigableConstId_SelectCardBGM));
				break;
			case CharacterMode.MyCharacter:
				AudioPlayUtility.PlayBackGroundMusic("BGM_Character_0");
				break;
			default:
				AudioPlayUtility.PlayBackGroundMusic("BGM_Character_0");
				break;
			}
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
}
