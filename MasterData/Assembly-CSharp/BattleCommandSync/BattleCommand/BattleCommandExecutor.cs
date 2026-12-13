using System;
using BlackJack.ProjectU.Common;

namespace BattleCommandSync.BattleCommand;

public class BattleCommandExecutor
{
	protected readonly BattleBase m_battle;

	public BattleCommandExecutor(BattleBase _1)
	{
		m_battle = _1;
	}

	public virtual bool CheckCommandExec(IRawBattleCommand _1, out int _1)
	{
		switch (_1._0024pHd())
		{
		case BattleCommandType.Echo:
			_1 = 0;
			return true;
		case BattleCommandType.SetPlayerActorInFormation:
		{
			RawBattleCommandSetPlayerActorInFormation rawBattleCommandSetPlayerActorInFormation = _1 as RawBattleCommandSetPlayerActorInFormation;
			return m_battle._0024IXC(rawBattleCommandSetPlayerActorInFormation._0024OHd(), rawBattleCommandSetPlayerActorInFormation.CharInstanceInfo, rawBattleCommandSetPlayerActorInFormation.Location, out _1);
		}
		case BattleCommandType.RemovePlayerActorInFormation:
		{
			RawBattleCommandRemovePlayerActorInFormation rawBattleCommandRemovePlayerActorInFormation = _1 as RawBattleCommandRemovePlayerActorInFormation;
			return m_battle._0024bWA(rawBattleCommandRemovePlayerActorInFormation._0024OHd(), rawBattleCommandRemovePlayerActorInFormation.ActorId, Grid2D.Null, out _1);
		}
		case BattleCommandType.MovePlayerActorInFormation:
		{
			RawBattleCommandMovePlayerActorInFormation rawBattleCommandMovePlayerActorInFormation = _1 as RawBattleCommandMovePlayerActorInFormation;
			return m_battle._0024KXC(rawBattleCommandMovePlayerActorInFormation._0024OHd(), rawBattleCommandMovePlayerActorInFormation.ActorId, rawBattleCommandMovePlayerActorInFormation.Location, out _1);
		}
		case BattleCommandType.FormationConfirm:
		{
			RawBattleCommandFormationConfirm rawBattleCommandFormationConfirm = _1 as RawBattleCommandFormationConfirm;
			if (rawBattleCommandFormationConfirm.ExecuteTime == 0L)
			{
				rawBattleCommandFormationConfirm.ExecuteTime = DateTime.Now.Ticks;
			}
			return m_battle._0024SXC(rawBattleCommandFormationConfirm._0024OHd(), out _1);
		}
		case BattleCommandType.CancelFormationConfirm:
		{
			RawBattleCommandCancelFormationConfirm rawBattleCommandCancelFormationConfirm = _1 as RawBattleCommandCancelFormationConfirm;
			return m_battle._0024NxC(rawBattleCommandCancelFormationConfirm._0024OHd(), out _1);
		}
		case BattleCommandType.SelectSkill:
		{
			_1 = 0;
			RawBattleCommandActorSelectSkill rawBattleCommandActorSelectSkill = _1 as RawBattleCommandActorSelectSkill;
			if (rawBattleCommandActorSelectSkill.SkillType == SkillTypeEnum.PositiveSkill)
			{
				if (rawBattleCommandActorSelectSkill.IsSelect)
				{
					m_battle._0024lWA(rawBattleCommandActorSelectSkill._0024OHd(), rawBattleCommandActorSelectSkill.ActorId, rawBattleCommandActorSelectSkill.SkillId, out _1);
				}
				else
				{
					m_battle._0024mWA(rawBattleCommandActorSelectSkill._0024OHd(), rawBattleCommandActorSelectSkill.ActorId, rawBattleCommandActorSelectSkill.SkillId, out _1);
				}
			}
			else if (rawBattleCommandActorSelectSkill.SkillType == SkillTypeEnum.PassiveSkill)
			{
				if (rawBattleCommandActorSelectSkill.IsSelect)
				{
					m_battle._0024MWA(rawBattleCommandActorSelectSkill._0024OHd(), rawBattleCommandActorSelectSkill.ActorId, rawBattleCommandActorSelectSkill.SkillId, out _1);
				}
				else
				{
					m_battle._0024nWA(rawBattleCommandActorSelectSkill._0024OHd(), rawBattleCommandActorSelectSkill.ActorId, rawBattleCommandActorSelectSkill.SkillId, out _1);
				}
			}
			return _1 == 0;
		}
		case BattleCommandType.CastSkill:
		{
			RawBattleCommandActorCastSkill rawBattleCommandActorCastSkill = _1 as RawBattleCommandActorCastSkill;
			if (rawBattleCommandActorCastSkill.FightStep != m_battle._0024IzC())
			{
				_1 = 1054;
				return false;
			}
			foreach (BattleActorChar item in m_battle._0024qUC())
			{
				if (item is BattleActorPlayer battleActorPlayer2 && battleActorPlayer2._0024qJC() && battleActorPlayer2._0024AFC() != rawBattleCommandActorCastSkill.ActorId)
				{
					m_battle._0024HWA(battleActorPlayer2._0024UJC(), battleActorPlayer2._0024AFC());
				}
			}
			if (!m_battle._0024GWA(rawBattleCommandActorCastSkill._0024OHd(), rawBattleCommandActorCastSkill.ActorId))
			{
				_1 = 1009;
				return false;
			}
			m_battle._0024Tdd(rawBattleCommandActorCastSkill.ActorId)?._0024IHC();
			if (rawBattleCommandActorCastSkill.UsedPublicInputTimeOut != 0)
			{
				m_battle._0024oXA(rawBattleCommandActorCastSkill._0024OHd(), rawBattleCommandActorCastSkill.UsedPublicInputTimeOut);
			}
			else
			{
				uint num4 = m_battle._0024NXA(rawBattleCommandActorCastSkill._0024OHd());
				if (num4 != 0)
				{
					rawBattleCommandActorCastSkill._0024BIb(num4);
				}
			}
			if (rawBattleCommandActorCastSkill.ExecuteTime == 0L)
			{
				rawBattleCommandActorCastSkill.ExecuteTime = DateTime.Now.Ticks;
			}
			return m_battle._0024IWA(rawBattleCommandActorCastSkill._0024OHd(), rawBattleCommandActorCastSkill.ActorId, rawBattleCommandActorCastSkill.SkillId, rawBattleCommandActorCastSkill.MoveLocation, rawBattleCommandActorCastSkill.CastLocation1, rawBattleCommandActorCastSkill.CastLocation2, out _1);
		}
		case BattleCommandType.Wait:
		{
			RawBattleCommandActorWait rawBattleCommandActorWait = _1 as RawBattleCommandActorWait;
			if (rawBattleCommandActorWait.FightStep != m_battle._0024IzC())
			{
				_1 = 1054;
				return false;
			}
			foreach (BattleActorChar item2 in m_battle._0024qUC())
			{
				if (item2 is BattleActorPlayer battleActorPlayer && battleActorPlayer._0024qJC() && battleActorPlayer._0024AFC() != rawBattleCommandActorWait.ActorId)
				{
					m_battle._0024HWA(battleActorPlayer._0024UJC(), battleActorPlayer._0024AFC());
				}
			}
			if (!m_battle._0024GWA(rawBattleCommandActorWait._0024OHd(), rawBattleCommandActorWait.ActorId))
			{
				_1 = 1009;
				return false;
			}
			m_battle._0024Tdd(rawBattleCommandActorWait.ActorId)?._0024IHC();
			if (rawBattleCommandActorWait.UsedPublicInputTimeOut != 0)
			{
				m_battle._0024oXA(rawBattleCommandActorWait._0024OHd(), rawBattleCommandActorWait.UsedPublicInputTimeOut);
			}
			else
			{
				uint num = m_battle._0024NXA(rawBattleCommandActorWait._0024OHd());
				if (num != 0)
				{
					rawBattleCommandActorWait._0024cIb(num);
				}
			}
			if (rawBattleCommandActorWait.ExecuteTime == 0L)
			{
				rawBattleCommandActorWait.ExecuteTime = DateTime.Now.Ticks;
			}
			return m_battle._0024jWA(rawBattleCommandActorWait._0024OHd(), rawBattleCommandActorWait.ActorId, rawBattleCommandActorWait.MoveLocation, out _1);
		}
		case BattleCommandType.SetTrusteeship:
		{
			RawBattleCommandSetTrusteeship rawBattleCommandSetTrusteeship = _1 as RawBattleCommandSetTrusteeship;
			m_battle._0024KWA(rawBattleCommandSetTrusteeship._0024OHd(), rawBattleCommandSetTrusteeship.IsTrusteeship);
			_1 = 0;
			return true;
		}
		case BattleCommandType.GiveUp:
		{
			RawBattleCommandGiveUp rawBattleCommandGiveUp = _1 as RawBattleCommandGiveUp;
			return m_battle._0024VDd(rawBattleCommandGiveUp._0024OHd(), rawBattleCommandGiveUp.GiveUpType, out _1);
		}
		case BattleCommandType.SetBattleAssist:
		{
			RawBattleCommandSetBattleAssist rawBattleCommandSetBattleAssist = _1 as RawBattleCommandSetBattleAssist;
			ControllerId controllerId = rawBattleCommandSetBattleAssist._0024OHd();
			return m_battle._0024Rcd(controllerId, rawBattleCommandSetBattleAssist.BattleAssistId, out _1);
		}
		case BattleCommandType.ConnectStatusUpdate:
		{
			RawBattleCommandConnectStatusUpdate rawBattleCommandConnectStatusUpdate = _1 as RawBattleCommandConnectStatusUpdate;
			_1 = 0;
			m_battle._0024rDC(rawBattleCommandConnectStatusUpdate._0024OHd(), rawBattleCommandConnectStatusUpdate.IsConnected);
			return true;
		}
		case BattleCommandType.StartTeamQuitVote:
		{
			RawBattleCommandStartTeamQuitVote rawBattleCommandStartTeamQuitVote = _1 as RawBattleCommandStartTeamQuitVote;
			_1 = 0;
			return m_battle._0024Ped(rawBattleCommandStartTeamQuitVote._0024OHd(), out _1);
		}
		case BattleCommandType.JoinTeamQuitVote:
		{
			RawBattleCommandJoinTeamQuitVote rawBattleCommandJoinTeamQuitVote = _1 as RawBattleCommandJoinTeamQuitVote;
			_1 = 0;
			return m_battle._0024Qed(rawBattleCommandJoinTeamQuitVote._0024OHd(), rawBattleCommandJoinTeamQuitVote.Status, out _1);
		}
		case BattleCommandType.GetReady:
		{
			RawBattleCommandGetReady rawBattleCommandGetReady = _1 as RawBattleCommandGetReady;
			if (rawBattleCommandGetReady.GetReadyTime == 0L)
			{
				rawBattleCommandGetReady._0024CIb(DateTime.Now.Ticks);
			}
			return m_battle._0024tXA(rawBattleCommandGetReady._0024OHd(), rawBattleCommandGetReady.GetReadyTime, out _1);
		}
		case BattleCommandType.BanPick:
		{
			RawBattleCommandBanPick rawBattleCommandBanPick = _1 as RawBattleCommandBanPick;
			if (rawBattleCommandBanPick.UsedPublicBanPickTimeOut != 0)
			{
				m_battle._0024qXA(rawBattleCommandBanPick._0024OHd(), rawBattleCommandBanPick.UsedPublicBanPickTimeOut);
			}
			else
			{
				uint num2 = m_battle._0024PXA(rawBattleCommandBanPick._0024OHd());
				if (num2 != 0)
				{
					rawBattleCommandBanPick._0024dIb(num2);
				}
			}
			if (rawBattleCommandBanPick.ExecuteTime == 0L)
			{
				rawBattleCommandBanPick.ExecuteTime = DateTime.Now.Ticks;
			}
			return m_battle._0024cxC(rawBattleCommandBanPick._0024OHd(), rawBattleCommandBanPick.BanPickType, rawBattleCommandBanPick.TargetCharIds, rawBattleCommandBanPick.ExecuteTime, out _1, ref rawBattleCommandBanPick.PickedCharInfos);
		}
		case BattleCommandType.SetFirstAction:
		{
			RawBattleCommandSetFirstAction rawBattleCommandSetFirstAction = _1 as RawBattleCommandSetFirstAction;
			if (rawBattleCommandSetFirstAction.ExecuteTime == 0L)
			{
				rawBattleCommandSetFirstAction.ExecuteTime = DateTime.Now.Ticks;
			}
			return m_battle._0024ExC(rawBattleCommandSetFirstAction._0024OHd(), rawBattleCommandSetFirstAction.IsFirstAction, rawBattleCommandSetFirstAction.ExecuteTime, out _1);
		}
		case BattleCommandType.UpdatePrepareTeam:
		{
			RawBattleCommandUpdatePrepareTeam rawBattleCommandUpdatePrepareTeam = _1 as RawBattleCommandUpdatePrepareTeam;
			if (rawBattleCommandUpdatePrepareTeam.ExecuteTime == 0L)
			{
				rawBattleCommandUpdatePrepareTeam.ExecuteTime = DateTime.Now.Ticks;
			}
			return m_battle._0024FxC(rawBattleCommandUpdatePrepareTeam._0024OHd(), rawBattleCommandUpdatePrepareTeam.BoxCharIds, rawBattleCommandUpdatePrepareTeam.ExecuteTime, out _1);
		}
		case BattleCommandType.CardExchangeHandCard:
		{
			RawBattleCommandCardExchangeHandCard rawBattleCommandCardExchangeHandCard = _1 as RawBattleCommandCardExchangeHandCard;
			if (rawBattleCommandCardExchangeHandCard.ExecuteTime == 0L)
			{
				rawBattleCommandCardExchangeHandCard.ExecuteTime = DateTime.Now.Ticks;
			}
			return m_battle._0024vDd(rawBattleCommandCardExchangeHandCard._0024OHd(), rawBattleCommandCardExchangeHandCard.InstanceCardIds, rawBattleCommandCardExchangeHandCard.ExecuteTime, out _1);
		}
		case BattleCommandType.CardPlayCard:
		{
			RawBattleCommandCardPlayCard rawBattleCommandCardPlayCard = _1 as RawBattleCommandCardPlayCard;
			if (rawBattleCommandCardPlayCard.FightStep != m_battle._0024IzC())
			{
				_1 = 1054;
				return false;
			}
			return m_battle._0024sWA(rawBattleCommandCardPlayCard._0024OHd(), rawBattleCommandCardPlayCard.CardInstanceId, rawBattleCommandCardPlayCard.ExtraIntParam, rawBattleCommandCardPlayCard.Pos1, rawBattleCommandCardPlayCard.Pos2, out _1);
		}
		case BattleCommandType.CardEndTurn:
		{
			RawBattleCommandCardEndTurn rawBattleCommandCardEndTurn = _1 as RawBattleCommandCardEndTurn;
			if (rawBattleCommandCardEndTurn.FightStep != m_battle._0024IzC())
			{
				_1 = 1054;
				return false;
			}
			if (rawBattleCommandCardEndTurn.NextTurnInputTimeout > 0)
			{
				m_battle._0024rXA(rawBattleCommandCardEndTurn.NextTurnInputTimeout);
			}
			else
			{
				int num3 = m_battle._0024RXA(rawBattleCommandCardEndTurn._0024OHd());
				if (num3 > 0)
				{
					rawBattleCommandCardEndTurn.NextTurnInputTimeout = num3;
					m_battle._0024rXA(rawBattleCommandCardEndTurn.NextTurnInputTimeout);
				}
			}
			if (rawBattleCommandCardEndTurn.ExecuteTime == 0L)
			{
				rawBattleCommandCardEndTurn.ExecuteTime = DateTime.Now.Ticks;
			}
			return m_battle._0024TWA(rawBattleCommandCardEndTurn._0024OHd(), rawBattleCommandCardEndTurn.TeamId, out _1);
		}
		case BattleCommandType.CardCastMonsterRefinerSpell:
		{
			RawBattleCommandCardCastMonsterRefinerSpell rawBattleCommandCardCastMonsterRefinerSpell = _1 as RawBattleCommandCardCastMonsterRefinerSpell;
			if (rawBattleCommandCardCastMonsterRefinerSpell.FightStep != m_battle._0024IzC())
			{
				_1 = 1054;
				return false;
			}
			return m_battle._0024uWA(rawBattleCommandCardCastMonsterRefinerSpell._0024OHd(), rawBattleCommandCardCastMonsterRefinerSpell.Pos1, rawBattleCommandCardCastMonsterRefinerSpell.Pos2, rawBattleCommandCardCastMonsterRefinerSpell.ExtraIntParam, out _1);
		}
		case BattleCommandType.GMCmd:
		{
			RawBattleCommandGMCmd rawBattleCommandGMCmd = _1 as RawBattleCommandGMCmd;
			if (rawBattleCommandGMCmd.FightStep != m_battle._0024IzC())
			{
				_1 = 1054;
				return false;
			}
			return m_battle._0024UWA(rawBattleCommandGMCmd._0024OHd(), rawBattleCommandGMCmd.StrCmd, out _1);
		}
		case BattleCommandType.SetReInforceActorInFormation:
		{
			RawBattleCommandSetReInforceActorInFormation rawBattleCommandSetReInforceActorInFormation = _1 as RawBattleCommandSetReInforceActorInFormation;
			return m_battle._0024PXC(rawBattleCommandSetReInforceActorInFormation._0024OHd(), rawBattleCommandSetReInforceActorInFormation.CharId, rawBattleCommandSetReInforceActorInFormation.SkillId, rawBattleCommandSetReInforceActorInFormation.SkinId, rawBattleCommandSetReInforceActorInFormation.Star, out _1);
		}
		case BattleCommandType.RemoveReInforceActorInFormation:
		{
			RawBattleCommandRemoveReInforceActorInFormation rawBattleCommandRemoveReInforceActorInFormation = _1 as RawBattleCommandRemoveReInforceActorInFormation;
			return m_battle._0024QXC(rawBattleCommandRemoveReInforceActorInFormation._0024OHd(), rawBattleCommandRemoveReInforceActorInFormation.CharId, rawBattleCommandRemoveReInforceActorInFormation.SkillId, out _1);
		}
		case BattleCommandType.MoveReInforceActorInFormation:
		{
			RawBattleCommandMoveReInforceActorInFormation rawBattleCommandMoveReInforceActorInFormation = _1 as RawBattleCommandMoveReInforceActorInFormation;
			return m_battle._0024RXC(rawBattleCommandMoveReInforceActorInFormation._0024OHd(), rawBattleCommandMoveReInforceActorInFormation.SkillId1, rawBattleCommandMoveReInforceActorInFormation.SkillId2, out _1);
		}
		default:
			throw new ArgumentOutOfRangeException();
		}
	}
}
