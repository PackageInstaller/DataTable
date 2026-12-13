using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using ProjectU.LogicBase.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SBSectFormationUITask(string _1) : FormationUITaskBase(_1)
{
	private class FormationSceneActorInfo
	{
		public NormalSceneActor SceneActor { get; private set; }

		public int CharacterId { get; private set; }

		public int OrganInsId { get; private set; }

		private FormationSceneActorInfo()
		{
		}

		public static FormationSceneActorInfo CreateCharacter(NormalSceneActor _1, int _1)
		{
			return new FormationSceneActorInfo
			{
				SceneActor = _1,
				CharacterId = _1,
				OrganInsId = 0
			};
		}

		public static FormationSceneActorInfo CreateOrgan(NormalSceneActor _1, int _1)
		{
			return new FormationSceneActorInfo
			{
				SceneActor = _1,
				CharacterId = 0,
				OrganInsId = _1
			};
		}
	}

	public class FormationActorTacticInfo
	{
		public int CharId;

		public int ActionValue;

		public int TacticId;

		public FormationActorTacticInfo(int _1, int _1, int _1)
		{
			CharId = _1;
			ActionValue = _1;
			TacticId = Math.Max(1, _1);
		}

		public FormationActorTacticInfo Clone()
		{
			return new FormationActorTacticInfo(CharId, ActionValue, TacticId);
		}
	}

	protected Action m_loadUIEndAction;

	protected bool m_isImport;

	private SBSectCityDefenceSimpleInfo m_defenceSimpleInfo;

	private SBSectCityDefenceSimpleInfo m_initDefenceSimpleInfo;

	private ConfigDataSelfBuildSectCityLevelInfo m_cityLevelInfo;

	private int m_currentSelectStrategyId;

	private readonly Dictionary<int, Grid2D> m_formationActors = new Dictionary<int, Grid2D>();

	private readonly List<int> m_formationActorCharIds = new List<int>(16);

	private readonly List<int> m_tempFormationActorCharIds = new List<int>(16);

	private readonly Dictionary<Grid2D, FormationSceneActorInfo> m_formationSceneActors = new Dictionary<Grid2D, FormationSceneActorInfo>();

	private readonly List<Grid2D> m_tempGrid2DList = new List<Grid2D>(64);

	private readonly HashSet<Grid2D> m_setupGridHashSet = new HashSet<Grid2D>();

	private readonly Dictionary<int, FormationActorTacticInfo> m_formationActorTacticInfos = new Dictionary<int, FormationActorTacticInfo>();

	private readonly List<FormationActorTacticInfo> m_allFormationActorTacticInfos = new List<FormationActorTacticInfo>(64);

	private readonly List<FormationActorTacticInfo> m_tempTacticInfoList = new List<FormationActorTacticInfo>(16);

	private readonly Dictionary<Grid2D, int> m_gridRepelStateDic = new Dictionary<Grid2D, int>();

	private readonly List<CharAssistUint> m_tempAssistActors = new List<CharAssistUint>(16);

	private readonly List<CharAssistUint> m_temp2AssistActors = new List<CharAssistUint>(16);

	private readonly Dictionary<int, int> m_historyFormationCharacters = new Dictionary<int, int>();

	private readonly int m_maxPoolSize = 16;

	private int m_incrementOrganInstanceId = 1;

	private int m_selectOrganInsId = -1;

	protected ConfigDataSelfBuildSectOrganLevelInfo m_selectOrganLevelInfo;

	private readonly Dictionary<int, Grid2D> m_formationOrgans = new Dictionary<int, Grid2D>();

	private readonly Dictionary<int, ConfigDataSelfBuildSectOrganLevelInfo> m_formationOrganInfo = new Dictionary<int, ConfigDataSelfBuildSectOrganLevelInfo>();

	private readonly Dictionary<int, int> m_formationOrganCount = new Dictionary<int, int>();

	private int m_currentAutoFormationIndex;

	private readonly List<ConfigDataSBSectAutoFormationInfo> m_autoFormationInfoList = new List<ConfigDataSBSectAutoFormationInfo>();

	protected SceneLayerBase m_tacticLayer;

	protected SBSectFormationTacticUIController m_tacticUICtrl;

	protected bool m_formationHasChanged;

	private SBSectOrganDecsUIController m_organDecsUIController;

	protected const string ParamKeyDefenseInfo = "DefenseInfo";

	protected const string ParamKeyLoadUIEndAction = "LoadUIEndAction";

	protected const string ParamKeyIsImport = "IsImport";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[7]
	{
		new LayerDesc
		{
			m_layerName = "FormationUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleSBVBeastPrefab/SBVBeastBattleFormationUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "FormationActorInfoUI",
			m_layerResPath = ConstDefine.m_formationActorInfoUIResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "CharacterSkillSelect",
			m_layerResPath = ConstDefine.m_selectSkillResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "CharacterSelectSoulStonePack",
			m_layerResPath = ConstDefine.s_selectSoulStonePackResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "CharacterSelectAccessories",
			m_layerResPath = ConstDefine.s_selectAccessoriesResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "SBSectFormationTactic",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleSBVBeastPrefab/SBVBeastBattleWindowsUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "SBSectFormationOrganDecsUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleSBVBeastPrefab/OrganAndTrapDescUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[7]
	{
		new UIControllerDesc
		{
			m_ctrlName = "SBSectFormationUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SBSectFormationUIController"),
			m_attachLayerName = "FormationUI"
		},
		new UIControllerDesc
		{
			m_ctrlName = "FormationActorInfoUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FormationActorInfoUIController"),
			m_attachLayerName = "FormationActorInfoUI"
		},
		new UIControllerDesc
		{
			m_ctrlName = "CharacterSelectSkillUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterSelectSkillUIController"),
			m_attachLayerName = "CharacterSkillSelect"
		},
		new UIControllerDesc
		{
			m_ctrlName = "SelectSoulStonePackUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SelectSoulStonePackUIController"),
			m_attachLayerName = "CharacterSelectSoulStonePack"
		},
		new UIControllerDesc
		{
			m_ctrlName = "SelectAccessoriesUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SelectAccessoriesUIController"),
			m_attachLayerName = "CharacterSelectAccessories"
		},
		new UIControllerDesc
		{
			m_ctrlName = "SBSectFormationTacticUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SBSectFormationTacticUIController"),
			m_attachLayerName = "SBSectFormationTactic"
		},
		new UIControllerDesc
		{
			m_ctrlName = "SBSectOrganDecsUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SBSectOrganDecsUIController"),
			m_attachLayerName = "SBSectFormationOrganDecsUI"
		}
	};

	private SBSectFormationUIController FormationUICtrl => m_formationUICtrlBase as SBSectFormationUIController;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SBSectFormationUITask StartUITask(SBSectCityDefenceSimpleInfo _1, bool _1 = false, UIIntent _1 = null, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SBSectFormationUITask).Name);
		uIIntentReturnable.SetParam("DefenseInfo", _1);
		uIIntentReturnable.SetParam("LoadUIEndAction", _1);
		uIIntentReturnable.SetParam("IsImport", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as SBSectFormationUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_initDefenceSimpleInfo = uIIntentCustom.GetClassParam<SBSectCityDefenceSimpleInfo>("DefenseInfo");
			m_loadUIEndAction = uIIntentCustom.GetClassParam<Action>("LoadUIEndAction");
			m_isImport = uIIntentCustom.GetStructParam<bool>("IsImport");
		}
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.DefendFormation);
		}
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.DefendFormation);
		}
		return base.OnResume(_1, _1);
	}

	protected override void OnPause()
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.DefendFormation);
		}
		base.OnPause();
	}

	protected override void OnStop()
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.DefendFormation);
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		FormationUICtrl.SetButtonClickListener("m_saveButton", FormationSaveButtonClick);
		FormationUICtrl.SetButtonClickListener("m_backButton", ReturnButtonClick);
		FormationUICtrl.SetButtonClickListener("m_changeStrategyButton", OnClickChangeStrategy);
		FormationUICtrl.SetButtonClickListener("m_resetButton", OnClickResetFormation);
		FormationUICtrl.SetButtonClickListener("m_autoFormationButton", OnClickAutoFormation);
		FormationUICtrl.SetButtonClickListener("m_tacticButton", OnClickBattleTactic);
		FormationUICtrl.EventOnClickOrganItem += OnOrganItemClick;
		FormationUICtrl.EventOnOrganItemDragBegin += OnOrganItemDragBegin;
		FormationUICtrl.EventOnOrganItemDragEnd += OnOrganItemDragEnd;
		FormationUICtrl.AssistUICtrl.SetButtonClickListener("m_targetButton", OnAssistItemButtonClick);
		FormationUICtrl.AssistUICtrl.EventOnBattleAssistSelect += EventOnBattleAssistSelect;
		FormationUICtrl.AssistDetailUICtrl.EventOnBattleAssistReplace += EventOnBattleAssistReplace;
		m_tacticUICtrl = m_uiCtrlArray[5] as SBSectFormationTacticUIController;
		m_tacticUICtrl.SetButtonClickListener("m_closeButton", OnClickCloseBattleTactic);
		m_tacticUICtrl.SetButtonClickListener("m_backBGButton", OnClickCloseBattleTactic);
		m_tacticUICtrl.SetButtonClickListener("m_confirmButton", OnClickConfirmBattleTactic);
		m_organDecsUIController = m_uiCtrlArray[6] as SBSectOrganDecsUIController;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		if (m_layerArray.Length > 5)
		{
			m_tacticLayer = m_layerArray[5];
			UIUtility.SetLayerProperty(m_tacticLayer, 100);
			UIUtility.SetLayerProperty(m_layerArray[6], 100);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_enablePreBattleQuickChange = false;
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override void StartLoadDynamicRes()
	{
		base.StartLoadDynamicRes();
		foreach (KeyValuePair<int, Grid2D> formationActor in m_formationActors)
		{
			int key = formationActor.Key;
			int weaponGrade = m_playerContext.GetWeaponGrade(formationActor.Key);
			int num = m_playerContext.GetSkinId(formationActor.Key);
			if (num == 0)
			{
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(key);
				if (configDataCharacterInfo != null)
				{
					num = configDataCharacterInfo.CharacterShowId;
				}
			}
			Singleton<LoaderManager>.Instance.AddLoader(new LoaderCharacterBase(key, weaponGrade, num));
		}
		m_loadingDynamicResCorutineCount++;
		Singleton<LoaderManager>.Instance.StartLoad(() =>
		{
			m_loadingDynamicResCorutineCount--;
			OnLoadDynamicResCompleted();
		}, _1: true);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		FormationUICtrl.AssistUICtrl.EventOnBattleAssistSelect -= EventOnBattleAssistSelect;
		FormationUICtrl.AssistDetailUICtrl.EventOnBattleAssistReplace -= EventOnBattleAssistReplace;
	}

	protected override void UpdateView()
	{
		base.UpdateView();
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			InitFromDefenseInfo(m_initDefenceSimpleInfo, m_isImport);
		}
		FormationUICtrl.SetCityLevelInfo(m_cityLevelInfo);
		UpdateInfo();
		ConfigDataSelfBuildSectBattleInfo configDataSelfBuildSectBattleInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectBattleInfo(m_battleSceneInfo.ID);
		if (configDataSelfBuildSectBattleInfo != null)
		{
			FormationUICtrl.UpdateFormationWinCondition(configDataSelfBuildSectBattleInfo.DefendWinDesc);
		}
		FormationUICtrl.UpdateStrategyInfo(m_currentSelectStrategyId);
		ShowOrHideSetupEfx(_1: true);
		AudioPlayUtility.PlayBackGroundMusic(m_battleSceneInfo.FormationBGM);
		PostDelayTicksExecuteAction(EventOnFireLoadUIEndEvent, 1uL);
	}

	protected override void ChangeSkillButtonClick(UIControllerBase _1)
	{
		if (IsDraging)
		{
			return;
		}
		if (!m_playerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_ChangeSkillInUI, out var _))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_ChangeSkillInUI);
		}
		else
		{
			if (m_selectCharacterId == -1)
			{
				return;
			}
			StaticActor staticActorFollowId = GetStaticActorFollowId(m_selectCharacterId);
			if (staticActorFollowId != null)
			{
				if (m_characterSelectSkillUILayer.State != SceneLayerBase.LayerState.InStack)
				{
					SceneManager.Instance.PushLayer(m_characterSelectSkillUILayer);
				}
				CharacterShowInfo characterShowInfo = new CharacterShowInfo(staticActorFollowId, _1: true);
				m_characterSelectSkillUICtrl.UpdateCharacterView(characterShowInfo, CharacterSelectChgType.SBSect);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CannotChangeActorSkillTip);
			}
		}
	}

	protected override void OnChangeSoulStoneBtnClick()
	{
	}

	protected override void OnChangeAccessoriesBtnClick()
	{
	}

	private void EventOnFireLoadUIEndEvent()
	{
		if (m_loadUIEndAction != null)
		{
			m_loadUIEndAction();
			m_loadUIEndAction = null;
		}
	}

	protected override void OnFilterButtonClick(UIControllerBase _1)
	{
		if (!IsDraging)
		{
			CloseAssistRelatePanel();
			base.OnFilterButtonClick(_1);
		}
	}

	protected override void EventOnCharacterSelectSkill_OnSkillSelect(int _1, int _1, bool _1, bool _1, string _1)
	{
		if (!IsDraging)
		{
			if (m_selectCharacterId != _1)
			{
				CharacterSelectSkill_OnReturn();
				return;
			}
			StaticActor staticActorFollowId = GetStaticActorFollowId(m_selectCharacterId);
			ChangeSkillButtonClick(null);
			m_actorInfoCtrl.ShowAndUpdateInfo(staticActorFollowId, null, m_enablePreBattleQuickChange, _1: false, GetCharacterDetailDataType());
			FormationUICtrl.UpdateFormationActorTotalPower(GetCurrentTotalBattlePower());
		}
	}

	protected override bool IsSoulStonePackInFormation(SoulPlanInfo _1)
	{
		long[] soulInstanceIds = _1.m_soulInstanceIds;
		foreach (long num in soulInstanceIds)
		{
			if (m_playerContext.GamePlayer._0024zCD(num))
			{
				int key = m_playerContext.GamePlayer._0024ZCD(num);
				if (m_formationActors.ContainsKey(key))
				{
					return true;
				}
			}
		}
		return false;
	}

	protected override void OnSelectSoulStonePackConfirm(int _1, int _1)
	{
		if (!IsDraging)
		{
			if (m_selectCharacterId != _1)
			{
				OnSelectSoulStonePackPanelClose();
				return;
			}
			StaticActor staticActorFollowId = GetStaticActorFollowId(m_selectCharacterId);
			m_playerContext.GamePlayer._0024iXd(_1, staticActorFollowId._0024QeC());
			OnChangeSoulStoneBtnClick();
			m_actorInfoCtrl.ShowAndUpdateInfo(staticActorFollowId, null, m_enablePreBattleQuickChange, _1: false, GetCharacterDetailDataType());
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SuccessfulReplacement));
			FormationUICtrl.UpdateFormationActorTotalPower(GetCurrentTotalBattlePower());
		}
	}

	protected override List<int> GetFormationCharIdList()
	{
		m_tempFormationActorCharIds.Clear();
		m_tempFormationActorCharIds.AddRange(m_formationActorCharIds);
		return m_tempFormationActorCharIds;
	}

	protected override void OnSelectAccessoryConfirm(int _1, CharacterEquipType _1, long _1)
	{
		if (!IsDraging)
		{
			if (m_selectCharacterId != _1)
			{
				OnSelectAccessoriesPanelClose();
				return;
			}
			InstanceBagItem instanceBagItem = m_playerContext.GamePlayer._0024lcD<InstanceBagItem>(_1);
			StaticActor staticActorFollowId = GetStaticActorFollowId(m_selectCharacterId);
			staticActorFollowId._0024Ahd(instanceBagItem);
			m_actorInfoCtrl.ShowAndUpdateInfo(staticActorFollowId, null, m_enablePreBattleQuickChange, _1: false, GetCharacterDetailDataType());
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SuccessfulReplacement));
			OnChangeAccessoriesBtnClick();
			FormationUICtrl.UpdateFormationActorTotalPower(GetCurrentTotalBattlePower());
		}
	}

	protected override void OnApplyJewelryPlan(int _1, JewelryPlanInfo _1)
	{
		if (!IsDraging)
		{
			if (m_selectCharacterId == _1)
			{
				CloseAssistRelatePanel();
				OnChangeAccessoriesBtnClick();
				StaticActor staticActorFollowId = GetStaticActorFollowId(m_selectCharacterId);
				m_actorInfoCtrl.ShowAndUpdateInfo(staticActorFollowId, null, m_enablePreBattleQuickChange, _1: false, GetCharacterDetailDataType());
			}
			else
			{
				OnSelectAccessoriesPanelClose();
			}
			FormationUICtrl.UpdateFormationActorTotalPower(GetCurrentTotalBattlePower());
		}
	}

	private void EventOnBattleAssistSelect(int _1)
	{
		if (!IsDraging)
		{
			FormationUICtrl.AssistDetailUICtrl.UpdateInfo(_1, _1 != m_currentSelectAssist, GetFormationCharIdList());
		}
	}

	private void EventOnBattleAssistReplace(int _1)
	{
		if (IsDraging)
		{
			return;
		}
		if (m_currentSelectAssist != _1)
		{
			MarkFormationHasChanged();
		}
		m_currentSelectAssist = _1;
		FormationUICtrl.AssistDetailUICtrl.ShowOrHideAssistDetailPanel(false, false);
		m_tempAssistActors.Clear();
		foreach (int formationActorCharId in m_formationActorCharIds)
		{
			m_tempAssistActors.Add(new CharAssistUint
			{
				m_charId = formationActorCharId
			});
		}
		bool flag = BattleAssistHelper._0024wDb(_1, m_tempAssistActors, out var _);
		FormationUICtrl.AssistUICtrl.UpdateInfo(m_battleAssistList, _1, flag, GetFormationCharIdList());
	}

	private void OnAssistItemButtonClick(UIControllerBase _1)
	{
		if (!IsDraging)
		{
			HideActorInfoUI();
			FormationUICtrl.AssistUICtrl.ShowOrHideAssistsPanel();
		}
	}

	private void FormationSaveButtonClick(UIControllerBase _1)
	{
		if (IsDraging)
		{
			return;
		}
		if (m_formationActorCharIds.Count <= 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SBSectFormationNeedCharTip);
			return;
		}
		SortOutTacticInfo();
		if (m_defenceSimpleInfo == null)
		{
			m_defenceSimpleInfo = new SBSectCityDefenceSimpleInfo();
		}
		m_defenceSimpleInfo.Id = m_cityLevelInfo.CityId;
		m_defenceSimpleInfo.Strategy = m_currentSelectStrategyId;
		m_defenceSimpleInfo.BattleAssistId = m_currentSelectAssist;
		m_defenceSimpleInfo.CharSimpleInfos.Clear();
		foreach (int formationActorCharId in m_formationActorCharIds)
		{
			FormationActorTacticInfo tacticInfo = GetTacticInfo(formationActorCharId);
			if (tacticInfo != null && m_formationActors.TryGetValue(formationActorCharId, out var value))
			{
				SBSectDefenceCharSimpleInfo sBSectDefenceCharSimpleInfo = new SBSectDefenceCharSimpleInfo();
				sBSectDefenceCharSimpleInfo.CharId = formationActorCharId;
				sBSectDefenceCharSimpleInfo.ActionValue = tacticInfo.ActionValue;
				sBSectDefenceCharSimpleInfo.Position = value;
				sBSectDefenceCharSimpleInfo.AiTacticId = tacticInfo.TacticId;
				m_defenceSimpleInfo.CharSimpleInfos.Add(sBSectDefenceCharSimpleInfo);
			}
		}
		m_defenceSimpleInfo.OrganSimpleInfos.Clear();
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectOrganLevelInfo> item in m_formationOrganInfo)
		{
			if (m_formationOrgans.TryGetValue(item.Key, out var value2))
			{
				SBSectDefenceOrganSimpleInfo sBSectDefenceOrganSimpleInfo = new SBSectDefenceOrganSimpleInfo();
				sBSectDefenceOrganSimpleInfo.Id = item.Value.OrganId;
				sBSectDefenceOrganSimpleInfo.Position = value2;
				m_defenceSimpleInfo.OrganSimpleInfos.Add(sBSectDefenceOrganSimpleInfo);
			}
		}
		new SBSectSaveCityDefenceInfoReqNetTask(m_defenceSimpleInfo).Send((SBSectSaveCityDefenceInfoReqNetTask sBSectSaveCityDefenceInfoReqNetTask) =>
		{
			if (sBSectSaveCityDefenceInfoReqNetTask.Result == 0)
			{
				m_formationHasChanged = false;
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SBSectFormationSaveSuccessTip);
			}
		});
	}

	private void ReturnButtonClick(UIControllerBase _1)
	{
		if (!IsDraging)
		{
			Action action = () =>
			{
				LoadingUITask.StartLoadingUITask(LoadingType.Normal, Return2World);
			};
			if (m_formationHasChanged)
			{
				MessageBox.Show(StringTableId.StringTableId_SBSectFormationWillLoseTip, action, null);
			}
			else
			{
				action();
			}
		}
	}

	private void Return2World()
	{
		UIManager.Instance.StopUITaskByGroup(5);
		Singleton<BattleSceneManager>.Instance.Stop();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("IsDefendSetting", true);
		dictionary.Add("SelectCityId", m_cityLevelInfo.CityId);
		Singleton<HappeningManager>.Instance.RecordBattleEndStep(BattleType.BattleType_SelfBuildSect, dictionary, _1: false);
		CommonUITask.Instance.EnterWorldMap();
	}

	private void OnClickChangeStrategy(UIControllerBase _1)
	{
		SBSectDefenseStrategyUITask.StartUITaskInBattle(m_cityLevelInfo.ID, m_currentSelectStrategyId, null, null, OnSelectDefenseStrategy);
	}

	private void OnSelectDefenseStrategy(int _1)
	{
		if (_1 != m_currentSelectStrategyId)
		{
			MarkFormationHasChanged();
		}
		m_currentSelectStrategyId = _1;
		FormationUICtrl.UpdateStrategyInfo(m_currentSelectStrategyId);
	}

	private void RemoveAllSceneActor()
	{
		m_tempGrid2DList.Clear();
		m_tempGrid2DList.AddRange(m_formationSceneActors.Keys);
		foreach (Grid2D tempGrid2D in m_tempGrid2DList)
		{
			RemoveActor(tempGrid2D);
		}
		m_formationSceneActors.Clear();
		m_formationActorCharIds.Clear();
		m_formationActors.Clear();
		m_formationOrgans.Clear();
		m_formationOrganInfo.Clear();
		m_formationOrganCount.Clear();
	}

	private void OnClickResetFormation(UIControllerBase _1)
	{
		MessageBox.Show(StringTableId.StringTableId_SBSectClearFormationTip, () =>
		{
			RemoveAllSceneActor();
			UpdateInfo();
		}, null);
	}

	private bool TryAddCharacter(Grid2D _1)
	{
		int num = 0;
		foreach (FormationStaticActor canFormationActor in m_canFormationActors)
		{
			if (!m_formationActors.ContainsKey(canFormationActor.CharacterId) && !SBSectFormationUIUtility.CheckIsLockedFormationCharId(m_cityLevelInfo.CityId, canFormationActor.CharacterId))
			{
				num = canFormationActor.CharacterId;
				break;
			}
		}
		if (num == 0)
		{
			return false;
		}
		if (TryAddCharacter(_1, num))
		{
			AddTacticInfo(num);
			return true;
		}
		return false;
	}

	private bool TryAddCharacter(Grid2D _1, int _1)
	{
		if (_1 == 0)
		{
			return false;
		}
		if (IsOutOfFormationActorCount())
		{
			return false;
		}
		if (m_formationActors.ContainsKey(_1))
		{
			return false;
		}
		if (SBSectFormationUIUtility.CheckIsLockedFormationCharId(m_cityLevelInfo.CityId, _1))
		{
			return false;
		}
		RefreshGridRepel();
		if (CheckGridRepelValid(_1))
		{
			m_formationActors.Add(_1, _1);
			m_formationActorCharIds.Add(_1);
			int weaponGrade = m_playerContext.GetWeaponGrade(_1);
			int skinId = m_playerContext.GetSkinId(_1);
			LoaderCharacterBase loaderCharacterBase = new LoaderCharacterBase(_1, weaponGrade, skinId);
			Singleton<LoaderManager>.Instance.AddLoader(loaderCharacterBase);
			Singleton<LoaderManager>.Instance.StartLoad(() =>
			{
				CreateSceneCharacter(_1, _1);
			});
			return true;
		}
		return false;
	}

	private bool TryAddOrgan(Grid2D _1, int _1)
	{
		if (_1 == 0)
		{
			return false;
		}
		if (!SBSectMechanismUIUtil.IsOrganUnlock(_1))
		{
			return false;
		}
		if (IsOutOfFormationOrganCount(_1))
		{
			return false;
		}
		RefreshGridRepel(_1);
		if (CheckGridRepelValid(_1))
		{
			int organLevel = SBSectMechanismUIUtil.GetOrganLevel(_1);
			organLevel = Math.Max(organLevel, 1);
			ConfigDataSelfBuildSectOrganLevelInfo organLevelConfig = SBSectMechanismUIUtil.GetOrganLevelConfig(_1, organLevel);
			int charId = organLevelConfig.CharacterId;
			if (charId == 0 && organLevelConfig.FacilitieId > 0)
			{
				ConfigDataFacilitieInfo configDataFacilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(organLevelConfig.FacilitieId);
				if (configDataFacilitieInfo != null)
				{
					charId = configDataFacilitieInfo.CharacterID;
				}
			}
			if (charId == 0)
			{
				return false;
			}
			int organInsId = m_incrementOrganInstanceId++;
			m_formationOrgans.set_Item(organInsId, _1);
			m_formationOrganInfo.set_Item(organInsId, organLevelConfig);
			int value = 0;
			if (m_formationOrganCount.TryGetValue(_1, out value))
			{
				m_formationOrganCount.set_Item(_1, value + 1);
			}
			else
			{
				m_formationOrganCount.set_Item(_1, 1);
			}
			LoaderCharacterBase loaderCharacterBase = new LoaderCharacterBase(charId, 0, 0);
			Singleton<LoaderManager>.Instance.AddLoader(loaderCharacterBase);
			Singleton<LoaderManager>.Instance.StartLoad(() =>
			{
				CreateSceneOrgan(_1, charId, organInsId);
			});
			return true;
		}
		return false;
	}

	private void OnClickAutoFormation(UIControllerBase _1)
	{
		RemoveAllSceneActor();
		if (m_autoFormationInfoList.Count <= 0)
		{
			return;
		}
		m_currentAutoFormationIndex %= m_autoFormationInfoList.Count;
		foreach (AutoFormationInfo autoFormation in m_autoFormationInfoList.get_Item(m_currentAutoFormationIndex).AutoFormationList)
		{
			Grid2D grid2D = new Grid2D(autoFormation.X, autoFormation.Y);
			switch (autoFormation.Type)
			{
			case SBSectAutoFormationType.SBSectAutoFormationType_Character:
				TryAddCharacter(grid2D);
				break;
			case SBSectAutoFormationType.SBSectAutoFormationType_Organ:
				TryAddOrgan(grid2D, autoFormation.ParamValue);
				break;
			}
		}
		MarkFormationHasChanged();
		UpdateInfo();
		m_currentAutoFormationIndex++;
	}

	private void OnClickBattleTactic(UIControllerBase _1)
	{
		if (m_tacticLayer != null && m_tacticLayer.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_tacticLayer);
		}
		PlayUIProcess(m_tacticUICtrl.CreateUIProcess(_1: true));
		SortOutTacticInfo();
		m_tempTacticInfoList.Clear();
		foreach (FormationActorTacticInfo allFormationActorTacticInfo in m_allFormationActorTacticInfos)
		{
			if (m_formationActors.ContainsKey(allFormationActorTacticInfo.CharId))
			{
				m_tempTacticInfoList.Add(allFormationActorTacticInfo);
			}
		}
		m_tacticUICtrl.UpdateView(m_tempTacticInfoList, m_cityLevelInfo.MaxActor);
	}

	private bool TacticInfoHasChanged()
	{
		bool result = false;
		foreach (FormationActorTacticInfo item in m_tacticUICtrl.GetAllTacticInfo())
		{
			if (m_formationActorTacticInfos.TryGetValue(item.CharId, out var value) && (value.ActionValue != item.ActionValue || value.TacticId != item.TacticId))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private void OnClickCloseBattleTactic(UIControllerBase _1)
	{
		if (TacticInfoHasChanged())
		{
			MessageBox.Show(StringTableId.StringTableId_SBSectFormationTacticLoseTip, CloseBattleTacticUI, null);
		}
		else
		{
			CloseBattleTacticUI();
		}
	}

	private void CloseBattleTacticUI()
	{
		PlayUIProcess(m_tacticUICtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			if (m_tacticLayer != null && m_tacticLayer.State == SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PopLayer(m_tacticLayer);
			}
		});
	}

	private void OnClickConfirmBattleTactic(UIControllerBase _1)
	{
		if (TacticInfoHasChanged())
		{
			foreach (FormationActorTacticInfo item in m_tacticUICtrl.GetAllTacticInfo())
			{
				if (m_formationActorTacticInfos.TryGetValue(item.CharId, out var value))
				{
					value.ActionValue = item.ActionValue;
					value.TacticId = item.TacticId;
				}
			}
			MarkFormationHasChanged();
		}
		CloseBattleTacticUI();
	}

	protected override CharacterDetailDataType GetCharacterDetailDataType()
	{
		return CharacterDetailDataType.SBSect;
	}

	protected override void OnHeroItemClick(int _1, string _1)
	{
		base.OnHeroItemClick(_1, _1);
		CloseAssistRelatePanel();
	}

	protected override void OnHeroItemDragBegin(int _1, string _1)
	{
		if (!IsDraging)
		{
			CloseAssistRelatePanel();
			base.OnHeroItemDragBegin(_1, _1);
			m_selectCharacterId = _1;
			UpdateGridRepelEffect();
		}
	}

	protected override void OnHeroItemDragEnd(Vector2 _1)
	{
		base.OnHeroItemDragEnd(_1);
		if (m_selectCharacterId == -1)
		{
			return;
		}
		bool positionByScreenPosition = MonoSingleton<BattleSceneCameraManager>.Instance.GetPositionByScreenPosition(_1, out var _2);
		if ((!CheckDragIsDrop(_1) & positionByScreenPosition) && CheckIsFormationGrid(_2, out var _3))
		{
			if (m_formationSceneActors.TryGetValue(_3, out var value))
			{
				if (value.CharacterId > 0)
				{
					RemoveActor(_3);
					AddCharacter(_3, m_selectCharacterId);
				}
				else
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SBSectFormationFailedTip);
				}
			}
			else if (CheckGridRepelValid(_3))
			{
				if (IsOutOfFormationActorCount())
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_FormationActorNumEnough);
				}
				else
				{
					AddCharacter(_3, m_selectCharacterId);
				}
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SBSectFormationFailedTip);
			}
		}
		m_selectCharacterId = -1;
		UpdateGridRepelEffect();
	}

	protected void OnOrganItemClick(ConfigDataSelfBuildSectOrganLevelInfo _1)
	{
		ShowOrganItemDescPanel(_1);
		CloseAssistRelatePanel();
		CharacterSelectSkill_OnReturn();
		OnSelectSoulStonePackPanelClose();
		OnSelectAccessoriesPanelClose();
	}

	protected void ShowOrganItemDescPanel(ConfigDataSelfBuildSectOrganLevelInfo _1)
	{
		if (_1 != null)
		{
			base.HideActorInfoUI();
			if (m_layerArray[6].State != SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PushLayer(m_layerArray[6]);
			}
			m_organDecsUIController.ShowAndUpdateUIByConfig(_1.ID, Input.mousePosition);
		}
	}

	protected void HideOrganInfoUI()
	{
		m_organDecsUIController.ShowUI(false, true);
		if (m_layerArray[6].State == SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PopLayer(m_layerArray[6]);
		}
	}

	protected void OnOrganItemDragBegin(ConfigDataSelfBuildSectOrganLevelInfo _1)
	{
		if (!IsDraging)
		{
			CloseAssistRelatePanel();
			base.OnHeroItemDragBegin(_1.OrganId, null);
			m_selectOrganLevelInfo = _1;
			UpdateGridRepelEffect();
		}
	}

	protected void OnOrganItemDragEnd(Vector2 _1)
	{
		base.OnHeroItemDragEnd(_1);
		if (m_selectOrganLevelInfo == null)
		{
			return;
		}
		bool positionByScreenPosition = MonoSingleton<BattleSceneCameraManager>.Instance.GetPositionByScreenPosition(_1, out var _2);
		if ((!CheckDragIsDrop(_1) & positionByScreenPosition) && CheckIsFormationGrid(_2, out var _3))
		{
			if (CheckGridRepelValid(_3) && !m_formationSceneActors.ContainsKey(_3))
			{
				AddOrgan(_3, m_selectOrganLevelInfo);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SBSectFormationFailedTip);
			}
		}
		m_selectOrganLevelInfo = null;
		UpdateGridRepelEffect();
	}

	protected override void EventOnFingerClick(Vector2 _1)
	{
		if (!MonoSingleton<BattleSceneCameraManager>.Instance.GetGrid2DByScreenPosition(_1, out var _2))
		{
			HideActorInfoUI();
			m_selectCharacterId = -1;
			CloseAssistRelatePanel();
			Singleton<BattleSceneGridManager>.Instance.ShowOrHideClickGrid(false);
			return;
		}
		if (m_formationSceneActors.TryGetValue(_2, out var value))
		{
			ConfigDataSelfBuildSectOrganLevelInfo value2;
			if (value.CharacterId > 0)
			{
				m_selectCharacterId = value.CharacterId;
				StaticActor staticActorFollowId = GetStaticActorFollowId(m_selectCharacterId);
				m_actorInfoCtrl.ShowAndUpdateInfo(staticActorFollowId, Input.mousePosition, m_enablePreBattleQuickChange, _1: false, GetCharacterDetailDataType());
			}
			else if (value.OrganInsId > 0 && m_formationOrganInfo.TryGetValue(value.OrganInsId, out value2))
			{
				ShowOrganItemDescPanel(value2);
			}
		}
		else
		{
			int num = 0;
			foreach (BattleSceneActorSetupInfo charActorSetup in m_battleSceneInfo.CharActorSetups)
			{
				if (charActorSetup.X == _2.X && charActorSetup.Y == _2.Y)
				{
					num = charActorSetup.CharacterId;
					break;
				}
			}
			if (num > 0)
			{
				m_actorInfoCtrl.ShowAndUpdateInfoWithCharId(num, m_battleSceneInfo.DefaultNpcLevel, Input.mousePosition, _1: false);
			}
			else
			{
				HideActorInfoUI();
				m_selectCharacterId = -1;
			}
		}
		Singleton<BattleSceneGridManager>.Instance.ShowOrHideClickGrid(_1: true, _2);
		CloseAssistRelatePanel();
		base.EventOnFingerClick(_1);
	}

	protected override void EventOnFingerDragBegin(Vector2 _1)
	{
		if (IsDraging)
		{
			return;
		}
		m_selectCharacterId = -1;
		m_selectOrganInsId = -1;
		if (MonoSingleton<BattleSceneCameraManager>.Instance.GetGrid2DByScreenPosition(_1, out var _2) && m_formationSceneActors.ContainsKey(_2))
		{
			m_sourceLocation = _2;
			IsDraging = true;
			ShowOrHideSceneActor(_1: false, _2);
			if (m_formationSceneActors.TryGetValue(_2, out var value))
			{
				if (value.CharacterId > 0)
				{
					m_selectCharacterId = value.CharacterId;
					FormationUICtrl.SetDragImagePos(_1);
					FormationUICtrl.UpdateDragImageInfo(GetStaticActorFollowId(m_selectCharacterId), m_playerContext.GamePlayer._0024PeD());
				}
				ConfigDataSelfBuildSectOrganLevelInfo value2 = null;
				if (value.OrganInsId > 0 && m_formationOrganInfo.TryGetValue(value.OrganInsId, out value2))
				{
					m_selectOrganInsId = value.OrganInsId;
					FormationUICtrl.SetDragOrganItemPos(_1);
					FormationUICtrl.SetDragOrganItemInfo(value2.OrganId);
				}
			}
			UpdateGridRepelEffect();
		}
		CloseAssistRelatePanel();
		base.EventOnFingerDragBegin(_1);
	}

	protected override void EventOnFingerDrag(Vector2 _1)
	{
		if (IsDraging)
		{
			if (m_selectCharacterId > 0)
			{
				FormationUICtrl.SetDragImagePos(_1);
			}
			else if (m_selectOrganInsId > 0)
			{
				FormationUICtrl.SetDragOrganItemPos(_1);
			}
		}
	}

	protected override void EventOnFingerDragEnd(Vector2 _1)
	{
		base.EventOnFingerDragEnd(_1);
		if (!IsDraging)
		{
			return;
		}
		FormationUICtrl.ReleaseDragOrganItem();
		MonoSingleton<BattleSceneCameraManager>.Instance.GetPositionByScreenPosition(_1, out var _2);
		if (!CheckDragIsDrop(_1) && CheckIsFormationGrid(_2, out var _3))
		{
			if (Grid2D._0024afb(m_sourceLocation, _3))
			{
				if (m_formationSceneActors.ContainsKey(_3))
				{
					ChangeActorPose(m_sourceLocation, _3);
				}
				else if (CheckGridRepelValid(_3))
				{
					MoveActor(m_sourceLocation, _3);
				}
				else
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SBSectFormationFailedTip);
				}
			}
			ShowOrHideSceneActor(_1: true, _3);
			ShowOrHideSceneActor(_1: true, m_sourceLocation);
		}
		else
		{
			RemoveActor(m_sourceLocation);
		}
		IsDraging = false;
		m_selectCharacterId = -1;
		m_selectOrganInsId = -1;
		UpdateInfo();
	}

	protected override void InitFormationActorList(int _1)
	{
		Singleton<ClassPoolManager>.Instance.ReleaseCollection(m_canFormationActors, _1: true);
		m_canFormationActors.Clear();
		int num = m_playerContext.GamePlayer._0024EFd(m_battleSceneInfo);
		IEnumerable<IStaticActor> enumerable = m_playerContext.GamePlayer._0024OhD(_1, num)._0024Lld();
		string userId = m_playerContext.GamePlayer._0024PeD();
		foreach (IStaticActor item in enumerable)
		{
			FormationStaticActor formationStaticActor = Singleton<ClassPoolManager>.Instance.Fetch<FormationStaticActor>();
			StaticActor staticActor = item as StaticActor;
			formationStaticActor.m_staticActor = staticActor;
			formationStaticActor.m_userId = userId;
			m_canFormationActors.Add(formationStaticActor);
		}
		m_canFormationActors.Sort((FormationStaticActor formationStaticActor2, FormationStaticActor formationStaticActor3) => (formationStaticActor2.BattlePower == formationStaticActor3.BattlePower) ? formationStaticActor2.CharacterId.CompareTo(formationStaticActor3.CharacterId) : formationStaticActor3.BattlePower.CompareTo(formationStaticActor2.BattlePower));
	}

	private void IncreaseGridRepel(Grid2D _1)
	{
		int value = 0;
		if (m_gridRepelStateDic.TryGetValue(_1, out value))
		{
			m_gridRepelStateDic.set_Item(_1, value + 1);
		}
		else
		{
			m_gridRepelStateDic.set_Item(_1, 1);
		}
	}

	private bool CheckGridRepelValid(Grid2D _1)
	{
		int value = 0;
		if (m_gridRepelStateDic.TryGetValue(_1, out value))
		{
			return value <= 0;
		}
		return true;
	}

	private void IncreaseGridRepel(Grid2D _1, int _1, int _1, List<Grid2D> _1)
	{
		if (!m_formationOrganInfo.TryGetValue(_1, out var value))
		{
			return;
		}
		ConfigDataSelfBuildSectOrganInfo configDataSelfBuildSectOrganInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(value.OrganId);
		if (configDataSelfBuildSectOrganInfo == null)
		{
			return;
		}
		if (configDataSelfBuildSectOrganInfo.IsGiantism)
		{
			foreach (GridOffset item in SkillFormHelper._0024Cy(SkillFormType.SkillFormType_Square1, null))
			{
				foreach (Grid2D item2 in _1)
				{
					IncreaseGridRepel(new Grid2D(_1.X + item.X - item2.X, _1.Y + item.Y - item2.Y));
				}
			}
		}
		else
		{
			foreach (Grid2D item3 in _1)
			{
				IncreaseGridRepel(new Grid2D(_1.X - item3.X, _1.Y - item3.Y));
			}
		}
		if (_1 <= 0)
		{
			return;
		}
		ConfigDataSelfBuildSectOrganRepelInfo configDataSelfBuildSectOrganRepelInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganRepelInfo((int)configDataSelfBuildSectOrganInfo.Type);
		if (configDataSelfBuildSectOrganRepelInfo != null)
		{
			foreach (SBSectOrganRepelInfo repelInfo in configDataSelfBuildSectOrganRepelInfo.RepelInfos)
			{
				if (repelInfo.Type != _1)
				{
					continue;
				}
				foreach (GridOffset item4 in SkillFormHelper._0024Cy((SkillFormType)repelInfo.Form, null))
				{
					foreach (Grid2D item5 in _1)
					{
						IncreaseGridRepel(new Grid2D(_1.X + item4.X - item5.X, _1.Y + item4.Y - item5.Y));
					}
				}
			}
		}
		configDataSelfBuildSectOrganRepelInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganRepelInfo(_1);
		if (configDataSelfBuildSectOrganRepelInfo == null)
		{
			return;
		}
		foreach (SBSectOrganRepelInfo repelInfo2 in configDataSelfBuildSectOrganRepelInfo.RepelInfos)
		{
			if (repelInfo2.Type != (int)configDataSelfBuildSectOrganInfo.Type)
			{
				continue;
			}
			List<GridOffset> list = SkillFormHelper._0024Cy((SkillFormType)repelInfo2.Form, null);
			if (configDataSelfBuildSectOrganInfo.IsGiantism)
			{
				foreach (GridOffset item6 in SkillFormHelper._0024Cy(SkillFormType.SkillFormType_Square1, null))
				{
					foreach (GridOffset item7 in list)
					{
						IncreaseGridRepel(new Grid2D(_1.X + item6.X - item7.X, _1.Y + item6.Y - item7.Y));
					}
				}
				continue;
			}
			foreach (GridOffset item8 in list)
			{
				IncreaseGridRepel(new Grid2D(_1.X - item8.X, _1.Y - item8.Y));
			}
		}
	}

	private void RefreshGridRepel(int _1 = 0)
	{
		int num = -1;
		List<Grid2D> tempGrid2DList = m_tempGrid2DList;
		tempGrid2DList.Clear();
		tempGrid2DList.Add(Grid2D.Zero);
		ConfigDataSelfBuildSectOrganInfo configDataSelfBuildSectOrganInfo = ((_1 > 0) ? ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(_1) : null);
		if (configDataSelfBuildSectOrganInfo != null)
		{
			num = (int)configDataSelfBuildSectOrganInfo.Type;
			if (configDataSelfBuildSectOrganInfo.IsGiantism)
			{
				List<GridOffset> list = SkillFormHelper._0024Cy(SkillFormType.SkillFormType_Square1, null);
				tempGrid2DList.Clear();
				foreach (GridOffset item2 in list)
				{
					tempGrid2DList.Add(new Grid2D(item2.X, item2.Y));
				}
			}
		}
		m_gridRepelStateDic.Clear();
		if (configDataSelfBuildSectOrganInfo != null && configDataSelfBuildSectOrganInfo.IsGiantism)
		{
			foreach (Grid2D item3 in m_setupGridHashSet)
			{
				bool flag = true;
				foreach (Grid2D item4 in tempGrid2DList)
				{
					Grid2D item = new Grid2D(item3.X + item4.X, item3.Y + item4.Y);
					if (!m_setupGridHashSet.Contains(item))
					{
						flag = false;
						break;
					}
				}
				if (!flag)
				{
					IncreaseGridRepel(item3);
				}
			}
		}
		foreach (KeyValuePair<int, Grid2D> formationActor in m_formationActors)
		{
			if (formationActor.Key == m_selectCharacterId)
			{
				continue;
			}
			foreach (Grid2D item5 in tempGrid2DList)
			{
				IncreaseGridRepel(Grid2D._0024dfb(formationActor.Value, item5));
			}
		}
		foreach (KeyValuePair<int, Grid2D> formationOrgan in m_formationOrgans)
		{
			if (formationOrgan.Key != m_selectOrganInsId)
			{
				IncreaseGridRepel(formationOrgan.Value, formationOrgan.Key, num, tempGrid2DList);
			}
		}
	}

	private void UpdateGridRepelEffect()
	{
		ConfigDataSelfBuildSectOrganLevelInfo value = m_selectOrganLevelInfo;
		if (value == null && m_selectOrganInsId > 0)
		{
			m_formationOrganInfo.TryGetValue(m_selectOrganInsId, out value);
		}
		RefreshGridRepel(value?.OrganId ?? 0);
		foreach (Grid2D item in m_setupGridHashSet)
		{
			if (CheckGridRepelValid(item))
			{
				Singleton<BattleSceneGridManager>.Instance.SetGreenGrid(item);
			}
			else
			{
				Singleton<BattleSceneGridManager>.Instance.SetRedGrid(item);
			}
		}
	}

	protected override void ShowOrHideSetupEfx(bool _1)
	{
		GridEffectType gridEffectType = GridEffectType.EnemySetup;
		Singleton<BattleSceneGridManager>.Instance.RemoveAllGridSomeEfx(gridEffectType);
		if (_1)
		{
			foreach (ConfActorPose enemySetupGrid in m_enemySetupGrids)
			{
				Grid2D grid2D = new Grid2D(enemySetupGrid.X, enemySetupGrid.Y);
				Singleton<BattleSceneGridManager>.Instance.AddGirdSomeEfx(grid2D, GridEffectType.EnemySetup);
			}
		}
		Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
	}

	protected override void HideActorInfoUI()
	{
		base.HideActorInfoUI();
		HideOrganInfoUI();
	}

	protected override void InitFormationGridInfos()
	{
		if (m_battleSceneInfo == null)
		{
			return;
		}
		m_setupGrids = m_battleSceneInfo.DefendTeamFormationGrids;
		m_formationActorCountMax = m_cityLevelInfo.MaxActor;
		m_formationActorCountMin = 1;
		m_enemySetupGrids = m_battleSceneInfo.AttackTeamFormationGrids;
		m_enemyTeamFormationActorCountMax = m_battleSceneInfo.AttackTeamFormationMax;
		m_enemyTeamFormationActorCountMin = m_battleSceneInfo.AttackTeamFormationMin;
		foreach (ConfActorPose setupGrid in m_setupGrids)
		{
			m_setupGridHashSet.Add(new Grid2D(setupGrid.X, setupGrid.Y));
		}
	}

	private void InitFromDefenseInfo(SBSectCityDefenceSimpleInfo _1, bool _1)
	{
		m_currentSelectStrategyId = _1.Strategy;
		m_currentSelectAssist = _1.BattleAssistId;
		int val = GameStaticVar.gamePlayer._0024ZyD(_1.Id);
		val = Math.Max(val, 1);
		m_cityLevelInfo = ConfigDataSelfBuildSectCityLevelInfo.GetCityLevelInfo(_1.Id, val);
		if (m_cityLevelInfo == null)
		{
			Debug.LogError($"cityLevelInfo is null, cityId={_1.Id}, cityLevel={val}");
			return;
		}
		ConfigDataSelfBuildSectCityInfo configDataSelfBuildSectCityInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(m_cityLevelInfo.CityId);
		m_battleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataSelfBuildSectCityInfo.BattleSceneId);
		InitFormationGridInfos();
		InitFormationActorList(m_battleSceneInfo.DefendStaticActorPoolId);
		RemoveAllSceneActor();
		foreach (SBSectDefenceCharSimpleInfo charInfo in _1.CharSimpleInfos)
		{
			if (m_canFormationActors.Find((FormationStaticActor formationStaticActor) => formationStaticActor.CharacterId == charInfo.CharId) != null && TryAddCharacter(charInfo.Position, charInfo.CharId))
			{
				AddTacticInfo(charInfo.CharId, charInfo.ActionValue, charInfo.AiTacticId);
			}
		}
		foreach (SBSectDefenceOrganSimpleInfo organSimpleInfo in _1.OrganSimpleInfos)
		{
			TryAddOrgan(organSimpleInfo.Position, organSimpleInfo.Id);
		}
		m_autoFormationInfoList.Clear();
		foreach (ConfigDataSBSectAutoFormationInfo item in ConfigDataLoader.Instance.GetAllConfigDataSBSectAutoFormationInfoEx())
		{
			if (item.BattleSceneId == configDataSelfBuildSectCityInfo.BattleSceneId)
			{
				m_autoFormationInfoList.Add(item);
			}
		}
		int num = 0;
		ConfigDataSelfBuildSectCityLevelInfo cityLevelInfo = ConfigDataSelfBuildSectCityLevelInfo.GetCityLevelInfo(m_cityLevelInfo.CityId, configDataSelfBuildSectCityInfo.MaxLevel);
		if (cityLevelInfo != null)
		{
			foreach (AssistTargetInfo item2 in cityLevelInfo.Strategy)
			{
				if (ConfigDataSelfBuildSectCityLevelInfo.GetStrategyUnlockedLevel(m_cityLevelInfo.CityId, item2.AssistId) <= m_cityLevelInfo.Level && (num == 0 || num != m_currentSelectStrategyId))
				{
					num = item2.AssistId;
				}
			}
		}
		m_currentSelectStrategyId = num;
		if (_1)
		{
			MarkFormationHasChanged();
		}
	}

	protected void UpdateInfo()
	{
		FormationUICtrl.UpdateFormationActorCount(m_formationActors.Count, m_formationActorCountMax);
		m_formationStaticActors.Clear();
		foreach (FormationStaticActor canFormationActor in m_canFormationActors)
		{
			if (m_formationActors.ContainsKey(canFormationActor.CharacterId))
			{
				m_formationStaticActors.Add(canFormationActor);
			}
		}
		m_formationOrganCount.Clear();
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectOrganLevelInfo> item in m_formationOrganInfo)
		{
			int value = 0;
			if (m_formationOrganCount.TryGetValue(item.Value.OrganId, out value))
			{
				m_formationOrganCount.set_Item(item.Value.OrganId, value + 1);
			}
			else
			{
				m_formationOrganCount.set_Item(item.Value.OrganId, 1);
			}
		}
		FormationUICtrl.UpdateFormationActorTotalPower(GetCurrentTotalBattlePower());
		FormationUICtrl.UpdateOrganContent(m_formationOrganCount, m_cityLevelInfo.MaxOrganCost);
		FormationUICtrl.UpdateContentInfo(m_canFormationActors, m_formationStaticActors);
		UpdateAssistInfo();
		UpdateGridRepelEffect();
	}

	protected override bool CheckIsFormationGrid(Vector3 _1, out Grid2D _1)
	{
		float num = float.MaxValue;
		_1 = default;
		BattleGridInfo gridFollowPos = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetGridFollowPos(_1);
		if (m_setupGrids != null)
		{
			foreach (ConfActorPose setupGrid in m_setupGrids)
			{
				if (gridFollowPos != null && setupGrid.X == gridFollowPos.X && setupGrid.Y == gridFollowPos.Y)
				{
					_1 = new Grid2D(setupGrid.X, setupGrid.Y);
					return true;
				}
				Vector3 posFollowGrid = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid(setupGrid.X, setupGrid.Y);
				float num2 = Vector3.Distance(_1, posFollowGrid);
				if (num2 < 1f && num > num2)
				{
					num = num2;
					_1 = new Grid2D(setupGrid.X, setupGrid.Y);
				}
			}
		}
		return num <= 1.25f;
	}

	protected bool CheckDragIsDrop(Vector2 _1)
	{
		return FormationUICtrl.CheckDragIsDrop(_1);
	}

	protected int GetCurrentTotalBattlePower()
	{
		int num = 0;
		foreach (FormationStaticActor formationStaticActor in m_formationStaticActors)
		{
			num += formationStaticActor.m_staticActor._0024GfC();
		}
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectOrganLevelInfo> item in m_formationOrganInfo)
		{
			num += item.Value.Power;
		}
		return num;
	}

	protected bool IsOutOfFormationActorCount()
	{
		return m_formationActors.Count >= m_formationActorCountMax;
	}

	protected bool IsOutOfFormationOrganCount(int _1)
	{
		int num = GameStaticVar.gamePlayer._0024kXD(_1);
		if (num <= 0)
		{
			return true;
		}
		int value = 0;
		if (m_formationOrganCount.TryGetValue(_1, out value) && value >= num)
		{
			return true;
		}
		int num2 = 0;
		foreach (KeyValuePair<int, int> item in m_formationOrganCount)
		{
			ConfigDataSelfBuildSectOrganInfo configDataSelfBuildSectOrganInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(item.Key);
			if (configDataSelfBuildSectOrganInfo != null)
			{
				num2 += configDataSelfBuildSectOrganInfo.Cost * item.Value;
			}
		}
		return ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(_1).Cost + num2 > m_cityLevelInfo.MaxOrganCost;
	}

	private void AddCharacter(Grid2D _1, int _1)
	{
		int weaponGrade = m_playerContext.GetWeaponGrade(_1);
		int skinId = m_playerContext.GetSkinId(_1);
		LoaderCharacterBase loaderCharacterBase = new LoaderCharacterBase(_1, weaponGrade, skinId);
		Singleton<LoaderManager>.Instance.AddLoader(loaderCharacterBase);
		Singleton<LoaderManager>.Instance.StartLoad(() =>
		{
			CreateSceneCharacter(_1, _1);
			if (!m_formationActors.ContainsKey(_1))
			{
				m_formationActors.Add(_1, _1);
				m_formationActorCharIds.Add(_1);
				MarkFormationHasChanged();
			}
			AddTacticInfo(_1);
			UpdateInfo();
		});
	}

	private void AddOrgan(Grid2D _1, ConfigDataSelfBuildSectOrganLevelInfo _1)
	{
		int charId = _1.CharacterId;
		if (charId == 0 && _1.FacilitieId > 0)
		{
			ConfigDataFacilitieInfo configDataFacilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(_1.FacilitieId);
			if (configDataFacilitieInfo != null)
			{
				charId = configDataFacilitieInfo.CharacterID;
			}
		}
		if (charId != 0)
		{
			int organInsId = m_incrementOrganInstanceId++;
			LoaderCharacterBase loaderCharacterBase = new LoaderCharacterBase(charId, 0, 0);
			Singleton<LoaderManager>.Instance.AddLoader(loaderCharacterBase);
			Singleton<LoaderManager>.Instance.StartLoad(() =>
			{
				CreateSceneOrgan(_1, charId, organInsId);
				m_formationOrgans.set_Item(organInsId, _1);
				m_formationOrganInfo.set_Item(organInsId, _1);
				MarkFormationHasChanged();
				UpdateInfo();
			});
		}
	}

	private void TryClearCharacterPool()
	{
		if (m_historyFormationCharacters.Count <= m_maxPoolSize)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, int> historyFormationCharacter in m_historyFormationCharacters)
		{
			if (!m_formationActors.ContainsKey(historyFormationCharacter.Key))
			{
				list.Add(historyFormationCharacter.Key);
				MonoSingleton<CharacterResourceManager>.Instance.RemoveCharacter(historyFormationCharacter.Value);
			}
		}
		foreach (int item in list)
		{
			m_historyFormationCharacters.Remove(item);
		}
		ResourceManager.Instance.UnloadAllBundle("ArenaFormationUITask.TryClearCharacterPool");
		ResourceManager.Instance.UnloadUnusedResourceAll();
	}

	private NormalSceneActor CreateAndAddSceneActor(Grid2D _1, int _1)
	{
		Transform battleSceneActorRootTransform = Singleton<BattleSceneManager>.Instance.GetBattleSceneActorRootTransform();
		int weaponGrade = m_playerContext.GetWeaponGrade(_1);
		int skinId = m_playerContext.GetSkinId(_1);
		NormalSceneActor normalSceneActor = SceneActorUtility.CreateNormalSceneActor(_1, weaponGrade, skinId, battleSceneActorRootTransform);
		normalSceneActor.SetActorPosition(SceneUtility.GetPhysicsPosition(Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(_1)));
		Grid2D grid2D = m_battleSceneInfo._0024hnA(_1);
		normalSceneActor.SetActorDirection(new Vector3(grid2D.m_x - _1.m_x, 0f, grid2D.m_y - _1.m_y));
		m_historyFormationCharacters.set_Item(normalSceneActor.CharacterId, normalSceneActor.CharacterShowInfo.ID);
		TryClearCharacterPool();
		Singleton<BattleSceneManager>.Instance.GetBattleSceneTask().NewCharacterManager.AddActor(_1, normalSceneActor);
		return normalSceneActor;
	}

	private void CreateSceneCharacter(Grid2D _1, int _1)
	{
		NormalSceneActor normalSceneActor = CreateAndAddSceneActor(_1, _1);
		m_formationSceneActors.Add(_1, FormationSceneActorInfo.CreateCharacter(normalSceneActor, _1));
	}

	private void CreateSceneOrgan(Grid2D _1, int _1, int _1)
	{
		NormalSceneActor normalSceneActor = CreateAndAddSceneActor(_1, _1);
		BattleSceneUnitMaterialSet component = normalSceneActor.GetComponent<BattleSceneUnitMaterialSet>();
		if (component != null)
		{
			component.SetMaterialToNormal();
		}
		m_formationSceneActors.Add(_1, FormationSceneActorInfo.CreateOrgan(normalSceneActor, _1));
	}

	private void RemoveActor(Grid2D _1)
	{
		if (m_formationSceneActors.TryGetValue(_1, out var value))
		{
			m_formationSceneActors.Remove(_1);
			if (value.CharacterId > 0 && m_formationActors.ContainsKey(value.CharacterId))
			{
				m_formationActors.Remove(value.CharacterId);
				m_formationActorCharIds.Remove(value.CharacterId);
				RemoveTacticInfo(value.CharacterId);
			}
			if (value.OrganInsId > 0 && m_formationOrgans.ContainsKey(value.OrganInsId))
			{
				m_formationOrgans.Remove(value.OrganInsId);
				m_formationOrganInfo.Remove(value.OrganInsId);
			}
			Singleton<BattleSceneManager>.Instance.GetBattleSceneTask().NewCharacterManager.RemoveActor(value.CharacterId);
			value.SceneActor.UnInitialize();
			SceneActorUtility.DespawnTransform(value.SceneActor.transform);
			MarkFormationHasChanged();
		}
	}

	private void ShowOrHideSceneActor(bool _1, Grid2D _1)
	{
		if (m_formationSceneActors.TryGetValue(_1, out var value))
		{
			value.SceneActor.gameObject.SetActive(_1);
		}
	}

	private void ChangeActorPose(Grid2D _1, Grid2D _1)
	{
		FormationSceneActorInfo formationSceneActorInfo = m_formationSceneActors.get_Item(_1);
		FormationSceneActorInfo formationSceneActorInfo2 = m_formationSceneActors.get_Item(_1);
		if (formationSceneActorInfo.OrganInsId > 0 || formationSceneActorInfo2.OrganInsId > 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SBSectFormationFailedTip);
			return;
		}
		formationSceneActorInfo.SceneActor.SetActorPosition(SceneUtility.GetPhysicsPosition(Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(_1)));
		formationSceneActorInfo2.SceneActor.SetActorPosition(SceneUtility.GetPhysicsPosition(Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(_1)));
		m_formationSceneActors.set_Item(_1, formationSceneActorInfo2);
		if (formationSceneActorInfo2.CharacterId > 0)
		{
			m_formationActors.set_Item(formationSceneActorInfo2.CharacterId, _1);
		}
		if (formationSceneActorInfo2.OrganInsId > 0)
		{
			m_formationOrgans.set_Item(formationSceneActorInfo2.OrganInsId, _1);
		}
		m_formationSceneActors.set_Item(_1, formationSceneActorInfo);
		if (formationSceneActorInfo.CharacterId > 0)
		{
			m_formationActors.set_Item(formationSceneActorInfo.CharacterId, _1);
		}
		if (formationSceneActorInfo.OrganInsId > 0)
		{
			m_formationOrgans.set_Item(formationSceneActorInfo.OrganInsId, _1);
		}
		MarkFormationHasChanged();
	}

	private void MoveActor(Grid2D _1, Grid2D _1)
	{
		FormationSceneActorInfo formationSceneActorInfo = m_formationSceneActors.get_Item(_1);
		m_formationSceneActors.Remove(_1);
		formationSceneActorInfo.SceneActor.SetActorPosition(SceneUtility.GetPhysicsPosition(Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(_1)));
		m_formationSceneActors.Add(_1, formationSceneActorInfo);
		if (formationSceneActorInfo.CharacterId > 0)
		{
			m_formationActors.set_Item(formationSceneActorInfo.CharacterId, _1);
		}
		if (formationSceneActorInfo.OrganInsId > 0)
		{
			m_formationOrgans.set_Item(formationSceneActorInfo.OrganInsId, _1);
		}
		MarkFormationHasChanged();
	}

	private void UpdateAssistInfo()
	{
		m_battleAssistList.Clear();
		foreach (FormationStaticActor formationStaticActor in m_formationStaticActors)
		{
			if (formationStaticActor.m_staticActor._0024aFC())
			{
				m_battleAssistList.Add(FormationHelper.GetBattleAssistId(formationStaticActor.m_staticActor));
			}
		}
		if (m_battleAssistList.Count == 0)
		{
			FormationUICtrl.AssistUICtrl.UpdateInfo(m_battleAssistList, 0, _1: true, null);
			m_currentSelectAssist = 0;
			return;
		}
		m_tempAssistActors.Clear();
		foreach (int formationActorCharId in m_formationActorCharIds)
		{
			m_tempAssistActors.Add(new CharAssistUint
			{
				m_charId = formationActorCharId
			});
		}
		if (m_currentSelectAssist == 0 || !m_battleAssistList.Contains(m_currentSelectAssist))
		{
			m_currentSelectAssist = m_battleAssistList.get_Item(0);
			foreach (int battleAssist in m_battleAssistList)
			{
				m_temp2AssistActors.Clear();
				m_temp2AssistActors.AddRange(m_tempAssistActors);
				if (BattleAssistHelper._0024wDb(battleAssist, m_temp2AssistActors, out var _))
				{
					m_currentSelectAssist = battleAssist;
					break;
				}
			}
		}
		m_temp2AssistActors.Clear();
		m_temp2AssistActors.AddRange(m_tempAssistActors);
		bool flag = BattleAssistHelper._0024wDb(m_currentSelectAssist, m_temp2AssistActors, out var _);
		FormationUICtrl.AssistUICtrl.UpdateInfo(m_battleAssistList, m_currentSelectAssist, flag, GetFormationCharIdList());
	}

	private FormationActorTacticInfo GetTacticInfo(int _1)
	{
		if (m_formationActorTacticInfos.TryGetValue(_1, out var value))
		{
			return value;
		}
		return null;
	}

	private void AddTacticInfo(int _1)
	{
		if (m_formationActorTacticInfos.ContainsKey(_1))
		{
			return;
		}
		int num = m_formationActorCountMax + 1;
		foreach (FormationActorTacticInfo allFormationActorTacticInfo in m_allFormationActorTacticInfos)
		{
			num = Math.Min(num, allFormationActorTacticInfo.ActionValue);
		}
		AddTacticInfo(_1, num - 1, 1);
	}

	private void AddTacticInfo(int _1, int _1, int _1)
	{
		if (!m_formationActorTacticInfos.ContainsKey(_1))
		{
			FormationActorTacticInfo formationActorTacticInfo = new FormationActorTacticInfo(_1, _1, _1);
			m_formationActorTacticInfos.set_Item(_1, formationActorTacticInfo);
			m_allFormationActorTacticInfos.Add(formationActorTacticInfo);
		}
	}

	private void RemoveTacticInfo(int _1)
	{
		if (m_formationActorTacticInfos.TryGetValue(_1, out var value))
		{
			m_formationActorTacticInfos.Remove(_1);
			m_allFormationActorTacticInfos.Remove(value);
		}
	}

	private void SortOutTacticInfo()
	{
		m_allFormationActorTacticInfos.Sort((FormationActorTacticInfo formationActorTacticInfo, FormationActorTacticInfo formationActorTacticInfo2) =>
		{
			bool flag = m_formationActors.ContainsKey(formationActorTacticInfo.CharId);
			bool flag2 = m_formationActors.ContainsKey(formationActorTacticInfo2.CharId);
			return (flag == flag2) ? formationActorTacticInfo2.ActionValue.CompareTo(formationActorTacticInfo.ActionValue) : flag2.CompareTo(flag);
		});
		for (int num = 0; num < m_allFormationActorTacticInfos.Count; num++)
		{
			m_allFormationActorTacticInfos.get_Item(num).ActionValue = m_formationActorCountMax - num;
		}
	}

	private void MarkFormationHasChanged()
	{
		m_formationHasChanged = true;
	}
}
