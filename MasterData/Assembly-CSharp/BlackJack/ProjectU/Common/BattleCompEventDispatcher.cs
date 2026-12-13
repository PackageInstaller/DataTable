using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompEventDispatcher(IBattleCompOwner _1) : BattleCompBase(_1), IBattleCompEventDispatcher, IBattleCompBase
{
	protected List<IBattleEventListener> m_listenerList = new List<IBattleEventListener>();

	protected BattleCompFormationSetupBase m_compFormationSetup;

	private BattleCompProcessQueue _0024GU;

	protected BattleCompFightBase m_compFight;

	protected BattleCompCutscene m_compCutscene;

	protected BattleCompReferee m_compReferee;

	protected BattleCompController m_compController;

	protected BattleCompAssist m_compAssist;

	protected BattleCompSceneActionHandler m_compSceneActionHandler;

	protected BattleCompTeamVote m_compTeamVote;

	protected BattleCompReplay m_compReplay;

	protected BattleCompBanPick m_compBanPick;

	protected BattleCompPVPLobbyBanPick m_compPVPLobbyBanPick;

	protected BattleCompSouShenCardGroup m_compCardGroup;

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		_0024GU = m_owner._0024qCd() as BattleCompProcessQueue;
		m_compFormationSetup = m_owner._0024RCd() as BattleCompFormationSetupBase;
		m_compFight = m_owner._0024TCd() as BattleCompFightBase;
		m_compCutscene = m_owner._0024sCd() as BattleCompCutscene;
		m_compReferee = m_owner._0024UCd() as BattleCompReferee;
		m_compController = m_owner._0024PCd() as BattleCompController;
		m_compSceneActionHandler = m_owner._0024VCd() as BattleCompSceneActionHandler;
		m_compAssist = m_owner._0024add() as BattleCompAssist;
		m_compTeamVote = m_owner._0024Add() as BattleCompTeamVote;
		m_compBanPick = m_owner._0024bdd() as BattleCompBanPick;
		m_compPVPLobbyBanPick = m_owner._0024bdd() as BattleCompPVPLobbyBanPick;
		m_compCardGroup = m_owner._0024Bdd() as BattleCompSouShenCardGroup;
		return true;
	}

	public override bool _0024iUC()
	{
		if (!base._0024iUC())
		{
			return false;
		}
		_0024cuA();
		_0024IuA();
		_0024suA();
		_0024cUA();
		_0024DUA();
		_0024EUA();
		_0024KUA();
		_0024FUA();
		_0024MUA();
		if (m_compReplay != null)
		{
			m_compReplay.EventOnSkipReplayEnd += () =>
			{
				foreach (IBattleEventListener listener in m_listenerList)
				{
					listener.OnSkipReplayEnd();
				}
			};
		}
		return true;
	}

	public void _0024Bbd(Action<Battle4CutScene> _1)
	{
		m_compBasicCtx.EventOnPreCutsceneStart += _1;
	}

	public void _0024cbd(Action<Battle4CutScene> _1)
	{
		m_compBasicCtx.EventOnPreCutsceneStart -= _1;
	}

	public void _0024Cbd(Action _1)
	{
		m_compBasicCtx.EventOnPreCutsceneEnd += _1;
	}

	public void _0024dbd(Action _1)
	{
		m_compBasicCtx.EventOnPreCutsceneEnd -= _1;
	}

	public void _0024Dbd(Action<Battle4CutScene> _1)
	{
		m_compBasicCtx.EventOnPostCutsceneStart += _1;
	}

	public void _0024ebd(Action<Battle4CutScene> _1)
	{
		m_compBasicCtx.EventOnPostCutsceneStart -= _1;
	}

	public void _0024Ebd(Action _1)
	{
		m_compBasicCtx.EventOnPostCutsceneEnd += _1;
	}

	public void _0024fbd(Action _1)
	{
		m_compBasicCtx.EventOnPostCutsceneEnd -= _1;
	}

	public void _0024Fbd(Action<BattleRecord> _1)
	{
		m_compBasicCtx.EventOnBattleFinalize += _1;
	}

	public void _0024gbd(Action<BattleRecord> _1)
	{
		m_compBasicCtx.EventOnBattleFinalize -= _1;
	}

	public void _0024Gbd(Action<List<BattleCompFormationSetupBase.PlayerAndTeam>> _1)
	{
		m_compFormationSetup.EventOnFormationSetupStart += _1;
	}

	public void _0024hbd(Action<List<BattleCompFormationSetupBase.PlayerAndTeam>> _1)
	{
		m_compFormationSetup.EventOnFormationSetupStart -= _1;
	}

	public void _0024Hbd(Action<BattleTeamPlayer> _1)
	{
		m_compFormationSetup.EventOnTeamFormationSetupStart += _1;
	}

	public void _0024ibd(Action<BattleTeamPlayer> _1)
	{
		m_compFormationSetup.EventOnTeamFormationSetupStart -= _1;
	}

	public void _0024Ibd(Action _1)
	{
		m_compReplay.EventOnSkipReplayEnd += _1;
	}

	public void _0024jbd(Action _1)
	{
		m_compReplay.EventOnSkipReplayEnd -= _1;
	}

	public void _0024Jbd(Action<BattleActorBase, Grid2D> _1)
	{
		m_compFormationSetup.EventOnActorFormationSetup += _1;
	}

	public void _0024kbd(Action<BattleActorBase, Grid2D> _1)
	{
		m_compFormationSetup.EventOnActorFormationSetup -= _1;
	}

	public void _0024Kbd(Action<BattleActorFaBao> _1)
	{
		m_compFormationSetup.EventOnFaBaoActorFormationSetup += _1;
	}

	public void _0024lbd(Action<BattleActorFaBao> _1)
	{
		m_compFormationSetup.EventOnFaBaoActorFormationSetup -= _1;
	}

	public void _0024Lbd(Action<BattleActorFaBao> _1)
	{
		m_compFormationSetup.EventOnFaBaoActorFormationRemove += _1;
	}

	public void _0024mbd(Action<BattleActorFaBao> _1)
	{
		m_compFormationSetup.EventOnFaBaoActorFormationRemove -= _1;
	}

	public void _0024Mbd(Action<ControllerId, bool> _1)
	{
		m_compReferee.EventOnControllerGiveUp += _1;
	}

	public void _0024nbd(Action<ControllerId, bool> _1)
	{
		m_compReferee.EventOnControllerGiveUp -= _1;
	}

	public void _0024Nbd(Action<ControllerId> _1)
	{
		m_compTeamVote.EventOnStartTeamQuitVote += _1;
	}

	public void _0024obd(Action<ControllerId> _1)
	{
		m_compTeamVote.EventOnStartTeamQuitVote -= _1;
	}

	public void _0024Obd(Action<ControllerId, TeamVoteStatus> _1)
	{
		m_compTeamVote.EventOnJoinTeamQuitVote += _1;
	}

	public void _0024pbd(Action<ControllerId, TeamVoteStatus> _1)
	{
		m_compTeamVote.EventOnJoinTeamQuitVote -= _1;
	}

	public void _0024Pbd(Action<bool, TeamQuitVoteInfo> _1)
	{
		m_compTeamVote.EventOnNotifyTeamQuitVoteResult += _1;
	}

	public void _0024qbd(Action<bool, TeamQuitVoteInfo> _1)
	{
		m_compTeamVote.EventOnNotifyTeamQuitVoteResult -= _1;
	}

	public void _0024Qbd(Action<TeamQuitVoteInfo> _1)
	{
		m_compTeamVote.EventOnTeamQuitVoteTimeout += _1;
	}

	public void _0024rbd(Action<TeamQuitVoteInfo> _1)
	{
		m_compTeamVote.EventOnTeamQuitVoteTimeout -= _1;
	}

	public void _0024Rbd(Action<ControllerId, GiveUpType> _1)
	{
		m_compReferee.EventOnRaiseControllerGiveUp += _1;
	}

	public void _0024sbd(Action<ControllerId, GiveUpType> _1)
	{
		m_compReferee.EventOnRaiseControllerGiveUp -= _1;
	}

	public void _0024Sbd(Action _1)
	{
		m_compFight.EventOnBattleCancel += _1;
	}

	public void _0024tbd(Action _1)
	{
		m_compFight.EventOnBattleCancel -= _1;
	}

	public void _0024Tbd(Action<ControllerId> _1)
	{
		m_compFormationSetup.EventOnRaiseControllerGetReady += _1;
	}

	public void _0024ubd(Action<ControllerId> _1)
	{
		m_compFormationSetup.EventOnRaiseControllerGetReady -= _1;
	}

	public void _0024Ubd(Action _1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnBanPickTimeOut += _1;
		}
		if (m_compPVPLobbyBanPick != null)
		{
			m_compPVPLobbyBanPick.EventOnBanPickTimeOut += _1;
		}
	}

	public void _0024vbd(Action _1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnBanPickTimeOut -= _1;
		}
		if (m_compPVPLobbyBanPick != null)
		{
			m_compPVPLobbyBanPick.EventOnBanPickTimeOut -= _1;
		}
	}

	public void _0024Vbd(Action<ControllerId, bool> _1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnSetFirstActionTimeOut += _1;
		}
		if (m_compPVPLobbyBanPick != null)
		{
			m_compPVPLobbyBanPick.EventOnSetFirstActionTimeOut += _1;
		}
	}

	public void _0024wbd(Action<ControllerId, bool> _1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnSetFirstActionTimeOut -= _1;
		}
		if (m_compPVPLobbyBanPick != null)
		{
			m_compPVPLobbyBanPick.EventOnSetFirstActionTimeOut -= _1;
		}
	}

	public void _0024Wbd(Action<ControllerId> _1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnUpdatePrepareTeamTimeOut += _1;
		}
	}

	public void _0024xbd(Action<ControllerId> _1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnUpdatePrepareTeamTimeOut -= _1;
		}
	}

	public void _0024Xbd(Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>> _1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnUpdatePrepareTeam += _1;
		}
	}

	public void _0024ybd(Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>> _1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnUpdatePrepareTeam -= _1;
		}
	}

	public void _0024Ybd(Action<long, uint> _1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnSetFirstActionBegin += _1;
		}
		if (m_compPVPLobbyBanPick != null)
		{
			m_compPVPLobbyBanPick.EventOnSetFirstActionBegin += _1;
		}
	}

	public void _0024zbd(Action<long, uint> _1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnSetFirstActionBegin -= _1;
		}
		if (m_compPVPLobbyBanPick != null)
		{
			m_compPVPLobbyBanPick.EventOnSetFirstActionBegin -= _1;
		}
	}

	public void _0024Zbd(Action<ControllerId, long> _1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnSetFirstActionEnd += _1;
		}
		if (m_compPVPLobbyBanPick != null)
		{
			m_compPVPLobbyBanPick.EventOnSetFirstActionEnd += _1;
		}
	}

	public void _0024aBd(Action<ControllerId, long> _1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnSetFirstActionEnd -= _1;
		}
		if (m_compPVPLobbyBanPick != null)
		{
			m_compPVPLobbyBanPick.EventOnSetFirstActionEnd -= _1;
		}
	}

	public void _0024ABd(Action<ControllerId> _1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnBanPickStageStart += _1;
		}
		if (m_compPVPLobbyBanPick != null)
		{
			m_compPVPLobbyBanPick.EventOnBanPickStageStart += _1;
		}
	}

	public void _0024bBd(Action<ControllerId> _1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnBanPickStageStart -= _1;
		}
		if (m_compPVPLobbyBanPick != null)
		{
			m_compPVPLobbyBanPick.EventOnBanPickStageStart -= _1;
		}
	}

	public void _0024BBd(Action _1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnBanPickSetupEnd += _1;
		}
		if (m_compPVPLobbyBanPick != null)
		{
			m_compPVPLobbyBanPick.EventOnBanPickSetupEnd += _1;
		}
	}

	public void _0024cBd(Action _1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnBanPickSetupEnd -= _1;
		}
		if (m_compPVPLobbyBanPick != null)
		{
			m_compPVPLobbyBanPick.EventOnBanPickSetupEnd -= _1;
		}
	}

	public void _0024CBd(Action<ControllerId, List<int>, List<CharInstanceInfo>> _1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnGetCharInstanceInfos += _1;
		}
		if (m_compPVPLobbyBanPick != null)
		{
			m_compPVPLobbyBanPick.EventOnGetCharInstanceInfos += _1;
		}
	}

	public void _0024dBd(Action<ControllerId, List<int>, List<CharInstanceInfo>> _1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnGetCharInstanceInfos -= _1;
		}
		if (m_compPVPLobbyBanPick != null)
		{
			m_compPVPLobbyBanPick.EventOnGetCharInstanceInfos -= _1;
		}
	}

	public void _0024DBd(Func<ControllerId, BattleSouShenCard, bool> _1)
	{
		if (m_compFight is BattleCompFight4SouShenCard battleCompFight4SouShenCard)
		{
			battleCompFight4SouShenCard.InterceptorPlayCard += _1;
		}
	}

	public void _0024eBd(Func<ControllerId, BattleSouShenCard, bool> _1)
	{
		if (m_compFight is BattleCompFight4SouShenCard battleCompFight4SouShenCard)
		{
			battleCompFight4SouShenCard.InterceptorPlayCard -= _1;
		}
	}

	public void _0024xTA(Action<BattleActorBase, Grid2D> _1)
	{
		m_compFormationSetup.EventOnActorFormationMove += _1;
	}

	public void _0024XTA(Action<BattleActorBase, Grid2D> _1)
	{
		m_compFormationSetup.EventOnActorFormationMove -= _1;
	}

	public void _0024yTA(Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D> _1)
	{
		m_compFormationSetup.EventOnActorFormationExchangePose += _1;
	}

	public void _0024YTA(Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D> _1)
	{
		m_compFormationSetup.EventOnActorFormationExchangePose -= _1;
	}

	public void _0024zTA(Action<BattleActorBase> _1)
	{
		m_compFormationSetup.EventOnActorFormationRemove += _1;
	}

	public void _0024ZTA(Action<BattleActorBase> _1)
	{
		m_compFormationSetup.EventOnActorFormationRemove -= _1;
	}

	public void _0024EBd(Action<BattleTeamPlayer> _1)
	{
		m_compFormationSetup.EventOnTeamFormationSetupEnd += _1;
	}

	public void _0024fBd(Action<BattleTeamPlayer> _1)
	{
		m_compFormationSetup.EventOnTeamFormationSetupEnd -= _1;
	}

	public void _0024FBd(Action<BattleTeamPlayer> _1)
	{
		m_compFormationSetup.EventOnTeamCancelFormationSetup += _1;
	}

	public void _0024gBd(Action<BattleTeamPlayer> _1)
	{
		m_compFormationSetup.EventOnTeamCancelFormationSetup -= _1;
	}

	public void _0024GBd(Action<ControllerId> _1)
	{
		m_compFormationSetup.EventOnTeamFormationConfirmTimeOut += _1;
	}

	public void _0024hBd(Action<ControllerId> _1)
	{
		m_compFormationSetup.EventOnTeamFormationConfirmTimeOut -= _1;
	}

	public void _0024HBd(Action<ControllerId> _1)
	{
		m_compFormationSetup.EventOnTeamFormationTimeOutGiveUp += _1;
	}

	public void _0024iBd(Action<ControllerId> _1)
	{
		m_compFormationSetup.EventOnTeamFormationTimeOutGiveUp -= _1;
	}

	public void _0024IBd(Action<BattleTeamBase> _1)
	{
		BattleCompFightBase compFight = m_compFight;
		compFight.EventOnWaitInput = (Action<BattleTeamBase>)Delegate.Combine(compFight.EventOnWaitInput, _1);
	}

	public void _0024jBd(Action<BattleTeamBase> _1)
	{
		BattleCompFightBase compFight = m_compFight;
		compFight.EventOnWaitInput = (Action<BattleTeamBase>)Delegate.Remove(compFight.EventOnWaitInput, _1);
	}

	public void _0024JBd(Action<BattleTeamPlayer> _1)
	{
		BattleCompFightBase compFight = m_compFight;
		compFight.EventOnTeamInputTimeOut = (Action<BattleTeamPlayer>)Delegate.Combine(compFight.EventOnTeamInputTimeOut, _1);
	}

	public void _0024kBd(Action<BattleTeamPlayer> _1)
	{
		BattleCompFightBase compFight = m_compFight;
		compFight.EventOnTeamInputTimeOut = (Action<BattleTeamPlayer>)Delegate.Remove(compFight.EventOnTeamInputTimeOut, _1);
	}

	public void _0024KBd(Action _1)
	{
		m_compFormationSetup.EventOnFormationSetupEnd += _1;
	}

	public void _0024lBd(Action _1)
	{
		m_compFormationSetup.EventOnFormationSetupEnd -= _1;
	}

	public void _0024auA(Action _1)
	{
		m_compFormationSetup.EventOnAllPlayerGetReady += _1;
	}

	public void _0024AuA(Action _1)
	{
		m_compFormationSetup.EventOnAllPlayerGetReady -= _1;
	}

	public void _0024LBd(Action<bool> _1)
	{
		m_compFight.EventOnBattleStarting += _1;
	}

	public void _0024mBd(Action<bool> _1)
	{
		m_compFight.EventOnBattleStarting -= _1;
	}

	public void _0024MBd(Action<bool> _1)
	{
		m_compFight.EventOnBattleTurnStarting += _1;
	}

	public void _0024nBd(Action<bool> _1)
	{
		m_compFight.EventOnBattleTurnStarting -= _1;
	}

	public void _0024NBd(Action<bool> _1)
	{
		m_compFight.EventOnBattleTurnEnding += _1;
	}

	public void _0024oBd(Action<bool> _1)
	{
		m_compFight.EventOnBattleTurnEnding -= _1;
	}

	public void _0024OBd(Action<BattleTeamBase, BattleTeamType, bool> _1)
	{
		BattleCompFightBase compFight = m_compFight;
		compFight.EventOnTeamTurnStarting = (Action<BattleTeamBase, BattleTeamType, bool>)Delegate.Combine(compFight.EventOnTeamTurnStarting, _1);
	}

	public void _0024pBd(Action<BattleTeamBase, BattleTeamType, bool> _1)
	{
		BattleCompFightBase compFight = m_compFight;
		compFight.EventOnTeamTurnStarting = (Action<BattleTeamBase, BattleTeamType, bool>)Delegate.Remove(compFight.EventOnTeamTurnStarting, _1);
	}

	public void _0024PBd(Action<BattleTeamBase, bool> _1)
	{
		BattleCompFightBase compFight = m_compFight;
		compFight.EventOnTeamTurnEnding = (Action<BattleTeamBase, bool>)Delegate.Combine(compFight.EventOnTeamTurnEnding, _1);
	}

	public void _0024qBd(Action<BattleTeamBase, bool> _1)
	{
		BattleCompFightBase compFight = m_compFight;
		compFight.EventOnTeamTurnEnding = (Action<BattleTeamBase, bool>)Delegate.Remove(compFight.EventOnTeamTurnEnding, _1);
	}

	public void _0024QBd(Action<BattleRecord, bool> _1)
	{
		m_compFight.EventOnBattleEnding += _1;
	}

	public void _0024rBd(Action<BattleRecord, bool> _1)
	{
		m_compFight.EventOnBattleEnding -= _1;
	}

	public void _0024RBd(Action<BattleRecord> _1)
	{
		m_compFight.EventOnBattleEnd += _1;
	}

	public void _0024sBd(Action<BattleRecord> _1)
	{
		m_compFight.EventOnBattleEnd -= _1;
	}

	public void _0024SBd(Action<BattleActorBase, List<ActionProcess>> _1)
	{
	}

	public void _0024tBd(Action<BattleActorBase, List<ActionProcess>> _1)
	{
	}

	public void _0024TBd(Action<BattleActorChar> _1)
	{
		(m_owner._0024zCd() as BattleCompTreasureBox).EventOnGainTreasureBoxes += _1;
	}

	public void _0024uBd(Action<BattleActorChar> _1)
	{
		(m_owner._0024zCd() as BattleCompTreasureBox).EventOnGainTreasureBoxes -= _1;
	}

	public void _0024buA(Action<int> _1)
	{
		throw new NotImplementedException();
	}

	public void _0024BuA(Action<int> _1)
	{
		throw new NotImplementedException();
	}

	protected void _0024cuA()
	{
		m_compBasicCtx.EventOnPreCutsceneStart += (Battle4CutScene battle4CutScene) =>
		{
			foreach (IBattleEventListener listener in m_listenerList)
			{
				listener.OnPreCutsceneStart(battle4CutScene);
			}
		};
		m_compBasicCtx.EventOnPreCutsceneEnd += () =>
		{
			foreach (IBattleEventListener listener2 in m_listenerList)
			{
				listener2.OnPreCutsceneEnd();
			}
		};
		m_compBasicCtx.EventOnPostCutsceneStart += (Battle4CutScene battle4CutScene) =>
		{
			foreach (IBattleEventListener listener3 in m_listenerList)
			{
				listener3.OnPostCutsceneStart(battle4CutScene);
			}
		};
		m_compBasicCtx.EventOnPostCutsceneEnd += () =>
		{
			foreach (IBattleEventListener listener4 in m_listenerList)
			{
				listener4.OnPostCutsceneEnd();
			}
		};
		m_compBasicCtx.EventOnBattleFinalize += (BattleRecord battleRecord) =>
		{
			foreach (IBattleEventListener item in new List<IBattleEventListener>(m_listenerList))
			{
				item.OnBattleFinalize(battleRecord);
			}
		};
		m_compBasicCtx.EventOnBattleRebuildBegin += () =>
		{
			foreach (IBattleEventListener listener5 in m_listenerList)
			{
				listener5.OnBattleRebuildBegin();
			}
		};
		m_compBasicCtx.EventOnBattleRebuildEnd += () =>
		{
			foreach (IBattleEventListener listener6 in m_listenerList)
			{
				listener6.OnBattleRebuildEnd();
			}
		};
		m_compBasicCtx.EventOnBattleRebuildFail += () =>
		{
			foreach (IBattleEventListener listener7 in m_listenerList)
			{
				listener7.OnBattleRebuildFail();
			}
		};
	}

	protected void _0024CuA(Battle4CutScene _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnPreCutsceneStart(_1);
		}
	}

	protected void _0024duA()
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnPreCutsceneEnd();
		}
	}

	protected void _0024DuA(Battle4CutScene _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnPostCutsceneStart(_1);
		}
	}

	protected void _0024euA()
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnPostCutsceneEnd();
		}
	}

	protected void _0024EuA(BattleRecord _1)
	{
		foreach (IBattleEventListener item in new List<IBattleEventListener>(m_listenerList))
		{
			item.OnBattleFinalize(_1);
		}
	}

	protected void _0024fuA()
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnBattleRebuildBegin();
		}
	}

	protected void _0024FuA()
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnBattleRebuildEnd();
		}
	}

	protected void _0024guA()
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnBattleRebuildFail();
		}
	}

	protected void _0024GuA(List<ActionProcess> _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnActorAction(_1);
		}
	}

	protected void _0024huA(BattleTeamBase _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnWaitInput(_1);
		}
	}

	protected void _0024HuA(BattleTeamPlayer _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnTeamInputTimeOut(_1);
		}
	}

	protected void _0024iuA(BattleTeamPlayer _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnTeamTrusteeshipStatusChange(_1);
		}
	}

	protected void _0024IuA()
	{
		m_compFormationSetup.EventOnFormationSetupStart += (List<BattleCompFormationSetupBase.PlayerAndTeam> list) =>
		{
			foreach (IBattleEventListener listener in m_listenerList)
			{
				listener.OnFormationSetupStart(list);
			}
		};
		m_compFormationSetup.EventOnTeamFormationSetupStart += (BattleTeamPlayer battleTeamPlayer) =>
		{
			foreach (IBattleEventListener listener2 in m_listenerList)
			{
				listener2.OnTeamFormationSetupStart(battleTeamPlayer);
			}
		};
		m_compFormationSetup.EventOnActorFormationSetup += (BattleActorBase battleActorBase, Grid2D grid2D) =>
		{
			foreach (IBattleEventListener listener3 in m_listenerList)
			{
				listener3.OnActorFormationSetup(battleActorBase, grid2D);
			}
		};
		m_compFormationSetup.EventOnActorFormationMove += (BattleActorBase battleActorBase, Grid2D grid2D) =>
		{
			foreach (IBattleEventListener listener4 in m_listenerList)
			{
				listener4.OnActorFormationMove(battleActorBase, grid2D);
			}
		};
		m_compFormationSetup.EventOnActorFormationExchangePose += (BattleActorBase battleActorBase, BattleActorBase battleActorBase2, Grid2D grid2D, Grid2D grid2D2) =>
		{
			foreach (IBattleEventListener listener5 in m_listenerList)
			{
				listener5.OnActorFormationExchangePose(battleActorBase, battleActorBase2, grid2D, grid2D2);
			}
		};
		m_compFormationSetup.EventOnActorFormationRemove += (BattleActorBase battleActorBase) =>
		{
			foreach (IBattleEventListener listener6 in m_listenerList)
			{
				listener6.OnActorFormationRemove(battleActorBase);
			}
		};
		m_compFormationSetup.EventOnTeamFormationSetupEnd += (BattleTeamPlayer battleTeamPlayer) =>
		{
			foreach (IBattleEventListener listener7 in m_listenerList)
			{
				listener7.OnTeamFormationSetupEnd(battleTeamPlayer);
			}
		};
		m_compFormationSetup.EventOnFormationSetupEnd += () =>
		{
			foreach (IBattleEventListener listener8 in m_listenerList)
			{
				listener8.OnFormationSetupEnd();
			}
		};
		m_compFormationSetup.EventOnTeamFormationConfirmTimeOut += (ControllerId controllerId) =>
		{
			foreach (IBattleEventListener listener9 in m_listenerList)
			{
				listener9.OnTeamFormationConfirmTimeOut(controllerId);
			}
		};
		m_compFormationSetup.EventOnTeamFormationTimeOutGiveUp += (ControllerId controllerId) =>
		{
			foreach (IBattleEventListener listener10 in m_listenerList)
			{
				listener10.OnTeamFormationTimeOutGiveUp(controllerId);
			}
		};
		m_compFormationSetup.EventOnTeamCancelFormationSetup += (BattleTeamPlayer battleTeamPlayer) =>
		{
			foreach (IBattleEventListener listener11 in m_listenerList)
			{
				listener11.OnTeamCancelFormationSetup(battleTeamPlayer);
			}
		};
		m_compFormationSetup.EventOnAllPlayerGetReady += () =>
		{
			foreach (IBattleEventListener listener12 in m_listenerList)
			{
				listener12.OnAllPlayerGetReady();
			}
		};
		m_compFormationSetup.EventOnFaBaoActorFormationSetup += (BattleActorFaBao battleActorFaBao) =>
		{
			foreach (IBattleEventListener listener13 in m_listenerList)
			{
				listener13.OnFaBaoActorFormationSetup(battleActorFaBao);
			}
		};
		m_compFormationSetup.EventOnFaBaoActorFormationRemove += (BattleActorFaBao battleActorFaBao) =>
		{
			foreach (IBattleEventListener listener14 in m_listenerList)
			{
				listener14.OnFaBaoActorFormationRemove(battleActorFaBao);
			}
		};
		m_compFormationSetup.EventOnReInforceActorFormationSetup += (ControllerId controllerId, int num, int num2, int num3) =>
		{
			foreach (IBattleEventListener listener15 in m_listenerList)
			{
				listener15.OnReInforceActorFormationSetup(controllerId, num, num2, num3);
			}
		};
		m_compFormationSetup.EventOnReInforceActorFormationRemove += (ControllerId controllerId, int num, int num2, int num3) =>
		{
			foreach (IBattleEventListener listener16 in m_listenerList)
			{
				listener16.OnReInforceActorFormationRemove(controllerId, num, num2, num3);
			}
		};
		m_compFormationSetup.EventOnReInforceActorFormationMove += (ControllerId controllerId, int num, int num2, int num3, int num4) =>
		{
			foreach (IBattleEventListener listener17 in m_listenerList)
			{
				listener17.OnReInforceActorFormationMove(controllerId, num, num2, num3, num4);
			}
		};
	}

	protected void _0024juA(List<BattleCompFormationSetupBase.PlayerAndTeam> _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnFormationSetupStart(_1);
		}
	}

	protected void _0024JuA(BattleTeamPlayer _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnTeamFormationSetupStart(_1);
		}
	}

	protected void _0024kuA()
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnSkipReplayEnd();
		}
	}

	protected void _0024KuA(BattleActorBase _1, Grid2D _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnActorFormationSetup(_1, _1);
		}
	}

	protected void _0024luA(BattleActorBase _1, Grid2D _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnActorFormationMove(_1, _1);
		}
	}

	protected void _0024LuA(BattleActorBase _1, BattleActorBase _1, Grid2D _1, Grid2D _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnActorFormationExchangePose(_1, _1, _1, _1);
		}
	}

	protected void _0024muA(BattleActorBase _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnActorFormationRemove(_1);
		}
	}

	protected void _0024MuA(BattleActorFaBao _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnFaBaoActorFormationSetup(_1);
		}
	}

	protected void _0024nuA(BattleActorFaBao _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnFaBaoActorFormationRemove(_1);
		}
	}

	protected void _0024NuA(BattleTeamPlayer _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnTeamFormationSetupEnd(_1);
		}
	}

	protected void _0024ouA(BattleTeamPlayer _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnTeamCancelFormationSetup(_1);
		}
	}

	protected void _0024OuA()
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnFormationSetupEnd();
		}
	}

	protected void _0024puA(ControllerId _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnTeamFormationConfirmTimeOut(_1);
		}
	}

	protected void _0024PuA(ControllerId _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnTeamFormationTimeOutGiveUp(_1);
		}
	}

	protected void _0024quA()
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnAllPlayerGetReady();
		}
	}

	protected void _0024QuA(ControllerId _1, int _1, int _1, int _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnReInforceActorFormationSetup(_1, _1, _1, _1);
		}
	}

	protected void _0024ruA(ControllerId _1, int _1, int _1, int _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnReInforceActorFormationRemove(_1, _1, _1, _1);
		}
	}

	protected void _0024RuA(ControllerId _1, int _1, int _1, int _1, int _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnReInforceActorFormationMove(_1, _1, _1, _1, _1);
		}
	}

	protected void _0024suA()
	{
		_0024GU.EventOnActorAction += (List<ActionProcess> list) =>
		{
			foreach (IBattleEventListener listener in m_listenerList)
			{
				listener.OnActorAction(list);
			}
		};
		BattleCompFightBase compFight = m_compFight;
		compFight.EventOnActorSwapSkill = (Action<int, SkillTypeEnum, int, int, int>)Delegate.Combine(compFight.EventOnActorSwapSkill, (Action<int, SkillTypeEnum, int, int, int>)((int num, SkillTypeEnum skillTypeEnum, int num2, int num3, int num4) =>
		{
			foreach (IBattleEventListener listener2 in m_listenerList)
			{
				listener2.OnActorSwapSkill(num, skillTypeEnum, num2, num3, num4);
			}
		}));
		BattleCompFightBase compFight2 = m_compFight;
		compFight2.EventOnActorSkillChange = (Action<int, SkillTypeEnum, int, bool>)Delegate.Combine(compFight2.EventOnActorSkillChange, (Action<int, SkillTypeEnum, int, bool>)((int num, SkillTypeEnum skillTypeEnum, int num2, bool flag) =>
		{
			foreach (IBattleEventListener listener3 in m_listenerList)
			{
				listener3.OnActorSkillChange(num, skillTypeEnum, num2, flag);
			}
		}));
		BattleCompFightBase compFight3 = m_compFight;
		compFight3.EventOnActorTakeOnJewelry = (Action<int, CharacterEquipType, int>)Delegate.Combine(compFight3.EventOnActorTakeOnJewelry, (Action<int, CharacterEquipType, int>)((int num, CharacterEquipType characterEquipType, int num2) =>
		{
			foreach (IBattleEventListener listener4 in m_listenerList)
			{
				listener4.OnActorTakeOnJewelry(num, characterEquipType, num2);
			}
		}));
		BattleCompFightBase compFight4 = m_compFight;
		compFight4.EventOnActorTakeDownJewelry = (Action<int, CharacterEquipType>)Delegate.Combine(compFight4.EventOnActorTakeDownJewelry, (Action<int, CharacterEquipType>)((int num, CharacterEquipType characterEquipType) =>
		{
			foreach (IBattleEventListener listener5 in m_listenerList)
			{
				listener5.OnActorTakeDownJewelry(num, characterEquipType);
			}
		}));
		BattleCompFightBase compFight5 = m_compFight;
		compFight5.EventOnActorWeaponSoulUpdate = (Action<int>)Delegate.Combine(compFight5.EventOnActorWeaponSoulUpdate, (Action<int>)((int num) =>
		{
			foreach (IBattleEventListener listener6 in m_listenerList)
			{
				listener6.OnActorWeaponSoulUpdate(num);
			}
		}));
		BattleCompFightBase compFight6 = m_compFight;
		compFight6.EventOnActorEnterBattle = (Action<BattleActorChar>)Delegate.Combine(compFight6.EventOnActorEnterBattle, (Action<BattleActorChar>)((BattleActorChar battleActorChar) =>
		{
			foreach (IBattleEventListener listener7 in m_listenerList)
			{
				listener7.OnActorEnterBattle(battleActorChar);
			}
		}));
		m_compFight.EventOnBattleStarting += (bool flag) =>
		{
			foreach (IBattleEventListener listener8 in m_listenerList)
			{
				listener8.OnBattleStart(flag);
			}
		};
		m_compFight.EventOnBattleTurnStarting += (bool flag) =>
		{
			foreach (IBattleEventListener listener9 in m_listenerList)
			{
				listener9.OnBattleTurnStarting(flag);
			}
		};
		BattleCompFightBase compFight7 = m_compFight;
		compFight7.EventOnBattleCampActionStarting = (Action<BattleCamp, bool>)Delegate.Combine(compFight7.EventOnBattleCampActionStarting, (Action<BattleCamp, bool>)((BattleCamp battleCamp, bool flag) =>
		{
			foreach (IBattleEventListener listener10 in m_listenerList)
			{
				listener10.OnBattleCampActionStarting(battleCamp, flag);
			}
		}));
		BattleCompFightBase compFight8 = m_compFight;
		compFight8.EventOnBattleTeamActiving = (Action<BattleTeamBase, bool>)Delegate.Combine(compFight8.EventOnBattleTeamActiving, (Action<BattleTeamBase, bool>)((BattleTeamBase battleTeamBase, bool flag) =>
		{
			foreach (IBattleEventListener listener11 in m_listenerList)
			{
				listener11.OnBattleTeamActiving(battleTeamBase, flag);
			}
		}));
		m_compFight.EventOnBattleTurnEnding += (bool flag) =>
		{
			foreach (IBattleEventListener listener12 in m_listenerList)
			{
				listener12.OnBattleTurnEnding(flag);
			}
		};
		BattleCompFightBase compFight9 = m_compFight;
		compFight9.EventOnTeamTurnStarting = (Action<BattleTeamBase, BattleTeamType, bool>)Delegate.Combine(compFight9.EventOnTeamTurnStarting, (Action<BattleTeamBase, BattleTeamType, bool>)((BattleTeamBase battleTeamBase, BattleTeamType battleTeamType, bool flag) =>
		{
			foreach (IBattleEventListener listener13 in m_listenerList)
			{
				listener13.OnTeamTurnStarting(battleTeamBase, battleTeamBase._0024hHA(), flag);
			}
		}));
		BattleCompFightBase compFight10 = m_compFight;
		compFight10.EventOnTeamTurnEnding = (Action<BattleTeamBase, bool>)Delegate.Combine(compFight10.EventOnTeamTurnEnding, (Action<BattleTeamBase, bool>)((BattleTeamBase battleTeamBase, bool flag) =>
		{
			foreach (IBattleEventListener listener14 in m_listenerList)
			{
				listener14.OnTeamTurnEnding(battleTeamBase, flag);
			}
		}));
		m_compFight.EventOnBattleEnding += (BattleRecord battleRecord, bool flag) =>
		{
			foreach (IBattleEventListener listener15 in m_listenerList)
			{
				listener15.OnBattleEnding(battleRecord, flag);
			}
		};
		m_compFight.EventOnBattleEnd += (BattleRecord battleRecord) =>
		{
			foreach (IBattleEventListener listener16 in m_listenerList)
			{
				listener16.OnBattleEnd(battleRecord);
			}
		};
		BattleCompFightBase compFight11 = m_compFight;
		compFight11.EventOnWaitInput = (Action<BattleTeamBase>)Delegate.Combine(compFight11.EventOnWaitInput, (Action<BattleTeamBase>)((BattleTeamBase battleTeamBase) =>
		{
			foreach (IBattleEventListener listener17 in m_listenerList)
			{
				listener17.OnWaitInput(battleTeamBase);
			}
		}));
		BattleCompFightBase compFight12 = m_compFight;
		compFight12.EventOnTeamInputTimeOut = (Action<BattleTeamPlayer>)Delegate.Combine(compFight12.EventOnTeamInputTimeOut, (Action<BattleTeamPlayer>)((BattleTeamPlayer battleTeamPlayer) =>
		{
			foreach (IBattleEventListener listener18 in m_listenerList)
			{
				listener18.OnTeamInputTimeOut(battleTeamPlayer);
			}
		}));
		m_compFight.EventOnTeamTrusteeshipStatusChange = (BattleTeamPlayer battleTeamPlayer) =>
		{
			foreach (IBattleEventListener listener19 in m_listenerList)
			{
				listener19.OnTeamTrusteeshipStatusChange(battleTeamPlayer);
			}
		};
	}

	protected void _0024SuA(int _1, SkillTypeEnum _1, int _1, bool _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnActorSkillChange(_1, _1, _1, _1);
		}
	}

	protected void _0024tuA(int _1, CharacterEquipType _1, int _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnActorTakeOnJewelry(_1, _1, _1);
		}
	}

	protected void _0024TuA(int _1, CharacterEquipType _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnActorTakeDownJewelry(_1, _1);
		}
	}

	protected void _0024uuA(int _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnActorWeaponSoulUpdate(_1);
		}
	}

	protected void _0024UuA(BattleActorChar _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnActorEnterBattle(_1);
		}
	}

	protected void _0024vuA(int _1, SkillTypeEnum _1, int _1, int _1, int _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnActorSwapSkill(_1, _1, _1, _1, _1);
		}
	}

	protected void _0024VuA(bool _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnBattleStart(_1);
		}
	}

	protected void _0024wuA(bool _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnBattleTurnStarting(_1);
		}
	}

	protected void _0024WuA(BattleCamp _1, bool _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnBattleCampActionStarting(_1, _1);
		}
	}

	protected void _0024xuA(BattleTeamBase _1, bool _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnBattleTeamActiving(_1, _1);
		}
	}

	protected void _0024XuA(BattleTeamBase _1, BattleTeamType _1, bool _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnTeamTurnStarting(_1, _1._0024hHA(), _1);
		}
	}

	protected void _0024yuA(BattleTeamBase _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnTeamTurnStarted(_1);
		}
	}

	protected void _0024YuA(BattleActorBase _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnFireEventOnActorExtraMove(_1);
		}
	}

	protected void _0024zuA(BattleTeamBase _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnTeamTurnTimeOut(_1);
		}
	}

	protected void _0024ZuA(BattleTeamBase _1, bool _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnTeamTurnEnding(_1, _1);
		}
	}

	protected void _0024aUA(BattleTeamBase _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnTeamTurnEnd(_1);
		}
	}

	protected void _0024AUA(bool _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnBattleTurnEnding(_1);
		}
	}

	protected void _0024bUA(BattleRecord _1, bool _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnBattleEnding(_1, _1);
		}
	}

	protected void _0024BUA(BattleRecord _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnBattleEnd(_1);
		}
	}

	protected void _0024cUA()
	{
		m_compReferee.EventOnControllerGiveUp += (ControllerId controllerId, bool flag) =>
		{
			foreach (IBattleEventListener listener in m_listenerList)
			{
				listener._0024Wfd(controllerId, flag);
			}
		};
		m_compReferee.EventOnBattleCampGiveUp += (BattleCamp battleCamp, bool flag) =>
		{
			foreach (IBattleEventListener listener2 in m_listenerList)
			{
				listener2._0024xfd(battleCamp, flag);
			}
		};
	}

	protected void _0024CUA(ControllerId _1, bool _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener._0024Wfd(_1, _1);
		}
	}

	protected void _0024dUA(BattleCamp _1, bool _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener._0024xfd(_1, _1);
		}
	}

	protected void _0024DUA()
	{
		m_compController.EventOnControllerConnectStatusUpdate += (ControllerId controllerId, bool flag) =>
		{
			foreach (IBattleEventListener listener in m_listenerList)
			{
				listener._0024Xfd(controllerId, flag);
			}
		};
	}

	protected void _0024eUA(ControllerId _1, bool _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener._0024Xfd(_1, _1);
		}
	}

	protected void _0024EUA()
	{
		m_compAssist.EventOnSetBattleAssist += (ControllerId controllerId, int num) =>
		{
			foreach (IBattleEventListener listener in m_listenerList)
			{
				listener.OnBattleSetAssist(controllerId, num);
			}
		};
	}

	protected void _0024fUA(ControllerId _1, int _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnBattleSetAssist(_1, _1);
		}
	}

	protected void _0024FUA()
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnBanPickSetupStart += () =>
			{
				foreach (IBattleEventListener listener in m_listenerList)
				{
					listener.OnBanPickSetupStart();
				}
			};
			m_compBanPick.EventOnBanPickSequenceStart += (ControllerId controllerId, int num, int num2, long num3) =>
			{
				foreach (IBattleEventListener listener2 in m_listenerList)
				{
					listener2.OnBanPickSequenceStart(controllerId, num, num2, num3);
				}
			};
			m_compBanPick.EventOnBanPickSequenceEnd += (ControllerId controllerId, int num, List<int> list) =>
			{
				foreach (IBattleEventListener listener3 in m_listenerList)
				{
					listener3.OnBanPickSequenceEnd(controllerId, num, list);
				}
			};
			m_compBanPick.EventOnBanPickSetupEnd += () =>
			{
				foreach (IBattleEventListener listener4 in m_listenerList)
				{
					listener4.OnBanPickSetupEnd();
				}
			};
			m_compBanPick.EventOnSetFirstActionEnd += (ControllerId controllerId, long num) =>
			{
				foreach (IBattleEventListener listener5 in m_listenerList)
				{
					listener5.OnSetFirstAction(controllerId);
				}
			};
			m_compBanPick.EventOnUpdatePrepareTeamEnd += (ControllerId controllerId, List<int> list) =>
			{
				foreach (IBattleEventListener listener6 in m_listenerList)
				{
					listener6.OnUpdatePrepareTeam(controllerId, list);
				}
			};
			m_compBanPick.EventOnSetFirstActionBegin += (long num, uint num2) =>
			{
				foreach (IBattleEventListener listener7 in m_listenerList)
				{
					listener7.OnSetFirstActionBegin(num);
				}
			};
			m_compBanPick.EventOnUpdatePrepareTeamBegin += (long num) =>
			{
				foreach (IBattleEventListener listener8 in m_listenerList)
				{
					listener8.OnUpdatePrepareTeamBegin(num);
				}
			};
			m_compBanPick.EventOnPrePick += (ControllerId controllerId, int num, List<int> list) =>
			{
				foreach (IBattleEventListener listener9 in m_listenerList)
				{
					listener9.OnPrePick(controllerId, num, list);
				}
			};
		}
		if (m_owner._0024bdd() is BattleCompBanPick4Replay battleCompBanPick4Replay)
		{
			battleCompBanPick4Replay.EventOnBanPickSetupStart += () =>
			{
				foreach (IBattleEventListener listener10 in m_listenerList)
				{
					listener10.OnBanPickSetupStart();
				}
			};
			battleCompBanPick4Replay.EventOnBanPickSetupEnd += () =>
			{
				foreach (IBattleEventListener listener11 in m_listenerList)
				{
					listener11.OnBanPickSetupEnd();
				}
			};
		}
		if (m_compPVPLobbyBanPick != null)
		{
			m_compPVPLobbyBanPick.EventOnBanPickSetupStart += () =>
			{
				foreach (IBattleEventListener listener12 in m_listenerList)
				{
					listener12.OnBanPickSetupStart();
				}
			};
			m_compPVPLobbyBanPick.EventOnBanPickSequenceStart += (ControllerId controllerId, int num, int num2, long num3) =>
			{
				foreach (IBattleEventListener listener13 in m_listenerList)
				{
					listener13.OnBanPickSequenceStart(controllerId, num, num2, num3);
				}
			};
			m_compPVPLobbyBanPick.EventOnBanPickSequenceEnd += (ControllerId controllerId, int num, List<int> list) =>
			{
				foreach (IBattleEventListener listener14 in m_listenerList)
				{
					listener14.OnBanPickSequenceEnd(controllerId, num, list);
				}
			};
			m_compPVPLobbyBanPick.EventOnBanPickSetupEnd += () =>
			{
				foreach (IBattleEventListener listener15 in m_listenerList)
				{
					listener15.OnBanPickSetupEnd();
				}
			};
			m_compPVPLobbyBanPick.EventOnSetFirstActionEnd += (ControllerId controllerId, long num) =>
			{
				foreach (IBattleEventListener listener16 in m_listenerList)
				{
					listener16.OnSetFirstAction(controllerId);
				}
			};
			m_compPVPLobbyBanPick.EventOnSetFirstActionBegin += (long num, uint num2) =>
			{
				foreach (IBattleEventListener listener17 in m_listenerList)
				{
					listener17.OnSetFirstActionBegin(num);
				}
			};
			m_compPVPLobbyBanPick.EventOnPrePick += (ControllerId controllerId, int num, List<int> list) =>
			{
				foreach (IBattleEventListener listener18 in m_listenerList)
				{
					listener18.OnPrePick(controllerId, num, list);
				}
			};
		}
		if (!(m_owner._0024bdd() is BattleCompPVPLobbyBanPick4Replay battleCompPVPLobbyBanPick4Replay))
		{
			return;
		}
		battleCompPVPLobbyBanPick4Replay.EventOnBanPickSetupStart += () =>
		{
			foreach (IBattleEventListener listener19 in m_listenerList)
			{
				listener19.OnBanPickSetupStart();
			}
		};
		battleCompPVPLobbyBanPick4Replay.EventOnBanPickSetupEnd += () =>
		{
			foreach (IBattleEventListener listener20 in m_listenerList)
			{
				listener20.OnBanPickSetupEnd();
			}
		};
	}

	protected void _0024gUA(ControllerId _1, int _1, List<int> _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnPrePick(_1, _1, _1);
		}
	}

	protected void _0024GUA()
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnBanPickSetupStart();
		}
	}

	protected void _0024hUA(ControllerId _1, int _1, int _1, long _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnBanPickSequenceStart(_1, _1, _1, _1);
		}
	}

	protected void _0024HUA(ControllerId _1, int _1, List<int> _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnBanPickSequenceEnd(_1, _1, _1);
		}
	}

	protected void _0024iUA()
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnBanPickSetupEnd();
		}
	}

	protected void _0024IUA(ControllerId _1, long _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnSetFirstAction(_1);
		}
	}

	protected void _0024jUA(ControllerId _1, List<int> _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnUpdatePrepareTeam(_1, _1);
		}
	}

	protected void _0024JUA(long _1, uint _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnSetFirstActionBegin(_1);
		}
	}

	protected void _0024kUA(long _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnUpdatePrepareTeamBegin(_1);
		}
	}

	protected void _0024KUA()
	{
		m_compTeamVote.EventOnStartTeamQuitVote += (ControllerId controllerId) =>
		{
			foreach (IBattleEventListener listener in m_listenerList)
			{
				listener.OnStartTeamQuitVote(controllerId);
			}
		};
		m_compTeamVote.EventOnJoinTeamQuitVote += (ControllerId controllerId, TeamVoteStatus teamVoteStatus) =>
		{
			foreach (IBattleEventListener listener2 in m_listenerList)
			{
				listener2.OnJoinTeamQuitVote(controllerId, teamVoteStatus);
			}
		};
		m_compTeamVote.EventOnNotifyTeamQuitVoteResult += (bool flag, TeamQuitVoteInfo teamQuitVoteInfo) =>
		{
			foreach (IBattleEventListener listener3 in m_listenerList)
			{
				listener3.OnNotifyTeamQuitVoteResult(flag, teamQuitVoteInfo);
			}
		};
	}

	protected void _0024lUA(ControllerId _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnStartTeamQuitVote(_1);
		}
	}

	protected void _0024LUA(ControllerId _1, TeamVoteStatus _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnJoinTeamQuitVote(_1, _1);
		}
	}

	protected void _0024mUA(bool _1, TeamQuitVoteInfo _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnNotifyTeamQuitVoteResult(_1, _1);
		}
	}

	protected void _0024MUA()
	{
		if (m_compCardGroup == null)
		{
			return;
		}
		m_compCardGroup.EventOnPutCardIntoHand += (ControllerId controllerId, BattleSouShenCard battleSouShenCard) =>
		{
			foreach (IBattleEventListener listener in m_listenerList)
			{
				listener.OnPutCardIntoHand(controllerId, battleSouShenCard);
			}
		};
		m_compCardGroup.EventOnPutCardIntoCemetery += (ControllerId controllerId, BattleSouShenCard battleSouShenCard) =>
		{
			foreach (IBattleEventListener listener2 in m_listenerList)
			{
				listener2.OnPutCardIntoCemetery(controllerId, battleSouShenCard);
			}
		};
	}

	protected void _0024nUA(ControllerId _1, BattleSouShenCard _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnPutCardIntoHand(_1, _1);
		}
	}

	protected void _0024NUA(ControllerId _1, BattleSouShenCard _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnPutCardIntoCemetery(_1, _1);
		}
	}

	public void _0024UBd(IBattleEventListener _1)
	{
		if (!m_listenerList.Contains(_1))
		{
			m_listenerList.Add(_1);
		}
	}

	public void _0024vBd(IBattleEventListener _1)
	{
		m_listenerList.Remove(_1);
	}
}
