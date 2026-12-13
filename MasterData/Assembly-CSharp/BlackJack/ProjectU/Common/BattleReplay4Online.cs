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
	private Action<int> _0024XvA;

	private readonly List<IBattleCommand> _0024yvA = new List<IBattleCommand>();

	private HashSet<int> _0024YvA = new HashSet<int>();

	public IClientGameSessionController m_controller;

	public BattleBase m_battle;

	private int _0024zvA;

	private int _0024ZvA;

	private BattleState _0024aVA;

	private bool _0024AVA;

	private ControllerId _0024bVA;

	public event Action<int> EventOnReplayEnd
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024XvA;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024XvA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024XvA;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024XvA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public bool _0024ced()
	{
		return _0024yvA.Count == 0;
	}

	public bool _0024wnb()
	{
		return _0024yvA.Count > 0;
	}

	private void _0024Ced(Battle4CutScene _1)
	{
		_1._0024UXC();
	}

	void IBattleEventListener.OnPreCutsceneStart(Battle4CutScene _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ced
		this._0024Ced(_1);
	}

	private void _0024ded()
	{
	}

	void IBattleEventListener.OnPreCutsceneEnd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ded
		this._0024ded();
	}

	private void _0024Ded(List<BattleCompFormationSetupBase.PlayerAndTeam> _1)
	{
	}

	void IBattleEventListener.OnFormationSetupStart(List<BattleCompFormationSetupBase.PlayerAndTeam> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ded
		this._0024Ded(_1);
	}

	private void _0024eed(BattleTeamPlayer _1)
	{
		_0024zvA++;
		if (_0024zvA >= _0024Wnb())
		{
			_0024aVA = BattleState.InFormationSetup;
		}
	}

	void IBattleEventListener.OnTeamFormationSetupStart(BattleTeamPlayer _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $eed
		this._0024eed(_1);
	}

	public int _0024Wnb()
	{
		return m_battle._0024ywA();
	}

	public void _0024xnb()
	{
		IBattleCommand battleCommand = _0024yvA.FirstOrDefault();
		if (battleCommand == null || battleCommand._0024odd() == m_controller._0024BEd() + 1)
		{
			_0024Znb();
			if (_0024aVA == BattleState.InBanPick)
			{
				_0024Xnb();
			}
			else if (_0024aVA == BattleState.AllPlayerReady)
			{
				_0024ynb();
			}
			else if (_0024aVA == BattleState.InFormationSetup)
			{
				_0024Ynb();
			}
			else if (_0024aVA == BattleState.InFight)
			{
				_0024znb();
			}
		}
	}

	private void _0024Xnb()
	{
		while (_0024yvA.Count > 0)
		{
			IBattleCommand battleCommand = _0024yvA.FirstOrDefault();
			if (battleCommand != null && (battleCommand._0024ndd() == BattleCommandType.BanPick || battleCommand._0024ndd() == BattleCommandType.SetFirstAction || battleCommand._0024ndd() == BattleCommandType.UpdatePrepareTeam))
			{
				_0024yvA.RemoveAt(0);
				m_controller._0024cEd(battleCommand);
				continue;
			}
			break;
		}
	}

	private void _0024ynb()
	{
	}

	private void _0024Ynb()
	{
		while (_0024yvA.Count > 0)
		{
			IBattleCommand battleCommand = _0024yvA.FirstOrDefault();
			if (battleCommand != null && (battleCommand._0024ndd() == BattleCommandType.SetPlayerActorInFormation || battleCommand._0024ndd() == BattleCommandType.MovePlayerActorInFormation || battleCommand._0024ndd() == BattleCommandType.RemovePlayerActorInFormation || battleCommand._0024ndd() == BattleCommandType.FormationConfirm || battleCommand._0024ndd() == BattleCommandType.SelectSkill || battleCommand._0024ndd() == BattleCommandType.SetBattleAssist || battleCommand._0024ndd() == BattleCommandType.CancelFormationConfirm || battleCommand._0024ndd() == BattleCommandType.CardExchangeHandCard || battleCommand._0024ndd() == BattleCommandType.SetReInforceActorInFormation || battleCommand._0024ndd() == BattleCommandType.RemoveReInforceActorInFormation || battleCommand._0024ndd() == BattleCommandType.MoveReInforceActorInFormation))
			{
				_0024yvA.RemoveAt(0);
				m_controller._0024cEd(battleCommand);
				continue;
			}
			break;
		}
	}

	private void _0024znb()
	{
		if (_0024yvA.Count > 0)
		{
			IBattleCommand battleCommand = _0024yvA.FirstOrDefault();
			if (battleCommand._0024ndd() == BattleCommandType.SetTrusteeship || battleCommand._0024ndd() == BattleCommandType.StartTeamQuitVote || battleCommand._0024ndd() == BattleCommandType.JoinTeamQuitVote)
			{
				_0024yvA.RemoveAt(0);
				m_controller._0024cEd(battleCommand);
			}
		}
		if (!_0024AVA || _0024yvA.Count <= 0 || m_battle._0024wwA() || m_battle._0024szC())
		{
			return;
		}
		IBattleCommand battleCommand2 = _0024yvA.FirstOrDefault();
		if (battleCommand2 == null || battleCommand2._0024Mdd() != _0024bVA)
		{
			return;
		}
		bool flag = false;
		int num = 0;
		if (battleCommand2._0024ndd() == BattleCommandType.CastSkill || battleCommand2._0024ndd() == BattleCommandType.Wait)
		{
			if (battleCommand2._0024Ndd() is RawBattleCommandActorWait rawBattleCommandActorWait)
			{
				num = rawBattleCommandActorWait.FightStep;
				DebugUtility._0024Odb("BattleReplay4Online waitCommand fightStep:{0}, battle step:{1}", num, m_battle._0024GUC());
				if (num != m_battle._0024GUC())
				{
					return;
				}
			}
			if (battleCommand2._0024Ndd() is RawBattleCommandActorCastSkill rawBattleCommandActorCastSkill)
			{
				num = rawBattleCommandActorCastSkill.FightStep;
				DebugUtility._0024Odb("BattleReplay4Online castSkillCommand fightStep:{0}, battle step:{1}", num, m_battle._0024GUC());
				if (num != m_battle._0024GUC())
				{
					return;
				}
			}
			flag = true;
		}
		else if (battleCommand2._0024ndd() == BattleCommandType.CardPlayCard)
		{
			if (battleCommand2._0024Ndd() is RawBattleCommandCardPlayCard rawBattleCommandCardPlayCard)
			{
				num = rawBattleCommandCardPlayCard.FightStep;
				DebugUtility._0024Odb("BattleReplay4Online playCardCommand fightStep:{0}, battle step:{1}", num, m_battle._0024GUC());
				if (num != m_battle._0024GUC())
				{
					return;
				}
			}
			flag = true;
		}
		else if (battleCommand2._0024ndd() == BattleCommandType.CardCastMonsterRefinerSpell)
		{
			if (battleCommand2._0024Ndd() is RawBattleCommandCardCastMonsterRefinerSpell rawBattleCommandCardCastMonsterRefinerSpell)
			{
				num = rawBattleCommandCardCastMonsterRefinerSpell.FightStep;
				DebugUtility._0024Odb("BattleReplay4Online monsterRefinerSpellCommand fightStep:{0}, battle step:{1}", num, m_battle._0024GUC());
				if (num != m_battle._0024GUC())
				{
					return;
				}
			}
			flag = true;
		}
		else if (battleCommand2._0024ndd() == BattleCommandType.CardEndTurn)
		{
			if (battleCommand2._0024Ndd() is RawBattleCommandCardEndTurn rawBattleCommandCardEndTurn)
			{
				num = rawBattleCommandCardEndTurn.FightStep;
				DebugUtility._0024Odb("BattleReplay4Online endTurnCommand fightStep:{0}, battle step:{1}", num, m_battle._0024GUC());
				if (num != m_battle._0024GUC())
				{
					return;
				}
			}
			flag = true;
		}
		else if (battleCommand2._0024ndd() == BattleCommandType.GMCmd)
		{
			if (battleCommand2._0024Ndd() is RawBattleCommandGMCmd rawBattleCommandGMCmd)
			{
				num = rawBattleCommandGMCmd.FightStep;
				DebugUtility._0024Odb("BattleReplay4Online GMCmd fightStep:{0}, battle step:{1}", num, m_battle._0024GUC());
				if (num != m_battle._0024GUC())
				{
					return;
				}
			}
			flag = true;
		}
		if (flag)
		{
			_0024yvA.RemoveAt(0);
			m_controller._0024cEd(battleCommand2);
			_0024AVA = false;
			DebugUtility._0024Odb("BattleReplay4Online fightStep:{0} stepNum:{1}, cmdType:{2}", num, battleCommand2._0024odd(), battleCommand2._0024ndd());
			_0024bVA = ControllerId.ControllerId_None;
		}
	}

	private void _0024Znb()
	{
		while (_0024yvA.Count > 0)
		{
			IBattleCommand battleCommand = _0024yvA.FirstOrDefault();
			if (battleCommand != null && (battleCommand._0024ndd() == BattleCommandType.ConnectStatusUpdate || battleCommand._0024ndd() == BattleCommandType.GiveUp || battleCommand._0024ndd() == BattleCommandType.GetReady))
			{
				_0024yvA.RemoveAt(0);
				m_controller._0024cEd(battleCommand);
				continue;
			}
			break;
		}
	}

	private void _0024Eed(BattleActorBase _1, Grid2D _1)
	{
	}

	void IBattleEventListener.OnActorFormationSetup(BattleActorBase _1, Grid2D _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Eed
		this._0024Eed(_1, _1);
	}

	private void _0024fed(BattleActorBase _1, Grid2D _1)
	{
	}

	void IBattleEventListener.OnActorFormationMove(BattleActorBase _1, Grid2D _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fed
		this._0024fed(_1, _1);
	}

	private void _0024Fed(BattleActorBase _1, BattleActorBase _1, Grid2D _1, Grid2D _1)
	{
	}

	void IBattleEventListener.OnActorFormationExchangePose(BattleActorBase _1, BattleActorBase _1, Grid2D _1, Grid2D _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Fed
		this._0024Fed(_1, _1, _1, _1);
	}

	private void _0024ged(BattleActorBase _1)
	{
	}

	void IBattleEventListener.OnActorFormationRemove(BattleActorBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ged
		this._0024ged(_1);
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

	private void _0024Ged(int _1, SkillTypeEnum _1, int _1, bool _1)
	{
	}

	void IBattleEventListener.OnActorSkillChange(int _1, SkillTypeEnum _1, int _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ged
		this._0024Ged(_1, _1, _1, _1);
	}

	private void _0024hed(int _1, CharacterEquipType _1, int _1)
	{
	}

	void IBattleEventListener.OnActorTakeOnJewelry(int _1, CharacterEquipType _1, int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hed
		this._0024hed(_1, _1, _1);
	}

	private void _0024Hed(int _1, CharacterEquipType _1)
	{
	}

	void IBattleEventListener.OnActorTakeDownJewelry(int _1, CharacterEquipType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Hed
		this._0024Hed(_1, _1);
	}

	private void _0024ied(int _1)
	{
	}

	void IBattleEventListener.OnActorWeaponSoulUpdate(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ied
		this._0024ied(_1);
	}

	public void OnActorEnterBattle(BattleActorChar _1)
	{
	}

	public void OnActorSwapSkill(int _1, SkillTypeEnum _1, int _1, int _1, int _1)
	{
	}

	private void _0024Ied(BattleTeamPlayer _1)
	{
		_0024ZvA++;
		if (_0024ZvA >= _0024Wnb())
		{
			_0024aVA = BattleState.InFight;
		}
	}

	void IBattleEventListener.OnTeamFormationSetupEnd(BattleTeamPlayer _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ied
		this._0024Ied(_1);
	}

	public void OnTeamCancelFormationSetup(BattleTeamPlayer _1)
	{
		_0024ZvA--;
		if (_0024ZvA < _0024Wnb())
		{
			_0024aVA = BattleState.InFormationSetup;
		}
	}

	public void OnTeamFormationConfirmTimeOut(ControllerId _1)
	{
	}

	public void OnTeamFormationTimeOutGiveUp(ControllerId _1)
	{
	}

	private void _0024jed()
	{
	}

	void IBattleEventListener.OnFormationSetupEnd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jed
		this._0024jed();
	}

	public void OnAllPlayerGetReady()
	{
	}

	private void _0024Jed(bool _1)
	{
	}

	void IBattleEventListener.OnBattleStart(bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Jed
		this._0024Jed(_1);
	}

	private void _0024ked(bool _1)
	{
	}

	void IBattleEventListener.OnBattleTurnStarting(bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ked
		this._0024ked(_1);
	}

	private void _0024Ked(BattleCamp _1, bool _1)
	{
	}

	void IBattleEventListener.OnBattleCampActionStarting(BattleCamp _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ked
		this._0024Ked(_1, _1);
	}

	private void _0024led(BattleTeamBase _1, bool _1)
	{
	}

	void IBattleEventListener.OnBattleTeamActiving(BattleTeamBase _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $led
		this._0024led(_1, _1);
	}

	private void _0024Led(BattleTeamBase _1, BattleTeamType _1, bool _1)
	{
	}

	void IBattleEventListener.OnTeamTurnStarting(BattleTeamBase _1, BattleTeamType _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Led
		this._0024Led(_1, _1, _1);
	}

	private void _0024med(BattleTeamBase _1)
	{
	}

	void IBattleEventListener.OnTeamTurnStarted(BattleTeamBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $med
		this._0024med(_1);
	}

	private void _0024Med(BattleActorBase _1)
	{
	}

	void IBattleEventListener.OnFireEventOnActorExtraMove(BattleActorBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Med
		this._0024Med(_1);
	}

	private void _0024ned(bool _1)
	{
	}

	void IBattleEventListener.OnBattleTurnEnding(bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ned
		this._0024ned(_1);
	}

	private void _0024Ned(BattleTeamBase _1)
	{
	}

	void IBattleEventListener.OnTeamTurnTimeOut(BattleTeamBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ned
		this._0024Ned(_1);
	}

	private void _0024oed(BattleTeamBase _1)
	{
	}

	void IBattleEventListener.OnTeamTurnEnd(BattleTeamBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $oed
		this._0024oed(_1);
	}

	private void _0024Oed(BattleTeamBase _1, bool _1)
	{
	}

	void IBattleEventListener.OnTeamTurnEnding(BattleTeamBase _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Oed
		this._0024Oed(_1, _1);
	}

	private void _0024ped(List<ActionProcess> _1)
	{
	}

	void IBattleEventListener.OnActorAction(List<ActionProcess> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ped
		this._0024ped(_1);
	}

	private void _0024Ped(BattleTeamBase _1)
	{
		_0024bVA = _1._0024rHA();
		_0024AVA = true;
		DebugUtility._0024Odb("BattleReplay4Online OnWaitInput controllerId:{0}", _1._0024rHA());
	}

	void IBattleEventListener.OnWaitInput(BattleTeamBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ped
		this._0024Ped(_1);
	}

	public void OnTeamInputTimeOut(BattleTeamPlayer _1)
	{
	}

	private void _0024qed(BattleTeamPlayer _1)
	{
	}

	void IBattleEventListener.OnTeamTrusteeshipStatusChange(BattleTeamPlayer _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qed
		this._0024qed(_1);
	}

	private void _0024Qed(int _1, int _1)
	{
	}

	void IBattleEventListener.OnBattleCtxParamChange(int _1, int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Qed
		this._0024Qed(_1, _1);
	}

	private void _0024red(BattleRecord _1, bool _1)
	{
	}

	void IBattleEventListener.OnBattleEnding(BattleRecord _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $red
		this._0024red(_1, _1);
	}

	private void _0024Red(BattleRecord _1)
	{
	}

	void IBattleEventListener.OnBattleEnd(BattleRecord _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Red
		this._0024Red(_1);
	}

	private void _0024sed(Battle4CutScene _1)
	{
		_1._0024UXC();
	}

	void IBattleEventListener.OnPostCutsceneStart(Battle4CutScene _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sed
		this._0024sed(_1);
	}

	private void _0024Sed()
	{
	}

	void IBattleEventListener.OnPostCutsceneEnd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Sed
		this._0024Sed();
	}

	private void _0024ted(BattleRecord _1)
	{
	}

	void IBattleEventListener.OnBattleFinalize(BattleRecord _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ted
		this._0024ted(_1);
	}

	private void _0024Ted()
	{
	}

	void IBattleEventListener.OnBattleRebuildBegin()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ted
		this._0024Ted();
	}

	private void _0024ued()
	{
		if (_0024XvA != null)
		{
			_0024XvA(0);
		}
	}

	void IBattleEventListener.OnBattleRebuildEnd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ued
		this._0024ued();
	}

	private void _0024Ued()
	{
		if (_0024XvA != null)
		{
			_0024XvA(1);
		}
	}

	void IBattleEventListener.OnBattleRebuildFail()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ued
		this._0024Ued();
	}

	private void _0024ved(ControllerId _1, bool _1)
	{
	}

	void IBattleEventListener._0024UAd(ControllerId _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ved
		this._0024ved(_1, _1);
	}

	private void _0024Ved(BattleCamp _1, bool _1)
	{
	}

	void IBattleEventListener._0024vAd(BattleCamp _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ved
		this._0024Ved(_1, _1);
	}

	private void _0024wed(ControllerId _1, bool _1)
	{
	}

	void IBattleEventListener._0024VAd(ControllerId _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wed
		this._0024wed(_1, _1);
	}

	public void OnBattleSetAssist(ControllerId _1, int _1)
	{
	}

	public void OnBanPickSetupStart()
	{
		_0024aVA = BattleState.InBanPick;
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
		DebugUtility._0024Odb("BattleReplay4Online OnStartTeamQuitVote controllerId:{0}", _1);
	}

	public void OnJoinTeamQuitVote(ControllerId _1, TeamVoteStatus _1)
	{
		DebugUtility._0024Odb("BattleReplay4Online OnJoinTeamQuitVote controllerId:{0} status:{1}", _1, _1);
	}

	public void OnNotifyTeamQuitVoteResult(bool _1, TeamQuitVoteInfo _1)
	{
		DebugUtility._0024Odb("BattleReplay4Online OnNotifyTeamQuitVoteResult isQuit:{0}", _1);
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

	public void _0024aNb(IBattleCommand _1)
	{
		if (!_0024YvA.Contains(_1._0024odd()))
		{
			DebugUtility._0024Odb("AddPendingCommand BattleCommandCommitNtf stepNum:{0} battleCommand:{1} isAnyProcessInPlaying:{2}", _1._0024odd(), _1._0024Ndd(), m_battle._0024DWA());
			_0024yvA.Add(_1);
			_0024yvA.Sort((IBattleCommand battleCommand, IBattleCommand battleCommand2) => battleCommand._0024odd() - battleCommand2._0024odd());
			_0024YvA.Add(_1._0024odd());
		}
	}

	public bool _0024ANb(BattleCommandType _1, ControllerId _1)
	{
		foreach (IBattleCommand item in _0024yvA)
		{
			if (item._0024ndd() == _1 && item._0024Mdd() == _1)
			{
				return true;
			}
		}
		return false;
	}

	public IEnumerable<IBattleCommand> _0024bNb()
	{
		return _0024yvA;
	}
}
