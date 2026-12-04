#define LOG_PUBLISH
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Main.Client;

namespace CSnap.Client;

public class TPSGamePVE_Client : TPSGame_Client
{
	private uint Net_BattleMapIDCache;

	private uint Net_BattleMapIDPre;

	protected GameFaceDataComponent _gameFaceDataComp;

	private uint _newPOIID;

	private uint _extendModeID;

	protected override string GameModeTag => "PVE";

	protected override void CreateGameFace(GameFaceParams faceParams)
	{
		CGameFacePVE_Client cGameFacePVE_Client = new CGameFacePVE_Client(world, faceParams)
		{
			mBaseGame = this
		};
		mGameFace = cGameFacePVE_Client;
	}

	protected override void OnInitialize()
	{
		base.OnInitialize();
		if (_gameFaceDataComp == null)
		{
			_gameFaceDataComp = world.GetSingletonComponent<GameFaceDataComponent>();
		}
		Net_BattleMapIDCache = DSConnectionBlackBoard.GameMapId;
	}

	public override void OnNewSceneLoadCompleted()
	{
		base.OnNewSceneLoadCompleted();
		uint sceneAndModeId = LevelUtils.GetSceneAndModeId(world);
		uint extendId = LevelUtils.GetExtendId(world);
		CSnap.Core.MonoSingleton<GameAtmosphereManager>.Instance.SetLevelAtmosphereId(world);
		CSnap.Core.MonoSingleton<AudioControlManager>.Instance.InitByWorld(world);
		CustomGamePlay.EntityUtil.TryRemoveSingletonTagEnumExtendFlag(world, SingletonTagEnumExtend.MatchRoundResetFlag);
		if (!(mGameFace is CGameFace_Client cGameFace_Client))
		{
			Log.Error("[OnNewSceneLoadCompleted][POI]:TPSGamePVE_Client Do New Scene Loaded CallBack Exception ,GameFace NULL");
		}
		else
		{
			cGameFace_Client.ResetIDMS(sceneAndModeId, extendId);
		}
	}

	public override void DoSceneLoadedCommon()
	{
		base.DoSceneLoadedCommon();
		if (!LevelUtils.CheckIsLoadingHideMatchPhase(world, LevelUtils.GetMatchPhase(world)) && Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() != 6)
		{
			Main.Client.MonoSingleton<GameStateMgr>.Instance.SetGameState<GameState_InGame>();
		}
	}

	protected override void OnShutdown()
	{
		ResetPrePlotUIMask();
		base.OnShutdown();
	}

	public override void OnTPSGameReConnectedSuccess(bool isFirstConnect, bool wasSilent, float reconnectTimes)
	{
		PawnUtil.LocalRoleEntity(world);
		base.OnTPSGameReConnectedSuccess(isFirstConnect, wasSilent, reconnectTimes);
		CheckIsMissPOIChangeAfterReconnect();
	}

	private void CheckIsMissPOIChangeAfterReconnect()
	{
		if (mGameFace != null && mGameFace is CGameFace_Client { curIDMS: not 0u } cGameFace_Client)
		{
			uint sceneAndModeId = LevelUtils.GetSceneAndModeId(world);
			uint extendId = LevelUtils.GetExtendId(world);
			uint num = sceneAndModeId;
			uint newExtendModeID = extendId;
			uint curIDMS = cGameFace_Client.curIDMS;
			uint curExtendModeID = cGameFace_Client.curExtendModeID;
			if (curIDMS != 0 && curIDMS != num)
			{
				cGameFace_Client.ResetIDMS(0u, 0u);
				OnPOIChange(num, newExtendModeID, curIDMS, curExtendModeID, isNormalSwitch: false);
			}
		}
	}

	public override void OnBattleMapIDOrExtendModeChange(uint idMS, uint extendModeID, uint oldIdMS, uint oldExtendModeID)
	{
		base.OnBattleMapIDOrExtendModeChange(idMS, extendModeID, oldIdMS, oldExtendModeID);
		OnPOIChange(idMS, extendModeID, oldIdMS, oldExtendModeID, isNormalSwitch: true);
	}

	private void OnPOIChange(uint newPOIID, uint newExtendModeID, uint oldIdMS, uint oldExtendModeID, bool isNormalSwitch)
	{
		Log.Publish($"[LevelProcess][POI]OnPOIChange 【{oldIdMS}_{oldExtendModeID}】 => 【{newPOIID}_{newExtendModeID}】 IsReliableMsg ：【{isNormalSwitch}】");
		if (Net_BattleMapIDCache == newPOIID && newExtendModeID == oldExtendModeID)
		{
			Log.Error($"[LevelProcess][POI]:POIChangeEvent OnNewPOIChangeChanged :newPoiChange == netBattleMapID = {newPOIID},newExtendModeID == oldExtendModeID == {oldExtendModeID},return;");
			return;
		}
		if (newPOIID == 0)
		{
			Log.Error($"[LevelProcess][POI]:POIChangeEvent OnNewPOIChangeChanged = 0 ,newvalue ={newPOIID} ,oldvalue:{oldIdMS},cache = {Net_BattleMapIDCache};");
			return;
		}
		if (world?.GetSingletonComponent<GameFaceDataComponent>() == null)
		{
			Log.Error($"[LevelProcess][POI]:POIChangeEvent gameFaceComp == null,newvalue ={newPOIID} ,oldvalue:{oldIdMS},cache = {Net_BattleMapIDCache}");
			return;
		}
		RealTriggerSwitchPOI(newPOIID, newExtendModeID);
		Net_BattleMapIDPre = Net_BattleMapIDCache;
		Net_BattleMapIDCache = newPOIID;
	}

	private void RealTriggerSwitchPOI(uint newPOIID, uint extendModeID = 0u)
	{
		PawnUtil.RoleSwitchPOIBefore(world);
		world.GetSingletonComponent<POIWillTriggerSwitchComponent>().willTriggerPOIID = newPOIID;
		world.GetSingletonComponent<POIWillTriggerSwitchComponent>().willExtendModeID = extendModeID;
		world.GetSingletonComponent<POIWillTriggerSwitchComponent>().isSwitchPOI = true;
		_newPOIID = newPOIID;
		_extendModeID = extendModeID;
		EnterInGameBattleLoading();
	}

	private void EnterInGameBattleLoading()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenBossLoadingPanel(OnEnterInGameBattleLoading);
	}

	private void OnEnterInGameBattleLoading()
	{
		Main.Client.MonoSingleton<GameStateMgr>.Instance.SetGameState<GameState_InGameBattleLoading>(new GameStateAdditional
		{
			idMS = world.GetSingletonComponent<GameFaceDataComponent>().Net_BattleMapID
		});
		CustomGamePlay.EntityUtil.TryRemoveSingletonTagEnumFlag(world, SingletonTagEnum.ClientSceneLoadComplete);
		CustomGamePlay.EntityUtil.TryAddSingletonTagEnumExtendFlag(world, SingletonTagEnumExtend.LoadSceneTag);
		CustomGamePlay.EntityUtil.TryAddSingletonTagEnumExtendFlag(world, SingletonTagEnumExtend.MatchRoundResetFlag);
		world.GetService<IMessageSystem>("MessageService")?.DoBroadCast(40004u);
		ReInitGameFace(_newPOIID, _extendModeID);
	}

	protected override void OnMatchPhaseChanged(EGameMatchPhase _oldValue, EGameMatchPhase _newValue)
	{
		base.OnMatchPhaseChanged(_oldValue, _newValue);
		world.GetService<IInputService>(EServiceType.Input).ChangeInputServiceState(EGameMatchPhase.kMatchPhase3 == _newValue || EGameMatchPhase.kMatchPhase10 == _newValue || EGameMatchPhase.kMatchPhase11 == _newValue);
		EGameMatchPhaseExtend eGameMatchPhaseExtend = (EGameMatchPhaseExtend)_newValue;
		if (eGameMatchPhaseExtend == EGameMatchPhaseExtend.kMatchPhaseInit || eGameMatchPhaseExtend - 5 <= EGameMatchPhaseExtend.kMatchPhaseInit || eGameMatchPhaseExtend == EGameMatchPhaseExtend.kMatchPhaseGamePrePlot)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.SetHudState(HudState.PlotHideUI, value: true);
		}
		else
		{
			ResetPrePlotUIMask();
			if (EGameMatchPhase.kMatchPhase3 == _newValue && LevelUtils.CheckGameMode(world, EGameMode.GM_PVE_POI) && !LevelUtils.CheckInTowerBoss(world))
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowBroadCast(202);
			}
		}
		if (!LevelUtils.CheckIsLoadingHideMatchPhase(world, (EGameMatchPhaseExtend)_newValue) && Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() != 6)
		{
			Main.Client.MonoSingleton<GameStateMgr>.Instance.SetGameState<GameState_InGame>();
		}
	}

	private void ResetPrePlotUIMask()
	{
		if (CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetHudStateMask().GetHudState(HudState.PlotHideUI))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.SetHudState(HudState.PlotHideUI, value: false);
		}
	}
}
