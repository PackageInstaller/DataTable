using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientGameLevelSystem : SystemBase, IExecuteSystem, ISystem, IInitializeSystem, ICleanupSystem
{
	protected GameFaceDataComponent _commongameFaceComp;

	private LevelState CurLevelStateCache;

	private uint LevelStateChangeFrameCache;

	private uint BattleMapIDCache;

	private uint CurLevelIndexCache;

	public bool IsInited => _commongameFaceComp != null;

	public void Execute()
	{
		if (!IsInited)
		{
			InitializeByRep();
		}
	}

	public void Initialize()
	{
		InitializeByRep();
	}

	private void InitializeByRep()
	{
		if (_commongameFaceComp == null)
		{
			_commongameFaceComp = GetWorld().GetSingletonComponent<GameFaceDataComponent>(createNew: false);
		}
		if (_commongameFaceComp != null)
		{
			_commongameFaceComp.OnRep_CurLevelState.AddOnRepListener(OnRepCurLevelStateChanged);
			_commongameFaceComp.OnRep_LevelStateChangeFrame.AddOnRepListener(OnRepLevelStateChangeFrameChanged);
			_commongameFaceComp.OnRep_Net_BattleMapID.AddOnRepListener(OnRepBattleMapIDChanged);
			if (CurLevelStateCache != _commongameFaceComp.CurLevelState)
			{
				OnRepCurLevelStateChanged(LevelState.None, _commongameFaceComp.CurLevelState);
			}
			if (LevelStateChangeFrameCache != _commongameFaceComp.LevelStateChangeFrame)
			{
				OnRepLevelStateChangeFrameChanged(0u, _commongameFaceComp.LevelStateChangeFrame);
			}
			if (BattleMapIDCache != _commongameFaceComp.Net_BattleMapID)
			{
				OnRepBattleMapIDChanged(0u, _commongameFaceComp.Net_BattleMapID);
			}
		}
	}

	public void Cleanup()
	{
		if (_commongameFaceComp != null)
		{
			_commongameFaceComp.OnRep_CurLevelState.RemoveOnRepListener(OnRepCurLevelStateChanged);
			_commongameFaceComp.OnRep_LevelStateChangeFrame.RemoveOnRepListener(OnRepLevelStateChangeFrameChanged);
			_commongameFaceComp.OnRep_Net_BattleMapID.RemoveOnRepListener(OnRepBattleMapIDChanged);
			_commongameFaceComp = null;
		}
	}

	private void OnRepBattleMapIDChanged(uint oldvalue, uint newvalue)
	{
		BattleMapIDCache = _commongameFaceComp.Net_BattleMapID;
		_ = _commongameFaceComp.Tmp_SceneAndModeId;
		_ = _commongameFaceComp.Tmp_ExtendId;
		_commongameFaceComp.Tmp_SceneAndModeId = _commongameFaceComp.Net_BattleMapID;
		_commongameFaceComp.Tmp_ExtendId = _commongameFaceComp.Net_ExtendModeID;
		_commongameFaceComp.Tmp_SceneId = LevelUtils.CalcSceneId(_commongameFaceComp.Net_BattleMapID);
		_commongameFaceComp.Tmp_ModeId = LevelUtils.CalcModeId(_commongameFaceComp.Net_BattleMapID);
	}

	private void OnRepLevelStateChangeFrameChanged(uint oldvalue, uint newvalue)
	{
		LevelStateChangeFrameCache = _commongameFaceComp.LevelStateChangeFrame;
	}

	private void OnRepCurLevelStateChanged(LevelState oldvalue, LevelState newvalue)
	{
		CurLevelStateCache = _commongameFaceComp.CurLevelState;
		switch (newvalue)
		{
		case LevelState.Inited:
			CustomGamePlay.EntityUtil.TryAddSingletonTagEnumExtendFlag(GetWorld(), SingletonTagEnumExtend.MatchRoundRestartFlag);
			break;
		case LevelState.Playing:
		{
			IAllOfMatcher matcher = Matcher.AllOfTags(1001);
			Entity[] entities = GetContext<Game>().GetGroup(matcher).GetEntities();
			Signals.Get<PreloadInLoadingSignal>().Dispatch(BattleMapIDCache, entities);
			break;
		}
		case LevelState.POI_NormalWaitVote:
			OnLevelStateChange_NormalWaitVote();
			break;
		case LevelState.POI_NormalWaitSwitch:
			OnLevelStateChange_NormalWaitSwitch();
			break;
		case LevelState.POI_BossWaitVote:
			OnLevelStateChange_BossWaitVote();
			break;
		case LevelState.POI_BossVoteEnd:
			OnLevelStateChange_BossVoteEnd();
			break;
		case LevelState.None:
		case LevelState.Loading:
		case LevelState.SceneLoaded:
		case LevelState.AppearingShow:
		case LevelState.WaitPlaying:
		case LevelState.Pause:
		case LevelState.Reset:
		case LevelState.Reseted:
		case LevelState.Finishing:
		case LevelState.Finished:
			break;
		}
	}

	private void OnLevelStateChange_NormalWaitVote()
	{
	}

	private void OnLevelStateChange_NormalWaitSwitch()
	{
		if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("MatchPhaseTimePanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("MatchPhaseTimePanelController");
		}
	}

	private void OnLevelStateChange_BossWaitVote()
	{
		if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("MatchPhaseTimePanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("MatchPhaseTimePanelController");
		}
		if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("PoiTowerBossVotePanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("PoiTowerBossVotePanelController");
		}
	}

	private void OnLevelStateChange_BossVoteEnd()
	{
		if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("MatchPhaseTimePanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("MatchPhaseTimePanelController");
		}
	}
}
