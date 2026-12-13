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
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BattleFormationUITask(string _1) : FormationUITaskBase(_1)
{
	public struct FriendActorData
	{
		public string userId;

		public string userName;

		public bool isFriend;

		public int charId;
	}

	private BattleActorActionUIController m_battleActorOrderUICtrl;

	private FormationConfirmTipUIController m_formationConfirmTipUIController;

	private bool m_isReplaceSceneActor;

	protected int m_selectActorId;

	private bool m_onlineFormationTimingFlag;

	private bool m_guildAttackTimingFlag;

	private int m_formationTime;

	private float m_oneSecond;

	private bool m_continueBattleFormationTimingFlag;

	private int m_continueBattleCountDownTime;

	private bool m_forceMercenaryOnlyDisplay;

	private string m_selectCharacterUserId;

	private HelperSelectUITask m_helperSelectUITask;

	private SBSectOrganDecsUIController m_organDecsUIController;

	private readonly List<int> m_actorActionOrders = new List<int>();

	protected Dictionary<ControllerId, List<BattleActorInfo>> m_allFormationActorDic = new Dictionary<ControllerId, List<BattleActorInfo>>();

	protected Dictionary<ControllerId, List<ConfActorPose>> m_formationGridDic = new Dictionary<ControllerId, List<ConfActorPose>>();

	private readonly Dictionary<int, int> m_tempDic = new Dictionary<int, int>();

	private List<int> m_godDemonAffectActorIds = new List<int>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[8]
	{
		new LayerDesc
		{
			m_layerName = "BattleFormationUI",
			m_layerResPath = ConstDefine.m_formationUIResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "BattleFormationActorInfoUI",
			m_layerResPath = ConstDefine.m_formationActorInfoUIResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "BattleCharacterSkillSelect",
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
			m_layerName = "BattleActorOrderUI",
			m_layerResPath = ConstDefine.m_battleActionUIResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "FormationConfirmTipUI",
			m_layerResPath = ConstDefine.m_formationConfirmTipUIResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "BattleFormationOrganDecsUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleSBVBeastPrefab/OrganAndTrapDescUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[8]
	{
		new UIControllerDesc
		{
			m_ctrlName = "BattleFormationUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleFormationUIController"),
			m_attachLayerName = "BattleFormationUI"
		},
		new UIControllerDesc
		{
			m_ctrlName = "FormationActorInfoUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FormationActorInfoUIController"),
			m_attachLayerName = "BattleFormationActorInfoUI"
		},
		new UIControllerDesc
		{
			m_ctrlName = "CharacterSelectSkillUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterSelectSkillUIController"),
			m_attachLayerName = "BattleCharacterSkillSelect"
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
			m_ctrlName = "BattleActorActionUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleActorActionUIController"),
			m_attachLayerName = "BattleActorOrderUI"
		},
		new UIControllerDesc
		{
			m_ctrlName = "FormationConfirmTipUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FormationConfirmTipUIController"),
			m_attachLayerName = "FormationConfirmTipUI"
		},
		new UIControllerDesc
		{
			m_ctrlName = "SBSectOrganDecsUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SBSectOrganDecsUIController"),
			m_attachLayerName = "BattleFormationOrganDecsUI"
		}
	};

	private bool m_friendAidActorFormationDragFlag;

	private bool m_friendAidActorFormationFlag;

	private const int AidNum = 2;

	private const string BotGameAidUserId = "BotGameAssist";

	private FormationStaticActor[] m_friendAidActors;

	private bool m_supportYongBingNoBanPick;

	private List<FormationStaticActor> m_tempFormationActors;

	private List<FormationStaticActor> m_backupFormationActors;

	private BattleFormationUIController BattleFormationUICtrl => m_formationUICtrlBase as BattleFormationUIController;

	protected ControllerId OwnerControllerId => BattleStaticVar.hostTeam._0024oHA();

	protected BattleBase MainBattle => Singleton<BattleManager>.Instance.mainBattle;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	private bool HasAidActor
	{
		get
		{
			if (m_friendAidActors.IsNullOrEmpty())
			{
				return false;
			}
			FormationStaticActor[] friendAidActors = m_friendAidActors;
			for (int i = 0; i < friendAidActors.Length; i++)
			{
				if (friendAidActors[i] != null)
				{
					return true;
				}
			}
			return false;
		}
	}

	private bool IsBattleAidMode
	{
		get
		{
			if (BattleStaticVar.BattleAssistMode != BattleAssistMode.Friend)
			{
				return BattleStaticVar.BattleAssistMode == BattleAssistMode.BotGame;
			}
			return true;
		}
	}

	public static BattleFormationUITask StartUITask(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(BattleFormationUITask).Name);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as BattleFormationUITask;
	}

	public static void StopUITask()
	{
		GetFormationUITask()?.Stop();
	}

	public static BattleFormationUITask GetFormationUITask()
	{
		return UIManager.Instance.FindUITaskWithName(typeof(BattleFormationUITask).Name) as BattleFormationUITask;
	}

	public static GameObject GetHeroItemObject(int _1)
	{
		return GetFormationUITask()?.BattleFormationUICtrl.GetHeroItemObject(_1);
	}

	protected override void OnStop()
	{
		Singleton<BattleSceneGridManager>.Instance.HideAllGrid();
		MessageBox.Close();
		m_formationGridDic.Clear();
		m_allFormationActorDic.Clear();
		m_friendAidActorFormationFlag = false;
		m_friendAidActors = null;
		if (BattleHelper._0024SUb())
		{
			GameStaticVar.gamePlayer._0024ovd();
		}
		else if (BattleHelper._0024tUb())
		{
			GameStaticVar.gamePlayer._0024HaD();
		}
		base.OnStop();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		if (m_layerArray.Length > 5)
		{
			UIUtility.SetLayerProperty(m_layerArray[5], 100);
			SceneManager.Instance.PushLayer(m_layerArray[5]);
		}
		if (m_layerArray.Length > 6)
		{
			UIUtility.SetLayerProperty(m_layerArray[6], 100);
			SceneManager.Instance.PushLayer(m_layerArray[6]);
		}
		if (m_layerArray.Length > 7)
		{
			UIUtility.SetLayerProperty(m_layerArray[7], 100);
			SceneManager.Instance.PushLayer(m_layerArray[7]);
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_battleActorOrderUICtrl = m_uiCtrlArray[5] as BattleActorActionUIController;
		m_formationConfirmTipUIController = m_uiCtrlArray[6] as FormationConfirmTipUIController;
		m_organDecsUIController = m_uiCtrlArray[7] as SBSectOrganDecsUIController;
		BattleFormationUICtrl.SetButtonClickListener("m_startButton", FormationConfirmButtonClick);
		BattleFormationUICtrl.SetButtonClickListener("m_menuButtonButton", MenuButtonClick);
		BattleFormationUICtrl.SetButtonClickListener("m_placementButton", PlacementButtonClick);
		BattleFormationUICtrl.SetToggleValueChangedListener("m_enemyFormationToggle", EnemyFormationToggleClick);
		BattleFormationUICtrl.SetButtonClickListener("m_chatButton", OnChatButtonClick);
		BattleFormationUICtrl.SetButtonClickListener("m_actorOrderButton", OnActorOrderButtonClick);
		BattleFormationUICtrl.SetButtonClickListener("m_continueBattleButton", OnContinueBattleButtonClick);
		BattleFormationUICtrl.SetButtonClickListener("m_friendHelperBtn", OnFriendHelperBtnClick);
		BattleFormationUICtrl.SetButtonClickListener("m_yongBingBtn", OnYongBingClick);
		BattleFormationUICtrl.SetButtonClickListener("m_strategyButton", OnStrategyBtnClick);
		BattleFormationUICtrl.SetButtonClickListener("m_xunZiButton", OnXunZiBtnClick);
		BattleFormationUICtrl.SetButtonClickListener("m_couponButton", OnCouponClick);
		BattleFormationUICtrl.SetButtonClickListener("m_relicMissionBtn", OnRelicMissionClick);
		BattleFormationUICtrl.SetButtonClickListener("m_reinforceButton", OnReinforceBtnClick);
		BattleFormationUICtrl.AssistUICtrl.SetButtonClickListener("m_targetButton", OnAssistItemButtonClick);
		BattleFormationUICtrl.AssistUICtrl.EventOnBattleAssistSelect += EventOnBattleAssistSelect;
		BattleFormationUICtrl.AssistDetailUICtrl.EventOnBattleAssistReplace += EventOnBattleAssistReplace;
		int attackStaticActorPoolId = MainBattle._0024gdd().AttackStaticActorPoolId;
		m_isSupportYongBing = m_playerContext.GamePlayer._0024fMD(attackStaticActorPoolId);
		BattleFormationUICtrl.m_isSupportYongBing = m_isSupportYongBing;
		m_battleActorOrderUICtrl.EventOnConfirmButtonClick += EventOnConfirmButtonClickCallBack;
		InitForBeast();
		if ((bool)BattleFormationUICtrl.m_faBaoGroupUIController && (bool)BattleFormationUICtrl.m_faBaoGroupUIController.m_zhuliButton)
		{
			BattleFormationUICtrl.m_faBaoGroupUIController.m_zhuliButton.OnClick.AddListener(() =>
			{
				OnFriendHelperBtnClick(null);
			});
		}
	}

	private void InitForBeast()
	{
		if (Singleton<BattleManager>.Instance.IsHuanShouOpenAndHasHuanShou())
		{
			BattleFormationUICtrl.SetButtonClickListener("m_switchAssistOrBeastButton", OnRightUIChangeBtnClick);
			BattleFormationUICtrl.m_beastRightUIInFormation.SetButtonClickListener("m_changeBeastButton", OnChangeBeastBtnClick);
			BattleFormationUICtrl.m_beastRightUIInFormation.EventOnBeastItemClick += OnBeastScrollItemBtnClick;
			BattleFormationUICtrl.m_beastRightUIInFormation.EventOnCloseBeastDescUI += OnCloseBeastSelectDescUI;
			BattleFormationUICtrl.m_beastSelectDescUI.SetButtonClickListener("m_changeBeastConfirmButton", OnBeastItemChangeConfirmBtnClick);
			BattleFormationUICtrl.m_beastSelectDescUI.SetButtonClickListener("m_editPlanButton", OnBeastPlanEditBtnClick);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (BattleFormationUICtrl != null && BattleFormationUICtrl.AssistUICtrl != null)
		{
			BattleFormationUICtrl.AssistUICtrl.EventOnBattleAssistSelect -= EventOnBattleAssistSelect;
		}
		if (BattleFormationUICtrl != null && BattleFormationUICtrl.AssistDetailUICtrl != null)
		{
			BattleFormationUICtrl.AssistDetailUICtrl.EventOnBattleAssistReplace -= EventOnBattleAssistReplace;
		}
		if (m_battleActorOrderUICtrl != null)
		{
			m_battleActorOrderUICtrl.EventOnConfirmButtonClick -= EventOnConfirmButtonClickCallBack;
		}
		if (m_helperSelectUITask != null)
		{
			HelperSelectUITask.StopTask();
		}
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		Singleton<EventManager>.Instance._0024QNb<BattleTeamPlayer>(EventID.Formation_OnTeamFormationEnd, EventOnTeamFormationEnd);
		Singleton<EventManager>.Instance._0024QNb<BattleTeamPlayer>(EventID.Formation_OnTeamCancelFormationConfirm, EventOnBattleTeamCancelFormationConfirm);
		Singleton<EventManager>.Instance._0024QNb<BattleActorInfo>(EventID.Formation_SceneActorAdd, EventOnSceneActorAdd);
		Singleton<EventManager>.Instance._0024QNb<int>(EventID.Formation_SceneActorRemove, EventOnSceneActorRemove);
		Singleton<EventManager>.Instance._0024rNb<BattleActorInfo, Grid2D>(EventID.Formation_SceneActorMove, EventOnSceneActorMove);
		Singleton<EventManager>.Instance._0024sNb<BattleActorInfo, BattleActorInfo, Grid2D, Grid2D>(EventID.Formation_SceneActorExchangePos, EventOnSceneActorExchangePos);
		Singleton<EventManager>.Instance._0024rNb<ControllerId, int>(EventID.Formation_OnBattleAssistChange, EventOnBattleAssistChange);
		Singleton<EventManager>.Instance._0024QNb<BattleActorInfo>(EventID.Formation_FaBaoActorAdd, EventOnFaBaoActorAdd);
		Singleton<EventManager>.Instance._0024QNb<BattleActorInfo>(EventID.Formation_FaBaoActorRemove, EventOnFaBaoActorRemove);
		m_playerContext.EventOnReceiveChatMsg += EventOnRedPointOfChatMessage;
		Singleton<EventManager>.Instance._0024qNb(EventID.HuanShou_CloseInBattle, EventOnCloseHuanShouList);
		Singleton<EventManager>.Instance._0024QNb<int>(EventID.EquipSeparatorFormationUpdateActorData, UpdateActorCache);
		Singleton<EventManager>.Instance._0024rNb<ControllerId, EBattleEventID>(EventID.Formation_ReinforceActorChange, EventOnReinforceFormationChange);
	}

	protected override void UnregisterPlayerContextEvents()
	{
		base.UnregisterPlayerContextEvents();
		Singleton<EventManager>.Instance._0024tNb<BattleTeamPlayer>(EventID.Formation_OnTeamFormationEnd, EventOnTeamFormationEnd);
		Singleton<EventManager>.Instance._0024tNb<BattleTeamPlayer>(EventID.Formation_OnTeamCancelFormationConfirm, EventOnBattleTeamCancelFormationConfirm);
		Singleton<EventManager>.Instance._0024tNb<BattleActorInfo>(EventID.Formation_SceneActorAdd, EventOnSceneActorAdd);
		Singleton<EventManager>.Instance._0024tNb<int>(EventID.Formation_SceneActorRemove, EventOnSceneActorRemove);
		Singleton<EventManager>.Instance._0024TNb<BattleActorInfo, Grid2D>(EventID.Formation_SceneActorMove, EventOnSceneActorMove);
		Singleton<EventManager>.Instance._0024UNb<BattleActorInfo, BattleActorInfo, Grid2D, Grid2D>(EventID.Formation_SceneActorExchangePos, EventOnSceneActorExchangePos);
		Singleton<EventManager>.Instance._0024TNb<ControllerId, int>(EventID.Formation_OnBattleAssistChange, EventOnBattleAssistChange);
		Singleton<EventManager>.Instance._0024tNb<BattleActorInfo>(EventID.Formation_FaBaoActorAdd, EventOnFaBaoActorAdd);
		Singleton<EventManager>.Instance._0024tNb<BattleActorInfo>(EventID.Formation_FaBaoActorRemove, EventOnFaBaoActorRemove);
		m_playerContext.EventOnReceiveChatMsg -= EventOnRedPointOfChatMessage;
		Singleton<EventManager>.Instance._0024SNb(EventID.HuanShou_CloseInBattle, EventOnCloseHuanShouList);
		Singleton<EventManager>.Instance._0024tNb<int>(EventID.EquipSeparatorFormationUpdateActorData, UpdateActorCache);
		Singleton<EventManager>.Instance._0024TNb<ControllerId, EBattleEventID>(EventID.Formation_ReinforceActorChange, EventOnReinforceFormationChange);
	}

	protected override void UpdateView()
	{
		base.UpdateView();
		m_battleSceneInfo = MainBattle._0024gdd();
		BattleFormationArchiveType formationArchiveType = GameStaticVar.playerContext.GetFormationArchiveType();
		BattleFormationArchiveInfo battleFormationArchiveInfo = m_playerContext.GamePlayer._0024rJd(formationArchiveType);
		m_currentSelectAssist = battleFormationArchiveInfo.m_battleAssistId;
		InitFormationGridInfos();
		int attackStaticActorPoolId = MainBattle._0024gdd().AttackStaticActorPoolId;
		InitFormationActorList(attackStaticActorPoolId);
		ApplyMercenaryOnlyDisplayMode();
		UpdateFormationInfo();
		BattleFormationUICtrl.UpdateView();
		if (BattleHelper._0024oUb())
		{
			ControllerId controllerId = BattleTeamControllerHelper._0024Beb((BattleStaticVar.hostTeam._0024NHA() == BattleCamp.Attack) ? BattleCamp.Defend : BattleCamp.Attack, 0);
			BattleTeamBase battleTeamBase = MainBattle._0024MUC(controllerId);
			BattleFormationUICtrl.UpdateEnemyHeroInfo(battleTeamBase._0024JHA());
		}
		if (BattleHelper._0024pUb())
		{
			BattleFormationUICtrl.UpdateForamtionTeamPlayer();
		}
		if (!BattleStaticVar.isTeamUpMode)
		{
			UpdateActorActionOrderList(battleFormationArchiveInfo);
			UpdateActorInitActionValue();
		}
		if (BattleHelper._0024LUb())
		{
			BattleFormationUICtrl.ShowOrHideContinueBattleButton(_1: true);
			UpdateContinueBattleState();
		}
		else
		{
			BattleFormationUICtrl.ShowOrHideContinueBattleButton(_1: false);
			m_continueBattleFormationTimingFlag = false;
		}
		UpdatePVPOnlineBattleRemainTimeInfo();
		BattleFormationUICtrl.UpdateGMFormationPanel(BattleStaticVar.battleType == BattleType.BattleType_GMTest);
		BattleFormationUICtrl.UpdateAssistBuffInfo();
		BattleFormationUICtrl.UpdateFormationUIState(IsFormationConfirm(), _1: true);
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_CHAT_PRIVATE, m_playerContext.GetNewMessagePlayerCount(ChatChannelType.Wisper));
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_GUILDCHAT_GUILD, m_playerContext.GamePlayer._0024jUd(ChatChannelType.Guild));
		MonoSingleton<BattleSceneCameraManager>.Instance.ResetCameraToDefault();
		UpdateGuildAttackInfo();
		BattleFormationUICtrl.UpdateAndShowFaBaoEquipGroupInfo();
		BattleFormationUICtrl.UpdateYongBingState();
		UpdateYongBingHintState();
		m_formationUICtrlBase.InitAffixUI(() =>
		{
			HideActorInfoUI();
			CloseAssistRelatePanel();
		});
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_onlineFormationTimingFlag)
		{
			TickOnlineFormationTimeText(Time.unscaledDeltaTime);
		}
		if (m_guildAttackTimingFlag)
		{
			TickGuildFormationTimeText(Time.unscaledDeltaTime);
		}
		if (m_continueBattleFormationTimingFlag)
		{
			TickContinueBattleFormationTimeText(Time.unscaledDeltaTime);
		}
	}

	protected override void OnReconnectInitEnd()
	{
		InitFormationActorList(MainBattle._0024gdd().AttackStaticActorPoolId);
		ApplyMercenaryOnlyDisplayMode();
		BattleFormationUICtrl.UpdateAndShowFaBaoEquipGroupInfo();
		OpenOrCloseReinforceUI(_1: false);
		base.OnReconnectInitEnd();
	}

	private void EventOnSceneActorAdd(BattleActorInfo _1)
	{
		Debug.Log($"[BattleAction] AddSceneActor {_1.Name}({_1.CharacterId}_{_1.ActorId}), Location: {_1.Location}");
		UpdateFormationInfo();
		if (!m_actorActionOrders.Contains(_1.ActorId))
		{
			m_actorActionOrders.Add(_1.ActorId);
			UpdateActorInitActionValue();
		}
		if (!BattleStaticVar.isOnlineBattle || _1.ControllerId == OwnerControllerId)
		{
			AudioPlayUtility.PlaySoundIndependently("UI_Combat_Spirit_ShangZhen");
		}
		if (_1.ControllerId == OwnerControllerId)
		{
			CheckSceneActorEquipAndWeaponStone(_1);
			CheckCtriditionalStyleCurCharMax();
		}
		UpdateYongBingHintState();
	}

	private void CheckSceneActorEquipAndWeaponStone(BattleActorInfo _1)
	{
		if (_1.BattleActor == null)
		{
			return;
		}
		CharInstanceInfo charInstanceInfo = _1.BattleActor._0024mI();
		if ((charInstanceInfo != null && charInstanceInfo.SourceFrom == CharInstanceSourceFrom.SourceFrom_PeakArenaPublicBox) || !_1.BattleActor._0024EIC())
		{
			return;
		}
		int attackStaticActorPoolId = MainBattle._0024gdd().AttackStaticActorPoolId;
		ConfigDataStaticActorPoolInfo configDataStaticActorPoolInfo = ConfigDataLoader.Instance.GetConfigDataStaticActorPoolInfo(attackStaticActorPoolId);
		if (configDataStaticActorPoolInfo != null && (configDataStaticActorPoolInfo.PoolType == StaticActorPoolType.StaticActorPoolType_ClimbTower || configDataStaticActorPoolInfo.PoolType == StaticActorPoolType.StaticActorPoolType_YunShan))
		{
			return;
		}
		int num = m_playerContext.GamePlayer._0024uiD();
		int num2 = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_FormaitonPlayerLevel_WeaponStoneNotEquipped);
		int num3 = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_FormationPlayerLevel_EquipNotEquipped);
		int num4 = 0;
		int num5 = 0;
		if (charInstanceInfo != null)
		{
			foreach (CharacterEquipInstanceInfo equip in charInstanceInfo.m_equips)
			{
				if (equip != null && equip.m_scrollInfo != null)
				{
					num4++;
				}
			}
			if (charInstanceInfo.m_weapon != null && charInstanceInfo.m_weapon.SoulItemInfos != null)
			{
				SoulItemInfo[] soulItemInfos = charInstanceInfo.m_weapon.SoulItemInfos;
				for (int i = 0; i < soulItemInfos.Length; i++)
				{
					if (soulItemInfos[i] != null)
					{
						num5++;
					}
				}
			}
		}
		if (num4 < 4 && num >= num2 && num5 < 3 && num >= num3)
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_FormationTip_WeaponStoneAndEquipNotEquipped), _1.Name), TipWindowUITask.TipType.Loop);
		}
		else if (num4 < 4 && num >= num3)
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_FormationTip_EquipNotEquipped), _1.Name), TipWindowUITask.TipType.Loop);
		}
		else if (num5 < 3 && num >= num2)
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_FormationTip_WeaponStoneNotEquipped), _1.Name), TipWindowUITask.TipType.Loop);
		}
		FormationStaticActor formationStaticActor = null;
		bool flag = charInstanceInfo != null && charInstanceInfo.SourceFrom == CharInstanceSourceFrom.SourceFrom_FriendAid;
		foreach (FormationStaticActor canFormationActor in m_canFormationActors)
		{
			if (canFormationActor.CharacterId == _1.CharacterId && canFormationActor.m_staticActor._0024oLD() == StaticActorSourceFromType.FriendAid == flag)
			{
				formationStaticActor = canFormationActor;
				break;
			}
		}
		BattleHelper._0024cvb(formationStaticActor, m_formationStaticActors);
	}

	private void CheckCtriditionalStyleCurCharMax()
	{
		if (BattleStaticVar.battleType != BattleType.BattleType_CTriditionalStyle)
		{
			return;
		}
		ConfigDataCTriditionalStyleEntryInfo configDataCTriditionalStyleEntryInfo = GameStaticVar.gamePlayer._0024clD();
		if (configDataCTriditionalStyleEntryInfo == null || !configDataCTriditionalStyleEntryInfo.IsExtMode())
		{
			return;
		}
		List<BattleActorInfo> allActor = BattleActorInfoManager.Instance.GetAllActor(_1: true);
		int num = 1;
		foreach (BattleActorInfo item in allActor)
		{
			if (configDataCTriditionalStyleEntryInfo.CurCharData.Contains(item.CharacterId))
			{
				num--;
				if (num < 0)
				{
					TipWindowUITask.ShowTipWindow(15356, TipWindowUITask.TipType.Loop);
					break;
				}
			}
		}
	}

	private void EventOnSceneActorRemove(int _1)
	{
		Debug.Log($"[BattleAction] RemoveSceneActor ActorId: {_1}");
		if (!m_isReplaceSceneActor)
		{
			UpdateFormationInfo();
		}
		if (m_actorActionOrders.Contains(_1))
		{
			m_actorActionOrders.Remove(_1);
			UpdateActorInitActionValue();
		}
	}

	private void EventOnSceneActorMove(BattleActorInfo _1, Grid2D _1)
	{
		Debug.Log($"[BattleAction] MoveSceneActor {_1.Name}({_1.CharacterId}_{_1.ActorId}), NewLocation: {_1}");
		if (!BattleStaticVar.isOnlineBattle || _1.ControllerId == OwnerControllerId)
		{
			AudioPlayUtility.PlaySoundIndependently("UI_Combat_Spirit_ShangZhen");
			ShowOrHideSetupEfx(_1: true);
		}
	}

	private void EventOnSceneActorExchangePos(BattleActorInfo _1, BattleActorInfo _1, Grid2D _1, Grid2D _1)
	{
		Debug.Log($"[BattleAction] A ExchangeSceneActor {_1.Name}({_1.CharacterId}_{_1.ActorId}), NewLocation: {_1}");
		Debug.Log($"[BattleAction] B ExchangeSceneActor {_1.Name}({_1.CharacterId}_{_1.ActorId}), NewLocation: {_1}");
		if (!BattleStaticVar.isOnlineBattle || _1.ControllerId == OwnerControllerId)
		{
			AudioPlayUtility.PlaySoundIndependently("UI_Combat_Spirit_ShangZhen");
		}
	}

	private void EventOnRedPointOfChatMessage(ChatChannelType _1, ChatInfo _1)
	{
		switch (_1)
		{
		case ChatChannelType.Wisper:
			if (_1.m_playerInfo.UserId != m_playerContext.GamePlayer._0024ojD())
			{
				Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_CHAT_PRIVATE, m_playerContext.GetNewMessagePlayerCount(ChatChannelType.Wisper));
			}
			break;
		case ChatChannelType.Guild:
			Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_GUILDCHAT_GUILD, m_playerContext.GamePlayer._0024jUd(ChatChannelType.Guild));
			break;
		}
	}

	private void EventOnBattleAssistSelect(int _1)
	{
		if (!IsDraging)
		{
			bool flag = _1 != m_currentSelectAssist;
			if (BattleStaticVar.isTeamUpMode && !FormationHelper.IsOnlineTeamLeader(OwnerControllerId))
			{
				flag = false;
			}
			BattleFormationUICtrl.AssistDetailUICtrl.UpdateInfo(_1, flag, GetAllFormationCharIds());
		}
	}

	private void EventOnBattleAssistReplace(int _1)
	{
		int _2;
		if (BattleStaticVar.isTeamUpMode && !FormationHelper.IsOnlineTeamLeader(OwnerControllerId))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CannotSwitchBattleAssist);
		}
		else if (!m_playerContext.SetBattleAssist(OwnerControllerId, _1, out _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
		}
		else
		{
			BattleFormationUICtrl.AssistDetailUICtrl.ShowOrHideAssistDetailPanel(false, false);
		}
	}

	private void EventOnBattleAssistChange(ControllerId _1, int _1)
	{
		if (BattleStaticVar.isTeamUpMode || _1 == OwnerControllerId)
		{
			m_currentSelectAssist = _1;
			bool flag = m_currentSelectAssist != 0 && MainBattle._0024Scd(BattleStaticVar.hostTeam._0024NHA(), m_currentSelectAssist, out var _, out var _);
			BattleFormationUICtrl.AssistUICtrl.UpdateInfo(m_battleAssistList, m_currentSelectAssist, flag, GetAllFormationCharIds());
		}
	}

	private void EventOnConfirmButtonClickCallBack(List<int> _1)
	{
		m_actorActionOrders.Clear();
		_1.ForEach((int item) =>
		{
			m_actorActionOrders.Add(item);
		});
		UpdateActorInitActionValue();
	}

	private void EventOnTeamFormationEnd(BattleTeamPlayer _1)
	{
		if (_1._0024oHA() != OwnerControllerId)
		{
			return;
		}
		if (m_selectActorId != -1)
		{
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(m_selectActorId);
			if (actor != null && BattleSceneActorManager.Instance.GetSceneActor(m_selectActorId) == null)
			{
				BattleSceneActorManager.Instance.AddSceneActor(actor);
			}
		}
		if (IsDraging)
		{
			Singleton<EventManager>.Instance._0024wNb(EventID.TouchMoveLockEvent, TouchLockType.Formation, _1: false);
			Singleton<EventManager>.Instance._0024wNb(EventID.TouchClickLockEvent, TouchLockType.Formation, _1: false);
			IsDraging = false;
		}
	}

	private void EventOnBattleTeamCancelFormationConfirm(BattleTeamPlayer _1)
	{
	}

	private void EventOnFaBaoActorAdd(BattleActorInfo _1)
	{
		Debug.Log($"[BattleAction] AddFaBaoActor {_1.Name}({_1.CharacterId}_{_1.ActorId}), Location: {_1.Location}");
		BattleFormationUICtrl.UpdateAndShowFaBaoEquipGroupInfo();
	}

	private void EventOnFaBaoActorRemove(BattleActorInfo _1)
	{
		Debug.Log($"[BattleAction] RemoveFaBaoActor {_1.Name}({_1.CharacterId}_{_1.ActorId}), Location: {_1.Location}");
		BattleFormationUICtrl.UpdateAndShowFaBaoEquipGroupInfo();
	}

	private void EventOnCloseHuanShouList()
	{
		GetLayerByName("BattleFormationUI").LayerPrefabRoot.SetActiveSafely(_1: true);
		BattlePerformUITask.Instance.ShowOrHideSceneBloodWithBattleEvent(true);
		BattleFormationUICtrl.m_beastSelectDescUI.RefreshUI();
		BattleFormationUICtrl.m_beastRightUIInFormation.RefreshUI();
		BattleFormationUICtrl.m_beastRightUIInFormation.ShowBeastScrollView(_1: true, _1: true, _1: false, BattleFormationUICtrl.m_beastSelectDescUI.m_huanShouPrefabInstance._0024yhc());
		PlayerTeamBattleFormationInfo.HuanShouItem huanShouItem = MainBattle._0024dyC(OwnerControllerId);
		if (huanShouItem != null)
		{
			PlayerTeamBattleFormationInfo.HuanShouItem huanShouItem2 = m_playerContext.GamePlayer._0024LAD(huanShouItem.m_prefabIndex);
			if (huanShouItem2 != null && !huanShouItem.m_huanShouInstanceInfo.Equals(huanShouItem2.m_huanShouInstanceInfo))
			{
				MainBattle._0024DyC(OwnerControllerId, huanShouItem2, out var _);
			}
		}
	}

	private void OnRightUIChangeBtnClick(UIControllerBase _1)
	{
		if (Singleton<BattleManager>.Instance.IsHuanShouOpenAndHasHuanShou())
		{
			CloseAssistRelatePanel();
			HideActorInfoUI();
			BattleFormationUICtrl.SwitchRightUI();
		}
	}

	private void OnChangeBeastBtnClick(UIControllerBase _1)
	{
		HideActorInfoUI();
		PlayUIProcess(BattleFormationUICtrl.m_beastRightUIInFormation.AutoSwitchBeastScrollView());
	}

	private void OnBeastScrollItemBtnClick(SBVBeastScrollItemUIInFormation _1)
	{
		Debug.Log("OnBeastScrollItemBtnClick index:" + _1.m_huanShouPrefabInstance._0024yhc());
		int selectBeastScrollItem = _1.m_huanShouPrefabInstance._0024yhc();
		int num = GameStaticVar.gamePlayer._0024mAD();
		BattleFormationUICtrl.m_beastRightUIInFormation.SetSelectBeastScrollItem(selectBeastScrollItem);
		BattleFormationUICtrl.m_beastSelectDescUI.RefreshAndShowUI(_1.m_huanShouPrefabInstance, num);
	}

	private void OnCloseBeastSelectDescUI()
	{
		BattleFormationUICtrl.m_beastSelectDescUI.HideUI();
	}

	private void OnBeastItemChangeConfirmBtnClick(UIControllerBase _1)
	{
		SBVBeastHelper.ChangeBeastInFormation(BattleFormationUICtrl.m_beastRightUIInFormation.m_activeSelectBeastItemIndex, (bool flag) =>
		{
			if (flag)
			{
				BattleFormationUICtrl.m_beastRightUIInFormation.RefreshUI();
				BattleFormationUICtrl.m_beastRightUIInFormation.SetSelectBeastScrollItem(-1);
				BattleFormationUICtrl.m_beastSelectDescUI.HideUI();
			}
		});
	}

	private void OnBeastPlanEditBtnClick(UIControllerBase _1)
	{
		Debug.Log("OnBeastPlanEditBtnClick");
		SBVBeastSelectDescUI sBVBeastSelectDescUI = _1 as SBVBeastSelectDescUI;
		if (!(sBVBeastSelectDescUI == null))
		{
			GetLayerByName("BattleFormationUI").LayerPrefabRoot.SetActiveSafely(_1: false);
			BattlePerformUITask.Instance.ShowOrHideSceneBloodWithBattleEvent(false);
			HuanShouListUITask.StartUITask(m_currIntent, HuanShouListUITask.E_HuanShouType.Battle, null, sBVBeastSelectDescUI.m_huanShouPrefabInstance._0024yhc());
		}
	}

	protected override void ChangeSkillButtonClick(UIControllerBase _1)
	{
		if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_ChangeSkillInUI, out var _))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_ChangeSkillInUI);
			return;
		}
		CancelContinuousBattleState();
		if (m_selectCharacterId == -1)
		{
			return;
		}
		bool flag = IsFriendAidActor();
		bool flag2 = IsMercenary(m_selectActorId, m_selectCharacterId, m_selectCharacterUserId);
		StaticActor selectActorStaticInfo = GetSelectActorStaticInfo(m_selectActorId, m_selectCharacterId, m_selectCharacterUserId);
		if (selectActorStaticInfo != null)
		{
			if (m_characterSelectSkillUILayer.State != SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PushLayer(m_characterSelectSkillUILayer);
			}
			CharacterShowInfo characterShowInfo = new CharacterShowInfo(selectActorStaticInfo, _1: true);
			CharacterSelectChgType characterSelectChgType = CharacterSelectChgType.Change;
			EquipSeparatorType equipSeparatorType = BattleHelper._0024xUb();
			if (BattleHelper._0024sUb())
			{
				characterSelectChgType = CharacterSelectChgType.YunShan;
			}
			else if (flag2)
			{
				characterSelectChgType = CharacterSelectChgType.Mercenary;
			}
			else if (flag || BattleStaticVar.battleType == BattleType.BattleType_SkillEffectPreview)
			{
				characterSelectChgType = CharacterSelectChgType.ByYourSelf;
			}
			else if (BattleHelper._0024tUb())
			{
				characterSelectChgType = CharacterSelectChgType.SBSectBattle;
			}
			else if (equipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
			{
				characterSelectChgType = CharacterSelectChgType.EquipSeparator;
			}
			else if (BattleHelper._0024TUb())
			{
				characterSelectChgType = CharacterSelectChgType.FengShen;
			}
			m_characterSelectSkillUICtrl.UpdateCharacterView(characterShowInfo, characterSelectChgType, m_selectCharacterUserId, equipSeparatorType);
		}
		else
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CannotChangeActorSkillTip);
		}
	}

	protected override void OnChangeSoulStoneBtnClick()
	{
		CancelContinuousBattleState();
		base.OnChangeSoulStoneBtnClick();
	}

	protected override void OnChangeAccessoriesBtnClick()
	{
		CancelContinuousBattleState();
		base.OnChangeAccessoriesBtnClick();
	}

	private void PlacementButtonClick(UIControllerBase _1)
	{
		if (!IsDraging)
		{
			CloseAssistRelatePanel();
			BattlePlacementUITask.StartTask();
		}
	}

	private void MenuButtonClick(UIControllerBase _1)
	{
		if (!IsDraging)
		{
			CloseAssistRelatePanel();
			BattleMenuUITask.Show();
		}
	}

	private void OnStrategyBtnClick(UIControllerBase _1)
	{
		BattleStrategyUITask.StartUITask();
	}

	private void OnXunZiBtnClick(UIControllerBase _1)
	{
		CrosswordAchievementUITask.StartUITask(MainBattle._0024gdd());
	}

	private void OnCouponClick(UIControllerBase _1)
	{
		Singleton<BattleManager>.Instance.OnUseWorldRiftTicket();
	}

	private void OnRelicMissionClick(UIControllerBase _1)
	{
		if (BattleStaticVar.battleType == BattleType.BattleType_RelicBattle)
		{
			int num = GameStaticVar.gamePlayer._0024gZd();
			ConfigDataRelicBattleLevelInfo configDataRelicBattleLevelInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(num);
			RelicBattleMissionUITask.StartTask(null, configDataRelicBattleLevelInfo);
		}
	}

	private bool FormationConditionCheck(bool _1 = true)
	{
		switch (BattleStaticVar.battleType)
		{
		case BattleType.BattleType_RelicBattle:
		{
			if (!(Singleton<BattleManager>.Instance.mainBattle is IRelicBattleEnv relicBattleEnv))
			{
				return true;
			}
			Grid2D grid2D = relicBattleEnv._0024yfd();
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(grid2D, _1: true);
			if (actor == null || !relicBattleEnv._0024Zfd(actor.CharacterId))
			{
				if (_1)
				{
					TipWindowUITask.ShowTipWindow(15309, TipWindowUITask.TipType.Normal);
				}
				return false;
			}
			break;
		}
		case BattleType.BattleType_WuDaoCup:
			if (!CheckWuDaoCupCareerActorMax(_1))
			{
				return false;
			}
			break;
		}
		return true;
	}

	private bool CheckWuDaoCupCareerActorMax(bool _1)
	{
		int num = GameStaticVar.gamePlayer._0024IJd(0);
		ConfigDataWuDaoCupLevelInfo configDataWuDaoCupLevelInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(num);
		if (configDataWuDaoCupLevelInfo == null)
		{
			return false;
		}
		ConfigDataWuDaoCupSectInfo configDataWuDaoCupSectInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(configDataWuDaoCupLevelInfo.SectId);
		if (configDataWuDaoCupSectInfo == null || !configDataWuDaoCupSectInfo.IsChallenge || configDataWuDaoCupSectInfo.CareerActorMax <= 0)
		{
			return true;
		}
		Dictionary<CareerType, int> dictionary = new Dictionary<CareerType, int>();
		foreach (int selfFormationCharId in GetSelfFormationCharIdList())
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(selfFormationCharId);
			if (configDataCharacterInfo == null)
			{
				continue;
			}
			dictionary.TryGetValue(configDataCharacterInfo.Career, out var value);
			value++;
			if (value > configDataWuDaoCupSectInfo.CareerActorMax)
			{
				if (_1)
				{
					TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_WuDaoCupTip4.GetString(), configDataWuDaoCupSectInfo.CareerActorMax));
				}
				return false;
			}
			dictionary.set_Item(configDataCharacterInfo.Career, value);
		}
		return true;
	}

	private void FormationConfirmButtonClick(UIControllerBase _1)
	{
		if (IsDraging || m_playerContext == null)
		{
			return;
		}
		CloseAssistRelatePanel();
		OpenOrCloseReinforceUI(_1: false);
		if (CheckAndCancelFormationConfirmState() || !FormationConditionCheck())
		{
			return;
		}
		List<string> list = new List<string>();
		int count = GetSelfFormationCharIdList().Count;
		if (count < m_formationActorCountMin)
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_FormationActorNumLessMin), m_formationActorCountMin));
			return;
		}
		if (MessageBox.NeedConfirm(ENMessageBoxConfirmMask.BattleAssistNotActive) && !BattleStaticVar.isTeamUpMode)
		{
			if (count < m_formationActorCountMax)
			{
				list.Add(ConfigDataUtils._0024nGb(StringTableId.StringTableId_FormationActorNumLessMax));
			}
			if (m_battleAssistList.Count > 0 && m_formationActorCountMax >= 3 && (m_currentSelectAssist == 0 || !MainBattle._0024Scd(BattleStaticVar.hostTeam._0024NHA(), m_currentSelectAssist, out var _, out var _)))
			{
				list.Add(ConfigDataUtils._0024nGb(StringTableId.StringTableId_BattleAssetNotActive));
			}
			if (JiuRuFetterFormationUIController.IsShowJiuRuBuffNotActiveTip(MainBattle._0024gdd(), GetSelfFormationCharIdList()))
			{
				list.Add(ConfigDataUtils._0024nGb(StringTableId.StringTableId_JiuRuTowerGroupBuffTip));
			}
			if (BattleStaticVar.BattleAssistMode == BattleAssistMode.Fabao && BattleFaBaoHelper.IsHaveEmptyFaBaoSlot())
			{
				list.Add(ConfigDataUtils._0024nGb(StringTableId.StringTableId_Formation_HaveEmptyFaBaoSlotTip));
			}
			if (BattleHelper._0024Cvb(m_formationStaticActors))
			{
				list.Add(StringTableId.StringTableId_GodDemonBattleConflict.GetString());
			}
			if (BattleHelper._0024dvb(m_formationStaticActors))
			{
				list.Add(StringTableId.StringTableId_GodDemonBattleFull.GetString());
			}
			if (ReinforceHelper._0024Kvb())
			{
				List<PlayerTeamBattleFormationInfo.ReInforceItem> list2 = MainBattle._0024OuC(OwnerControllerId);
				if (list2.Count < ConstDefine.ReinforceHeroNum)
				{
					foreach (FormationStaticActor actor in m_canFormationActors)
					{
						if (actor.m_staticActor._0024ehC().Any() && list2.FindIndex((PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem) => reInforceItem.m_charId == actor.CharacterId) < 0)
						{
							list.Add(StringTableId.StringTableId_ReinforceTips0.GetString());
							break;
						}
					}
				}
			}
		}
		if (list.Count > 0)
		{
			m_formationConfirmTipUIController.UpdateInfo(list, FormationConfirm);
		}
		else
		{
			FormationConfirm();
		}
	}

	private void EnemyFormationToggleClick(UIControllerBase _1, bool _1)
	{
		if (IsDraging)
		{
			return;
		}
		CloseAssistRelatePanel();
		BattleStaticVar.hostTeam = Singleton<BattleManager>.Instance.curBattle._0024zUC(_1 ? "TestEnemy" : BattleStaticVar.hostUserId);
		InitFormationGridInfos();
		UpdateFormationInfo();
		bool flag = m_playerContext.IsFormationConfirm(BattleStaticVar.hostTeamControllerId);
		BattleFormationUICtrl.ShowOrHideReinforceItemGroup(!flag);
		if (flag)
		{
			BattleFormationUICtrl.UpdateReinforceItemInfo();
		}
		m_actorActionOrders.Clear();
		foreach (BattleActorInfo item in m_allFormationActorDic.get_Item(OwnerControllerId))
		{
			if (!m_actorActionOrders.Contains(item.ActorId))
			{
				m_actorActionOrders.Add(item.ActorId);
			}
		}
		UpdateActorInitActionValue();
		InitFormationActorList(MainBattle._0024gdd().AttackStaticActorPoolId);
	}

	protected override void EventOnCharacterSelectSkill_OnSkillSelect(int _1, int _1, bool _1, bool _1, string _1)
	{
		if (IsDraging)
		{
			return;
		}
		CloseAssistRelatePanel();
		StaticActor staticActor = null;
		FormationStaticActor formationStaticActor = TryGetActorFromAidListByUserId(_1);
		if (formationStaticActor != null)
		{
			staticActor = formationStaticActor.m_staticActor;
		}
		else
		{
			UpdateSelectedEquipSeparatorActorInFormation();
		}
		StaticActor selectActorStaticInfo = GetSelectActorStaticInfo(m_selectActorId, _1, m_selectCharacterUserId);
		if (BattleStaticVar.battleType == BattleType.BattleType_SkillEffectPreview)
		{
			staticActor = selectActorStaticInfo;
		}
		if (staticActor != null)
		{
			if (_1)
			{
				if (_1)
				{
					staticActor._0024KhC(_1);
				}
				else
				{
					staticActor._0024LhC(_1);
				}
			}
			else if (_1)
			{
				staticActor._0024ohC(_1);
			}
			else
			{
				staticActor._0024phC(_1);
			}
		}
		ChangeSkillButtonClick(null);
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(m_selectActorId);
		if (actor != null && actor.CharacterId == _1)
		{
			if (BattleHelper._0024uUb())
			{
				if (_1)
				{
					if (_1)
					{
						actor.BattleActor._0024KhC(_1);
					}
					else
					{
						actor.BattleActor._0024LhC(_1);
					}
				}
				else if (_1)
				{
					actor.BattleActor._0024ohC(_1);
				}
				else
				{
					actor.BattleActor._0024phC(_1);
				}
			}
			else
			{
				actor._0024ATb(_1, _1, _1);
			}
			bool flag = m_enablePreBattleQuickChange && _1 == m_playerContext.GamePlayer._0024ojD();
			bool flag2 = IsFriendAidActor();
			m_actorInfoCtrl.ShowAndUpdateInfoWithBattleActor(actor, null, flag, flag2, selectActorStaticInfo, BattleHelper._0024vUb());
		}
		else if (m_selectCharacterId == _1)
		{
			bool flag3 = m_enablePreBattleQuickChange && _1 == m_playerContext.GamePlayer._0024ojD();
			bool flag4 = IsFriendAidActor();
			m_actorInfoCtrl.ShowAndUpdateInfo(selectActorStaticInfo, null, flag3, flag4, BattleHelper._0024vUb());
		}
		else
		{
			Debug.Log($"[Skill] SelectCharID:{m_selectCharacterId}, CharID:{_1}, SkillID:{_1}");
			CharacterSelectSkill_OnReturn();
		}
		BattleFormationUICtrl.UpdateFormationActorTotalPower(GetCurrentTotalBattlePower());
	}

	protected override void OnChangeGodDemonSlotChar(int _1, int _1, int _1, int _1)
	{
		if (IsDraging)
		{
			return;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo == null || !GodDemonUIUtil.IsGodDemon(_1))
		{
			return;
		}
		bool flag = GodDemonUIUtil.IsAttackSlot(configDataCharacterInfo.ActorSign, _1);
		int num = GetStaticActorFollowId(_1)?._0024BFC() ?? 0;
		StaticActor staticActorFollowId = GetStaticActorFollowId(_1);
		staticActorFollowId?._0024AIC(flag, _1, _1, num);
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(OwnerControllerId, _1, staticActorFollowId?._0024MLD().SourceFrom ?? CharInstanceSourceFrom.SourceFrom_None);
		if (actor != null)
		{
			actor.BattleActor._0024AIC(flag, _1, _1, num);
			if (!m_godDemonAffectActorIds.Contains(actor.ActorId))
			{
				m_godDemonAffectActorIds.Add(actor.ActorId);
			}
		}
		if (_1 <= 0 || _1 == _1 || !GodDemonUIUtil.IsGodDemon(_1))
		{
			return;
		}
		ConfigDataCharacterInfo configDataCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		StaticActor staticActorFollowId2 = GetStaticActorFollowId(_1);
		int slotCharSlotId = GodDemonUIUtil.GetSlotCharSlotId(staticActorFollowId2, _1);
		if (slotCharSlotId > 0)
		{
			flag = GodDemonUIUtil.IsAttackSlot(configDataCharacterInfo2.ActorSign, slotCharSlotId);
			staticActorFollowId2?._0024AIC(flag, slotCharSlotId, 0, 0);
		}
		BattleActorInfo actor2 = BattleActorInfoManager.Instance.GetActor(OwnerControllerId, _1, staticActorFollowId2?._0024MLD().SourceFrom ?? CharInstanceSourceFrom.SourceFrom_None);
		if (actor2 == null)
		{
			return;
		}
		slotCharSlotId = GodDemonUIUtil.GetSlotCharSlotId(actor2.BattleActor, _1);
		if (slotCharSlotId > 0)
		{
			flag = GodDemonUIUtil.IsAttackSlot(configDataCharacterInfo2.ActorSign, slotCharSlotId);
			actor2.BattleActor._0024AIC(flag, slotCharSlotId, 0, 0);
			if (!m_godDemonAffectActorIds.Contains(actor2.ActorId))
			{
				m_godDemonAffectActorIds.Add(actor2.ActorId);
			}
		}
	}

	protected override void OnChangeGodDemonSlotCharClose()
	{
		BattleFormationUICtrl.UpdateContentInfo(m_canFormationActors, m_formationStaticActors);
		BattleFormationUICtrl.UpdateFormationActorTotalPower(GetCurrentTotalBattlePower());
		foreach (int godDemonAffectActorId in m_godDemonAffectActorIds)
		{
			Singleton<EventManager>.Instance._0024VNb(EventID.UpdateSceneActorBloodState, godDemonAffectActorId);
		}
		m_godDemonAffectActorIds.Clear();
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(m_selectActorId);
		if (actor != null)
		{
			bool enablePreBattleQuickChange = m_enablePreBattleQuickChange;
			bool flag = IsFriendAidActor();
			StaticActor selectActorStaticInfo = GetSelectActorStaticInfo(m_selectActorId, m_selectCharacterId, m_selectCharacterUserId);
			m_actorInfoCtrl.ShowAndUpdateInfoWithBattleActor(actor, null, enablePreBattleQuickChange, flag, selectActorStaticInfo, BattleHelper._0024vUb());
		}
		else
		{
			StaticActor selectActorStaticInfo2 = GetSelectActorStaticInfo(m_selectActorId, m_selectCharacterId, m_selectCharacterUserId);
			bool enablePreBattleQuickChange2 = m_enablePreBattleQuickChange;
			bool flag2 = IsFriendAidActor();
			m_actorInfoCtrl.ShowAndUpdateInfo(selectActorStaticInfo2, null, enablePreBattleQuickChange2, flag2, BattleHelper._0024vUb());
		}
	}

	private void UpdateSelectedEquipSeparatorActorInFormation()
	{
		if (!IsMercenary(m_selectActorId, m_selectCharacterId, m_selectCharacterUserId))
		{
			UpdateActorCache(m_selectCharacterId);
		}
	}

	private void UpdateActorCache(int _1)
	{
		if (BattleHelper._0024xUb() == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			return;
		}
		int num = m_playerContext.GamePlayer._0024hkd(MainBattle._0024gdd());
		IStaticActorPool staticActorPool = m_playerContext.GamePlayer._0024EMD(MainBattle._0024gdd().AttackStaticActorPoolId, num);
		if (!staticActorPool._0024QPd(_1) || !(staticActorPool._0024PPd(_1) is StaticActor staticActor))
		{
			return;
		}
		for (int i = 0; i < m_canFormationActors.Count; i++)
		{
			if (m_canFormationActors.get_Item(i).CharacterId == _1)
			{
				m_canFormationActors.get_Item(i).m_staticActor = staticActor;
				break;
			}
		}
	}

	protected override bool IsSoulStonePackInFormation(SoulPlanInfo _1)
	{
		List<int> selfFormationCharIdList = GetSelfFormationCharIdList();
		EquipSeparatorType equipSeparatorType = BattleHelper._0024xUb();
		long[] soulInstanceIds = _1.m_soulInstanceIds;
		foreach (long num in soulInstanceIds)
		{
			if (equipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
			{
				if (m_playerContext.GamePlayer._0024XHD(num))
				{
					int item = m_playerContext.GamePlayer._0024yHD(num);
					if (selfFormationCharIdList.Contains(item))
					{
						return true;
					}
				}
			}
			else
			{
				int item2 = m_playerContext.GamePlayer._0024MVd(equipSeparatorType, num);
				if (selfFormationCharIdList.Contains(item2))
				{
					return true;
				}
			}
		}
		return false;
	}

	protected override void OnSelectSoulStonePackConfirm(int _1, int _1)
	{
		if (IsDraging)
		{
			return;
		}
		if (BattleHelper._0024xUb() != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			UpdateSelectedEquipSeparatorActorInFormation();
		}
		CloseAssistRelatePanel();
		OnChangeSoulStoneBtnClick();
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(m_selectActorId);
		SoulPlanInfo soulPlanInfo = m_playerContext.GamePlayer._0024sae(_1);
		long[] array = new long[3]
		{
			soulPlanInfo.m_soulInstanceIds[0],
			soulPlanInfo.m_soulInstanceIds[1],
			soulPlanInfo.m_soulInstanceIds[2]
		};
		m_playerContext.ManualActionCtxFindAndTakeDownSoul(BattleStaticVar.hostTeamControllerId, array[0], array[1], array[2], out var _2);
		if (actor != null && actor.CharacterId == _1)
		{
			SoulItemInfo[] array2 = new SoulItemInfo[3];
			for (int i = 0; i < array.Length; i++)
			{
				SoulItemInfo soulItemInfo = m_playerContext.GamePlayer._0024JhD<SoulItemInfo>(array[i]);
				array2[i] = soulItemInfo;
			}
			m_playerContext.ManualActionCtxWeaponInlaySoul(BattleStaticVar.hostTeamControllerId, actor.ActorId, array2[0], array2[1], array2[2], out _2);
			if (_2 != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(_2);
				return;
			}
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SuccessfulReplacement));
			Debug.Log($"OnSelectSoulStonePackConfirm charId:{m_selectCharacterId}, soulStoneId:{array[0]}, soulStoneId:{array[1]}, soulStoneId:{array[2]}");
		}
		if (m_selectCharacterId == _1)
		{
			StaticActor staticActorFollowId = GetStaticActorFollowId(m_selectCharacterId);
			m_actorInfoCtrl.ShowAndUpdateInfo(staticActorFollowId, null, m_enablePreBattleQuickChange, _1: false, BattleHelper._0024vUb());
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SuccessfulReplacement));
		}
		else
		{
			OnSelectSoulStonePackPanelClose();
		}
		BattleFormationUICtrl.UpdateFormationActorTotalPower(GetCurrentTotalBattlePower());
	}

	protected override List<int> GetFormationCharIdList()
	{
		return GetSelfFormationCharIdList();
	}

	protected override void OnSelectAccessoryConfirm(int _1, CharacterEquipType _1, long _1)
	{
		if (IsDraging)
		{
			return;
		}
		if (BattleHelper._0024xUb() != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			UpdateSelectedEquipSeparatorActorInFormation();
		}
		CloseAssistRelatePanel();
		OnChangeAccessoriesBtnClick();
		InstanceBagItem instanceBagItem = m_playerContext.GamePlayer._0024JhD<InstanceBagItem>(_1);
		m_playerContext.ManualActionCtxFindAndTakeDownJewelry(BattleStaticVar.hostTeamControllerId, _1, instanceBagItem, out var _2);
		if (_2 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(m_selectActorId);
		if (actor != null && actor.CharacterId == _1)
		{
			instanceBagItem = m_playerContext.GamePlayer._0024JhD<InstanceBagItem>(_1);
			m_playerContext.ManualActionCtxTakeOnJewelry(BattleStaticVar.hostTeamControllerId, actor.ActorId, _1, instanceBagItem, out _2);
			if (_2 != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(_2);
				return;
			}
			Debug.Log($"OnSelectAccessoryConfirm battleActor charId:{m_selectCharacterId}, accessoryInsId:{_1}");
		}
		if (m_selectCharacterId == _1)
		{
			StaticActor staticActorFollowId = GetStaticActorFollowId(m_selectCharacterId);
			m_actorInfoCtrl.ShowAndUpdateInfo(staticActorFollowId, null, m_enablePreBattleQuickChange, _1: false, BattleHelper._0024vUb());
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SuccessfulReplacement));
		}
		else
		{
			OnSelectAccessoriesPanelClose();
		}
		BattleFormationUICtrl.UpdateFormationActorTotalPower(GetCurrentTotalBattlePower());
	}

	protected override void OnApplyJewelryPlan(int _1, JewelryPlanInfo _1)
	{
		if (!IsDraging)
		{
			BattleHelper._0024xUb();
			UpdateBattleCharActorAfterPlanApply(_1);
			if (m_selectCharacterId == _1)
			{
				CloseAssistRelatePanel();
				OnChangeAccessoriesBtnClick();
				StaticActor staticActorFollowId = GetStaticActorFollowId(m_selectCharacterId);
				m_actorInfoCtrl.ShowAndUpdateInfo(staticActorFollowId, null, m_enablePreBattleQuickChange, _1: false, BattleHelper._0024vUb());
			}
			else
			{
				OnSelectAccessoriesPanelClose();
			}
			BattleFormationUICtrl.UpdateFormationActorTotalPower(GetCurrentTotalBattlePower());
		}
	}

	private void UpdateBattleCharActorAfterPlanApply(int _1)
	{
		foreach (int selfFormationActorId in GetSelfFormationActorIdList())
		{
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(selfFormationActorId);
			if (actor == null || actor.BattleActor == null || actor.CharacterId != _1)
			{
				continue;
			}
			StaticActor staticActorFollowId = GetStaticActorFollowId(_1);
			if (staticActorFollowId == null)
			{
				break;
			}
			for (int i = 0; i < 4; i++)
			{
				CharacterEquipType characterEquipType = (CharacterEquipType)i;
				InstanceBagItem instanceBagItem = staticActorFollowId._0024ELd(characterEquipType);
				int _2;
				if (instanceBagItem != null)
				{
					m_playerContext.ManualActionCtxTakeOnJewelry(BattleStaticVar.hostTeamControllerId, actor.ActorId, characterEquipType, instanceBagItem, out _2);
				}
				else
				{
					m_playerContext.ManualActionCtxTakeDownJewelry(BattleStaticVar.hostTeamControllerId, actor.ActorId, characterEquipType, out _2);
				}
			}
			break;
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

	private void OnChatButtonClick(UIControllerBase _1)
	{
		if (!IsDraging)
		{
			BattleFormationUICtrl.AssistDetailUICtrl.ShowOrHideAssistDetailPanel(false, false);
			if (BattleHelper._0024NUb(_1: false))
			{
				EmotionUITask.StartEmotionUITaskInBattle(new Vector2(114f, 298f));
			}
			else if (BattleStaticVar.battleType == BattleType.BattleType_PeakArenaLobby && !Singleton<BattleManager>.Instance.isReportReplay)
			{
				ChatNetHandlerWrapPVPLobby chatNetHandlerWrapPVPLobby = new ChatNetHandlerWrapPVPLobby(_1: true);
				ChatUITask.StartTask(ChatChannelType.Team, chatNetHandlerWrapPVPLobby);
			}
			else if (BattleStaticVar.isTeamUpMode)
			{
				ChatUITask.StartTask(ChatChannelType.Team);
			}
			else
			{
				ChatUITask.StartTask();
			}
		}
	}

	private void OnActorOrderButtonClick(UIControllerBase _1)
	{
		if (IsDraging)
		{
			return;
		}
		CancelContinuousBattleState();
		CloseAssistRelatePanel();
		for (int num = m_actorActionOrders.Count - 1; num >= 0; num--)
		{
			int num2 = m_actorActionOrders.get_Item(num);
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(num2);
			if (actor == null || actor.BattleActor._0024kIC())
			{
				m_actorActionOrders.RemoveAt(num);
			}
		}
		m_battleActorOrderUICtrl.UpdateInfo(m_actorActionOrders);
	}

	private void OnAssistItemButtonClick(UIControllerBase _1)
	{
		if (!IsDraging)
		{
			HideActorInfoUI();
			BattleFormationUICtrl.AssistUICtrl.ShowOrHideAssistsPanel();
		}
	}

	private void OnContinueBattleButtonClick(UIControllerBase _1)
	{
		if (!IsDraging)
		{
			if (GetSelfFormationCharIdList().Count < m_formationActorCountMin)
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_FormationActorNumLessMin), m_formationActorCountMin));
				return;
			}
			Singleton<BattleManager>.Instance.IsActiveContinuousBattle = !Singleton<BattleManager>.Instance.IsActiveContinuousBattle;
			UpdateContinueBattleState();
		}
	}

	protected override void OnHeroItemClick(int _1, string _1)
	{
		if (!IsDraging)
		{
			m_selectCharacterId = _1;
			m_selectCharacterUserId = _1;
			if (m_isReinforceFormation)
			{
				OnReinforceHeroClick(_1, _1);
				return;
			}
			FormationStaticActor formationStaticActorFollowId = GetFormationStaticActorFollowId(m_selectCharacterId, _1);
			bool flag = m_enablePreBattleQuickChange && _1 == m_playerContext.GamePlayer._0024ojD();
			bool flag2 = IsFriendAidActor();
			m_actorInfoCtrl.ShowAndUpdateInfo(formationStaticActorFollowId.m_staticActor, Input.mousePosition, flag, flag2, BattleHelper._0024vUb());
			CharacterSelectSkill_OnReturn();
			OnSelectSoulStonePackPanelClose();
			OnSelectAccessoriesPanelClose();
			CloseAssistRelatePanel();
		}
	}

	protected override void OnHeroItemDragBegin(int _1, string _1)
	{
		if (!IsDraging)
		{
			CheckAndCancelFormationConfirmState();
			CancelContinuousBattleState();
			base.OnHeroItemDragBegin(_1, _1);
			m_selectCharacterId = _1;
			m_selectActorId = -1;
			FormationStaticActor formationStaticActor = TryGetActorFromAidListByCharacterId(_1);
			if (formationStaticActor != null && formationStaticActor.m_userId == _1)
			{
				m_friendAidActorFormationDragFlag = true;
				BattleFormationUICtrl.UpdateDragImageInfo(formationStaticActor.m_staticActor, _1, formationStaticActor.m_star, formationStaticActor.m_skinId);
			}
			else
			{
				m_friendAidActorFormationDragFlag = false;
			}
			CloseAssistRelatePanel();
			Singleton<BattleSceneGridManager>.Instance.HideInteractionGrid();
			BattlePerformUITask.Instance.ShowOrHideActorSignState(false);
		}
	}

	protected override void OnHeroItemDragEnd(Vector2 _1)
	{
		base.OnHeroItemDragEnd(_1);
		if (m_selectCharacterId == -1)
		{
			return;
		}
		if (m_isReinforceFormation)
		{
			OnReinforceHeroDragEnd(_1);
			return;
		}
		Grid2D location = Grid2D.Null;
		bool isValid = false;
		bool canFormation = false;
		if (MonoSingleton<BattleSceneCameraManager>.Instance.GetPositionByScreenPosition(_1, out var _2) && CheckIsFormationGrid(_2, out location))
		{
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(location, _1: true);
			isValid = true;
			canFormation = actor?._0024Ttb() ?? true;
		}
		if ((isValid & canFormation) && ReinforceHelper._0024Kvb())
		{
			List<PlayerTeamBattleFormationInfo.ReInforceItem> list = BattleStaticVar.mainBattle._0024OuC(BattleStaticVar.hostTeam._0024oHA());
			PlayerTeamBattleFormationInfo.ReInforceItem reinforceItem = list.Find((PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem) => reInforceItem.m_charId == m_selectCharacterId);
			if (reinforceItem != null)
			{
				MessageBox.Show(StringTableId.StringTableId_ReinforceTips1, () =>
				{
					ReinforceFormation(2, reinforceItem, null);
					BattleFormationUICtrl.UpdateReinforceItemInfo();
					OnHeroItemDragEndFormation(isValid, canFormation, location);
				}, null);
				return;
			}
		}
		OnHeroItemDragEndFormation(isValid, canFormation, location);
	}

	private void OnHeroItemDragEndFormation(bool _1, bool _1, Grid2D _1)
	{
		if (_1)
		{
			if (_1)
			{
				SetPlayerActorInFormation(_1);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_CannotExchangeActorPosition));
			}
		}
		else
		{
			Debug.Log("error, cannot formation!!! please check");
		}
		m_friendAidActorFormationDragFlag = false;
		m_selectCharacterId = -1;
	}

	protected override void EventOnFingerClick(Vector2 _1)
	{
		m_selectCharacterId = (m_selectActorId = -1);
		if (!MonoSingleton<BattleSceneCameraManager>.Instance.GetGrid2DByScreenPosition(_1, out var _2))
		{
			HideActorInfoUI();
			Singleton<BattleSceneGridManager>.Instance.HideInteractionGrid();
			BattlePerformUITask.Instance.ShowOrHideActorSignState(false);
		}
		else
		{
			CloseAssistRelatePanel();
			ShowClickedFacilities(_2);
			ShowClickedCharActor(_2, _1);
			m_sourceLocation = _2;
			base.EventOnFingerClick(_1);
		}
	}

	private void ShowClickedFacilities(Grid2D _1)
	{
		BattleGrid battleGrid = MainBattle._0024YwA(_1);
		if (battleGrid == null)
		{
			return;
		}
		List<BattleActorChar> list = new List<BattleActorChar>();
		BattleActorFacilitie battleActorFacilitie = battleGrid._0024oH();
		if (battleActorFacilitie != null)
		{
			BattleSceneFacilitie sceneActor = BattleSceneActorManager.Instance.GetSceneActor<BattleSceneFacilitie>(battleActorFacilitie._0024AFC());
			if (sceneActor != null && sceneActor.IsVisible && !battleActorFacilitie._0024ZJC())
			{
				list.Add(battleActorFacilitie);
			}
		}
		BattleActorGroundBuf battleActorGroundBuf = battleGrid._0024OH();
		if (battleActorGroundBuf != null)
		{
			BattleSceneGBuf sceneActor2 = BattleSceneActorManager.Instance.GetSceneActor<BattleSceneGBuf>(battleActorGroundBuf._0024AFC());
			if (sceneActor2 != null && sceneActor2.IsVisible)
			{
				list.Add(battleActorGroundBuf);
			}
		}
		if (list.Count == 0)
		{
			BattleFormationUICtrl.FacilityUIController.HideFacilityInfo();
		}
		else
		{
			BattleFormationUICtrl.FacilityUIController.ShowFacilityInfo(list);
		}
		if (battleActorFacilitie != null && battleActorFacilitie._0024ZJC())
		{
			m_organDecsUIController.ShowAndUpdateUIByActor(battleActorFacilitie, Input.mousePosition);
		}
	}

	private void ShowClickedCharActor(Grid2D _1, Vector2 _1)
	{
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(_1, _1: true);
		if (actor == null || !actor.IsVisible)
		{
			HideActorInfoUI();
			Singleton<BattleSceneGridManager>.Instance.HideInteractionGrid();
			Singleton<BattleSceneGridManager>.Instance.ShowOrHideClickGrid(_1: true, _1);
			BattlePerformUITask.Instance.ShowOrHideActorSignState(false);
			return;
		}
		m_selectCharacterId = actor.CharacterId;
		FormationStaticActor formationStaticActor = TryGetActorFromAidListByCharacterId(m_selectCharacterId);
		if (m_friendAidActorFormationFlag && formationStaticActor != null)
		{
			m_selectCharacterUserId = formationStaticActor.m_userId;
		}
		else
		{
			m_selectCharacterUserId = m_playerContext.GamePlayer._0024ojD();
		}
		ShowActorInfoUI(actor, _1);
		if (actor.ActorId != m_selectActorId || Grid2D._0024Bfb(m_sourceLocation, _1))
		{
			List<BattleGridInfo4Move> list = actor._0024sTb();
			List<BattleGridInfo4Select> list2 = actor._0024UTb();
			list = AdjustMoveAble(list, actor);
			Singleton<BattleSceneGridManager>.Instance.ShowInteractionGrid(actor._0024VTb(), list, list2, null);
			Singleton<BattleSceneGridManager>.Instance.ShowOrHideClickGrid(_1: true, _1);
			int normalSkillId = actor.NormalSkillId;
			BattlePerformUITask.Instance.ShowOrHideActorSignState(_1: true, actor, list2, normalSkillId);
		}
		m_selectActorId = actor.ActorId;
	}

	private void ShowActorInfoUI(BattleActorInfo _1, Vector2 _1)
	{
		if (_1 != null && _1.BattleActor != null)
		{
			if (_1.BattleActor._0024ZJC())
			{
				ShowOrganInfoUI(_1.BattleActor);
				return;
			}
			bool flag = m_enablePreBattleQuickChange && m_selectCharacterUserId == m_playerContext.GamePlayer._0024ojD();
			bool flag2 = IsFriendAidActor();
			StaticActor selectActorStaticInfo = GetSelectActorStaticInfo(m_selectActorId, m_selectCharacterId, m_selectCharacterUserId);
			m_actorInfoCtrl.ShowAndUpdateInfoWithBattleActor(_1, _1, flag, flag2, selectActorStaticInfo, BattleHelper._0024vUb());
		}
	}

	private void ShowOrganInfoUI(BattleActorChar _1)
	{
		if (m_layerArray[7].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[7]);
		}
		m_organDecsUIController.ShowAndUpdateUIByActor(_1, Input.mousePosition);
	}

	private void HideOrganInfoUI()
	{
		m_organDecsUIController.ShowUI(false, true);
	}

	protected override void EventOnFingerDragBegin(Vector2 _1)
	{
		if (IsDraging)
		{
			return;
		}
		CloseAssistRelatePanel();
		if (MonoSingleton<BattleSceneCameraManager>.Instance.GetGrid2DByScreenPosition(_1, out var _2))
		{
			if (!CheckIsFormationGrid(_2))
			{
				return;
			}
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(_2, _1: true);
			if (actor == null)
			{
				return;
			}
			CheckAndCancelFormationConfirmState();
			CancelContinuousBattleState();
			m_selectActorId = actor.ActorId;
			m_selectCharacterId = actor.CharacterId;
			int num = 0;
			int num2 = 0;
			FormationStaticActor formationStaticActor = TryGetActorFromAidListByCharacterId(m_selectCharacterId);
			string text;
			StaticActor staticActor;
			if (m_friendAidActorFormationFlag && formationStaticActor != null)
			{
				text = formationStaticActor.m_userId;
				staticActor = formationStaticActor.m_staticActor;
				num = formationStaticActor.m_skinId;
				num2 = formationStaticActor.m_star;
			}
			else
			{
				text = m_playerContext.GamePlayer._0024ojD();
				staticActor = GetSelectActorStaticInfo(m_selectActorId, m_selectCharacterId, text);
			}
			if (ControllerUtility.HasControllerPermission(actor) || TeamUtility.IsHostTeamActorId(actor.ActorId))
			{
				Singleton<BattleSceneGridManager>.Instance.HideInteractionGrid();
				BattlePerformUITask.Instance.ShowOrHideActorSignState(false);
				BattleFormationUICtrl.SetDragImagePos(_1);
				if (actor._0024ttb())
				{
					BattleSceneActorManager.Instance.RemoveSceneActor(actor.ActorId);
					BattleFormationUICtrl.UpdateDragImageInfo(staticActor, text, num2, num);
					IsDraging = true;
					AudioPlayUtility.PlaySoundIndependently("UI_Combat_SpiritItem_PickUp");
				}
				else
				{
					TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_CannotMoveActorPosition));
					m_selectCharacterId = (m_selectActorId = -1);
				}
			}
		}
		base.EventOnFingerDragBegin(_1);
	}

	protected override void EventOnFingerDragEnd(Vector2 _1)
	{
		base.EventOnFingerDragEnd(_1);
		if (!IsDraging)
		{
			return;
		}
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(m_selectActorId);
		if (actor != null)
		{
			MonoSingleton<BattleSceneCameraManager>.Instance.GetPositionByScreenPosition(_1, out var _2);
			if (CheckIsFormationGrid(_2, out var _3))
			{
				if (actor.ActorId == m_selectActorId && Grid2D._0024bfb(_3, actor.Location))
				{
					BattleSceneActorManager.Instance.AddSceneActor(actor);
				}
				else
				{
					BattleActorInfo actor2 = BattleActorInfoManager.Instance.GetActor(_3, _1: true);
					if (actor2 == null || actor2._0024ttb())
					{
						if (!MovePlayerActorInFormation(_3))
						{
							BattleSceneActorManager.Instance.AddSceneActor(actor);
						}
					}
					else
					{
						TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_CannotExchangeActorPosition));
						BattleSceneActorManager.Instance.AddSceneActor(actor);
					}
				}
			}
			else if (BattleStaticVar.isTeamUpMode)
			{
				BattleSceneActorManager.Instance.AddSceneActor(actor);
			}
			else
			{
				int count = GetSelfFormationCharIdList().Count;
				if (BattleStaticVar.isOnlineBattle && count == 1)
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CannotRemoveLastFormationActor);
					BattleSceneActorManager.Instance.AddSceneActor(actor);
				}
				else if (BattleHelper._0024oUb())
				{
					TipWindowUITask.ShowTipWindow(8940, TipWindowUITask.TipType.Normal);
					BattleSceneActorManager.Instance.AddSceneActor(actor);
				}
				else if (!RemovePlayerActorInFormation(m_selectActorId))
				{
					BattleSceneActorManager.Instance.AddSceneActor(actor);
				}
				else
				{
					FormationStaticActor formationStaticActor = TryGetActorFromAidListByCharacterId(actor.CharacterId);
					if (m_friendAidActorFormationFlag && formationStaticActor != null)
					{
						ChangeFriendAidActorFormationFlag();
					}
				}
			}
		}
		m_selectCharacterId = -1;
		m_selectActorId = -1;
		IsDraging = false;
	}

	protected override void CloseAssistRelatePanel()
	{
		base.CloseAssistRelatePanel();
		if ((bool)BattleFormationUICtrl.m_beastRightUIInFormation)
		{
			BattleFormationUICtrl.m_beastRightUIInFormation.ShowBeastScrollView(false, true);
		}
	}

	protected override void InitFormationActorList(int _1)
	{
		base.InitFormationActorList(_1);
		if (BattleStaticVar.battleType == BattleType.BattleType_PeakArenaOldWorld)
		{
			ConfigDataPeakArenaOldWorldSeasonInfo configDataPeakArenaOldWorldSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaOldWorldSeasonInfo(GameStaticVar.gamePlayer._0024OZD());
			if (configDataPeakArenaOldWorldSeasonInfo != null)
			{
				HashSet<int> validCharIds = new HashSet<int>(configDataPeakArenaOldWorldSeasonInfo.SupportCharIds);
				m_canFormationActors.RemoveAll((FormationStaticActor formationStaticActor) => !validCharIds.Contains(formationStaticActor.CharacterId));
			}
		}
		HandlePeakArenaYongBingHero();
		string userId = m_playerContext.GamePlayer._0024ojD();
		foreach (FormationStaticActor canFormationActor in m_canFormationActors)
		{
			canFormationActor.m_userId = userId;
		}
	}

	private void UpdateContinueBattleState()
	{
		if (Singleton<BattleManager>.Instance.IsActiveContinuousBattle)
		{
			m_oneSecond = 0f;
			m_continueBattleCountDownTime = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_ContinuousBattleCountDownDuration) / 1000;
			BattleFormationUICtrl.UpdateContinueCountDownText(m_continueBattleCountDownTime);
			m_continueBattleFormationTimingFlag = true;
			BattleFormationUICtrl.UpdateContinueBattleState(_1: true);
		}
		else
		{
			m_continueBattleFormationTimingFlag = false;
			BattleFormationUICtrl.UpdateContinueBattleState(_1: false);
		}
	}

	protected override void HideActorInfoUI()
	{
		m_selectCharacterUserId = string.Empty;
		HideOrganInfoUI();
		base.HideActorInfoUI();
	}

	protected override void ShowOrHideSetupEfx(bool _1)
	{
		Singleton<BattleSceneGridManager>.Instance.RemoveAllGridSomeEfx(GridEffectType.MineSetup | GridEffectType.MineSetupArrow | GridEffectType.EnemySetup | GridEffectType.EnemySetupArrow | GridEffectType.DynamicSetUp);
		if (_1)
		{
			foreach (ConfActorPose setupGrid in m_setupGrids)
			{
				Grid2D grid2D = new Grid2D(setupGrid.X, setupGrid.Y);
				Singleton<BattleSceneGridManager>.Instance.AddGirdSomeEfx(grid2D, GridEffectType.MineSetup);
				if (BattleActorInfoManager.Instance.GetActor(grid2D, _1: true) == null)
				{
					Singleton<BattleSceneGridManager>.Instance.AddGirdSomeEfx(grid2D, GridEffectType.MineSetupArrow);
				}
			}
			foreach (ConfActorPose enemySetupGrid in m_enemySetupGrids)
			{
				Grid2D grid2D2 = new Grid2D(enemySetupGrid.X, enemySetupGrid.Y);
				Singleton<BattleSceneGridManager>.Instance.AddGirdSomeEfx(grid2D2, GridEffectType.EnemySetup);
				if (BattleActorInfoManager.Instance.GetActor(grid2D2, _1: true) == null)
				{
					Singleton<BattleSceneGridManager>.Instance.AddGirdSomeEfx(grid2D2, GridEffectType.EnemySetupArrow);
				}
			}
			SetupShowSpecialEfx();
		}
		Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
	}

	private void SetupShowSpecialEfx()
	{
		switch (BattleStaticVar.battleType)
		{
		case BattleType.BattleType_RiftReview:
		{
			int num = GameStaticVar.gamePlayer._0024IJd(0);
			ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(num);
			if (configDataRiftReviewSectionInfo == null)
			{
				break;
			}
			ConfigDataRiftReviewLevelInfo configDataRiftReviewLevelInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewLevelInfo(configDataRiftReviewSectionInfo.RiftLevelId);
			if (configDataRiftReviewLevelInfo.AttackTeamBufGrids.IsNullOrEmpty())
			{
				break;
			}
			GameObject asset2 = AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SetupPrefab_Mine_Gold.prefab");
			{
				foreach (ConfActorPose attackTeamBufGrid in configDataRiftReviewLevelInfo.AttackTeamBufGrids)
				{
					Grid2D grid2D = new Grid2D(attackTeamBufGrid.X, attackTeamBufGrid.Y);
					Singleton<BattleSceneGridManager>.Instance.RemoveGridSomeEfx(grid2D, GridEffectType.MineSetup);
					Singleton<BattleSceneGridManager>.Instance.AddGirdSomeEfx(grid2D, GridEffectType.DynamicSetUp, 0f, 0, asset2);
				}
				break;
			}
		}
		case BattleType.BattleType_RelicBattle:
			if (Singleton<BattleManager>.Instance.mainBattle is IRelicBattleEnv relicBattleEnv)
			{
				Grid2D grid2D2 = relicBattleEnv._0024yfd();
				GameObject asset3 = AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SetupPrefab_Mine_Gold.prefab");
				Singleton<BattleSceneGridManager>.Instance.RemoveGridSomeEfx(grid2D2, GridEffectType.MineSetup);
				Singleton<BattleSceneGridManager>.Instance.AddGirdSomeEfx(grid2D2, GridEffectType.DynamicSetUp, 0f, 0, asset3);
			}
			break;
		case BattleType.BattleType_GDTribulation:
		{
			if (GameStaticVar.gamePlayer._0024Bxd(m_battleSceneInfo, out var _, out var _2))
			{
				GameObject asset = AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SetupPrefab_Mine_Gold.prefab");
				Singleton<BattleSceneGridManager>.Instance.RemoveGridSomeEfx(_2, GridEffectType.MineSetup);
				Singleton<BattleSceneGridManager>.Instance.RemoveGridSomeEfx(_2, GridEffectType.MineSetupArrow);
				Singleton<BattleSceneGridManager>.Instance.AddGirdSomeEfx(_2, GridEffectType.DynamicSetUp, 0f, 0, asset);
			}
			break;
		}
		}
	}

	protected override void InitFormationGridInfos()
	{
		if (BattleHelper._0024MUb())
		{
			switch (BattleStaticVar.hostTeam._0024NHA())
			{
			case BattleCamp.Attack:
				m_setupGrids = MainBattle._0024GXC();
				m_formationActorCountMin = m_battleSceneInfo.AttackTeamFormationMin;
				m_formationActorCountMax = MainBattle._0024zXC();
				m_enemySetupGrids = MainBattle._0024hXC();
				break;
			case BattleCamp.Defend:
				m_setupGrids = MainBattle._0024hXC();
				m_formationActorCountMin = m_battleSceneInfo.DefendTeamFormationMin;
				m_formationActorCountMax = MainBattle._0024ZXC();
				m_enemySetupGrids = MainBattle._0024GXC();
				break;
			default:
				Debug.LogError("自己的战斗阵营不合法");
				break;
			}
		}
		else
		{
			ControllerId ownerControllerId = OwnerControllerId;
			m_setupGrids = MainBattle._0024HXC(ownerControllerId);
			m_formationActorCountMin = m_battleSceneInfo.AttackTeamFormationMin;
			m_formationActorCountMax = (BattleStaticVar.isTeamUpMode ? m_setupGrids.Count : MainBattle._0024zXC());
		}
	}

	protected void UpdateFormationInfo()
	{
		UpdateFormationActors();
		BattleFormationUICtrl.UpdateFormationActorTotalPower(GetCurrentTotalBattlePower());
		BattleFormationUICtrl.UpdateFormationWinCondition(MainBattle._0024UCd()._0024Pad());
		List<int> selfFormationCharIdList = GetSelfFormationCharIdList();
		BattleFormationUICtrl.UpdateFormationActorCount(selfFormationCharIdList.Count, m_formationActorCountMax);
		BattleFormationUICtrl.UpdateJiuRuFetterInfo(MainBattle._0024gdd(), selfFormationCharIdList);
		if (!BattleHelper._0024oUb())
		{
			GetFormationStaticActors();
			BattleFormationUICtrl.UpdateContentInfo(m_canFormationActors, m_formationStaticActors);
		}
		UpdateAssistInfo();
		ShowOrHideSetupEfx(_1: true);
		UpdateLingHangSkillInfo();
	}

	private void UpdateFormationActors()
	{
		switch (OwnerControllerId)
		{
		case ControllerId.ControllerId_AttackPlayer0:
		case ControllerId.ControllerId_AttackPlayer1:
		case ControllerId.ControllerId_AttackPlayer2:
			UpdateFormationActorIdWithControllerId(ControllerId.ControllerId_AttackPlayer0);
			UpdateFormationActorIdWithControllerId(ControllerId.ControllerId_AttackPlayer1);
			UpdateFormationActorIdWithControllerId(ControllerId.ControllerId_AttackPlayer2);
			break;
		case ControllerId.ControllerId_DefendPlayer0:
		case ControllerId.ControllerId_DefendPlayer1:
		case ControllerId.ControllerId_DefendPlayer2:
			UpdateFormationActorIdWithControllerId(ControllerId.ControllerId_DefendPlayer0);
			UpdateFormationActorIdWithControllerId(ControllerId.ControllerId_DefendPlayer1);
			UpdateFormationActorIdWithControllerId(ControllerId.ControllerId_DefendPlayer2);
			break;
		}
	}

	private void UpdateFormationActorIdWithControllerId(ControllerId _1)
	{
		if (!m_allFormationActorDic.TryGetValue(_1, out var value))
		{
			value = new List<BattleActorInfo>();
			m_allFormationActorDic.Add(_1, value);
		}
		value.Clear();
		BattleActorInfoManager.Instance.GetActorWithControllerId(_1, ref value);
	}

	private List<int> GetAllFormationCharIds()
	{
		List<int>  = new List<int>();
		switch (OwnerControllerId)
		{
		case ControllerId.ControllerId_AttackPlayer0:
		case ControllerId.ControllerId_AttackPlayer1:
		case ControllerId.ControllerId_AttackPlayer2:
			GetFormationCharIdWithControllerId(ControllerId.ControllerId_AttackPlayer0, ref );
			GetFormationCharIdWithControllerId(ControllerId.ControllerId_AttackPlayer1, ref );
			GetFormationCharIdWithControllerId(ControllerId.ControllerId_AttackPlayer2, ref );
			break;
		case ControllerId.ControllerId_DefendPlayer0:
		case ControllerId.ControllerId_DefendPlayer1:
		case ControllerId.ControllerId_DefendPlayer2:
			GetFormationCharIdWithControllerId(ControllerId.ControllerId_DefendPlayer0, ref );
			GetFormationCharIdWithControllerId(ControllerId.ControllerId_DefendPlayer1, ref );
			GetFormationCharIdWithControllerId(ControllerId.ControllerId_DefendPlayer2, ref );
			break;
		}
		return ;
	}

	private void GetFormationCharIdWithControllerId(ControllerId _1, ref List<int> _1)
	{
		if (!m_allFormationActorDic.ContainsKey(_1))
		{
			return;
		}
		foreach (BattleActorInfo item in m_allFormationActorDic.get_Item(_1))
		{
			if ((item.BattleActor == null || !item.BattleActor._0024kIC()) && CheckIsOnFormationGrid(_1, item))
			{
				_1.Add(item.CharacterId);
			}
		}
	}

	private List<int> GetSelfFormationCharIdList()
	{
		List<int>  = new List<int>();
		GetFormationCharIdWithControllerId(OwnerControllerId, ref );
		return ;
	}

	private List<FormationActorData> GetSelfFormationActorList()
	{
		List<FormationActorData> list = new List<FormationActorData>();
		if (m_allFormationActorDic.ContainsKey(OwnerControllerId))
		{
			foreach (BattleActorInfo item2 in m_allFormationActorDic.get_Item(OwnerControllerId))
			{
				if ((item2.BattleActor != null && item2.BattleActor._0024kIC()) || !CheckIsOnFormationGrid(OwnerControllerId, item2))
				{
					continue;
				}
				FormationActorData item = new FormationActorData
				{
					charId = item2.CharacterId,
					from = StaticActorSourceFromType.Character
				};
				if (item2.BattleActor != null)
				{
					switch (item2.BattleActor._0024mI().SourceFrom)
					{
					case CharInstanceSourceFrom.SourceFrom_PeakArenaPublicBox:
						item.from = StaticActorSourceFromType.PeakArenaPublicBox;
						break;
					case CharInstanceSourceFrom.SourceFrom_FriendAid:
						item.from = StaticActorSourceFromType.FriendAid;
						break;
					case CharInstanceSourceFrom.SourceFrom_BotGameAid:
						item.from = StaticActorSourceFromType.BotGameAid;
						break;
					}
				}
				list.Add(item);
			}
		}
		return list;
	}

	private List<int> GetAllFormationActorIds()
	{
		List<int>  = new List<int>();
		switch (OwnerControllerId)
		{
		case ControllerId.ControllerId_AttackPlayer0:
		case ControllerId.ControllerId_AttackPlayer1:
		case ControllerId.ControllerId_AttackPlayer2:
			GetFormationActorIdWithControllerId(ControllerId.ControllerId_AttackPlayer0, ref );
			GetFormationActorIdWithControllerId(ControllerId.ControllerId_AttackPlayer1, ref );
			GetFormationActorIdWithControllerId(ControllerId.ControllerId_AttackPlayer2, ref );
			break;
		case ControllerId.ControllerId_DefendPlayer0:
		case ControllerId.ControllerId_DefendPlayer1:
		case ControllerId.ControllerId_DefendPlayer2:
			GetFormationActorIdWithControllerId(ControllerId.ControllerId_DefendPlayer0, ref );
			GetFormationActorIdWithControllerId(ControllerId.ControllerId_DefendPlayer1, ref );
			GetFormationActorIdWithControllerId(ControllerId.ControllerId_DefendPlayer2, ref );
			break;
		}
		return ;
	}

	private void GetFormationActorIdWithControllerId(ControllerId _1, ref List<int> _1)
	{
		if (!m_allFormationActorDic.ContainsKey(_1))
		{
			return;
		}
		foreach (BattleActorInfo item in m_allFormationActorDic.get_Item(_1))
		{
			if ((item.BattleActor == null || !item.BattleActor._0024kIC()) && CheckIsOnFormationGrid(_1, item))
			{
				_1.Add(item.ActorId);
			}
		}
	}

	private List<int> GetSelfFormationActorIdList()
	{
		List<int>  = new List<int>();
		GetFormationActorIdWithControllerId(OwnerControllerId, ref );
		return ;
	}

	private bool CheckIsOnFormationGrid(ControllerId _1, BattleActorInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (!m_formationGridDic.TryGetValue(_1, out var value))
		{
			value = MainBattle._0024HXC(_1);
			m_formationGridDic.Add(_1, value);
		}
		if (value == null)
		{
			return false;
		}
		foreach (ConfActorPose item in value)
		{
			if (_1.Location.m_x == item.X && _1.Location.m_y == item.Y)
			{
				return true;
			}
		}
		return false;
	}

	private bool IsFormationConfirm()
	{
		if (BattleStaticVar.isOnlineBattle && m_playerContext.IsFormationConfirm(OwnerControllerId))
		{
			return true;
		}
		return false;
	}

	private bool CheckAndCancelFormationConfirmState()
	{
		if (IsFormationConfirm() && m_playerContext.CancelFormationConfirm(OwnerControllerId, out var _))
		{
			BattleFormationUICtrl.UpdateFormationUIState(false, false);
			return true;
		}
		return false;
	}

	private void CancelContinuousBattleState()
	{
		if (m_continueBattleFormationTimingFlag && m_continueBattleCountDownTime > 0)
		{
			Singleton<BattleManager>.Instance.IsActiveContinuousBattle = false;
			UpdateContinueBattleState();
		}
	}

	private void FormationConfirm()
	{
		if (m_friendAidActorFormationFlag)
		{
			StaticActorSourceFromType staticActorSourceFromType = StaticActorSourceFromType.Character;
			List<string> list = null;
			foreach (FormationStaticActor formationStaticActor2 in m_formationStaticActors)
			{
				if (formationStaticActor2 == null)
				{
					continue;
				}
				if (formationStaticActor2.SourceFrom == StaticActorSourceFromType.FriendAid)
				{
					staticActorSourceFromType = StaticActorSourceFromType.FriendAid;
					break;
				}
				if (formationStaticActor2.SourceFrom == StaticActorSourceFromType.BotGameAid)
				{
					staticActorSourceFromType = StaticActorSourceFromType.BotGameAid;
					if (list == null)
					{
						list = new List<string>();
					}
					list.Add(formationStaticActor2.m_userId);
					if (list.Count >= 2)
					{
						break;
					}
				}
			}
			switch (staticActorSourceFromType)
			{
			case StaticActorSourceFromType.FriendAid:
			{
				FormationStaticActor formationStaticActor = m_friendAidActors[0];
				if (formationStaticActor == null)
				{
					break;
				}
				FriendAidCharacterFormationConfirmNetTask friendAidCharacterFormationConfirmNetTask = new FriendAidCharacterFormationConfirmNetTask(formationStaticActor.m_userId, formationStaticActor.CharacterId);
				friendAidCharacterFormationConfirmNetTask.EventOnStop += (Task task) =>
				{
					if (task is FriendAidCharacterFormationConfirmNetTask friendAidCharacterFormationConfirmNetTask2)
					{
						if (friendAidCharacterFormationConfirmNetTask2.Result == 0)
						{
							FormationCheckAndConfirm();
						}
						else
						{
							TipWindowUITask.ShowTipWindow(friendAidCharacterFormationConfirmNetTask2.Result, TipWindowUITask.TipType.Normal);
						}
					}
				};
				friendAidCharacterFormationConfirmNetTask.Start();
				break;
			}
			case StaticActorSourceFromType.BotGameAid:
				new BotGameAssistCharacterFormationConfirmNetTask(list).Send((BotGameAssistCharacterFormationConfirmNetTask botGameAssistCharacterFormationConfirmNetTask) =>
				{
					if (botGameAssistCharacterFormationConfirmNetTask != null && botGameAssistCharacterFormationConfirmNetTask.Result == 0)
					{
						FormationCheckAndConfirm();
					}
				});
				break;
			}
		}
		else
		{
			FormationCheckAndConfirm();
		}
	}

	private void RefreshFaBaoFormationBeforeStartBattle()
	{
	}

	private void FormationCheckAndConfirm()
	{
		RefreshFaBaoFormationBeforeStartBattle();
		SendMsgFormationCheckCharacterStart(() =>
		{
			if (m_playerContext.FormationConfirm(OwnerControllerId, out var ))
			{
				if (BattleStaticVar.battleType == BattleType.BattleType_GMTest)
				{
					string text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_BattleFormationSuccessful);
					TipWindowUITask.ShowTipWindow(OwnerControllerId.ToString() + text);
				}
				BattleFormationUICtrl.UpdateFormationUIState(true, false);
				RecordChallengeNewHardFormation();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo();
			}
		});
	}

	private void RecordChallengeNewHardFormation()
	{
		if (BattleStaticVar.battleType != BattleType.BattleType_AbysslChallengeNewHard || BattleHelper._0024ZUb())
		{
			return;
		}
		LocalUserConfigData data = LocalUserConfig.Instance.Data;
		List<BattleActorBase> list = BattleStaticVar.mainBattle._0024lUC(OwnerControllerId)._0024JHA();
		if (!data.ChallengeNewHardFormationRecord.TryGetValue(BattleStaticVar.battleSceneId, out var value))
		{
			value = new List<ChallengeNewHardFormationRecord>(list.Count);
		}
		value.Clear();
		foreach (BattleActorBase item2 in list)
		{
			if (!item2._0024nFC() && item2._0024aFC() == BattleActorType.Player && item2 is BattleActorChar battleActorChar)
			{
				ChallengeNewHardFormationRecord item = new ChallengeNewHardFormationRecord
				{
					characterId = battleActorChar._0024MIC(),
					pos = battleActorChar._0024SFC()._0024DH()
				};
				value.Add(item);
			}
		}
		data.ChallengeNewHardFormationRecord.set_Item(BattleStaticVar.battleSceneId, value);
		LocalUserConfig.Instance.Save();
	}

	protected void SetPlayerActorInFormation(Grid2D _1)
	{
		if (m_selectCharacterId == -1)
		{
			return;
		}
		FormationStaticActor formationStaticActor = TryGetActorFromAidListByCharacterId(m_selectCharacterId);
		StaticActor staticActor = ((m_friendAidActorFormationDragFlag && formationStaticActor != null) ? formationStaticActor.m_staticActor : GetStaticActorFollowId(m_selectCharacterId));
		if (staticActor == null)
		{
			return;
		}
		List<int> selfFormationCharIdList = GetSelfFormationCharIdList();
		int num = m_selectCharacterId;
		bool flag = selfFormationCharIdList.Contains(num);
		if (m_isSupportYongBing)
		{
			int relationalBasicCharacterId = CharacterHelper.GetRelationalBasicCharacterId(m_selectCharacterId);
			foreach (int item in selfFormationCharIdList)
			{
				if (relationalBasicCharacterId == CharacterHelper.GetRelationalBasicCharacterId(item))
				{
					num = item;
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			int num2 = 0;
			foreach (int selfFormationActorId in GetSelfFormationActorIdList())
			{
				BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(selfFormationActorId);
				if (actor != null && actor._0024Ttb() && actor.CharacterId == num)
				{
					num2 = actor.ActorId;
					break;
				}
			}
			if (num2 != 0 && RemovePlayerActorInFormation(num2))
			{
				if (m_friendAidActorFormationFlag)
				{
					ChangeFriendAidActorFormationFlag();
				}
				UnityEngine.Debug.Log("remove : " + num2);
			}
		}
		bool flag2 = false;
		BattleActorInfo actor2 = BattleActorInfoManager.Instance.GetActor(_1, _1: true);
		if (actor2 != null)
		{
			m_isReplaceSceneActor = true;
			FormationStaticActor formationStaticActor2 = TryGetActorFromAidListByCharacterId(actor2.CharacterId);
			if (m_friendAidActorFormationFlag && formationStaticActor2 != null)
			{
				flag2 = true;
			}
		}
		if (m_friendAidActorFormationFlag)
		{
			if (flag2)
			{
				ChangeFriendAidActorFormationFlag();
			}
		}
		else if (m_friendAidActorFormationDragFlag)
		{
			m_friendAidActorFormationFlag = true;
		}
		CharInstanceInfo charInstanceInfo = staticActor._0024MLD();
		if (!m_playerContext.SetPlayerActorInFormation(OwnerControllerId, charInstanceInfo, _1, out var _2))
		{
			if (m_friendAidActorFormationDragFlag)
			{
				ChangeFriendAidActorFormationFlag();
			}
			else if (flag2)
			{
				m_friendAidActorFormationFlag = true;
			}
			CommonUtility.ShowErrorCodeStringInfo(_2);
		}
		m_isReplaceSceneActor = false;
	}

	protected bool MovePlayerActorInFormation(Grid2D _1)
	{
		if (m_selectActorId == -1)
		{
			return false;
		}
		if (!m_playerContext.MovePlayerActorInFormation(OwnerControllerId, m_selectActorId, _1, out var _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return false;
		}
		return true;
	}

	protected bool RemovePlayerActorInFormation(int _1)
	{
		if (!m_playerContext.RemovePlayerActorInFormation(OwnerControllerId, _1, out var _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return false;
		}
		return true;
	}

	private List<BattleGridInfo4Move> AdjustMoveAble(List<BattleGridInfo4Move> _1, BattleActorInfo _1)
	{
		List<BattleGridInfo4Move> list = new List<BattleGridInfo4Move>();
		for (int i = 0; i < _1.Count; i++)
		{
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(_1.get_Item(i).m_battleGrid._0024DH(), _1: true);
			if (_1._0024Stb(_1.get_Item(i).m_battleGrid) && (actor == null || _1._0024stb(actor)))
			{
				list.Add(new BattleGridInfo4Move
				{
					m_battleGrid = _1.get_Item(i).m_battleGrid,
					m_stayable = true
				});
			}
			else
			{
				list.Add(new BattleGridInfo4Move
				{
					m_battleGrid = _1.get_Item(i).m_battleGrid,
					m_stayable = false
				});
			}
		}
		return list;
	}

	protected int GetCurrentTotalBattlePower()
	{
		int num = 0;
		foreach (BattleActorChar item in MainBattle._0024pUC(BattleStaticVar.hostTeam._0024hHA()))
		{
			if (item != null)
			{
				num += item._0024dJC();
			}
		}
		return num;
	}

	private void FillAssistListForEightDiagram()
	{
		EightDiagramUtils.GetCanUseBattleAssistIdListInBattle(m_battleAssistList);
		_ = m_canFormationActors;
		if (m_currentSelectAssist != 0 && !m_battleAssistList.Contains(m_currentSelectAssist))
		{
			m_currentSelectAssist = 0;
		}
		if (m_currentSelectAssist != 0)
		{
			ConfigDataBattleAssistInfo assistConfig = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(m_currentSelectAssist);
			if (!GetFormationStaticActors().Exists((FormationStaticActor formationStaticActor) => formationStaticActor.m_staticActor._0024MIC() == assistConfig.EyeCharacter))
			{
				BattleStaticVar.mainBattle._0024scd(BattleCamp.Attack, m_currentSelectAssist);
				m_currentSelectAssist = 0;
			}
		}
		if (m_currentSelectAssist == 0)
		{
			List<FormationStaticActor> formationStaticActors = GetFormationStaticActors();
			for (int num = m_battleAssistList.Count - 1; num >= 0; num--)
			{
				int num2 = m_battleAssistList.get_Item(num);
				ConfigDataBattleAssistInfo assistConfig2 = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(num2);
				if (formationStaticActors.Exists((FormationStaticActor formationStaticActor) => formationStaticActor.m_staticActor._0024MIC() == assistConfig2.EyeCharacter))
				{
					m_currentSelectAssist = num2;
					break;
				}
			}
		}
		if (!BattleStaticVar.isOnlineBattle || FormationHelper.IsOnlineTeamLeader(OwnerControllerId))
		{
			m_playerContext.SetBattleAssist(OwnerControllerId, m_currentSelectAssist, out var _);
		}
		EventOnBattleAssistChange(OwnerControllerId, m_currentSelectAssist);
	}

	private void UpdateAssistInfo()
	{
		m_battleAssistList.Clear();
		if (BattleStaticVar.battleType == BattleType.BattleType_SkillEffectPreview)
		{
			return;
		}
		if (BattleStaticVar.battleType == BattleType.BattleType_EightDiagram)
		{
			FillAssistListForEightDiagram();
			return;
		}
		foreach (int item in BattleStaticVar.isTeamUpMode ? GetAllFormationActorIds() : GetSelfFormationActorIdList())
		{
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(item);
			if (actor != null)
			{
				List<int> list = actor.BattleActor._0024wJC();
				if (list != null && list.Count > 0 && !m_battleAssistList.Contains(list.get_Item(0)))
				{
					m_battleAssistList.Add(list.get_Item(0));
				}
			}
		}
		if (m_battleAssistList.Count == 0)
		{
			BattleFormationUICtrl.AssistUICtrl.UpdateInfo(m_battleAssistList, 0, _1: true, null);
			return;
		}
		int ;
		if (m_currentSelectAssist == 0 || !m_battleAssistList.Contains(m_currentSelectAssist))
		{
			m_currentSelectAssist = m_battleAssistList.get_Item(0);
			foreach (int battleAssist in m_battleAssistList)
			{
				if (MainBattle._0024Scd(BattleStaticVar.hostTeam._0024NHA(), battleAssist, out , out var _))
				{
					m_currentSelectAssist = battleAssist;
					break;
				}
			}
		}
		if (!BattleStaticVar.isOnlineBattle || FormationHelper.IsOnlineTeamLeader(OwnerControllerId))
		{
			if (m_playerContext.SetBattleAssist(OwnerControllerId, m_currentSelectAssist, out ))
			{
				EventOnBattleAssistChange(OwnerControllerId, m_currentSelectAssist);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(, TipWindowUITask.TipType.Normal);
			}
		}
		else
		{
			EventOnBattleAssistChange(OwnerControllerId, m_currentSelectAssist);
		}
	}

	private void UpdateActorActionOrderList(BattleFormationArchiveInfo _1)
	{
		m_actorActionOrders.Clear();
		foreach (int charId in _1.m_forceActionOrderCharIds)
		{
			bool flag = false;
			BattleActorInfo battleActorInfo = m_allFormationActorDic.get_Item(OwnerControllerId).Find((BattleActorInfo battleActorInfo2) => battleActorInfo2.CharacterId == charId);
			if (battleActorInfo != null && !m_actorActionOrders.Contains(battleActorInfo.ActorId))
			{
				m_actorActionOrders.Add(battleActorInfo.ActorId);
				flag = true;
			}
			if (flag)
			{
				continue;
			}
			foreach (BattleActorInfo item in m_allFormationActorDic.get_Item(OwnerControllerId))
			{
				if (!m_actorActionOrders.Contains(item.ActorId) && !_1.m_forceActionOrderCharIds.Contains(item.CharacterId))
				{
					m_actorActionOrders.Add(item.ActorId);
				}
			}
		}
		foreach (BattleActorInfo item2 in m_allFormationActorDic.get_Item(OwnerControllerId))
		{
			if (!item2.BattleActor._0024kIC() && !m_actorActionOrders.Contains(item2.ActorId))
			{
				m_actorActionOrders.Add(item2.ActorId);
			}
		}
	}

	private void UpdateActorInitActionValue()
	{
		if (!BattleStaticVar.isTeamUpMode)
		{
			m_tempDic.Clear();
			for (int i = 0; i < m_actorActionOrders.Count; i++)
			{
				m_tempDic.set_Item(m_actorActionOrders.get_Item(i), m_actorActionOrders.Count - i);
			}
			if (!MainBattle._0024cXC(OwnerControllerId, m_tempDic, out var ))
			{
				TipWindowUITask.ShowTipWindow(, TipWindowUITask.TipType.Normal);
			}
		}
	}

	private void UpdatePVPOnlineBattleRemainTimeInfo()
	{
		if (BattleStaticVar.isTeamUpMode || BattleHelper._0024MUb())
		{
			m_onlineFormationTimingFlag = true;
			BattleBase mainBattle = BattleStaticVar.mainBattle;
			TimeSpan timeSpan = ((mainBattle == null) ? (m_playerContext.GetCurrServerTime() - new DateTime(GameStaticVar.playerContext.GameSessionStartTime)) : (m_playerContext.GetCurrServerTime() - new DateTime(mainBattle._0024ted())));
			m_formationTime = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_PlayerControllerFormationTimeOut) - (int)timeSpan.TotalSeconds;
			BattleFormationUICtrl.ShowOrHideFormationRemainTime(_1: true);
			BattleFormationUICtrl.UpdateFormationRemainTime(m_formationTime);
		}
		else
		{
			m_onlineFormationTimingFlag = false;
		}
	}

	private void TickOnlineFormationTimeText(float _1)
	{
		if (m_formationTime > 0)
		{
			m_oneSecond += _1;
			if (m_oneSecond > 1f)
			{
				m_oneSecond--;
				m_formationTime--;
				BattleFormationUICtrl.UpdateFormationRemainTime(m_formationTime);
			}
		}
		else
		{
			m_onlineFormationTimingFlag = false;
			m_formationTime = 0;
		}
	}

	private void TickGuildFormationTimeText(float _1)
	{
		m_oneSecond += _1;
		if (!(m_oneSecond > 1f))
		{
			return;
		}
		m_oneSecond--;
		int num = BattleHelper._0024rUb();
		if (num > 0)
		{
			BattleFormationUICtrl.UpdateFormationRemainTime(num);
			return;
		}
		Debug.LogErrorFormat("上阵阶段 公会战 战斗超时 ({0})，失败！！！！", num);
		m_guildAttackTimingFlag = false;
		if (Singleton<BattleManager>.HasInstance)
		{
			m_playerContext.GiveUp(BattleStaticVar.hostTeam._0024oHA(), out var _);
		}
	}

	private void TickContinueBattleFormationTimeText(float _1)
	{
		if (m_continueBattleCountDownTime > 0)
		{
			m_oneSecond += _1;
			if (m_oneSecond > 1f)
			{
				m_oneSecond--;
				m_continueBattleCountDownTime--;
				BattleFormationUICtrl.UpdateContinueCountDownText(m_continueBattleCountDownTime);
			}
		}
		else
		{
			m_continueBattleFormationTimingFlag = false;
			m_continueBattleCountDownTime = 0;
			m_oneSecond = 0f;
			FormationConfirm();
		}
	}

	protected StaticActor GetSelectActorStaticInfo(int _1, int _1, string _1)
	{
		IStaticActor staticActor = null;
		if (IsMercenary(_1, _1, _1))
		{
			staticActor = ((Singleton<BattleManager>.Instance.curBattle == null || !Singleton<BattleManager>.Instance.curBattle._0024xXA()) ? GetYongBingFormationStaticActorFollowId(_1, _1).m_staticActor : m_playerContext.GamePlayer._0024YZD(_1));
		}
		else
		{
			FormationStaticActor formationStaticActorFollowId = GetFormationStaticActorFollowId(_1, _1, _1: false);
			staticActor = ((formationStaticActorFollowId != null) ? formationStaticActorFollowId.m_staticActor : GetStaticActorFollowId(_1));
		}
		return (StaticActor)staticActor;
	}

	private bool IsFriendAidActor()
	{
		bool result = false;
		if (m_friendAidActorFormationFlag)
		{
			if (TryGetActorFromAidListByCharacterId(m_selectCharacterId) != null)
			{
				result = true;
			}
		}
		else if (TryGetActorFromAidListByUserId(m_selectCharacterUserId) != null)
		{
			result = true;
		}
		return result;
	}

	private bool IsMercenary(int _1, int _1, string _1)
	{
		bool result = false;
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(_1);
		if (actor != null)
		{
			result = actor._0024ztb();
		}
		else if (_1 != 0 && !string.IsNullOrEmpty(_1))
		{
			FormationStaticActor formationStaticActorFollowId = GetFormationStaticActorFollowId(_1, _1);
			result = formationStaticActorFollowId != null && formationStaticActorFollowId.m_staticActor._0024oLD() == StaticActorSourceFromType.PeakArenaPublicBox;
		}
		return result;
	}

	private void UpdateGuildAttackInfo()
	{
		if (BattleStaticVar.battleType != BattleType.BattleType_GuildBattleAttack)
		{
			m_guildAttackTimingFlag = false;
			return;
		}
		GuildBattleAttackBattleInfo guildBattleAttackBattleInfo = m_playerContext.GamePlayer._0024tAe();
		if (guildBattleAttackBattleInfo == null || guildBattleAttackBattleInfo.FormationInfo == null || guildBattleAttackBattleInfo.FormationInfo.ActorDetailInfos == null)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (PlayerTeamBattleFormationInfo.Item actorDetailInfo in guildBattleAttackBattleInfo.FormationInfo.ActorDetailInfos)
		{
			list.Add(actorDetailInfo.m_charIntanceInfo.m_charId);
		}
		BattleFormationUICtrl.UpdateGuildFetterInfo(list);
		BattleFormationUICtrl.UpdateFormationRemainTime(BattleHelper._0024rUb());
		BattleFormationUICtrl.ShowOrHideFormationRemainTime(_1: true);
		m_oneSecond = 0f;
		m_guildAttackTimingFlag = true;
	}

	private void UpdateLingHangSkillInfo()
	{
		int num = 0;
		if (BattleHelper._0024uUb())
		{
			foreach (FormationStaticActor formationStaticActor in m_formationStaticActors)
			{
				if (GameStaticVar.gamePlayer._0024cxd(formationStaticActor.CharacterId))
				{
					num = formationStaticActor.CharacterId;
					break;
				}
			}
		}
		BattleFormationUICtrl.UpdateLingHangSkillInfo(num);
	}

	private List<FormationStaticActor> GetFormationStaticActors()
	{
		List<FormationActorData> selfFormationActorList = GetSelfFormationActorList();
		m_formationStaticActors.Clear();
		foreach (FormationStaticActor canFormationActor in m_canFormationActors)
		{
			if (!ListHasFormationActor(selfFormationActorList, canFormationActor))
			{
				continue;
			}
			if (IsSameAidActor(canFormationActor))
			{
				if (m_friendAidActorFormationFlag)
				{
					m_formationStaticActors.Add(canFormationActor);
					RemoveFormFormationActorList(selfFormationActorList, canFormationActor.CharacterId);
				}
			}
			else
			{
				m_formationStaticActors.Add(canFormationActor);
				RemoveFormFormationActorList(selfFormationActorList, canFormationActor.CharacterId);
			}
		}
		return m_formationStaticActors;
	}

	private bool ListHasFormationActor(List<FormationActorData> _1, FormationStaticActor _1)
	{
		int characterId = _1.CharacterId;
		foreach (FormationActorData item in _1)
		{
			if (item.charId == characterId)
			{
				if (item.from == StaticActorSourceFromType.PeakArenaPublicBox || _1.m_staticActor._0024oLD() == StaticActorSourceFromType.PeakArenaPublicBox)
				{
					return item.from == _1.m_staticActor._0024oLD();
				}
				if (item.from == StaticActorSourceFromType.BotGameAid || _1.m_staticActor._0024oLD() == StaticActorSourceFromType.BotGameAid)
				{
					return item.from == _1.m_staticActor._0024oLD();
				}
				return true;
			}
		}
		return false;
	}

	private void RemoveFormFormationActorList(List<FormationActorData> _1, int _1)
	{
		for (int num = _1.Count - 1; num >= 0; num--)
		{
			if (_1.get_Item(num).charId == _1)
			{
				_1.RemoveAt(num);
				break;
			}
		}
	}

	private void SendMsgFormationCheckCharacterStart(Action _1)
	{
		if (!Singleton<BattleManager>.HasInstance || Singleton<BattleManager>.Instance.isOnlineBattle || BattleStaticVar.battleType == BattleType.BattleType_None || BattleStaticVar.battleType == BattleType.BattleType_SkillEffectPreview || BattleStaticVar.battleType == BattleType.BattleType_GMTest || BattleStaticVar.isReviewBattle())
		{
			if (_1 != null)
			{
				_1();
			}
			return;
		}
		GetPlayerTeamFormationInfo(out var _2, out var _3, out var _4, out var _5);
		FormationCheckCharacterReqNetTask formationCheckCharacterReqNetTask = new FormationCheckCharacterReqNetTask(m_battleSceneInfo.ID, _2, _3, _4, _5);
		formationCheckCharacterReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is FormationCheckCharacterReqNetTask formationCheckCharacterReqNetTask2))
			{
				Debug.LogError("FormationCheckCharacterReqNetTask net == null");
			}
			else if (formationCheckCharacterReqNetTask2.IsNetworkError)
			{
				Debug.LogError("FormationCheckCharacterReqNetTask.IsNetworkError");
			}
			else if (formationCheckCharacterReqNetTask2.Result == 0)
			{
				if (_1 != null)
				{
					_1();
				}
			}
			else
			{
				CommonUITask.ClearContextAndReturn2Login();
				CommonUtility.ShowVitalErrorCodeMessageBox(formationCheckCharacterReqNetTask2.Result, null);
			}
		};
		formationCheckCharacterReqNetTask.SetAutoRetry();
		formationCheckCharacterReqNetTask.Start();
	}

	private void GetPlayerTeamFormationInfo(out List<PlayerTeamBattleFormationInfo.Item> _1, out List<PlayerTeamBattleFormationInfo.FaBaoItem> _1, out PlayerTeamBattleFormationInfo.HuanShouItem _1, out List<PlayerTeamBattleFormationInfo.ReInforceItem> _1)
	{
		_1 = new List<PlayerTeamBattleFormationInfo.Item>();
		_1 = new List<PlayerTeamBattleFormationInfo.FaBaoItem>();
		BattleTeamPlayer battleTeamPlayer = MainBattle._0024zUC(BattleStaticVar.hostUserId);
		if (battleTeamPlayer != null)
		{
			foreach (BattleActorBase item3 in battleTeamPlayer._0024JHA(_1: true))
			{
				if (!(item3 is BattleActorChar battleActorChar) || battleActorChar._0024ZfC() != BattleActorSourceType.Formation)
				{
					continue;
				}
				if (battleActorChar._0024kIC())
				{
					if (battleActorChar is BattleActorFaBao battleActorFaBao)
					{
						int slotId = battleTeamPlayer._0024PiA(battleActorFaBao._0024Hj());
						PlayerTeamBattleFormationInfo.FaBaoItem item = new PlayerTeamBattleFormationInfo.FaBaoItem
						{
							m_actorId = battleActorChar._0024AFC(),
							m_slotId = slotId,
							m_faBaoInstanceInfo = battleActorFaBao._0024hj()
						};
						_1.Add(item);
					}
				}
				else
				{
					PlayerTeamBattleFormationInfo.Item item2 = new PlayerTeamBattleFormationInfo.Item();
					item2.m_actorId = battleActorChar._0024AFC();
					item2.m_charIntanceInfo = battleActorChar._0024mI();
					item2.m_location = battleActorChar._0024lFC();
					item2.m_actionValue = battleActorChar._0024pI();
					_1.Add(item2);
				}
			}
		}
		_1 = MainBattle._0024OuC(OwnerControllerId);
		_1 = MainBattle._0024dyC(OwnerControllerId);
		if (_1 != null)
		{
			PlayerTeamBattleFormationInfo.HuanShouItem huanShouItem = m_playerContext.GamePlayer._0024LAD(_1.m_prefabIndex);
			if (huanShouItem != null && !_1.m_huanShouInstanceInfo.Equals(huanShouItem.m_huanShouInstanceInfo))
			{
				MainBattle._0024DyC(OwnerControllerId, huanShouItem, out var _);
				_1 = huanShouItem;
			}
		}
	}

	private void OnYongBingClick(UIControllerBase _1)
	{
		if (!m_forceMercenaryOnlyDisplay)
		{
			string key = GameStaticVar.gamePlayer._0024ojD() + "battleFormationYongBing";
			int num = ((PlayerPrefs.GetInt(key, 1) != 1) ? 1 : 0);
			PlayerPrefs.SetInt(key, num);
			PlayerPrefs.Save();
			if (num == 1)
			{
				m_characterSourceFromType = StaticActorSourceFromType.Character;
			}
			else if (m_supportYongBingNoBanPick)
			{
				m_characterSourceFromType = StaticActorSourceFromType.PeakArenaPublicBox;
			}
			else if (m_isSupportYongBing)
			{
				m_characterSourceFromType = StaticActorSourceFromType.Mercenary;
			}
			BattleFormationUICtrl.UpdateYongBingState();
			BattleFormationUICtrl.UpdateContentInfo(m_canFormationActors, m_formationStaticActors, _1: true);
		}
	}

	private void ApplyMercenaryOnlyDisplayMode()
	{
		m_forceMercenaryOnlyDisplay = false;
		if (!m_isSupportYongBing || m_canFormationActors.IsNullOrEmpty())
		{
			BattleFormationUICtrl.m_isSupportYongBing = m_isSupportYongBing;
			return;
		}
		bool flag = false;
		bool flag2 = false;
		foreach (FormationStaticActor canFormationActor in m_canFormationActors)
		{
			if (canFormationActor?.m_staticActor != null)
			{
				StaticActorSourceFromType staticActorSourceFromType = canFormationActor.m_staticActor._0024oLD();
				if (staticActorSourceFromType == StaticActorSourceFromType.Mercenary || staticActorSourceFromType == StaticActorSourceFromType.PeakArenaPublicBox)
				{
					flag = true;
				}
				else
				{
					flag2 = true;
				}
				if (flag & flag2)
				{
					break;
				}
			}
		}
		m_forceMercenaryOnlyDisplay = flag && !flag2;
		if (m_forceMercenaryOnlyDisplay)
		{
			m_characterSourceFromType = StaticActorSourceFromType.Mercenary;
			BattleFormationUICtrl.m_isSupportYongBing = false;
		}
		else
		{
			BattleFormationUICtrl.m_isSupportYongBing = m_isSupportYongBing;
		}
	}

	private int GetSelfFormationActorIdByCharId(int _1)
	{
		foreach (int selfFormationActorId in GetSelfFormationActorIdList())
		{
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(selfFormationActorId);
			if (actor != null && actor.CharacterId == _1)
			{
				return selfFormationActorId;
			}
		}
		return 0;
	}

	private void OnFriendHelperBtnClick(UIControllerBase _1)
	{
		if (!IsDraging && (BattleStaticVar.BattleAssistMode == BattleAssistMode.Friend || BattleStaticVar.BattleAssistMode == BattleAssistMode.BotGame))
		{
			HideActorInfoUI();
			CloseAssistRelatePanel();
			int num = ((BattleStaticVar.BattleAssistMode != BattleAssistMode.Friend) ? 1 : 0);
			m_helperSelectUITask = HelperSelectUITask.StartUITask(num);
			m_helperSelectUITask.EventOnFriendHelperSelect += OnFriendHelperSelect;
			m_helperSelectUITask.EventOnBotGameAssistSelect += OnBotGameAidSelect;
		}
	}

	private void OnFriendHelperSelect(CharInstanceInfo _1, string _1, int _1, string _1, bool _1)
	{
		RemoveAidActorFromFormation(BattleStaticVar.BattleAssistMode);
		InitOrClearFriendAidActors();
		IStaticActor staticActor = m_playerContext.GamePlayer._0024mWd(_1, _1);
		CharInstanceInfo charInstanceInfo = m_playerContext.GamePlayer._0024LWd(_1, _1);
		FormationStaticActor formationStaticActor = Singleton<ClassPoolManager>.Instance.Fetch<FormationStaticActor>();
		formationStaticActor.m_staticActor = staticActor as StaticActor;
		formationStaticActor.m_userId = _1;
		formationStaticActor.m_skinId = charInstanceInfo.m_currentSkin;
		formationStaticActor.m_star = charInstanceInfo.m_star;
		m_canFormationActors.Insert(0, formationStaticActor);
		m_friendAidActors[0] = formationStaticActor;
		BattleStaticVar.SetBattleAssistMode(BattleAssistMode.Friend);
		UpdateFormationInfo();
	}

	private void OnBotGameAidSelect()
	{
		RemoveAidActorFromFormation(BattleStaticVar.BattleAssistMode);
		InitOrClearFriendAidActors();
		List<BotGameAidBattleInfo> list = GameStaticVar.gamePlayer._0024Mkd(_1: false);
		for (int i = 0; i < 2; i++)
		{
			if (list == null)
			{
				break;
			}
			if (list.Count <= i)
			{
				break;
			}
			BotGameAidBattleInfo botGameAidBattleInfo = list.get_Item(i);
			IStaticActor staticActor = StaticActor.Builder._0024PoB(botGameAidBattleInfo.CharInfo, null, StaticActorSourceFromType.BotGameAid);
			CharInstanceInfo charInfo = botGameAidBattleInfo.CharInfo;
			FormationStaticActor formationStaticActor = Singleton<ClassPoolManager>.Instance.Fetch<FormationStaticActor>();
			formationStaticActor.m_staticActor = staticActor as StaticActor;
			formationStaticActor.m_userId = botGameAidBattleInfo._0024AFb();
			formationStaticActor.m_skinId = charInfo.m_currentSkin;
			formationStaticActor.m_star = charInfo.m_star;
			m_canFormationActors.Insert(0, formationStaticActor);
			m_friendAidActors[i] = formationStaticActor;
		}
		BattleStaticVar.SetBattleAssistMode(BattleAssistMode.BotGame);
		UpdateFormationInfo();
	}

	private void RemoveAidActorFromFormation(BattleAssistMode _1)
	{
		if (!HasAidActor)
		{
			return;
		}
		if (_1 == BattleAssistMode.Friend && m_friendAidActorFormationFlag)
		{
			BattleActorInfo battleActorInfo = null;
			foreach (int selfFormationActorId in GetSelfFormationActorIdList())
			{
				BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(selfFormationActorId);
				if (actor != null && TryGetActorFromAidListByCharacterId(actor.CharacterId) != null)
				{
					battleActorInfo = actor;
					break;
				}
			}
			if (battleActorInfo != null && RemovePlayerActorInFormation(battleActorInfo.ActorId))
			{
				m_friendAidActorFormationFlag = false;
			}
		}
		if (_1 == BattleAssistMode.BotGame && m_friendAidActorFormationFlag)
		{
			int num = 0;
			foreach (int selfFormationActorId2 in GetSelfFormationActorIdList())
			{
				BattleActorInfo actor2 = BattleActorInfoManager.Instance.GetActor(selfFormationActorId2);
				if (actor2 != null)
				{
					if (TryGetActorFromAidListByCharacterId(actor2.CharacterId) != null && RemovePlayerActorInFormation(actor2.ActorId))
					{
						num++;
					}
					if (num >= 2)
					{
						break;
					}
				}
			}
			m_friendAidActorFormationFlag = num < 2;
		}
		FormationStaticActor[] friendAidActors = m_friendAidActors;
		foreach (FormationStaticActor formationStaticActor in friendAidActors)
		{
			if (formationStaticActor != null)
			{
				m_canFormationActors.Remove(formationStaticActor);
			}
		}
	}

	private FormationStaticActor TryGetActorFromAidListByUserId(string _1)
	{
		if (m_friendAidActors.IsNullOrEmpty())
		{
			return null;
		}
		FormationStaticActor[] friendAidActors = m_friendAidActors;
		foreach (FormationStaticActor formationStaticActor in friendAidActors)
		{
			if (formationStaticActor != null && (formationStaticActor.SourceFrom == StaticActorSourceFromType.BotGameAid || formationStaticActor.SourceFrom == StaticActorSourceFromType.FriendAid) && formationStaticActor.m_userId == _1)
			{
				return formationStaticActor;
			}
		}
		return null;
	}

	private FormationStaticActor TryGetActorFromAidListByCharacterId(int _1)
	{
		if (m_friendAidActors.IsNullOrEmpty())
		{
			return null;
		}
		FormationStaticActor[] friendAidActors = m_friendAidActors;
		foreach (FormationStaticActor formationStaticActor in friendAidActors)
		{
			if (formationStaticActor != null && (formationStaticActor.SourceFrom == StaticActorSourceFromType.BotGameAid || formationStaticActor.SourceFrom == StaticActorSourceFromType.FriendAid) && formationStaticActor.CharacterId == _1)
			{
				return formationStaticActor;
			}
		}
		return null;
	}

	private bool IsSameAidActor(FormationStaticActor _1)
	{
		if (m_friendAidActors.IsNullOrEmpty())
		{
			return false;
		}
		FormationStaticActor[] friendAidActors = m_friendAidActors;
		foreach (FormationStaticActor formationStaticActor in friendAidActors)
		{
			if (formationStaticActor != null && formationStaticActor.IsSameActor(_1))
			{
				return true;
			}
		}
		return false;
	}

	private void InitOrClearFriendAidActors()
	{
		if (m_friendAidActors == null)
		{
			m_friendAidActors = new FormationStaticActor[2];
		}
		for (int i = 0; i < 2; i++)
		{
			if (m_friendAidActors[i] != null)
			{
				Singleton<ClassPoolManager>.Instance.Release(m_friendAidActors[i], _1: true);
			}
			m_friendAidActors[i] = null;
		}
	}

	private void ChangeFriendAidActorFormationFlag()
	{
		m_friendAidActorFormationFlag = false;
		foreach (FormationActorData selfFormationActor in GetSelfFormationActorList())
		{
			if (selfFormationActor.from == StaticActorSourceFromType.FriendAid || selfFormationActor.from == StaticActorSourceFromType.BotGameAid)
			{
				m_friendAidActorFormationFlag = true;
				break;
			}
		}
	}

	private void HandlePeakArenaYongBingHero()
	{
		if (BattleStaticVar.battleType != BattleType.BattleType_PeakArena)
		{
			return;
		}
		List<CharInstanceInfo> list = Singleton<BattleManager>.Instance.mainBattle._0024XXC();
		if (list.IsNullOrEmpty())
		{
			return;
		}
		m_isSupportYongBing = true;
		m_supportYongBingNoBanPick = true;
		BattleFormationUICtrl.m_isSupportYongBing = m_isSupportYongBing;
		foreach (CharInstanceInfo item in list)
		{
			FormationStaticActor formationStaticActor = Singleton<ClassPoolManager>.Instance.Fetch<FormationStaticActor>();
			StaticActor staticActor = (formationStaticActor.m_staticActor = GameStaticVar.gamePlayer._0024YZD(item.m_charId) as StaticActor);
			formationStaticActor.m_star = staticActor._0024BFC();
			formationStaticActor.m_skinId = staticActor._0024NIC();
			m_canFormationActors.Add(formationStaticActor);
		}
	}

	private void UpdateYongBingHintState()
	{
		if (!m_isSupportYongBing)
		{
			return;
		}
		m_characterSourceFromType = ((BattleFormationUICtrl.GetYongBingSelectState() != 1) ? (m_supportYongBingNoBanPick ? StaticActorSourceFromType.PeakArenaPublicBox : StaticActorSourceFromType.Mercenary) : StaticActorSourceFromType.Character);
		BattleFormationUICtrl.ShowOrHideYongBingHint(_1: false);
		if (m_supportYongBingNoBanPick)
		{
			int num = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_PvpYongBingHintMax);
			foreach (FormationStaticActor formationStaticActor in m_formationStaticActors)
			{
				if (formationStaticActor.m_staticActor != null && formationStaticActor.BattlePower < num)
				{
					BattleFormationUICtrl.ShowOrHideYongBingHint(_1: true);
					break;
				}
			}
		}
		if (MainBattle._0024MDC() == BattleType.BattleType_Rift)
		{
			BattleFormationUICtrl.ShowOrHideYongBingHint(GameStaticVar.gamePlayer._0024uiD() < MainBattle._0024gdd().DefaultNpcLevel);
		}
	}

	private void OnReinforceBtnClick(UIControllerBase _1)
	{
		if (BattleHelper._0024oUb())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ReinforceTips18);
		}
		else
		{
			OpenOrCloseReinforceUI(_1: true);
		}
	}

	private void OpenOrCloseReinforceUI(bool _1)
	{
		if (!ReinforceHelper._0024Kvb() || m_isReinforceFormation == _1)
		{
			return;
		}
		if (BattleFormationUICtrl.ReinforceFormationUICtrl.ActionOnReinforceFormation == null)
		{
			BattleFormationUICtrl.ReinforceFormationUICtrl.ActionOnReinforceFormation = ReinforceFormation;
			BattleFormationUICtrl.ReinforceFormationUICtrl.ActionOnClose = OpenOrCloseReinforceUI;
		}
		List<PlayerTeamBattleFormationInfo.ReInforceItem> list = MainBattle._0024OuC(OwnerControllerId);
		BattleFormationUICtrl.ReinforceFormationUICtrl.ShowOrHide(_1);
		m_isReinforceFormation = (BattleFormationUICtrl.m_isReinforceFormation = _1);
		BattleFormationUICtrl.ShowOrHideReinforceItemGroup(!_1);
		if (_1)
		{
			HideActorInfoUI();
			BattleFormationUICtrl.ReinforceFormationUICtrl.UpdateView(list);
		}
		if (m_isReinforceFormation)
		{
			if (m_backupFormationActors.IsNullOrEmpty())
			{
				if (m_backupFormationActors == null)
				{
					m_backupFormationActors = new List<FormationStaticActor>();
				}
				m_backupFormationActors.Clear();
				foreach (IStaticActor item in GameStaticVar.gamePlayer._0024QmD())
				{
					FormationStaticActor formationStaticActor = Singleton<ClassPoolManager>.Instance.Fetch<FormationStaticActor>();
					formationStaticActor.m_staticActor = item as StaticActor;
					formationStaticActor.m_userId = GameStaticVar.gamePlayer._0024ojD();
					m_backupFormationActors.Add(formationStaticActor);
				}
			}
			ExchangeNormalOrReinforceFormationActors();
			SortCanFormationActors();
		}
		else
		{
			ExchangeNormalOrReinforceFormationActors();
		}
		BattleFormationUICtrl.UpdateContentInfo(m_canFormationActors, m_formationStaticActors, _1: true);
	}

	private void ExchangeNormalOrReinforceFormationActors()
	{
		if (m_tempFormationActors == null)
		{
			m_tempFormationActors = new List<FormationStaticActor>();
		}
		m_tempFormationActors.Clear();
		m_tempFormationActors.AddRange(m_canFormationActors);
		m_canFormationActors.Clear();
		m_canFormationActors.AddRange(m_backupFormationActors);
		m_backupFormationActors.Clear();
		m_backupFormationActors.AddRange(m_tempFormationActors);
		m_tempFormationActors.Clear();
	}

	private void OnReinforceHeroClick(int _1, string _1)
	{
		if (m_isReinforceFormation)
		{
			FormationStaticActor formationStaticActor = m_canFormationActors.Find((FormationStaticActor formationStaticActor2) => formationStaticActor2.m_staticActor._0024MIC() == _1 && formationStaticActor2.SourceFrom == StaticActorSourceFromType.Character);
			if (CanFormationReinforce(formationStaticActor, _1: false))
			{
				int num = ReinforceHelper._0024Mvb(formationStaticActor.m_staticActor);
				bool flag = formationStaticActor.m_staticActor._0024ehC().Any();
				BattleFormationUICtrl.ReinforceFormationUICtrl.ShowSkillDetailInfo(_1, num, formationStaticActor.m_staticActor._0024NIC(), formationStaticActor.m_staticActor._0024BFC(), flag);
			}
		}
	}

	private void OnReinforceHeroDragEnd(Vector2 _1)
	{
		if (m_isReinforceFormation)
		{
			FormationStaticActor formationStaticActor = m_canFormationActors.Find((FormationStaticActor formationStaticActor2) => formationStaticActor2.CharacterId == m_selectCharacterId && formationStaticActor2.SourceFrom == StaticActorSourceFromType.Character);
			if (CanFormationReinforce(formationStaticActor))
			{
				int num = ReinforceHelper._0024Mvb(formationStaticActor.m_staticActor);
				BattleFormationUICtrl.ReinforceFormationUICtrl.UpdateDragItemInfo(m_selectCharacterId, num, formationStaticActor.m_staticActor._0024NIC(), formationStaticActor.m_staticActor._0024BFC());
				BattleFormationUICtrl.ReinforceFormationUICtrl.OnDragEnd(_1);
			}
		}
	}

	private bool CanFormationReinforce(FormationStaticActor _1, bool _1 = true)
	{
		if (_1 == null)
		{
			return false;
		}
		if (!_1.m_staticActor._0024ChC())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ReinforceTips2);
			return false;
		}
		if (_1 && !_1.m_staticActor._0024ehC().Any())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ReinforceTips3);
			return false;
		}
		return true;
	}

	private void ReinforceFormation(int _1, PlayerTeamBattleFormationInfo.ReInforceItem _1, PlayerTeamBattleFormationInfo.ReInforceItem _1)
	{
		ProjectUPlayerContext playerContext = GameStaticVar.playerContext;
		int errCode = 0;
		bool isSuccess = false;
		switch (_1)
		{
		case 0:
		{
			List<PlayerTeamBattleFormationInfo.ReInforceItem> list = MainBattle._0024OuC(OwnerControllerId);
			if (list.Count >= ConstDefine.ReinforceHeroNum)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ReinforceTips4);
				return;
			}
			ConfigDataCharacterInfo configDataCharacterInfo3 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.m_charId);
			foreach (PlayerTeamBattleFormationInfo.ReInforceItem item in list)
			{
				if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(item.m_charId).Career == configDataCharacterInfo3.Career)
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ReinforceTips5);
					return;
				}
			}
			BattleActorInfo battleActorInfo = BattleActorInfoManager.Instance.GetActor(OwnerControllerId, _1.m_charId, CharInstanceSourceFrom.SourceFrom_None);
			if (battleActorInfo != null)
			{
				if (!battleActorInfo._0024Ttb())
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ReinforceTips6);
					return;
				}
				MessageBox.Show(StringTableId.StringTableId_ReinforceTips7, () =>
				{
					isSuccess = RemovePlayerActorInFormation(battleActorInfo.ActorId);
					playerContext.SetReInforceActorInFormation(OwnerControllerId, _1.m_charId, _1.m_skillId, _1.m_skinId, _1.m_star, out errCode);
				}, null);
			}
			else
			{
				isSuccess = playerContext.SetReInforceActorInFormation(OwnerControllerId, _1.m_charId, _1.m_skillId, _1.m_skinId, _1.m_star, out errCode);
			}
			break;
		}
		case 1:
			isSuccess = playerContext.MoveReInforceActorInFormation(OwnerControllerId, _1.m_skillId, _1.m_skillId, out errCode);
			break;
		case 2:
			if (_1 != null)
			{
				isSuccess = playerContext.RemoveReInforceActorInFormation(OwnerControllerId, _1.m_charId, _1.m_skillId, out errCode);
			}
			if ((_1 != null) & isSuccess)
			{
				isSuccess = playerContext.RemoveReInforceActorInFormation(OwnerControllerId, _1.m_charId, _1.m_skillId, out errCode);
			}
			break;
		case 3:
		{
			int charId = _1.m_charId;
			int charId2 = _1.m_charId;
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(charId);
			ConfigDataCharacterInfo configDataCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(charId2);
			if (configDataCharacterInfo2.Career != configDataCharacterInfo.Career)
			{
				foreach (PlayerTeamBattleFormationInfo.ReInforceItem item2 in MainBattle._0024OuC(OwnerControllerId))
				{
					if (item2.m_charId != charId && ConfigDataLoader.Instance.GetConfigDataCharacterInfo(item2.m_charId).Career == configDataCharacterInfo2.Career)
					{
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ReinforceTips5);
						return;
					}
				}
			}
			isSuccess = playerContext.RemoveReInforceActorInFormation(OwnerControllerId, _1.m_charId, _1.m_skillId, out errCode);
			if (isSuccess)
			{
				isSuccess = playerContext.SetReInforceActorInFormation(OwnerControllerId, _1.m_charId, _1.m_skillId, _1.m_skinId, _1.m_star, out errCode);
			}
			break;
		}
		}
		if (!isSuccess && errCode != 0)
		{
			TipWindowUITask.ShowTipWindow(errCode, TipWindowUITask.TipType.Normal);
		}
	}

	private void EventOnReinforceFormationChange(ControllerId _1, EBattleEventID _1)
	{
		if (_1 == OwnerControllerId)
		{
			BattleFormationUICtrl.UpdateReinforceItemInfo();
			if (m_isReinforceFormation)
			{
				BattleFormationUICtrl.UpdateContentInfo(m_canFormationActors, m_formationStaticActors);
				List<PlayerTeamBattleFormationInfo.ReInforceItem> list = MainBattle._0024OuC(OwnerControllerId);
				BattleFormationUICtrl.ReinforceFormationUICtrl.UpdateView(list);
				BattleFormationUICtrl.ReinforceFormationUICtrl.FormationChanged(_1);
			}
		}
	}
}
