using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompEventDispatcher(IBattleCompOwner p1) : BattleCompBase(p1), IBattleCompEventDispatcher, IBattleCompBase
{
	protected List<IBattleEventListener> m_listenerList = new List<IBattleEventListener>();

	protected BattleCompFormationSetupBase m_compFormationSetup;

	private BattleCompProcessQueue _0024sU;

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

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		_0024sU = m_owner._0024sDd() as BattleCompProcessQueue;
		m_compFormationSetup = m_owner._0024TDd() as BattleCompFormationSetupBase;
		m_compFight = m_owner._0024VDd() as BattleCompFightBase;
		m_compCutscene = m_owner._0024uDd() as BattleCompCutscene;
		m_compReferee = m_owner._0024WDd() as BattleCompReferee;
		m_compController = m_owner._0024RDd() as BattleCompController;
		m_compSceneActionHandler = m_owner._0024XDd() as BattleCompSceneActionHandler;
		m_compAssist = m_owner._0024ced() as BattleCompAssist;
		m_compTeamVote = m_owner._0024Ced() as BattleCompTeamVote;
		m_compBanPick = m_owner._0024ded() as BattleCompBanPick;
		m_compPVPLobbyBanPick = m_owner._0024ded() as BattleCompPVPLobbyBanPick;
		m_compCardGroup = m_owner._0024Ded() as BattleCompSouShenCardGroup;
		return true;
	}

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		_0024wuA();
		_0024CUA();
		_0024mUA();
		_0024wUA();
		_0024XUA();
		_0024YUA();
		_0024EvA();
		_0024ZUA();
		_0024GvA();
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

	public void _0024Ccd(Action<Battle4CutScene> p1)
	{
		m_compBasicCtx.EventOnPreCutsceneStart += p1;
	}

	public void _0024dcd(Action<Battle4CutScene> p1)
	{
		m_compBasicCtx.EventOnPreCutsceneStart -= p1;
	}

	public void _0024Dcd(Action p1)
	{
		m_compBasicCtx.EventOnPreCutsceneEnd += p1;
	}

	public void _0024ecd(Action p1)
	{
		m_compBasicCtx.EventOnPreCutsceneEnd -= p1;
	}

	public void _0024Ecd(Action<Battle4CutScene> p1)
	{
		m_compBasicCtx.EventOnPostCutsceneStart += p1;
	}

	public void _0024fcd(Action<Battle4CutScene> p1)
	{
		m_compBasicCtx.EventOnPostCutsceneStart -= p1;
	}

	public void _0024Fcd(Action p1)
	{
		m_compBasicCtx.EventOnPostCutsceneEnd += p1;
	}

	public void _0024gcd(Action p1)
	{
		m_compBasicCtx.EventOnPostCutsceneEnd -= p1;
	}

	public void _0024Gcd(Action<BattleRecord> p1)
	{
		m_compBasicCtx.EventOnBattleFinalize += p1;
	}

	public void _0024hcd(Action<BattleRecord> p1)
	{
		m_compBasicCtx.EventOnBattleFinalize -= p1;
	}

	public void _0024Hcd(Action<List<BattleCompFormationSetupBase.PlayerAndTeam>> p1)
	{
		m_compFormationSetup.EventOnFormationSetupStart += p1;
	}

	public void _0024icd(Action<List<BattleCompFormationSetupBase.PlayerAndTeam>> p1)
	{
		m_compFormationSetup.EventOnFormationSetupStart -= p1;
	}

	public void _0024Icd(Action<BattleTeamPlayer> p1)
	{
		m_compFormationSetup.EventOnTeamFormationSetupStart += p1;
	}

	public void _0024jcd(Action<BattleTeamPlayer> p1)
	{
		m_compFormationSetup.EventOnTeamFormationSetupStart -= p1;
	}

	public void _0024Jcd(Action p1)
	{
		m_compReplay.EventOnSkipReplayEnd += p1;
	}

	public void _0024kcd(Action p1)
	{
		m_compReplay.EventOnSkipReplayEnd -= p1;
	}

	public void _0024Kcd(Action<BattleActorBase, Grid2D> p1)
	{
		m_compFormationSetup.EventOnActorFormationSetup += p1;
	}

	public void _0024lcd(Action<BattleActorBase, Grid2D> p1)
	{
		m_compFormationSetup.EventOnActorFormationSetup -= p1;
	}

	public void _0024Lcd(Action<BattleActorFaBao> p1)
	{
		m_compFormationSetup.EventOnFaBaoActorFormationSetup += p1;
	}

	public void _0024mcd(Action<BattleActorFaBao> p1)
	{
		m_compFormationSetup.EventOnFaBaoActorFormationSetup -= p1;
	}

	public void _0024Mcd(Action<BattleActorFaBao> p1)
	{
		m_compFormationSetup.EventOnFaBaoActorFormationRemove += p1;
	}

	public void _0024ncd(Action<BattleActorFaBao> p1)
	{
		m_compFormationSetup.EventOnFaBaoActorFormationRemove -= p1;
	}

	public void _0024Ncd(Action<ControllerId, bool> p1)
	{
		m_compReferee.EventOnControllerGiveUp += p1;
	}

	public void _0024ocd(Action<ControllerId, bool> p1)
	{
		m_compReferee.EventOnControllerGiveUp -= p1;
	}

	public void _0024Ocd(Action<ControllerId> p1)
	{
		m_compTeamVote.EventOnStartTeamQuitVote += p1;
	}

	public void _0024pcd(Action<ControllerId> p1)
	{
		m_compTeamVote.EventOnStartTeamQuitVote -= p1;
	}

	public void _0024Pcd(Action<ControllerId, TeamVoteStatus> p1)
	{
		m_compTeamVote.EventOnJoinTeamQuitVote += p1;
	}

	public void _0024qcd(Action<ControllerId, TeamVoteStatus> p1)
	{
		m_compTeamVote.EventOnJoinTeamQuitVote -= p1;
	}

	public void _0024Qcd(Action<bool, TeamQuitVoteInfo> p1)
	{
		m_compTeamVote.EventOnNotifyTeamQuitVoteResult += p1;
	}

	public void _0024rcd(Action<bool, TeamQuitVoteInfo> p1)
	{
		m_compTeamVote.EventOnNotifyTeamQuitVoteResult -= p1;
	}

	public void _0024Rcd(Action<TeamQuitVoteInfo> p1)
	{
		m_compTeamVote.EventOnTeamQuitVoteTimeout += p1;
	}

	public void _0024scd(Action<TeamQuitVoteInfo> p1)
	{
		m_compTeamVote.EventOnTeamQuitVoteTimeout -= p1;
	}

	public void _0024Scd(Action<ControllerId, GiveUpType> p1)
	{
		m_compReferee.EventOnRaiseControllerGiveUp += p1;
	}

	public void _0024tcd(Action<ControllerId, GiveUpType> p1)
	{
		m_compReferee.EventOnRaiseControllerGiveUp -= p1;
	}

	public void _0024Tcd(Action p1)
	{
		m_compFight.EventOnBattleCancel += p1;
	}

	public void _0024ucd(Action p1)
	{
		m_compFight.EventOnBattleCancel -= p1;
	}

	public void _0024Ucd(Action<ControllerId> p1)
	{
		m_compFormationSetup.EventOnRaiseControllerGetReady += p1;
	}

	public void _0024vcd(Action<ControllerId> p1)
	{
		m_compFormationSetup.EventOnRaiseControllerGetReady -= p1;
	}

	public void _0024Vcd(Action p1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnBanPickTimeOut += p1;
		}
		if (m_compPVPLobbyBanPick != null)
		{
			m_compPVPLobbyBanPick.EventOnBanPickTimeOut += p1;
		}
	}

	public void _0024wcd(Action p1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnBanPickTimeOut -= p1;
		}
		if (m_compPVPLobbyBanPick != null)
		{
			m_compPVPLobbyBanPick.EventOnBanPickTimeOut -= p1;
		}
	}

	public void _0024Wcd(Action<ControllerId, bool> p1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnSetFirstActionTimeOut += p1;
		}
		if (m_compPVPLobbyBanPick != null)
		{
			m_compPVPLobbyBanPick.EventOnSetFirstActionTimeOut += p1;
		}
	}

	public void _0024xcd(Action<ControllerId, bool> p1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnSetFirstActionTimeOut -= p1;
		}
		if (m_compPVPLobbyBanPick != null)
		{
			m_compPVPLobbyBanPick.EventOnSetFirstActionTimeOut -= p1;
		}
	}

	public void _0024Xcd(Action<ControllerId> p1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnUpdatePrepareTeamTimeOut += p1;
		}
	}

	public void _0024ycd(Action<ControllerId> p1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnUpdatePrepareTeamTimeOut -= p1;
		}
	}

	public void _0024Ycd(Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>> p1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnUpdatePrepareTeam += p1;
		}
	}

	public void _0024zcd(Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>> p1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnUpdatePrepareTeam -= p1;
		}
	}

	public void _0024Zcd(Action<long, uint> p1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnSetFirstActionBegin += p1;
		}
		if (m_compPVPLobbyBanPick != null)
		{
			m_compPVPLobbyBanPick.EventOnSetFirstActionBegin += p1;
		}
	}

	public void _0024aCd(Action<long, uint> p1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnSetFirstActionBegin -= p1;
		}
		if (m_compPVPLobbyBanPick != null)
		{
			m_compPVPLobbyBanPick.EventOnSetFirstActionBegin -= p1;
		}
	}

	public void _0024ACd(Action<ControllerId, long> p1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnSetFirstActionEnd += p1;
		}
		if (m_compPVPLobbyBanPick != null)
		{
			m_compPVPLobbyBanPick.EventOnSetFirstActionEnd += p1;
		}
	}

	public void _0024bCd(Action<ControllerId, long> p1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnSetFirstActionEnd -= p1;
		}
		if (m_compPVPLobbyBanPick != null)
		{
			m_compPVPLobbyBanPick.EventOnSetFirstActionEnd -= p1;
		}
	}

	public void _0024BCd(Action<ControllerId> p1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnBanPickStageStart += p1;
		}
		if (m_compPVPLobbyBanPick != null)
		{
			m_compPVPLobbyBanPick.EventOnBanPickStageStart += p1;
		}
	}

	public void _0024cCd(Action<ControllerId> p1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnBanPickStageStart -= p1;
		}
		if (m_compPVPLobbyBanPick != null)
		{
			m_compPVPLobbyBanPick.EventOnBanPickStageStart -= p1;
		}
	}

	public void _0024CCd(Action p1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnBanPickSetupEnd += p1;
		}
		if (m_compPVPLobbyBanPick != null)
		{
			m_compPVPLobbyBanPick.EventOnBanPickSetupEnd += p1;
		}
	}

	public void _0024dCd(Action p1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnBanPickSetupEnd -= p1;
		}
		if (m_compPVPLobbyBanPick != null)
		{
			m_compPVPLobbyBanPick.EventOnBanPickSetupEnd -= p1;
		}
	}

	public void _0024DCd(Action<ControllerId, List<int>, List<CharInstanceInfo>> p1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnGetCharInstanceInfos += p1;
		}
		if (m_compPVPLobbyBanPick != null)
		{
			m_compPVPLobbyBanPick.EventOnGetCharInstanceInfos += p1;
		}
	}

	public void _0024eCd(Action<ControllerId, List<int>, List<CharInstanceInfo>> p1)
	{
		if (m_compBanPick != null)
		{
			m_compBanPick.EventOnGetCharInstanceInfos -= p1;
		}
		if (m_compPVPLobbyBanPick != null)
		{
			m_compPVPLobbyBanPick.EventOnGetCharInstanceInfos -= p1;
		}
	}

	public void _0024ECd(Func<ControllerId, BattleSouShenCard, bool> p1)
	{
		if (m_compFight is BattleCompFight4SouShenCard battleCompFight4SouShenCard)
		{
			battleCompFight4SouShenCard.InterceptorPlayCard += p1;
		}
	}

	public void _0024fCd(Func<ControllerId, BattleSouShenCard, bool> p1)
	{
		if (m_compFight is BattleCompFight4SouShenCard battleCompFight4SouShenCard)
		{
			battleCompFight4SouShenCard.InterceptorPlayCard -= p1;
		}
	}

	public void _0024ruA(Action<BattleActorBase, Grid2D> p1)
	{
		m_compFormationSetup.EventOnActorFormationMove += p1;
	}

	public void _0024RuA(Action<BattleActorBase, Grid2D> p1)
	{
		m_compFormationSetup.EventOnActorFormationMove -= p1;
	}

	public void _0024suA(Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D> p1)
	{
		m_compFormationSetup.EventOnActorFormationExchangePose += p1;
	}

	public void _0024SuA(Action<BattleActorBase, BattleActorBase, Grid2D, Grid2D> p1)
	{
		m_compFormationSetup.EventOnActorFormationExchangePose -= p1;
	}

	public void _0024tuA(Action<BattleActorBase> p1)
	{
		m_compFormationSetup.EventOnActorFormationRemove += p1;
	}

	public void _0024TuA(Action<BattleActorBase> p1)
	{
		m_compFormationSetup.EventOnActorFormationRemove -= p1;
	}

	public void _0024FCd(Action<BattleTeamPlayer> p1)
	{
		m_compFormationSetup.EventOnTeamFormationSetupEnd += p1;
	}

	public void _0024gCd(Action<BattleTeamPlayer> p1)
	{
		m_compFormationSetup.EventOnTeamFormationSetupEnd -= p1;
	}

	public void _0024GCd(Action<BattleTeamPlayer> p1)
	{
		m_compFormationSetup.EventOnTeamCancelFormationSetup += p1;
	}

	public void _0024hCd(Action<BattleTeamPlayer> p1)
	{
		m_compFormationSetup.EventOnTeamCancelFormationSetup -= p1;
	}

	public void _0024HCd(Action<ControllerId> p1)
	{
		m_compFormationSetup.EventOnTeamFormationConfirmTimeOut += p1;
	}

	public void _0024iCd(Action<ControllerId> p1)
	{
		m_compFormationSetup.EventOnTeamFormationConfirmTimeOut -= p1;
	}

	public void _0024ICd(Action<ControllerId> p1)
	{
		m_compFormationSetup.EventOnTeamFormationTimeOutGiveUp += p1;
	}

	public void _0024jCd(Action<ControllerId> p1)
	{
		m_compFormationSetup.EventOnTeamFormationTimeOutGiveUp -= p1;
	}

	public void _0024JCd(Action<BattleTeamBase> p1)
	{
		BattleCompFightBase compFight = m_compFight;
		compFight.EventOnWaitInput = (Action<BattleTeamBase>)Delegate.Combine(compFight.EventOnWaitInput, p1);
	}

	public void _0024kCd(Action<BattleTeamBase> p1)
	{
		BattleCompFightBase compFight = m_compFight;
		compFight.EventOnWaitInput = (Action<BattleTeamBase>)Delegate.Remove(compFight.EventOnWaitInput, p1);
	}

	public void _0024KCd(Action<BattleTeamPlayer> p1)
	{
		BattleCompFightBase compFight = m_compFight;
		compFight.EventOnTeamInputTimeOut = (Action<BattleTeamPlayer>)Delegate.Combine(compFight.EventOnTeamInputTimeOut, p1);
	}

	public void _0024lCd(Action<BattleTeamPlayer> p1)
	{
		BattleCompFightBase compFight = m_compFight;
		compFight.EventOnTeamInputTimeOut = (Action<BattleTeamPlayer>)Delegate.Remove(compFight.EventOnTeamInputTimeOut, p1);
	}

	public void _0024LCd(Action p1)
	{
		m_compFormationSetup.EventOnFormationSetupEnd += p1;
	}

	public void _0024mCd(Action p1)
	{
		m_compFormationSetup.EventOnFormationSetupEnd -= p1;
	}

	public void _0024uuA(Action p1)
	{
		m_compFormationSetup.EventOnAllPlayerGetReady += p1;
	}

	public void _0024UuA(Action p1)
	{
		m_compFormationSetup.EventOnAllPlayerGetReady -= p1;
	}

	public void _0024MCd(Action<bool> p1)
	{
		m_compFight.EventOnBattleStarting += p1;
	}

	public void _0024nCd(Action<bool> p1)
	{
		m_compFight.EventOnBattleStarting -= p1;
	}

	public void _0024NCd(Action<bool> p1)
	{
		m_compFight.EventOnBattleTurnStarting += p1;
	}

	public void _0024oCd(Action<bool> p1)
	{
		m_compFight.EventOnBattleTurnStarting -= p1;
	}

	public void _0024OCd(Action<bool> p1)
	{
		m_compFight.EventOnBattleTurnEnding += p1;
	}

	public void _0024pCd(Action<bool> p1)
	{
		m_compFight.EventOnBattleTurnEnding -= p1;
	}

	public void _0024PCd(Action<BattleTeamBase, BattleTeamType, bool> p1)
	{
		BattleCompFightBase compFight = m_compFight;
		compFight.EventOnTeamTurnStarting = (Action<BattleTeamBase, BattleTeamType, bool>)Delegate.Combine(compFight.EventOnTeamTurnStarting, p1);
	}

	public void _0024qCd(Action<BattleTeamBase, BattleTeamType, bool> p1)
	{
		BattleCompFightBase compFight = m_compFight;
		compFight.EventOnTeamTurnStarting = (Action<BattleTeamBase, BattleTeamType, bool>)Delegate.Remove(compFight.EventOnTeamTurnStarting, p1);
	}

	public void _0024QCd(Action<BattleTeamBase, bool> p1)
	{
		BattleCompFightBase compFight = m_compFight;
		compFight.EventOnTeamTurnEnding = (Action<BattleTeamBase, bool>)Delegate.Combine(compFight.EventOnTeamTurnEnding, p1);
	}

	public void _0024rCd(Action<BattleTeamBase, bool> p1)
	{
		BattleCompFightBase compFight = m_compFight;
		compFight.EventOnTeamTurnEnding = (Action<BattleTeamBase, bool>)Delegate.Remove(compFight.EventOnTeamTurnEnding, p1);
	}

	public void _0024RCd(Action<BattleRecord, bool> p1)
	{
		m_compFight.EventOnBattleEnding += p1;
	}

	public void _0024sCd(Action<BattleRecord, bool> p1)
	{
		m_compFight.EventOnBattleEnding -= p1;
	}

	public void _0024SCd(Action<BattleRecord> p1)
	{
		m_compFight.EventOnBattleEnd += p1;
	}

	public void _0024tCd(Action<BattleRecord> p1)
	{
		m_compFight.EventOnBattleEnd -= p1;
	}

	public void _0024TCd(Action<BattleActorBase, List<ActionProcess>> p1)
	{
	}

	public void _0024uCd(Action<BattleActorBase, List<ActionProcess>> p1)
	{
	}

	public void _0024UCd(Action<BattleActorChar> p1)
	{
		(m_owner._0024bed() as BattleCompTreasureBox).EventOnGainTreasureBoxes += p1;
	}

	public void _0024vCd(Action<BattleActorChar> p1)
	{
		(m_owner._0024bed() as BattleCompTreasureBox).EventOnGainTreasureBoxes -= p1;
	}

	public void _0024vuA(Action<int> p1)
	{
		throw new NotImplementedException();
	}

	public void _0024VuA(Action<int> p1)
	{
		throw new NotImplementedException();
	}

	protected void _0024wuA()
	{
		m_compBasicCtx.EventOnPreCutsceneStart += (Battle4CutScene p1) =>
		{
			foreach (IBattleEventListener listener in m_listenerList)
			{
				listener.OnPreCutsceneStart(p1);
			}
		};
		m_compBasicCtx.EventOnPreCutsceneEnd += () =>
		{
			foreach (IBattleEventListener listener2 in m_listenerList)
			{
				listener2.OnPreCutsceneEnd();
			}
		};
		m_compBasicCtx.EventOnPostCutsceneStart += (Battle4CutScene p1) =>
		{
			foreach (IBattleEventListener listener3 in m_listenerList)
			{
				listener3.OnPostCutsceneStart(p1);
			}
		};
		m_compBasicCtx.EventOnPostCutsceneEnd += () =>
		{
			foreach (IBattleEventListener listener4 in m_listenerList)
			{
				listener4.OnPostCutsceneEnd();
			}
		};
		m_compBasicCtx.EventOnBattleFinalize += (BattleRecord p1) =>
		{
			foreach (IBattleEventListener item in new List<IBattleEventListener>(m_listenerList))
			{
				item.OnBattleFinalize(p1);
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

	protected void _0024WuA(Battle4CutScene p1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnPreCutsceneStart(p1);
		}
	}

	protected void _0024xuA()
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnPreCutsceneEnd();
		}
	}

	protected void _0024XuA(Battle4CutScene p1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnPostCutsceneStart(p1);
		}
	}

	protected void _0024yuA()
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnPostCutsceneEnd();
		}
	}

	protected void _0024YuA(BattleRecord p1)
	{
		foreach (IBattleEventListener item in new List<IBattleEventListener>(m_listenerList))
		{
			item.OnBattleFinalize(p1);
		}
	}

	protected void _0024zuA()
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnBattleRebuildBegin();
		}
	}

	protected void _0024ZuA()
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnBattleRebuildEnd();
		}
	}

	protected void _0024aUA()
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnBattleRebuildFail();
		}
	}

	protected void _0024AUA(List<ActionProcess> p1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnActorAction(p1);
		}
	}

	protected void _0024bUA(BattleTeamBase p1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnWaitInput(p1);
		}
	}

	protected void _0024BUA(BattleTeamPlayer p1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnTeamInputTimeOut(p1);
		}
	}

	protected void _0024cUA(BattleTeamPlayer p1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnTeamTrusteeshipStatusChange(p1);
		}
	}

	protected void _0024CUA()
	{
		m_compFormationSetup.EventOnFormationSetupStart += (List<BattleCompFormationSetupBase.PlayerAndTeam> p1) =>
		{
			foreach (IBattleEventListener listener in m_listenerList)
			{
				listener.OnFormationSetupStart(p1);
			}
		};
		m_compFormationSetup.EventOnTeamFormationSetupStart += (BattleTeamPlayer p1) =>
		{
			foreach (IBattleEventListener listener2 in m_listenerList)
			{
				listener2.OnTeamFormationSetupStart(p1);
			}
		};
		m_compFormationSetup.EventOnActorFormationSetup += (BattleActorBase p1, Grid2D p2) =>
		{
			foreach (IBattleEventListener listener3 in m_listenerList)
			{
				listener3.OnActorFormationSetup(p1, p2);
			}
		};
		m_compFormationSetup.EventOnActorFormationMove += (BattleActorBase p1, Grid2D p2) =>
		{
			foreach (IBattleEventListener listener4 in m_listenerList)
			{
				listener4.OnActorFormationMove(p1, p2);
			}
		};
		m_compFormationSetup.EventOnActorFormationExchangePose += (BattleActorBase p1, BattleActorBase p2, Grid2D p3, Grid2D p4) =>
		{
			foreach (IBattleEventListener listener5 in m_listenerList)
			{
				listener5.OnActorFormationExchangePose(p1, p2, p3, p4);
			}
		};
		m_compFormationSetup.EventOnActorFormationRemove += (BattleActorBase p1) =>
		{
			foreach (IBattleEventListener listener6 in m_listenerList)
			{
				listener6.OnActorFormationRemove(p1);
			}
		};
		m_compFormationSetup.EventOnTeamFormationSetupEnd += (BattleTeamPlayer p1) =>
		{
			foreach (IBattleEventListener listener7 in m_listenerList)
			{
				listener7.OnTeamFormationSetupEnd(p1);
			}
		};
		m_compFormationSetup.EventOnFormationSetupEnd += () =>
		{
			foreach (IBattleEventListener listener8 in m_listenerList)
			{
				listener8.OnFormationSetupEnd();
			}
		};
		m_compFormationSetup.EventOnTeamFormationConfirmTimeOut += (ControllerId p1) =>
		{
			foreach (IBattleEventListener listener9 in m_listenerList)
			{
				listener9.OnTeamFormationConfirmTimeOut(p1);
			}
		};
		m_compFormationSetup.EventOnTeamFormationTimeOutGiveUp += (ControllerId p1) =>
		{
			foreach (IBattleEventListener listener10 in m_listenerList)
			{
				listener10.OnTeamFormationTimeOutGiveUp(p1);
			}
		};
		m_compFormationSetup.EventOnTeamCancelFormationSetup += (BattleTeamPlayer p1) =>
		{
			foreach (IBattleEventListener listener11 in m_listenerList)
			{
				listener11.OnTeamCancelFormationSetup(p1);
			}
		};
		m_compFormationSetup.EventOnAllPlayerGetReady += () =>
		{
			foreach (IBattleEventListener listener12 in m_listenerList)
			{
				listener12.OnAllPlayerGetReady();
			}
		};
		m_compFormationSetup.EventOnFaBaoActorFormationSetup += (BattleActorFaBao p1) =>
		{
			foreach (IBattleEventListener listener13 in m_listenerList)
			{
				listener13.OnFaBaoActorFormationSetup(p1);
			}
		};
		m_compFormationSetup.EventOnFaBaoActorFormationRemove += (BattleActorFaBao p1) =>
		{
			foreach (IBattleEventListener listener14 in m_listenerList)
			{
				listener14.OnFaBaoActorFormationRemove(p1);
			}
		};
		m_compFormationSetup.EventOnReInforceActorFormationSetup += (ControllerId p1, int p2, int p3, int p4) =>
		{
			foreach (IBattleEventListener listener15 in m_listenerList)
			{
				listener15.OnReInforceActorFormationSetup(p1, p2, p3, p4);
			}
		};
		m_compFormationSetup.EventOnReInforceActorFormationRemove += (ControllerId p1, int p2, int p3, int p4) =>
		{
			foreach (IBattleEventListener listener16 in m_listenerList)
			{
				listener16.OnReInforceActorFormationRemove(p1, p2, p3, p4);
			}
		};
		m_compFormationSetup.EventOnReInforceActorFormationMove += (ControllerId p1, int p2, int p3, int p4, int p5) =>
		{
			foreach (IBattleEventListener listener17 in m_listenerList)
			{
				listener17.OnReInforceActorFormationMove(p1, p2, p3, p4, p5);
			}
		};
	}

	protected void _0024dUA(List<BattleCompFormationSetupBase.PlayerAndTeam> p1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnFormationSetupStart(p1);
		}
	}

	protected void _0024DUA(BattleTeamPlayer p1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnTeamFormationSetupStart(p1);
		}
	}

	protected void _0024eUA()
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnSkipReplayEnd();
		}
	}

	protected void _0024EUA(BattleActorBase p1, Grid2D p2)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnActorFormationSetup(p1, p2);
		}
	}

	protected void _0024fUA(BattleActorBase p1, Grid2D p2)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnActorFormationMove(p1, p2);
		}
	}

	protected void _0024FUA(BattleActorBase p1, BattleActorBase p2, Grid2D p3, Grid2D p4)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnActorFormationExchangePose(p1, p2, p3, p4);
		}
	}

	protected void _0024gUA(BattleActorBase p1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnActorFormationRemove(p1);
		}
	}

	protected void _0024GUA(BattleActorFaBao p1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnFaBaoActorFormationSetup(p1);
		}
	}

	protected void _0024hUA(BattleActorFaBao p1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnFaBaoActorFormationRemove(p1);
		}
	}

	protected void _0024HUA(BattleTeamPlayer p1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnTeamFormationSetupEnd(p1);
		}
	}

	protected void _0024iUA(BattleTeamPlayer p1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnTeamCancelFormationSetup(p1);
		}
	}

	protected void _0024IUA()
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnFormationSetupEnd();
		}
	}

	protected void _0024jUA(ControllerId p1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnTeamFormationConfirmTimeOut(p1);
		}
	}

	protected void _0024JUA(ControllerId p1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnTeamFormationTimeOutGiveUp(p1);
		}
	}

	protected void _0024kUA()
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnAllPlayerGetReady();
		}
	}

	protected void _0024KUA(ControllerId p1, int p2, int p3, int p4)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnReInforceActorFormationSetup(p1, p2, p3, p4);
		}
	}

	protected void _0024lUA(ControllerId p1, int p2, int p3, int p4)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnReInforceActorFormationRemove(p1, p2, p3, p4);
		}
	}

	protected void _0024LUA(ControllerId p1, int p2, int p3, int p4, int p5)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnReInforceActorFormationMove(p1, p2, p3, p4, p5);
		}
	}

	protected void _0024mUA()
	{
		_0024sU.EventOnActorAction += (List<ActionProcess> p1) =>
		{
			foreach (IBattleEventListener listener in m_listenerList)
			{
				listener.OnActorAction(p1);
			}
		};
		BattleCompFightBase compFight = m_compFight;
		compFight.EventOnActorSwapSkill = (Action<int, SkillTypeEnum, int, int, int>)Delegate.Combine(compFight.EventOnActorSwapSkill, (Action<int, SkillTypeEnum, int, int, int>)((int p1, SkillTypeEnum p2, int p3, int p4, int p5) =>
		{
			foreach (IBattleEventListener listener2 in m_listenerList)
			{
				listener2.OnActorSwapSkill(p1, p2, p3, p4, p5);
			}
		}));
		BattleCompFightBase compFight2 = m_compFight;
		compFight2.EventOnActorSkillChange = (Action<int, SkillTypeEnum, int, bool>)Delegate.Combine(compFight2.EventOnActorSkillChange, (Action<int, SkillTypeEnum, int, bool>)((int p1, SkillTypeEnum p2, int p3, bool p4) =>
		{
			foreach (IBattleEventListener listener3 in m_listenerList)
			{
				listener3.OnActorSkillChange(p1, p2, p3, p4);
			}
		}));
		BattleCompFightBase compFight3 = m_compFight;
		compFight3.EventOnActorTakeOnJewelry = (Action<int, CharacterEquipType, int>)Delegate.Combine(compFight3.EventOnActorTakeOnJewelry, (Action<int, CharacterEquipType, int>)((int p1, CharacterEquipType p2, int p3) =>
		{
			foreach (IBattleEventListener listener4 in m_listenerList)
			{
				listener4.OnActorTakeOnJewelry(p1, p2, p3);
			}
		}));
		BattleCompFightBase compFight4 = m_compFight;
		compFight4.EventOnActorTakeDownJewelry = (Action<int, CharacterEquipType>)Delegate.Combine(compFight4.EventOnActorTakeDownJewelry, (Action<int, CharacterEquipType>)((int p1, CharacterEquipType p2) =>
		{
			foreach (IBattleEventListener listener5 in m_listenerList)
			{
				listener5.OnActorTakeDownJewelry(p1, p2);
			}
		}));
		BattleCompFightBase compFight5 = m_compFight;
		compFight5.EventOnActorWeaponSoulUpdate = (Action<int>)Delegate.Combine(compFight5.EventOnActorWeaponSoulUpdate, (Action<int>)((int p1) =>
		{
			foreach (IBattleEventListener listener6 in m_listenerList)
			{
				listener6.OnActorWeaponSoulUpdate(p1);
			}
		}));
		BattleCompFightBase compFight6 = m_compFight;
		compFight6.EventOnActorEnterBattle = (Action<BattleActorChar>)Delegate.Combine(compFight6.EventOnActorEnterBattle, (Action<BattleActorChar>)((BattleActorChar p1) =>
		{
			foreach (IBattleEventListener listener7 in m_listenerList)
			{
				listener7.OnActorEnterBattle(p1);
			}
		}));
		m_compFight.EventOnBattleStarting += (bool p1) =>
		{
			foreach (IBattleEventListener listener8 in m_listenerList)
			{
				listener8.OnBattleStart(p1);
			}
		};
		m_compFight.EventOnBattleTurnStarting += (bool p1) =>
		{
			foreach (IBattleEventListener listener9 in m_listenerList)
			{
				listener9.OnBattleTurnStarting(p1);
			}
		};
		BattleCompFightBase compFight7 = m_compFight;
		compFight7.EventOnBattleCampActionStarting = (Action<BattleCamp, bool>)Delegate.Combine(compFight7.EventOnBattleCampActionStarting, (Action<BattleCamp, bool>)((BattleCamp p1, bool p2) =>
		{
			foreach (IBattleEventListener listener10 in m_listenerList)
			{
				listener10.OnBattleCampActionStarting(p1, p2);
			}
		}));
		BattleCompFightBase compFight8 = m_compFight;
		compFight8.EventOnBattleTeamActiving = (Action<BattleTeamBase, bool>)Delegate.Combine(compFight8.EventOnBattleTeamActiving, (Action<BattleTeamBase, bool>)((BattleTeamBase p1, bool p2) =>
		{
			foreach (IBattleEventListener listener11 in m_listenerList)
			{
				listener11.OnBattleTeamActiving(p1, p2);
			}
		}));
		m_compFight.EventOnBattleTurnEnding += (bool p1) =>
		{
			foreach (IBattleEventListener listener12 in m_listenerList)
			{
				listener12.OnBattleTurnEnding(p1);
			}
		};
		BattleCompFightBase compFight9 = m_compFight;
		compFight9.EventOnTeamTurnStarting = (Action<BattleTeamBase, BattleTeamType, bool>)Delegate.Combine(compFight9.EventOnTeamTurnStarting, (Action<BattleTeamBase, BattleTeamType, bool>)((BattleTeamBase p1, BattleTeamType p2, bool p3) =>
		{
			foreach (IBattleEventListener listener13 in m_listenerList)
			{
				listener13.OnTeamTurnStarting(p1, p1._0024VHA(), p3);
			}
		}));
		BattleCompFightBase compFight10 = m_compFight;
		compFight10.EventOnTeamTurnEnding = (Action<BattleTeamBase, bool>)Delegate.Combine(compFight10.EventOnTeamTurnEnding, (Action<BattleTeamBase, bool>)((BattleTeamBase p1, bool p2) =>
		{
			foreach (IBattleEventListener listener14 in m_listenerList)
			{
				listener14.OnTeamTurnEnding(p1, p2);
			}
		}));
		m_compFight.EventOnBattleEnding += (BattleRecord p1, bool p2) =>
		{
			foreach (IBattleEventListener listener15 in m_listenerList)
			{
				listener15.OnBattleEnding(p1, p2);
			}
		};
		m_compFight.EventOnBattleEnd += (BattleRecord p1) =>
		{
			foreach (IBattleEventListener listener16 in m_listenerList)
			{
				listener16.OnBattleEnd(p1);
			}
		};
		BattleCompFightBase compFight11 = m_compFight;
		compFight11.EventOnWaitInput = (Action<BattleTeamBase>)Delegate.Combine(compFight11.EventOnWaitInput, (Action<BattleTeamBase>)((BattleTeamBase p1) =>
		{
			foreach (IBattleEventListener listener17 in m_listenerList)
			{
				listener17.OnWaitInput(p1);
			}
		}));
		BattleCompFightBase compFight12 = m_compFight;
		compFight12.EventOnTeamInputTimeOut = (Action<BattleTeamPlayer>)Delegate.Combine(compFight12.EventOnTeamInputTimeOut, (Action<BattleTeamPlayer>)((BattleTeamPlayer p1) =>
		{
			foreach (IBattleEventListener listener18 in m_listenerList)
			{
				listener18.OnTeamInputTimeOut(p1);
			}
		}));
		m_compFight.EventOnTeamTrusteeshipStatusChange = (BattleTeamPlayer p1) =>
		{
			foreach (IBattleEventListener listener19 in m_listenerList)
			{
				listener19.OnTeamTrusteeshipStatusChange(p1);
			}
		};
	}

	protected void _0024MUA(int p1, SkillTypeEnum p2, int p3, bool p4)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnActorSkillChange(p1, p2, p3, p4);
		}
	}

	protected void _0024nUA(int p1, CharacterEquipType p2, int p3)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnActorTakeOnJewelry(p1, p2, p3);
		}
	}

	protected void _0024NUA(int p1, CharacterEquipType p2)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnActorTakeDownJewelry(p1, p2);
		}
	}

	protected void _0024oUA(int p1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnActorWeaponSoulUpdate(p1);
		}
	}

	protected void _0024OUA(BattleActorChar p1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnActorEnterBattle(p1);
		}
	}

	protected void _0024pUA(int p1, SkillTypeEnum p2, int p3, int p4, int p5)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnActorSwapSkill(p1, p2, p3, p4, p5);
		}
	}

	protected void _0024PUA(bool p1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnBattleStart(p1);
		}
	}

	protected void _0024qUA(bool p1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnBattleTurnStarting(p1);
		}
	}

	protected void _0024QUA(BattleCamp p1, bool p2)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnBattleCampActionStarting(p1, p2);
		}
	}

	protected void _0024rUA(BattleTeamBase p1, bool p2)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnBattleTeamActiving(p1, p2);
		}
	}

	protected void _0024RUA(BattleTeamBase p1, BattleTeamType p2, bool p3)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnTeamTurnStarting(p1, p1._0024VHA(), p3);
		}
	}

	protected void _0024sUA(BattleTeamBase p1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnTeamTurnStarted(p1);
		}
	}

	protected void _0024SUA(BattleActorBase p1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnFireEventOnActorExtraMove(p1);
		}
	}

	protected void _0024tUA(BattleTeamBase p1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnTeamTurnTimeOut(p1);
		}
	}

	protected void _0024TUA(BattleTeamBase p1, bool p2)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnTeamTurnEnding(p1, p2);
		}
	}

	protected void _0024uUA(BattleTeamBase p1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnTeamTurnEnd(p1);
		}
	}

	protected void _0024UUA(bool p1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnBattleTurnEnding(p1);
		}
	}

	protected void _0024vUA(BattleRecord p1, bool p2)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnBattleEnding(p1, p2);
		}
	}

	protected void _0024VUA(BattleRecord p1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnBattleEnd(p1);
		}
	}

	protected void _0024wUA()
	{
		m_compReferee.EventOnControllerGiveUp += (ControllerId p1, bool p2) =>
		{
			foreach (IBattleEventListener listener in m_listenerList)
			{
				listener._0024Ygd(p1, p2);
			}
		};
		m_compReferee.EventOnBattleCampGiveUp += (BattleCamp p1, bool p2) =>
		{
			foreach (IBattleEventListener listener2 in m_listenerList)
			{
				listener2._0024zgd(p1, p2);
			}
		};
	}

	protected void _0024WUA(ControllerId p1, bool p2)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener._0024Ygd(p1, p2);
		}
	}

	protected void _0024xUA(BattleCamp p1, bool p2)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener._0024zgd(p1, p2);
		}
	}

	protected void _0024XUA()
	{
		m_compController.EventOnControllerConnectStatusUpdate += (ControllerId p1, bool p2) =>
		{
			foreach (IBattleEventListener listener in m_listenerList)
			{
				listener._0024Zgd(p1, p2);
			}
		};
	}

	protected void _0024yUA(ControllerId p1, bool p2)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener._0024Zgd(p1, p2);
		}
	}

	protected void _0024YUA()
	{
		m_compAssist.EventOnSetBattleAssist += (ControllerId p1, int p2) =>
		{
			foreach (IBattleEventListener listener in m_listenerList)
			{
				listener.OnBattleSetAssist(p1, p2);
			}
		};
	}

	protected void _0024zUA(ControllerId p1, int p2)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnBattleSetAssist(p1, p2);
		}
	}

	protected void _0024ZUA()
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
			m_compBanPick.EventOnBanPickSequenceStart += (ControllerId p1, int p2, int p3, long p4) =>
			{
				foreach (IBattleEventListener listener2 in m_listenerList)
				{
					listener2.OnBanPickSequenceStart(p1, p2, p3, p4);
				}
			};
			m_compBanPick.EventOnBanPickSequenceEnd += (ControllerId p1, int p2, List<int> p3) =>
			{
				foreach (IBattleEventListener listener3 in m_listenerList)
				{
					listener3.OnBanPickSequenceEnd(p1, p2, p3);
				}
			};
			m_compBanPick.EventOnBanPickSetupEnd += () =>
			{
				foreach (IBattleEventListener listener4 in m_listenerList)
				{
					listener4.OnBanPickSetupEnd();
				}
			};
			m_compBanPick.EventOnSetFirstActionEnd += (ControllerId p1, long p2) =>
			{
				foreach (IBattleEventListener listener5 in m_listenerList)
				{
					listener5.OnSetFirstAction(p1);
				}
			};
			m_compBanPick.EventOnUpdatePrepareTeamEnd += (ControllerId p1, List<int> p2) =>
			{
				foreach (IBattleEventListener listener6 in m_listenerList)
				{
					listener6.OnUpdatePrepareTeam(p1, p2);
				}
			};
			m_compBanPick.EventOnSetFirstActionBegin += (long p1, uint p2) =>
			{
				foreach (IBattleEventListener listener7 in m_listenerList)
				{
					listener7.OnSetFirstActionBegin(p1);
				}
			};
			m_compBanPick.EventOnUpdatePrepareTeamBegin += (long p1) =>
			{
				foreach (IBattleEventListener listener8 in m_listenerList)
				{
					listener8.OnUpdatePrepareTeamBegin(p1);
				}
			};
			m_compBanPick.EventOnPrePick += (ControllerId p1, int p2, List<int> p3) =>
			{
				foreach (IBattleEventListener listener9 in m_listenerList)
				{
					listener9.OnPrePick(p1, p2, p3);
				}
			};
		}
		if (m_owner._0024ded() is BattleCompBanPick4Replay battleCompBanPick4Replay)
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
			m_compPVPLobbyBanPick.EventOnBanPickSequenceStart += (ControllerId p1, int p2, int p3, long p4) =>
			{
				foreach (IBattleEventListener listener13 in m_listenerList)
				{
					listener13.OnBanPickSequenceStart(p1, p2, p3, p4);
				}
			};
			m_compPVPLobbyBanPick.EventOnBanPickSequenceEnd += (ControllerId p1, int p2, List<int> p3) =>
			{
				foreach (IBattleEventListener listener14 in m_listenerList)
				{
					listener14.OnBanPickSequenceEnd(p1, p2, p3);
				}
			};
			m_compPVPLobbyBanPick.EventOnBanPickSetupEnd += () =>
			{
				foreach (IBattleEventListener listener15 in m_listenerList)
				{
					listener15.OnBanPickSetupEnd();
				}
			};
			m_compPVPLobbyBanPick.EventOnSetFirstActionEnd += (ControllerId p1, long p2) =>
			{
				foreach (IBattleEventListener listener16 in m_listenerList)
				{
					listener16.OnSetFirstAction(p1);
				}
			};
			m_compPVPLobbyBanPick.EventOnSetFirstActionBegin += (long p1, uint p2) =>
			{
				foreach (IBattleEventListener listener17 in m_listenerList)
				{
					listener17.OnSetFirstActionBegin(p1);
				}
			};
			m_compPVPLobbyBanPick.EventOnPrePick += (ControllerId p1, int p2, List<int> p3) =>
			{
				foreach (IBattleEventListener listener18 in m_listenerList)
				{
					listener18.OnPrePick(p1, p2, p3);
				}
			};
		}
		if (!(m_owner._0024ded() is BattleCompPVPLobbyBanPick4Replay battleCompPVPLobbyBanPick4Replay))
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

	protected void _0024avA(ControllerId p1, int p2, List<int> p3)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnPrePick(p1, p2, p3);
		}
	}

	protected void _0024AvA()
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnBanPickSetupStart();
		}
	}

	protected void _0024bvA(ControllerId p1, int p2, int p3, long p4)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnBanPickSequenceStart(p1, p2, p3, p4);
		}
	}

	protected void _0024BvA(ControllerId p1, int p2, List<int> p3)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnBanPickSequenceEnd(p1, p2, p3);
		}
	}

	protected void _0024cvA()
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnBanPickSetupEnd();
		}
	}

	protected void _0024CvA(ControllerId p1, long p2)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnSetFirstAction(p1);
		}
	}

	protected void _0024dvA(ControllerId p1, List<int> p2)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnUpdatePrepareTeam(p1, p2);
		}
	}

	protected void _0024DvA(long p1, uint p2)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnSetFirstActionBegin(p1);
		}
	}

	protected void _0024evA(long p1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnUpdatePrepareTeamBegin(p1);
		}
	}

	protected void _0024EvA()
	{
		m_compTeamVote.EventOnStartTeamQuitVote += (ControllerId p1) =>
		{
			foreach (IBattleEventListener listener in m_listenerList)
			{
				listener.OnStartTeamQuitVote(p1);
			}
		};
		m_compTeamVote.EventOnJoinTeamQuitVote += (ControllerId p1, TeamVoteStatus p2) =>
		{
			foreach (IBattleEventListener listener2 in m_listenerList)
			{
				listener2.OnJoinTeamQuitVote(p1, p2);
			}
		};
		m_compTeamVote.EventOnNotifyTeamQuitVoteResult += (bool p1, TeamQuitVoteInfo p2) =>
		{
			foreach (IBattleEventListener listener3 in m_listenerList)
			{
				listener3.OnNotifyTeamQuitVoteResult(p1, p2);
			}
		};
	}

	protected void _0024fvA(ControllerId p1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnStartTeamQuitVote(p1);
		}
	}

	protected void _0024FvA(ControllerId p1, TeamVoteStatus p2)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnJoinTeamQuitVote(p1, p2);
		}
	}

	protected void _0024gvA(bool p1, TeamQuitVoteInfo p2)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnNotifyTeamQuitVoteResult(p1, p2);
		}
	}

	protected void _0024GvA()
	{
		if (m_compCardGroup == null)
		{
			return;
		}
		m_compCardGroup.EventOnPutCardIntoHand += (ControllerId p1, BattleSouShenCard p2) =>
		{
			foreach (IBattleEventListener listener in m_listenerList)
			{
				listener.OnPutCardIntoHand(p1, p2);
			}
		};
		m_compCardGroup.EventOnPutCardIntoCemetery += (ControllerId p1, BattleSouShenCard p2) =>
		{
			foreach (IBattleEventListener listener2 in m_listenerList)
			{
				listener2.OnPutCardIntoCemetery(p1, p2);
			}
		};
	}

	protected void _0024hvA(ControllerId p1, BattleSouShenCard p2)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnPutCardIntoHand(p1, p2);
		}
	}

	protected void _0024HvA(ControllerId p1, BattleSouShenCard p2)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnPutCardIntoCemetery(p1, p2);
		}
	}

	public void _0024VCd(IBattleEventListener p1)
	{
		if (!m_listenerList.Contains(p1))
		{
			m_listenerList.Add(p1);
		}
	}

	public void _0024wCd(IBattleEventListener p1)
	{
		m_listenerList.Remove(p1);
	}
}
