using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.StatisticPoint;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Scenario;
using Lens.Gameplay.UI.Util;
using Protocal.ProtoID;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.Scenario;

public class ScenarioManager : BasePlay<EScenarioEvent>
{
	private bool m_isInCulMain;

	private bool m_xiaoyuTrueEndingTimeUnlocked;

	private bool m_qiandaiTrueEndingTimeUnlocked;

	public StateMachine StateMachine { get; private set; }

	public NetRequester Requester { get; private set; } = new NetRequester();

	public NetResponser Responser { get; private set; } = new NetResponser();

	public GlobalData GlobalData { get; private set; }

	public RuntimeData RuntimeData { get; private set; }

	public ScenarioEffect EffectExcuter { get; private set; } = new ScenarioEffect();

	public ScenarioCondition ConditionChecker { get; private set; } = new ScenarioCondition();

	public ScenarioStage ScenarioStage { get; private set; } = new ScenarioStage();

	public ScenarioStory ScenarioStory { get; private set; } = new ScenarioStory();

	public ScenarioDataHelper DataHelper { get; private set; } = new ScenarioDataHelper();

	public ScenarioEndlessTrial EndlessTrial { get; private set; }

	public int EndlessSaveId
	{
		get
		{
			return EndlessTrial?.SaveId ?? 0;
		}
		set
		{
			EndlessTrial?.SetSaveIdForCompatibility(value);
		}
	}

	protected override void OnCreate()
	{
		base.OnCreate();
		GlobalData = new GlobalData();
		RuntimeData = new RuntimeData();
		RegisterTrueEndingReddot(60001);
		RegisterTrueEndingReddot(60002);
		EventAdapter<EWorldEvent>.GetInstance().RegisterEvent(EWorldEvent.OnServerTimeSync, OnServerTimeSync);
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.SimpleReconnected, OnSimpleReconnected);
		EndlessTrial = new ScenarioEndlessTrial(this);
		EnterScenario();
	}

	protected override void OnDispose()
	{
		OnExitCulMain();
		EndlessTrial?.Dispose();
		EndlessTrial = null;
		base.OnDispose();
		EventAdapter<EWorldEvent>.GetInstance().UnregisterEvent(EWorldEvent.OnServerTimeSync, OnServerTimeSync);
		UnregisterTrueEndingReddot(60001);
		UnregisterTrueEndingReddot(60002);
		RuntimeData.Destroy();
		ScenarioStage.Destroy();
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.SimpleReconnected, OnSimpleReconnected);
	}

	private void EnterScenario()
	{
		StateMachine = new StateMachine();
		StateMachine.AddState<StateRaisingMainTrial>(EStateType.StateRaisingMainTrial);
		StateMachine.AddState<StateTrainReady>(EStateType.StateTrainReady);
		StateMachine.AddState<StateTraining>(EStateType.StateTraining);
		StateMachine.AddState<StateTravelReady>(EStateType.StateTravelReady);
		StateMachine.AddState<StateDayChange>(EStateType.StateDayChange);
		StateMachine.AddState<StageRest>(EStateType.StateResting);
		StateMachine.AddState<StateRaisingMainTrain>(EStateType.StateRaisingMainTrain);
		StateMachine.AddState<StateFightReady>(EStateType.StateFightLoading);
		StateMachine.AddState<StateFighting>(EStateType.StateFighting);
		StateMachine.AddState<StateMain>(EStateType.StateMain);
		StateMachine.AddState<StateEndSelect>(EStateType.StateEndingSelect);
		StateMachine.AddState<StateDungeonSettlement>(EStateType.StateDungeonSettlement);
		StateMachine.AddState<StateGamePlaySettlement>(EStateType.StateGamePlaySettlement);
		StateMachine.AddState<StateStoryBond>(EStateType.StateStoryBond);
		StateMachine.AddState<StateHeadPat>(EStateType.Headpat);
	}

	private void ExitScenaio()
	{
		StateMachine?.Destroy();
		StateMachine = null;
	}

	private void PushStatisticPoint(int activityID, int actType)
	{
		AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.EXiaoyuSession, VarList.Get() > activityID > RuntimeData.ScenarioUUID > actType > RuntimeData.StartTimeStamp);
	}

	public void PushXiaoyuClickStatisticPoint(int clickTimes)
	{
		AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.EXiaoyuClick, VarList.Get() < clickTimes < string.Empty);
	}

	public void PushQiandaiClickStatisticPoint()
	{
		AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.EQiandaiClick, VarList.Get() < string.Empty);
	}

	public void NewScenario(uint startID, uint[] assists, EScenarioDifficulty difficulty = EScenarioDifficulty.Normal)
	{
		if (!StoreManager.GetStore<GameEventStore>().TryGetGameEventData(GlobalData.CurSelectionID, out var gameEventData) || !gameEventData.HasEventData || gameEventData.IsFinishClose())
		{
			return;
		}
		RuntimeData.ActivityID = GlobalData.CurSelectionID;
		RuntimeData.RefreshData();
		StateMachine.EnterScenario();
		Requester.ActivityGrowUpSelectStart(startID, assists, (uint)difficulty, (int errorCode, object args) =>
		{
			if (errorCode == 0)
			{
				Requester.ActivityGrowUpEnterReq();
				RuntimeData.StartTimeStamp = (long)TimeUtility.NowServer;
				AzurWorld.proxyCenter.RequestTransfer(ScenarioStage.SceneID);
				PushStatisticPoint(GlobalData.CurSelectionID, 1);
			}
		});
	}

	public void ContinueScenario()
	{
		if (!StoreManager.GetStore<GameEventStore>().TryGetGameEventData(GlobalData.CurSelectionID, out var gameEventData) || !gameEventData.HasEventData || gameEventData.IsFinishClose())
		{
			return;
		}
		Requester.ActivityGrowUpEnterReq();
		RuntimeData.ActivityID = GlobalData.CurSelectionID;
		Requester.ReqGrowUpTravelResumeInfo(() =>
		{
			RuntimeData.RefreshData();
			StateMachine.EnterScenario();
			if (RuntimeData.PlayDone)
			{
				StateMachine.ChangeState(EStateType.StateGamePlaySettlement);
			}
			else
			{
				AzurWorld.proxyCenter.RequestTransfer(ScenarioStage.SceneID);
			}
			RuntimeData.StartTimeStamp = (long)TimeUtility.NowServer;
			PushStatisticPoint(GlobalData.CurSelectionID, 2);
		});
	}

	public void LeaveScenario()
	{
		RuntimeData.growUpShopData.Reset();
		StateMachine.ExitScenario();
		NetManager.SendMessage(CSProtoIDType.CSProtoQuitPhotoGraphScene);
		PushStatisticPoint(RuntimeData.ActivityID, 3);
	}

	public void SettlementScenario()
	{
		Requester.ActivityExitGamePlay(RuntimeData.ResetData);
		StateMachine.ExitScenario();
		PushStatisticPoint(RuntimeData.ActivityID, 4);
	}

	public void OnEscExitCulTrial()
	{
		if (AzurWorld.scenarioManager.EndlessTrial.IsInTrial)
		{
			AzurWorld.culTrialMgr.ReqExitCulTrial();
		}
		else
		{
			AzurWorld.proxyCenter.RequestTransfer(ScenarioStage.SceneID);
		}
	}

	private void OnEnterCulMain()
	{
		if (!m_isInCulMain)
		{
			m_isInCulMain = true;
			AzurWorld.positionMgr.CheckPlayerPos(check: false);
			GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
			GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
			GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldEnd, OnCutWorldComplete);
			GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.TransferSceneEnd, OnCutWorldComplete);
		}
	}

	private void OnExitCulMain()
	{
		if (m_isInCulMain)
		{
			m_isInCulMain = false;
			AzurWorld.positionMgr.CheckPlayerPos(check: true);
			GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
			GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
			GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldEnd, OnCutWorldComplete);
			GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneEnd, OnCutWorldComplete);
			AzurWorld.scenarioManager.ScenarioStage.Destroy();
			UIManager.Close<PageRaisingScenarioMain>();
			UIManager.Close<PageScenarioTips>();
			UIManager.Close<PageScenarioTips_Qiandai>();
			UIManager.Close<PageRaisingScenarioMain_Qiandai>();
		}
	}

	private void OnCutWorldStart(EGameFlowEvent id, VarList args)
	{
		EWorldType curWorldType = AzurWorld.proxyCenter.curWorldType;
		if (curWorldType != EWorldType.CulMain && curWorldType != EWorldType.CulTrial && !RuntimeData.PlayDone)
		{
			StateMachine.ChangeState(EStateType.None);
		}
	}

	private void OnCutWorldComplete(EGameFlowEvent id, VarList args)
	{
		switch (AzurWorld.proxyCenter.curWorldType)
		{
		default:
		{
			if (RuntimeData.PlayDone)
			{
				StateMachine.ChangeState(EStateType.StateGamePlaySettlement);
				break;
			}
			PageGameActParams pageGameActParams = ClassManager.Get<PageGameActParams>();
			pageGameActParams.initEventId = GlobalData.CurSelectionID;
			UIManager.Open<PageGameAct>(pageGameActParams);
			UIManager.Open<PageActivityScenarioMain>();
			StateMachine.ChangeState(EStateType.None);
			break;
		}
		case EWorldType.CulTrial:
			break;
		case EWorldType.CulMain:
			return;
		}
		OnExitCulMain();
	}

	public void OnCompleteLoading()
	{
		EWorldType curWorldType = AzurWorld.proxyCenter.curWorldType;
		if (curWorldType == EWorldType.CulMain)
		{
			ScenarioStage.Initial();
			CloseLoading().Forget();
			OnEnterCulMain();
			return;
		}
		OnExitCulMain();
		if (curWorldType != EWorldType.CulTrial)
		{
			StateMachine.ChangeState(EStateType.None);
		}
	}

	private async UniTask CloseLoading()
	{
		await UniTask.WaitUntil(() => ScenarioStage.IsReady || AzurWorld.proxyCenter.curWorldType != EWorldType.CulMain);
		if (AzurWorld.proxyCenter.curWorldType == EWorldType.CulMain)
		{
			StateMachine.ChangeState(EStateType.StateMain);
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set("progress", 1);
			luaTable.Set("finish", value: true);
			LuaShitManager.LoadingManager.DoAction("sendOnLoadProcess", luaTable);
			if (RuntimeData.ActivityID == 60001)
			{
				UIManager.Open<PageScenarioTips>();
			}
			else
			{
				UIManager.Open<PageScenarioTips_Qiandai>();
			}
			TimerMgr.instance.Once((float t) =>
			{
				Dispatch(EScenarioEvent.CVCutWorldCpt);
			}, 0.167f);
		}
	}

	public Color GetStaminaColor(int stamina, int maxStamina)
	{
		float num = ((maxStamina > 0) ? ((float)stamina / (float)maxStamina) : 0f);
		string htmlString;
		if (num >= 0.45f)
		{
			htmlString = "#D0EF86";
		}
		else
		{
			htmlString = ((num >= 0.35f) ? "#FF9465" : "#FF6464");
		}
		ColorUtility.TryParseHtmlString(htmlString, out var color);
		return color;
	}

	public void ResetGameplay()
	{
		Requester.ActivityExitGamePlay(() =>
		{
			RuntimeData?.ResetData();
			GlobalData.ResetActivityProgress(GlobalData.CurSelectionID);
		});
	}

	public void SetHeroIcon(LPhotoImage photoImage, int heroID)
	{
		if (heroID == 1)
		{
			string photoName = LuaShitManager.L_PlayerStore.DoFunc<int, string>("getAvatarTexturePath", 4);
			photoImage.LoadPhoto(photoName);
		}
		else
		{
			photoImage.UnLoadPhoto();
			photoImage.LoadSprite(GameUtil.GetAvatarTexturePath(heroID, 1));
		}
	}

	public void SetAssistIcon(LImage image, int id, string[] icon, bool isHero)
	{
		if (id > 0)
		{
			if (isHero)
			{
				if (image is LPhotoImage photoImage)
				{
					SetHeroIcon(photoImage, id);
				}
				else
				{
					MJLog.LogError("Scenario HeroIcon Need LPhotoImage");
				}
				return;
			}
			TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(id);
			if (data != null && data.petIcon.Length != 0)
			{
				if (image is LPhotoImage lPhotoImage)
				{
					lPhotoImage.UnLoadPhoto();
				}
				image.LoadSprite(data.petIcon[0]);
			}
		}
		else
		{
			if (image is LPhotoImage lPhotoImage2)
			{
				lPhotoImage2.UnLoadPhoto();
			}
			if (icon.Length != 0)
			{
				image.LoadSprite(icon[0]);
			}
		}
	}

	public void SetAssistIcon(LImage image, int assistLevelID)
	{
		TDGameEventsCulAssistlevel data = TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetData(assistLevelID);
		if (data == null)
		{
			MJLog.LogError("GameEventsCulAssistlevel配置缺失：{0}", assistLevelID);
			return;
		}
		TDGameEventsCulAssist data2 = TDBaseTable<TDGameEventsCulAssistTable, TDGameEventsCulAssist, int>.GetData(data.assisId);
		if (data2 == null)
		{
			MJLog.LogError("GameEventsCulAssist配置缺失：{0}", data.assisId);
		}
		else
		{
			SetAssistIcon(image, data.assistoriginid, data.icon, data2.assisttype == 1);
		}
	}

	private void OnSimpleReconnected(EGameConnectStatus status, VarList args)
	{
		if (AzurWorld.proxyCenter.curWorldType != EWorldType.CulMain)
		{
			return;
		}
		Requester.ReqGrowUpTravelResumeInfo(() =>
		{
			if (StateMachine.curStateType == EStateType.StateTravelReady)
			{
				DispatchEvent(EScenarioEvent.CVTravelResumeRefresh);
			}
		});
	}

	public void SetAssistIcon(LImage image, CulAssistCharData assistCharData)
	{
		TDGameEventsCulAssist data = TDBaseTable<TDGameEventsCulAssistTable, TDGameEventsCulAssist, int>.GetData(assistCharData.id);
		if (data == null)
		{
			MJLog.LogError("GameEventsCulAssist配置缺失：{0}", assistCharData.id);
			return;
		}
		TDGameEventsCulAssistlevel data2 = TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetData(assistCharData.id, assistCharData.level);
		if (data2 == null)
		{
			MJLog.LogError("GameEventsCulAssistlevel配置缺失：{0}", assistCharData.id);
		}
		else
		{
			SetAssistIcon(image, data2.assistoriginid, data2.icon, data.assisttype == 1);
		}
	}

	private void RegisterTrueEndingReddot(int activityId)
	{
		AzurWorld.RedDotMgr.RegistRedDot($"ScenarioTrueEnding_{activityId}", (RedDotNode _) => DataHelper.NeedTrueEndingReddot(activityId));
		AzurWorld.RedDotMgr.RegistRedDot($"ScenarioTrueEndingStarting_{activityId}", (RedDotNode _) => DataHelper.NeedTrueEndingStartingReddot(activityId));
	}

	private void UnregisterTrueEndingReddot(int activityId)
	{
		AzurWorld.RedDotMgr.UnRegistRedDot($"ScenarioTrueEnding_{activityId}");
		AzurWorld.RedDotMgr.UnRegistRedDot($"ScenarioTrueEndingStarting_{activityId}");
	}

	private void OnServerTimeSync(EWorldEvent e, VarList args)
	{
		bool flag = DataHelper.IsTrueEndingTimeUnlocked(60001);
		bool flag2 = DataHelper.IsTrueEndingTimeUnlocked(60002);
		if (m_xiaoyuTrueEndingTimeUnlocked != flag || m_qiandaiTrueEndingTimeUnlocked != flag2)
		{
			m_xiaoyuTrueEndingTimeUnlocked = flag;
			m_qiandaiTrueEndingTimeUnlocked = flag2;
			MarkTrueEndingReddotDirty();
		}
	}

	public void MarkTrueEndingReddotDirty()
	{
		AzurWorld.RedDotMgr.MarkDirty($"ScenarioTrueEnding_{60001}");
		AzurWorld.RedDotMgr.MarkDirty($"ScenarioTrueEnding_{60002}");
		AzurWorld.RedDotMgr.MarkDirty($"ScenarioTrueEndingStarting_{60001}");
		AzurWorld.RedDotMgr.MarkDirty($"ScenarioTrueEndingStarting_{60002}");
		AzurWorld.RedDotMgr.MarkDirty($"GameAct_Events_{60001}");
		AzurWorld.RedDotMgr.MarkDirty($"GameAct_Events_{60002}");
		AzurWorld.RedDotMgr.MarkDirty("GameAct");
		LuaShitManager.L_ReddotManager.DoAction("setDirty", "GameAct_Scenario_PreTask_%s", t2: true);
		LuaShitManager.L_ReddotManager.DoAction("setDirty", "GameAct_EventsInCenter_%d", t2: true);
		LuaShitManager.L_GameEventStore.DoAction("forceRefreshDot");
	}
}
