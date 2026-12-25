using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleReplay4Online : IBattleReplay, IBattleEventListener
{
	[CompilerGenerated]
	private Action<int> _0024kXA;

	private readonly List<IBattleCommand> _0024KXA = new List<IBattleCommand>();

	private HashSet<int> _0024lXA = new HashSet<int>();

	public IClientGameSessionController m_controller;

	public BattleBase m_battle;

	private int _0024LXA;

	private int _0024mXA;

	private BattleState _0024MXA;

	private bool _0024nXA;

	private ControllerId _0024NXA;

	public event Action<int> EventOnReplayEnd
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024kXA;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024kXA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024kXA;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024kXA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public bool _0024gJd()
	{
		return _0024KXA.Count == 0;
	}

	public bool _0024Fob()
	{
		return _0024KXA.Count > 0;
	}

	private void _0024GJd(Battle4CutScene p1)
	{
		p1._0024Ydd();
	}

	void IBattleEventListener.OnPreCutsceneStart(Battle4CutScene p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GJd
		this._0024GJd(p1);
	}

	private void _0024hJd()
	{
	}

	void IBattleEventListener.OnPreCutsceneEnd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hJd
		this._0024hJd();
	}

	private void _0024HJd(List<BattleCompFormationSetupBase.PlayerAndTeam> p1)
	{
	}

	void IBattleEventListener.OnFormationSetupStart(List<BattleCompFormationSetupBase.PlayerAndTeam> p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HJd
		this._0024HJd(p1);
	}

	private void _0024iJd(BattleTeamPlayer p1)
	{
		_0024LXA++;
		if (_0024LXA >= _0024gob())
		{
			_0024MXA = BattleState.InFormationSetup;
		}
	}

	void IBattleEventListener.OnTeamFormationSetupStart(BattleTeamPlayer p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $iJd
		this._0024iJd(p1);
	}

	public int _0024gob()
	{
		return m_battle._0024TWA();
	}

	public void _0024Gob()
	{
		IBattleCommand battleCommand = _0024KXA.FirstOrDefault();
		if (battleCommand == null || battleCommand._0024sId() == m_controller._0024Fkd() + 1)
		{
			_0024job();
			if (_0024MXA == BattleState.InBanPick)
			{
				_0024hob();
			}
			else if (_0024MXA == BattleState.AllPlayerReady)
			{
				_0024Hob();
			}
			else if (_0024MXA == BattleState.InFormationSetup)
			{
				_0024iob();
			}
			else if (_0024MXA == BattleState.InFight)
			{
				_0024Iob();
			}
		}
	}

	private void _0024hob()
	{
		while (_0024KXA.Count > 0)
		{
			IBattleCommand battleCommand = _0024KXA.FirstOrDefault();
			if (battleCommand != null && (battleCommand._0024rId() == BattleCommandType.BanPick || battleCommand._0024rId() == BattleCommandType.SetFirstAction || battleCommand._0024rId() == BattleCommandType.UpdatePrepareTeam))
			{
				_0024KXA.RemoveAt(0);
				m_controller._0024gkd(battleCommand);
				continue;
			}
			break;
		}
	}

	private void _0024Hob()
	{
	}

	private void _0024iob()
	{
		while (_0024KXA.Count > 0)
		{
			IBattleCommand battleCommand = _0024KXA.FirstOrDefault();
			if (battleCommand != null && (battleCommand._0024rId() == BattleCommandType.SetPlayerActorInFormation || battleCommand._0024rId() == BattleCommandType.MovePlayerActorInFormation || battleCommand._0024rId() == BattleCommandType.RemovePlayerActorInFormation || battleCommand._0024rId() == BattleCommandType.FormationConfirm || battleCommand._0024rId() == BattleCommandType.SelectSkill || battleCommand._0024rId() == BattleCommandType.SetBattleAssist || battleCommand._0024rId() == BattleCommandType.CancelFormationConfirm || battleCommand._0024rId() == BattleCommandType.CardExchangeHandCard || battleCommand._0024rId() == BattleCommandType.SetReInforceActorInFormation || battleCommand._0024rId() == BattleCommandType.RemoveReInforceActorInFormation || battleCommand._0024rId() == BattleCommandType.MoveReInforceActorInFormation))
			{
				_0024KXA.RemoveAt(0);
				m_controller._0024gkd(battleCommand);
				continue;
			}
			break;
		}
	}

	private void _0024Iob()
	{
		if (_0024KXA.Count > 0)
		{
			IBattleCommand battleCommand = _0024KXA.FirstOrDefault();
			if (battleCommand._0024rId() == BattleCommandType.SetTrusteeship || battleCommand._0024rId() == BattleCommandType.StartTeamQuitVote || battleCommand._0024rId() == BattleCommandType.JoinTeamQuitVote)
			{
				_0024KXA.RemoveAt(0);
				m_controller._0024gkd(battleCommand);
			}
		}
		if (!_0024nXA || _0024KXA.Count <= 0 || m_battle._0024RWA() || m_battle._0024wEd())
		{
			return;
		}
		IBattleCommand battleCommand2 = _0024KXA.FirstOrDefault();
		if (battleCommand2 == null || battleCommand2._0024QId() != _0024NXA)
		{
			return;
		}
		bool flag = false;
		int num = 0;
		if (battleCommand2._0024rId() == BattleCommandType.CastSkill || battleCommand2._0024rId() == BattleCommandType.Wait)
		{
			if (battleCommand2._0024RId() is RawBattleCommandActorWait rawBattleCommandActorWait)
			{
				num = rawBattleCommandActorWait.FightStep;
				DebugUtility._0024VDb("BattleReplay4Online waitCommand fightStep:{0}, battle step:{1}", num, m_battle._0024Jad());
				if (num != m_battle._0024Jad())
				{
					return;
				}
			}
			if (battleCommand2._0024RId() is RawBattleCommandActorCastSkill rawBattleCommandActorCastSkill)
			{
				num = rawBattleCommandActorCastSkill.FightStep;
				DebugUtility._0024VDb("BattleReplay4Online castSkillCommand fightStep:{0}, battle step:{1}", num, m_battle._0024Jad());
				if (num != m_battle._0024Jad())
				{
					return;
				}
			}
			flag = true;
		}
		else if (battleCommand2._0024rId() == BattleCommandType.CardPlayCard)
		{
			if (battleCommand2._0024RId() is RawBattleCommandCardPlayCard rawBattleCommandCardPlayCard)
			{
				num = rawBattleCommandCardPlayCard.FightStep;
				DebugUtility._0024VDb("BattleReplay4Online playCardCommand fightStep:{0}, battle step:{1}", num, m_battle._0024Jad());
				if (num != m_battle._0024Jad())
				{
					return;
				}
			}
			flag = true;
		}
		else if (battleCommand2._0024rId() == BattleCommandType.CardCastMonsterRefinerSpell)
		{
			if (battleCommand2._0024RId() is RawBattleCommandCardCastMonsterRefinerSpell rawBattleCommandCardCastMonsterRefinerSpell)
			{
				num = rawBattleCommandCardCastMonsterRefinerSpell.FightStep;
				DebugUtility._0024VDb("BattleReplay4Online monsterRefinerSpellCommand fightStep:{0}, battle step:{1}", num, m_battle._0024Jad());
				if (num != m_battle._0024Jad())
				{
					return;
				}
			}
			flag = true;
		}
		else if (battleCommand2._0024rId() == BattleCommandType.CardEndTurn)
		{
			if (battleCommand2._0024RId() is RawBattleCommandCardEndTurn rawBattleCommandCardEndTurn)
			{
				num = rawBattleCommandCardEndTurn.FightStep;
				DebugUtility._0024VDb("BattleReplay4Online endTurnCommand fightStep:{0}, battle step:{1}", num, m_battle._0024Jad());
				if (num != m_battle._0024Jad())
				{
					return;
				}
			}
			flag = true;
		}
		else if (battleCommand2._0024rId() == BattleCommandType.GMCmd)
		{
			if (battleCommand2._0024RId() is RawBattleCommandGMCmd rawBattleCommandGMCmd)
			{
				num = rawBattleCommandGMCmd.FightStep;
				DebugUtility._0024VDb("BattleReplay4Online GMCmd fightStep:{0}, battle step:{1}", num, m_battle._0024Jad());
				if (num != m_battle._0024Jad())
				{
					return;
				}
			}
			flag = true;
		}
		if (flag)
		{
			_0024KXA.RemoveAt(0);
			m_controller._0024gkd(battleCommand2);
			_0024nXA = false;
			DebugUtility._0024VDb("BattleReplay4Online fightStep:{0} stepNum:{1}, cmdType:{2}", num, battleCommand2._0024sId(), battleCommand2._0024rId());
			_0024NXA = ControllerId.ControllerId_None;
		}
	}

	private void _0024job()
	{
		while (_0024KXA.Count > 0)
		{
			IBattleCommand battleCommand = _0024KXA.FirstOrDefault();
			if (battleCommand != null && (battleCommand._0024rId() == BattleCommandType.ConnectStatusUpdate || battleCommand._0024rId() == BattleCommandType.GiveUp || battleCommand._0024rId() == BattleCommandType.GetReady))
			{
				_0024KXA.RemoveAt(0);
				m_controller._0024gkd(battleCommand);
				continue;
			}
			break;
		}
	}

	private void _0024IJd(BattleActorBase p1, Grid2D p2)
	{
	}

	void IBattleEventListener.OnActorFormationSetup(BattleActorBase p1, Grid2D p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IJd
		this._0024IJd(p1, p2);
	}

	private void _0024jJd(BattleActorBase p1, Grid2D p2)
	{
	}

	void IBattleEventListener.OnActorFormationMove(BattleActorBase p1, Grid2D p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jJd
		this._0024jJd(p1, p2);
	}

	private void _0024JJd(BattleActorBase p1, BattleActorBase p2, Grid2D p3, Grid2D p4)
	{
	}

	void IBattleEventListener.OnActorFormationExchangePose(BattleActorBase p1, BattleActorBase p2, Grid2D p3, Grid2D p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JJd
		this._0024JJd(p1, p2, p3, p4);
	}

	private void _0024kJd(BattleActorBase p1)
	{
	}

	void IBattleEventListener.OnActorFormationRemove(BattleActorBase p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kJd
		this._0024kJd(p1);
	}

	public void OnFaBaoActorFormationSetup(BattleActorFaBao p1)
	{
	}

	public void OnFaBaoActorFormationRemove(BattleActorFaBao p1)
	{
	}

	public void OnReInforceActorFormationSetup(ControllerId p1, int p2, int p3, int p4)
	{
	}

	public void OnReInforceActorFormationRemove(ControllerId p1, int p2, int p3, int p4)
	{
	}

	public void OnReInforceActorFormationMove(ControllerId p1, int p2, int p3, int p4, int p5)
	{
	}

	private void _0024KJd(int p1, SkillTypeEnum p2, int p3, bool p4)
	{
	}

	void IBattleEventListener.OnActorSkillChange(int p1, SkillTypeEnum p2, int p3, bool p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KJd
		this._0024KJd(p1, p2, p3, p4);
	}

	private void _0024lJd(int p1, CharacterEquipType p2, int p3)
	{
	}

	void IBattleEventListener.OnActorTakeOnJewelry(int p1, CharacterEquipType p2, int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lJd
		this._0024lJd(p1, p2, p3);
	}

	private void _0024LJd(int p1, CharacterEquipType p2)
	{
	}

	void IBattleEventListener.OnActorTakeDownJewelry(int p1, CharacterEquipType p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LJd
		this._0024LJd(p1, p2);
	}

	private void _0024mJd(int p1)
	{
	}

	void IBattleEventListener.OnActorWeaponSoulUpdate(int p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mJd
		this._0024mJd(p1);
	}

	public void OnActorEnterBattle(BattleActorChar p1)
	{
	}

	public void OnActorSwapSkill(int p1, SkillTypeEnum p2, int p3, int p4, int p5)
	{
	}

	private void _0024MJd(BattleTeamPlayer p1)
	{
		_0024mXA++;
		if (_0024mXA >= _0024gob())
		{
			_0024MXA = BattleState.InFight;
		}
	}

	void IBattleEventListener.OnTeamFormationSetupEnd(BattleTeamPlayer p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MJd
		this._0024MJd(p1);
	}

	public void OnTeamCancelFormationSetup(BattleTeamPlayer p1)
	{
		_0024mXA--;
		if (_0024mXA < _0024gob())
		{
			_0024MXA = BattleState.InFormationSetup;
		}
	}

	public void OnTeamFormationConfirmTimeOut(ControllerId p1)
	{
	}

	public void OnTeamFormationTimeOutGiveUp(ControllerId p1)
	{
	}

	private void _0024nJd()
	{
	}

	void IBattleEventListener.OnFormationSetupEnd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nJd
		this._0024nJd();
	}

	public void OnAllPlayerGetReady()
	{
	}

	private void _0024NJd(bool p1)
	{
	}

	void IBattleEventListener.OnBattleStart(bool p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NJd
		this._0024NJd(p1);
	}

	private void _0024oJd(bool p1)
	{
	}

	void IBattleEventListener.OnBattleTurnStarting(bool p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $oJd
		this._0024oJd(p1);
	}

	private void _0024OJd(BattleCamp p1, bool p2)
	{
	}

	void IBattleEventListener.OnBattleCampActionStarting(BattleCamp p1, bool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $OJd
		this._0024OJd(p1, p2);
	}

	private void _0024pJd(BattleTeamBase p1, bool p2)
	{
	}

	void IBattleEventListener.OnBattleTeamActiving(BattleTeamBase p1, bool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pJd
		this._0024pJd(p1, p2);
	}

	private void _0024PJd(BattleTeamBase p1, BattleTeamType p2, bool p3)
	{
	}

	void IBattleEventListener.OnTeamTurnStarting(BattleTeamBase p1, BattleTeamType p2, bool p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $PJd
		this._0024PJd(p1, p2, p3);
	}

	private void _0024qJd(BattleTeamBase p1)
	{
	}

	void IBattleEventListener.OnTeamTurnStarted(BattleTeamBase p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qJd
		this._0024qJd(p1);
	}

	private void _0024QJd(BattleActorBase p1)
	{
	}

	void IBattleEventListener.OnFireEventOnActorExtraMove(BattleActorBase p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $QJd
		this._0024QJd(p1);
	}

	private void _0024rJd(bool p1)
	{
	}

	void IBattleEventListener.OnBattleTurnEnding(bool p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rJd
		this._0024rJd(p1);
	}

	private void _0024RJd(BattleTeamBase p1)
	{
	}

	void IBattleEventListener.OnTeamTurnTimeOut(BattleTeamBase p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $RJd
		this._0024RJd(p1);
	}

	private void _0024sJd(BattleTeamBase p1)
	{
	}

	void IBattleEventListener.OnTeamTurnEnd(BattleTeamBase p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sJd
		this._0024sJd(p1);
	}

	private void _0024SJd(BattleTeamBase p1, bool p2)
	{
	}

	void IBattleEventListener.OnTeamTurnEnding(BattleTeamBase p1, bool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $SJd
		this._0024SJd(p1, p2);
	}

	private void _0024tJd(List<ActionProcess> p1)
	{
	}

	void IBattleEventListener.OnActorAction(List<ActionProcess> p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $tJd
		this._0024tJd(p1);
	}

	private void _0024TJd(BattleTeamBase p1)
	{
		_0024NXA = p1._0024CiA();
		_0024nXA = true;
		DebugUtility._0024VDb("BattleReplay4Online OnWaitInput controllerId:{0}", p1._0024CiA());
	}

	void IBattleEventListener.OnWaitInput(BattleTeamBase p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $TJd
		this._0024TJd(p1);
	}

	public void OnTeamInputTimeOut(BattleTeamPlayer p1)
	{
	}

	private void _0024uJd(BattleTeamPlayer p1)
	{
	}

	void IBattleEventListener.OnTeamTrusteeshipStatusChange(BattleTeamPlayer p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $uJd
		this._0024uJd(p1);
	}

	private void _0024UJd(int p1, int p2)
	{
	}

	void IBattleEventListener.OnBattleCtxParamChange(int p1, int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $UJd
		this._0024UJd(p1, p2);
	}

	private void _0024vJd(BattleRecord p1, bool p2)
	{
	}

	void IBattleEventListener.OnBattleEnding(BattleRecord p1, bool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $vJd
		this._0024vJd(p1, p2);
	}

	private void _0024VJd(BattleRecord p1)
	{
	}

	void IBattleEventListener.OnBattleEnd(BattleRecord p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $VJd
		this._0024VJd(p1);
	}

	private void _0024wJd(Battle4CutScene p1)
	{
		p1._0024Ydd();
	}

	void IBattleEventListener.OnPostCutsceneStart(Battle4CutScene p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wJd
		this._0024wJd(p1);
	}

	private void _0024WJd()
	{
	}

	void IBattleEventListener.OnPostCutsceneEnd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $WJd
		this._0024WJd();
	}

	private void _0024xJd(BattleRecord p1)
	{
	}

	void IBattleEventListener.OnBattleFinalize(BattleRecord p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xJd
		this._0024xJd(p1);
	}

	private void _0024XJd()
	{
	}

	void IBattleEventListener.OnBattleRebuildBegin()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XJd
		this._0024XJd();
	}

	private void _0024yJd()
	{
		if (_0024kXA != null)
		{
			_0024kXA(0);
		}
	}

	void IBattleEventListener.OnBattleRebuildEnd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yJd
		this._0024yJd();
	}

	private void _0024YJd()
	{
		if (_0024kXA != null)
		{
			_0024kXA(1);
		}
	}

	void IBattleEventListener.OnBattleRebuildFail()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $YJd
		this._0024YJd();
	}

	private void _0024zJd(ControllerId p1, bool p2)
	{
	}

	void IBattleEventListener._0024Ygd(ControllerId p1, bool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $zJd
		this._0024zJd(p1, p2);
	}

	private void _0024ZJd(BattleCamp p1, bool p2)
	{
	}

	void IBattleEventListener._0024zgd(BattleCamp p1, bool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ZJd
		this._0024ZJd(p1, p2);
	}

	private void _0024akd(ControllerId p1, bool p2)
	{
	}

	void IBattleEventListener._0024Zgd(ControllerId p1, bool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $akd
		this._0024akd(p1, p2);
	}

	public void OnBattleSetAssist(ControllerId p1, int p2)
	{
	}

	public void OnBanPickSetupStart()
	{
		_0024MXA = BattleState.InBanPick;
	}

	public void OnBanPickSequenceStart(ControllerId p1, int p2, int p3, long p4)
	{
	}

	public void OnBanPickSequenceEnd(ControllerId p1, int p2, List<int> p3)
	{
	}

	public void OnBanPickSetupEnd()
	{
	}

	public void OnPrePick(ControllerId p1, int p2, List<int> p3)
	{
	}

	public void OnSetFirstAction(ControllerId p1)
	{
	}

	public void OnUpdatePrepareTeam(ControllerId p1, List<int> p2)
	{
	}

	public void OnSetFirstActionBegin(long p1)
	{
	}

	public void OnUpdatePrepareTeamBegin(long p1)
	{
	}

	public void OnStartTeamQuitVote(ControllerId p1)
	{
		DebugUtility._0024VDb("BattleReplay4Online OnStartTeamQuitVote controllerId:{0}", p1);
	}

	public void OnJoinTeamQuitVote(ControllerId p1, TeamVoteStatus p2)
	{
		DebugUtility._0024VDb("BattleReplay4Online OnJoinTeamQuitVote controllerId:{0} status:{1}", p1, p2);
	}

	public void OnNotifyTeamQuitVoteResult(bool p1, TeamQuitVoteInfo p2)
	{
		DebugUtility._0024VDb("BattleReplay4Online OnNotifyTeamQuitVoteResult isQuit:{0}", p1);
	}

	public void OnSkipReplayEnd()
	{
	}

	public void OnPutCardIntoHand(ControllerId p1, BattleSouShenCard p2)
	{
	}

	public void OnPutCardIntoCemetery(ControllerId p1, BattleSouShenCard p2)
	{
	}

	public void OnPopSelectBuf(int p1, List<int> p2)
	{
	}

	public void _0024Job(IBattleCommand p1)
	{
		if (!_0024lXA.Contains(p1._0024sId()))
		{
			DebugUtility._0024VDb("AddPendingCommand BattleCommandCommitNtf stepNum:{0} battleCommand:{1} isAnyProcessInPlaying:{2}", p1._0024sId(), p1._0024RId(), m_battle._0024zWA());
			_0024KXA.Add(p1);
			_0024KXA.Sort((IBattleCommand battleCommand, IBattleCommand battleCommand2) => battleCommand._0024sId() - battleCommand2._0024sId());
			_0024lXA.Add(p1._0024sId());
		}
	}

	public bool _0024kob(BattleCommandType p1, ControllerId p2)
	{
		foreach (IBattleCommand item in _0024KXA)
		{
			if (item._0024rId() == p1 && item._0024QId() == p2)
			{
				return true;
			}
		}
		return false;
	}

	public IEnumerable<IBattleCommand> _0024Kob()
	{
		return _0024KXA;
	}
}
