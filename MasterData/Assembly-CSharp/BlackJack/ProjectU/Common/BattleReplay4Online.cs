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
	private Action<int> _0024OxA;

	private readonly List<IBattleCommand> _0024pxA = new List<IBattleCommand>();

	private HashSet<int> _0024PxA = new HashSet<int>();

	public IClientGameSessionController m_controller;

	public BattleBase m_battle;

	private int _0024qxA;

	private int _0024QxA;

	private BattleState _0024rxA;

	private bool _0024RxA;

	private ControllerId _0024sxA;

	public event Action<int> EventOnReplayEnd
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024OxA;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024OxA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024OxA;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024OxA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public bool _0024eId()
	{
		return _0024pxA.Count == 0;
	}

	public bool _0024Znb()
	{
		return _0024pxA.Count > 0;
	}

	private void _0024EId(Battle4CutScene _1)
	{
		_1._0024Wcd();
	}

	void IBattleEventListener.OnPreCutsceneStart(Battle4CutScene _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $EId
		this._0024EId(_1);
	}

	private void _0024fId()
	{
	}

	void IBattleEventListener.OnPreCutsceneEnd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fId
		this._0024fId();
	}

	private void _0024FId(List<BattleCompFormationSetupBase.PlayerAndTeam> _1)
	{
	}

	void IBattleEventListener.OnFormationSetupStart(List<BattleCompFormationSetupBase.PlayerAndTeam> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FId
		this._0024FId(_1);
	}

	private void _0024gId(BattleTeamPlayer _1)
	{
		_0024qxA++;
		if (_0024qxA >= _0024aNb())
		{
			_0024rxA = BattleState.InFormationSetup;
		}
	}

	void IBattleEventListener.OnTeamFormationSetupStart(BattleTeamPlayer _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gId
		this._0024gId(_1);
	}

	public int _0024aNb()
	{
		return m_battle._0024ZwA();
	}

	public void _0024ANb()
	{
		IBattleCommand battleCommand = _0024pxA.FirstOrDefault();
		if (battleCommand == null || battleCommand._0024qHd() == m_controller._0024Djd() + 1)
		{
			_0024dNb();
			if (_0024rxA == BattleState.InBanPick)
			{
				_0024bNb();
			}
			else if (_0024rxA == BattleState.AllPlayerReady)
			{
				_0024BNb();
			}
			else if (_0024rxA == BattleState.InFormationSetup)
			{
				_0024cNb();
			}
			else if (_0024rxA == BattleState.InFight)
			{
				_0024CNb();
			}
		}
	}

	private void _0024bNb()
	{
		while (_0024pxA.Count > 0)
		{
			IBattleCommand battleCommand = _0024pxA.FirstOrDefault();
			if (battleCommand != null && (battleCommand._0024pHd() == BattleCommandType.BanPick || battleCommand._0024pHd() == BattleCommandType.SetFirstAction || battleCommand._0024pHd() == BattleCommandType.UpdatePrepareTeam))
			{
				_0024pxA.RemoveAt(0);
				m_controller._0024ejd(battleCommand);
				continue;
			}
			break;
		}
	}

	private void _0024BNb()
	{
	}

	private void _0024cNb()
	{
		while (_0024pxA.Count > 0)
		{
			IBattleCommand battleCommand = _0024pxA.FirstOrDefault();
			if (battleCommand != null && (battleCommand._0024pHd() == BattleCommandType.SetPlayerActorInFormation || battleCommand._0024pHd() == BattleCommandType.MovePlayerActorInFormation || battleCommand._0024pHd() == BattleCommandType.RemovePlayerActorInFormation || battleCommand._0024pHd() == BattleCommandType.FormationConfirm || battleCommand._0024pHd() == BattleCommandType.SelectSkill || battleCommand._0024pHd() == BattleCommandType.SetBattleAssist || battleCommand._0024pHd() == BattleCommandType.CancelFormationConfirm || battleCommand._0024pHd() == BattleCommandType.CardExchangeHandCard || battleCommand._0024pHd() == BattleCommandType.SetReInforceActorInFormation || battleCommand._0024pHd() == BattleCommandType.RemoveReInforceActorInFormation || battleCommand._0024pHd() == BattleCommandType.MoveReInforceActorInFormation))
			{
				_0024pxA.RemoveAt(0);
				m_controller._0024ejd(battleCommand);
				continue;
			}
			break;
		}
	}

	private void _0024CNb()
	{
		if (_0024pxA.Count > 0)
		{
			IBattleCommand battleCommand = _0024pxA.FirstOrDefault();
			if (battleCommand._0024pHd() == BattleCommandType.SetTrusteeship || battleCommand._0024pHd() == BattleCommandType.StartTeamQuitVote || battleCommand._0024pHd() == BattleCommandType.JoinTeamQuitVote)
			{
				_0024pxA.RemoveAt(0);
				m_controller._0024ejd(battleCommand);
			}
		}
		if (!_0024RxA || _0024pxA.Count <= 0 || m_battle._0024XwA() || m_battle._0024uDd())
		{
			return;
		}
		IBattleCommand battleCommand2 = _0024pxA.FirstOrDefault();
		if (battleCommand2 == null || battleCommand2._0024OHd() != _0024sxA)
		{
			return;
		}
		bool flag = false;
		int num = 0;
		if (battleCommand2._0024pHd() == BattleCommandType.CastSkill || battleCommand2._0024pHd() == BattleCommandType.Wait)
		{
			if (battleCommand2._0024PHd() is RawBattleCommandActorWait rawBattleCommandActorWait)
			{
				num = rawBattleCommandActorWait.FightStep;
				DebugUtility._0024qdb("BattleReplay4Online waitCommand fightStep:{0}, battle step:{1}", num, m_battle._0024IzC());
				if (num != m_battle._0024IzC())
				{
					return;
				}
			}
			if (battleCommand2._0024PHd() is RawBattleCommandActorCastSkill rawBattleCommandActorCastSkill)
			{
				num = rawBattleCommandActorCastSkill.FightStep;
				DebugUtility._0024qdb("BattleReplay4Online castSkillCommand fightStep:{0}, battle step:{1}", num, m_battle._0024IzC());
				if (num != m_battle._0024IzC())
				{
					return;
				}
			}
			flag = true;
		}
		else if (battleCommand2._0024pHd() == BattleCommandType.CardPlayCard)
		{
			if (battleCommand2._0024PHd() is RawBattleCommandCardPlayCard rawBattleCommandCardPlayCard)
			{
				num = rawBattleCommandCardPlayCard.FightStep;
				DebugUtility._0024qdb("BattleReplay4Online playCardCommand fightStep:{0}, battle step:{1}", num, m_battle._0024IzC());
				if (num != m_battle._0024IzC())
				{
					return;
				}
			}
			flag = true;
		}
		else if (battleCommand2._0024pHd() == BattleCommandType.CardCastMonsterRefinerSpell)
		{
			if (battleCommand2._0024PHd() is RawBattleCommandCardCastMonsterRefinerSpell rawBattleCommandCardCastMonsterRefinerSpell)
			{
				num = rawBattleCommandCardCastMonsterRefinerSpell.FightStep;
				DebugUtility._0024qdb("BattleReplay4Online monsterRefinerSpellCommand fightStep:{0}, battle step:{1}", num, m_battle._0024IzC());
				if (num != m_battle._0024IzC())
				{
					return;
				}
			}
			flag = true;
		}
		else if (battleCommand2._0024pHd() == BattleCommandType.CardEndTurn)
		{
			if (battleCommand2._0024PHd() is RawBattleCommandCardEndTurn rawBattleCommandCardEndTurn)
			{
				num = rawBattleCommandCardEndTurn.FightStep;
				DebugUtility._0024qdb("BattleReplay4Online endTurnCommand fightStep:{0}, battle step:{1}", num, m_battle._0024IzC());
				if (num != m_battle._0024IzC())
				{
					return;
				}
			}
			flag = true;
		}
		else if (battleCommand2._0024pHd() == BattleCommandType.GMCmd)
		{
			if (battleCommand2._0024PHd() is RawBattleCommandGMCmd rawBattleCommandGMCmd)
			{
				num = rawBattleCommandGMCmd.FightStep;
				DebugUtility._0024qdb("BattleReplay4Online GMCmd fightStep:{0}, battle step:{1}", num, m_battle._0024IzC());
				if (num != m_battle._0024IzC())
				{
					return;
				}
			}
			flag = true;
		}
		if (flag)
		{
			_0024pxA.RemoveAt(0);
			m_controller._0024ejd(battleCommand2);
			_0024RxA = false;
			DebugUtility._0024qdb("BattleReplay4Online fightStep:{0} stepNum:{1}, cmdType:{2}", num, battleCommand2._0024qHd(), battleCommand2._0024pHd());
			_0024sxA = ControllerId.ControllerId_None;
		}
	}

	private void _0024dNb()
	{
		while (_0024pxA.Count > 0)
		{
			IBattleCommand battleCommand = _0024pxA.FirstOrDefault();
			if (battleCommand != null && (battleCommand._0024pHd() == BattleCommandType.ConnectStatusUpdate || battleCommand._0024pHd() == BattleCommandType.GiveUp || battleCommand._0024pHd() == BattleCommandType.GetReady))
			{
				_0024pxA.RemoveAt(0);
				m_controller._0024ejd(battleCommand);
				continue;
			}
			break;
		}
	}

	private void _0024GId(BattleActorBase _1, Grid2D _1)
	{
	}

	void IBattleEventListener.OnActorFormationSetup(BattleActorBase _1, Grid2D _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GId
		this._0024GId(_1, _1);
	}

	private void _0024hId(BattleActorBase _1, Grid2D _1)
	{
	}

	void IBattleEventListener.OnActorFormationMove(BattleActorBase _1, Grid2D _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hId
		this._0024hId(_1, _1);
	}

	private void _0024HId(BattleActorBase _1, BattleActorBase _1, Grid2D _1, Grid2D _1)
	{
	}

	void IBattleEventListener.OnActorFormationExchangePose(BattleActorBase _1, BattleActorBase _1, Grid2D _1, Grid2D _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HId
		this._0024HId(_1, _1, _1, _1);
	}

	private void _0024iId(BattleActorBase _1)
	{
	}

	void IBattleEventListener.OnActorFormationRemove(BattleActorBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $iId
		this._0024iId(_1);
	}

	public void OnFaBaoActorFormationSetup(BattleActorFaBao _1)
	{
	}

	public void OnFaBaoActorFormationRemove(BattleActorFaBao _1)
	{
	}

	public void OnReInforceActorFormationSetup(ControllerId _1, int _1, int _1, int _1)
	{
	}

	public void OnReInforceActorFormationRemove(ControllerId _1, int _1, int _1, int _1)
	{
	}

	public void OnReInforceActorFormationMove(ControllerId _1, int _1, int _1, int _1, int _1)
	{
	}

	private void _0024IId(int _1, SkillTypeEnum _1, int _1, bool _1)
	{
	}

	void IBattleEventListener.OnActorSkillChange(int _1, SkillTypeEnum _1, int _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IId
		this._0024IId(_1, _1, _1, _1);
	}

	private void _0024jId(int _1, CharacterEquipType _1, int _1)
	{
	}

	void IBattleEventListener.OnActorTakeOnJewelry(int _1, CharacterEquipType _1, int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jId
		this._0024jId(_1, _1, _1);
	}

	private void _0024JId(int _1, CharacterEquipType _1)
	{
	}

	void IBattleEventListener.OnActorTakeDownJewelry(int _1, CharacterEquipType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JId
		this._0024JId(_1, _1);
	}

	private void _0024kId(int _1)
	{
	}

	void IBattleEventListener.OnActorWeaponSoulUpdate(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kId
		this._0024kId(_1);
	}

	public void OnActorEnterBattle(BattleActorChar _1)
	{
	}

	public void OnActorSwapSkill(int _1, SkillTypeEnum _1, int _1, int _1, int _1)
	{
	}

	private void _0024KId(BattleTeamPlayer _1)
	{
		_0024QxA++;
		if (_0024QxA >= _0024aNb())
		{
			_0024rxA = BattleState.InFight;
		}
	}

	void IBattleEventListener.OnTeamFormationSetupEnd(BattleTeamPlayer _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KId
		this._0024KId(_1);
	}

	public void OnTeamCancelFormationSetup(BattleTeamPlayer _1)
	{
		_0024QxA--;
		if (_0024QxA < _0024aNb())
		{
			_0024rxA = BattleState.InFormationSetup;
		}
	}

	public void OnTeamFormationConfirmTimeOut(ControllerId _1)
	{
	}

	public void OnTeamFormationTimeOutGiveUp(ControllerId _1)
	{
	}

	private void _0024lId()
	{
	}

	void IBattleEventListener.OnFormationSetupEnd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lId
		this._0024lId();
	}

	public void OnAllPlayerGetReady()
	{
	}

	private void _0024LId(bool _1)
	{
	}

	void IBattleEventListener.OnBattleStart(bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LId
		this._0024LId(_1);
	}

	private void _0024mId(bool _1)
	{
	}

	void IBattleEventListener.OnBattleTurnStarting(bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mId
		this._0024mId(_1);
	}

	private void _0024MId(BattleCamp _1, bool _1)
	{
	}

	void IBattleEventListener.OnBattleCampActionStarting(BattleCamp _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MId
		this._0024MId(_1, _1);
	}

	private void _0024nId(BattleTeamBase _1, bool _1)
	{
	}

	void IBattleEventListener.OnBattleTeamActiving(BattleTeamBase _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nId
		this._0024nId(_1, _1);
	}

	private void _0024NId(BattleTeamBase _1, BattleTeamType _1, bool _1)
	{
	}

	void IBattleEventListener.OnTeamTurnStarting(BattleTeamBase _1, BattleTeamType _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NId
		this._0024NId(_1, _1, _1);
	}

	private void _0024oId(BattleTeamBase _1)
	{
	}

	void IBattleEventListener.OnTeamTurnStarted(BattleTeamBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $oId
		this._0024oId(_1);
	}

	private void _0024OId(BattleActorBase _1)
	{
	}

	void IBattleEventListener.OnFireEventOnActorExtraMove(BattleActorBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $OId
		this._0024OId(_1);
	}

	private void _0024pId(bool _1)
	{
	}

	void IBattleEventListener.OnBattleTurnEnding(bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pId
		this._0024pId(_1);
	}

	private void _0024PId(BattleTeamBase _1)
	{
	}

	void IBattleEventListener.OnTeamTurnTimeOut(BattleTeamBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $PId
		this._0024PId(_1);
	}

	private void _0024qId(BattleTeamBase _1)
	{
	}

	void IBattleEventListener.OnTeamTurnEnd(BattleTeamBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qId
		this._0024qId(_1);
	}

	private void _0024QId(BattleTeamBase _1, bool _1)
	{
	}

	void IBattleEventListener.OnTeamTurnEnding(BattleTeamBase _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $QId
		this._0024QId(_1, _1);
	}

	private void _0024rId(List<ActionProcess> _1)
	{
	}

	void IBattleEventListener.OnActorAction(List<ActionProcess> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rId
		this._0024rId(_1);
	}

	private void _0024RId(BattleTeamBase _1)
	{
		_0024sxA = _1._0024oHA();
		_0024RxA = true;
		DebugUtility._0024qdb("BattleReplay4Online OnWaitInput controllerId:{0}", _1._0024oHA());
	}

	void IBattleEventListener.OnWaitInput(BattleTeamBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $RId
		this._0024RId(_1);
	}

	public void OnTeamInputTimeOut(BattleTeamPlayer _1)
	{
	}

	private void _0024sId(BattleTeamPlayer _1)
	{
	}

	void IBattleEventListener.OnTeamTrusteeshipStatusChange(BattleTeamPlayer _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sId
		this._0024sId(_1);
	}

	private void _0024SId(int _1, int _1)
	{
	}

	void IBattleEventListener.OnBattleCtxParamChange(int _1, int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $SId
		this._0024SId(_1, _1);
	}

	private void _0024tId(BattleRecord _1, bool _1)
	{
	}

	void IBattleEventListener.OnBattleEnding(BattleRecord _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $tId
		this._0024tId(_1, _1);
	}

	private void _0024TId(BattleRecord _1)
	{
	}

	void IBattleEventListener.OnBattleEnd(BattleRecord _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $TId
		this._0024TId(_1);
	}

	private void _0024uId(Battle4CutScene _1)
	{
		_1._0024Wcd();
	}

	void IBattleEventListener.OnPostCutsceneStart(Battle4CutScene _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $uId
		this._0024uId(_1);
	}

	private void _0024UId()
	{
	}

	void IBattleEventListener.OnPostCutsceneEnd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $UId
		this._0024UId();
	}

	private void _0024vId(BattleRecord _1)
	{
	}

	void IBattleEventListener.OnBattleFinalize(BattleRecord _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $vId
		this._0024vId(_1);
	}

	private void _0024VId()
	{
	}

	void IBattleEventListener.OnBattleRebuildBegin()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $VId
		this._0024VId();
	}

	private void _0024wId()
	{
		if (_0024OxA != null)
		{
			_0024OxA(0);
		}
	}

	void IBattleEventListener.OnBattleRebuildEnd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wId
		this._0024wId();
	}

	private void _0024WId()
	{
		if (_0024OxA != null)
		{
			_0024OxA(1);
		}
	}

	void IBattleEventListener.OnBattleRebuildFail()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $WId
		this._0024WId();
	}

	private void _0024xId(ControllerId _1, bool _1)
	{
	}

	void IBattleEventListener._0024Wfd(ControllerId _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xId
		this._0024xId(_1, _1);
	}

	private void _0024XId(BattleCamp _1, bool _1)
	{
	}

	void IBattleEventListener._0024xfd(BattleCamp _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XId
		this._0024XId(_1, _1);
	}

	private void _0024yId(ControllerId _1, bool _1)
	{
	}

	void IBattleEventListener._0024Xfd(ControllerId _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yId
		this._0024yId(_1, _1);
	}

	public void OnBattleSetAssist(ControllerId _1, int _1)
	{
	}

	public void OnBanPickSetupStart()
	{
		_0024rxA = BattleState.InBanPick;
	}

	public void OnBanPickSequenceStart(ControllerId _1, int _1, int _1, long _1)
	{
	}

	public void OnBanPickSequenceEnd(ControllerId _1, int _1, List<int> _1)
	{
	}

	public void OnBanPickSetupEnd()
	{
	}

	public void OnPrePick(ControllerId _1, int _1, List<int> _1)
	{
	}

	public void OnSetFirstAction(ControllerId _1)
	{
	}

	public void OnUpdatePrepareTeam(ControllerId _1, List<int> _1)
	{
	}

	public void OnSetFirstActionBegin(long _1)
	{
	}

	public void OnUpdatePrepareTeamBegin(long _1)
	{
	}

	public void OnStartTeamQuitVote(ControllerId _1)
	{
		DebugUtility._0024qdb("BattleReplay4Online OnStartTeamQuitVote controllerId:{0}", _1);
	}

	public void OnJoinTeamQuitVote(ControllerId _1, TeamVoteStatus _1)
	{
		DebugUtility._0024qdb("BattleReplay4Online OnJoinTeamQuitVote controllerId:{0} status:{1}", _1, _1);
	}

	public void OnNotifyTeamQuitVoteResult(bool _1, TeamQuitVoteInfo _1)
	{
		DebugUtility._0024qdb("BattleReplay4Online OnNotifyTeamQuitVoteResult isQuit:{0}", _1);
	}

	public void OnSkipReplayEnd()
	{
	}

	public void OnPutCardIntoHand(ControllerId _1, BattleSouShenCard _1)
	{
	}

	public void OnPutCardIntoCemetery(ControllerId _1, BattleSouShenCard _1)
	{
	}

	public void OnPopSelectBuf(int _1, List<int> _1)
	{
	}

	public void _0024DNb(IBattleCommand _1)
	{
		if (!_0024PxA.Contains(_1._0024qHd()))
		{
			DebugUtility._0024qdb("AddPendingCommand BattleCommandCommitNtf stepNum:{0} battleCommand:{1} isAnyProcessInPlaying:{2}", _1._0024qHd(), _1._0024PHd(), m_battle._0024fWA());
			_0024pxA.Add(_1);
			_0024pxA.Sort((IBattleCommand battleCommand, IBattleCommand battleCommand2) => battleCommand._0024qHd() - battleCommand2._0024qHd());
			_0024PxA.Add(_1._0024qHd());
		}
	}

	public bool _0024eNb(BattleCommandType _1, ControllerId _1)
	{
		foreach (IBattleCommand item in _0024pxA)
		{
			if (item._0024pHd() == _1 && item._0024OHd() == _1)
			{
				return true;
			}
		}
		return false;
	}

	public IEnumerable<IBattleCommand> _0024ENb()
	{
		return _0024pxA;
	}
}
