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
		switch (_1._0024ndd())
		{
		case BattleCommandType.Echo:
			_1 = 0;
			return true;
		case BattleCommandType.SetPlayerActorInFormation:
		{
			RawBattleCommandSetPlayerActorInFormation rawBattleCommandSetPlayerActorInFormation = _1 as RawBattleCommandSetPlayerActorInFormation;
			return m_battle._0024gtC(rawBattleCommandSetPlayerActorInFormation._0024Mdd(), rawBattleCommandSetPlayerActorInFormation.CharInstanceInfo, rawBattleCommandSetPlayerActorInFormation.Location, out _1);
		}
		case BattleCommandType.RemovePlayerActorInFormation:
		{
			RawBattleCommandRemovePlayerActorInFormation rawBattleCommandRemovePlayerActorInFormation = _1 as RawBattleCommandRemovePlayerActorInFormation;
			return m_battle._0024ZwA(rawBattleCommandRemovePlayerActorInFormation._0024Mdd(), rawBattleCommandRemovePlayerActorInFormation.ActorId, Grid2D.Null, out _1);
		}
		case BattleCommandType.MovePlayerActorInFormation:
		{
			RawBattleCommandMovePlayerActorInFormation rawBattleCommandMovePlayerActorInFormation = _1 as RawBattleCommandMovePlayerActorInFormation;
			return m_battle._0024itC(rawBattleCommandMovePlayerActorInFormation._0024Mdd(), rawBattleCommandMovePlayerActorInFormation.ActorId, rawBattleCommandMovePlayerActorInFormation.Location, out _1);
		}
		case BattleCommandType.FormationConfirm:
		{
			RawBattleCommandFormationConfirm rawBattleCommandFormationConfirm = _1 as RawBattleCommandFormationConfirm;
			if (rawBattleCommandFormationConfirm.ExecuteTime == 0L)
			{
				rawBattleCommandFormationConfirm.ExecuteTime = DateTime.Now.Ticks;
			}
			return m_battle._0024qtC(rawBattleCommandFormationConfirm._0024Mdd(), out _1);
		}
		case BattleCommandType.CancelFormationConfirm:
		{
			RawBattleCommandCancelFormationConfirm rawBattleCommandCancelFormationConfirm = _1 as RawBattleCommandCancelFormationConfirm;
			return m_battle._0024lSC(rawBattleCommandCancelFormationConfirm._0024Mdd(), out _1);
		}
		case BattleCommandType.SelectSkill:
		{
			_1 = 0;
			RawBattleCommandActorSelectSkill rawBattleCommandActorSelectSkill = _1 as RawBattleCommandActorSelectSkill;
			if (rawBattleCommandActorSelectSkill.SkillType == SkillTypeEnum.PositiveSkill)
			{
				if (rawBattleCommandActorSelectSkill.IsSelect)
				{
					m_battle._0024JWA(rawBattleCommandActorSelectSkill._0024Mdd(), rawBattleCommandActorSelectSkill.ActorId, rawBattleCommandActorSelectSkill.SkillId, out _1);
				}
				else
				{
					m_battle._0024KWA(rawBattleCommandActorSelectSkill._0024Mdd(), rawBattleCommandActorSelectSkill.ActorId, rawBattleCommandActorSelectSkill.SkillId, out _1);
				}
			}
			else if (rawBattleCommandActorSelectSkill.SkillType == SkillTypeEnum.PassiveSkill)
			{
				if (rawBattleCommandActorSelectSkill.IsSelect)
				{
					m_battle._0024lWA(rawBattleCommandActorSelectSkill._0024Mdd(), rawBattleCommandActorSelectSkill.ActorId, rawBattleCommandActorSelectSkill.SkillId, out _1);
				}
				else
				{
					m_battle._0024LWA(rawBattleCommandActorSelectSkill._0024Mdd(), rawBattleCommandActorSelectSkill.ActorId, rawBattleCommandActorSelectSkill.SkillId, out _1);
				}
			}
			return _1 == 0;
		}
		case BattleCommandType.CastSkill:
		{
			RawBattleCommandActorCastSkill rawBattleCommandActorCastSkill = _1 as RawBattleCommandActorCastSkill;
			if (rawBattleCommandActorCastSkill.FightStep != m_battle._0024GUC())
			{
				_1 = 1054;
				return false;
			}
			foreach (BattleActorChar item in m_battle._0024NqC())
			{
				if (item is BattleActorPlayer battleActorPlayer2 && battleActorPlayer2._0024TfC() && battleActorPlayer2._0024EbC() != rawBattleCommandActorCastSkill.ActorId)
				{
					m_battle._0024gWA(battleActorPlayer2._0024yfC(), battleActorPlayer2._0024EbC());
				}
			}
			if (!m_battle._0024fWA(rawBattleCommandActorCastSkill._0024Mdd(), rawBattleCommandActorCastSkill.ActorId))
			{
				_1 = 1009;
				return false;
			}
			m_battle._0024RYC(rawBattleCommandActorCastSkill.ActorId)?._0024ndC();
			if (rawBattleCommandActorCastSkill.UsedPublicInputTimeOut != 0)
			{
				m_battle._0024MXA(rawBattleCommandActorCastSkill._0024Mdd(), rawBattleCommandActorCastSkill.UsedPublicInputTimeOut);
			}
			else
			{
				uint num4 = m_battle._0024mXA(rawBattleCommandActorCastSkill._0024Mdd());
				if (num4 != 0)
				{
					rawBattleCommandActorCastSkill._0024zib(num4);
				}
			}
			if (rawBattleCommandActorCastSkill.ExecuteTime == 0L)
			{
				rawBattleCommandActorCastSkill.ExecuteTime = DateTime.Now.Ticks;
			}
			return m_battle._0024hWA(rawBattleCommandActorCastSkill._0024Mdd(), rawBattleCommandActorCastSkill.ActorId, rawBattleCommandActorCastSkill.SkillId, rawBattleCommandActorCastSkill.MoveLocation, rawBattleCommandActorCastSkill.CastLocation1, rawBattleCommandActorCastSkill.CastLocation2, out _1);
		}
		case BattleCommandType.Wait:
		{
			RawBattleCommandActorWait rawBattleCommandActorWait = _1 as RawBattleCommandActorWait;
			if (rawBattleCommandActorWait.FightStep != m_battle._0024GUC())
			{
				_1 = 1054;
				return false;
			}
			foreach (BattleActorChar item2 in m_battle._0024NqC())
			{
				if (item2 is BattleActorPlayer battleActorPlayer && battleActorPlayer._0024TfC() && battleActorPlayer._0024EbC() != rawBattleCommandActorWait.ActorId)
				{
					m_battle._0024gWA(battleActorPlayer._0024yfC(), battleActorPlayer._0024EbC());
				}
			}
			if (!m_battle._0024fWA(rawBattleCommandActorWait._0024Mdd(), rawBattleCommandActorWait.ActorId))
			{
				_1 = 1009;
				return false;
			}
			m_battle._0024RYC(rawBattleCommandActorWait.ActorId)?._0024ndC();
			if (rawBattleCommandActorWait.UsedPublicInputTimeOut != 0)
			{
				m_battle._0024MXA(rawBattleCommandActorWait._0024Mdd(), rawBattleCommandActorWait.UsedPublicInputTimeOut);
			}
			else
			{
				uint num = m_battle._0024mXA(rawBattleCommandActorWait._0024Mdd());
				if (num != 0)
				{
					rawBattleCommandActorWait._0024Zib(num);
				}
			}
			if (rawBattleCommandActorWait.ExecuteTime == 0L)
			{
				rawBattleCommandActorWait.ExecuteTime = DateTime.Now.Ticks;
			}
			return m_battle._0024HWA(rawBattleCommandActorWait._0024Mdd(), rawBattleCommandActorWait.ActorId, rawBattleCommandActorWait.MoveLocation, out _1);
		}
		case BattleCommandType.SetTrusteeship:
		{
			RawBattleCommandSetTrusteeship rawBattleCommandSetTrusteeship = _1 as RawBattleCommandSetTrusteeship;
			m_battle._0024jWA(rawBattleCommandSetTrusteeship._0024Mdd(), rawBattleCommandSetTrusteeship.IsTrusteeship);
			_1 = 0;
			return true;
		}
		case BattleCommandType.GiveUp:
		{
			RawBattleCommandGiveUp rawBattleCommandGiveUp = _1 as RawBattleCommandGiveUp;
			return m_battle._0024TzC(rawBattleCommandGiveUp._0024Mdd(), rawBattleCommandGiveUp.GiveUpType, out _1);
		}
		case BattleCommandType.SetBattleAssist:
		{
			RawBattleCommandSetBattleAssist rawBattleCommandSetBattleAssist = _1 as RawBattleCommandSetBattleAssist;
			ControllerId controllerId = rawBattleCommandSetBattleAssist._0024Mdd();
			return m_battle._0024PXC(controllerId, rawBattleCommandSetBattleAssist.BattleAssistId, out _1);
		}
		case BattleCommandType.ConnectStatusUpdate:
		{
			RawBattleCommandConnectStatusUpdate rawBattleCommandConnectStatusUpdate = _1 as RawBattleCommandConnectStatusUpdate;
			_1 = 0;
			m_battle._0024vzc(rawBattleCommandConnectStatusUpdate._0024Mdd(), rawBattleCommandConnectStatusUpdate.IsConnected);
			return true;
		}
		case BattleCommandType.StartTeamQuitVote:
		{
			RawBattleCommandStartTeamQuitVote rawBattleCommandStartTeamQuitVote = _1 as RawBattleCommandStartTeamQuitVote;
			_1 = 0;
			return m_battle._0024NZC(rawBattleCommandStartTeamQuitVote._0024Mdd(), out _1);
		}
		case BattleCommandType.JoinTeamQuitVote:
		{
			RawBattleCommandJoinTeamQuitVote rawBattleCommandJoinTeamQuitVote = _1 as RawBattleCommandJoinTeamQuitVote;
			_1 = 0;
			return m_battle._0024OZC(rawBattleCommandJoinTeamQuitVote._0024Mdd(), rawBattleCommandJoinTeamQuitVote.Status, out _1);
		}
		case BattleCommandType.GetReady:
		{
			RawBattleCommandGetReady rawBattleCommandGetReady = _1 as RawBattleCommandGetReady;
			if (rawBattleCommandGetReady.GetReadyTime == 0L)
			{
				rawBattleCommandGetReady._0024aIb(DateTime.Now.Ticks);
			}
			return m_battle._0024RXA(rawBattleCommandGetReady._0024Mdd(), rawBattleCommandGetReady.GetReadyTime, out _1);
		}
		case BattleCommandType.BanPick:
		{
			RawBattleCommandBanPick rawBattleCommandBanPick = _1 as RawBattleCommandBanPick;
			if (rawBattleCommandBanPick.UsedPublicBanPickTimeOut != 0)
			{
				m_battle._0024OXA(rawBattleCommandBanPick._0024Mdd(), rawBattleCommandBanPick.UsedPublicBanPickTimeOut);
			}
			else
			{
				uint num2 = m_battle._0024oXA(rawBattleCommandBanPick._0024Mdd());
				if (num2 != 0)
				{
					rawBattleCommandBanPick._0024AIb(num2);
				}
			}
			if (rawBattleCommandBanPick.ExecuteTime == 0L)
			{
				rawBattleCommandBanPick.ExecuteTime = DateTime.Now.Ticks;
			}
			return m_battle._0024ZsC(rawBattleCommandBanPick._0024Mdd(), rawBattleCommandBanPick.BanPickType, rawBattleCommandBanPick.TargetCharIds, rawBattleCommandBanPick.ExecuteTime, out _1, ref rawBattleCommandBanPick.PickedCharInfos);
		}
		case BattleCommandType.SetFirstAction:
		{
			RawBattleCommandSetFirstAction rawBattleCommandSetFirstAction = _1 as RawBattleCommandSetFirstAction;
			if (rawBattleCommandSetFirstAction.ExecuteTime == 0L)
			{
				rawBattleCommandSetFirstAction.ExecuteTime = DateTime.Now.Ticks;
			}
			return m_battle._0024cSC(rawBattleCommandSetFirstAction._0024Mdd(), rawBattleCommandSetFirstAction.IsFirstAction, rawBattleCommandSetFirstAction.ExecuteTime, out _1);
		}
		case BattleCommandType.UpdatePrepareTeam:
		{
			RawBattleCommandUpdatePrepareTeam rawBattleCommandUpdatePrepareTeam = _1 as RawBattleCommandUpdatePrepareTeam;
			if (rawBattleCommandUpdatePrepareTeam.ExecuteTime == 0L)
			{
				rawBattleCommandUpdatePrepareTeam.ExecuteTime = DateTime.Now.Ticks;
			}
			return m_battle._0024dSC(rawBattleCommandUpdatePrepareTeam._0024Mdd(), rawBattleCommandUpdatePrepareTeam.BoxCharIds, rawBattleCommandUpdatePrepareTeam.ExecuteTime, out _1);
		}
		case BattleCommandType.CardExchangeHandCard:
		{
			RawBattleCommandCardExchangeHandCard rawBattleCommandCardExchangeHandCard = _1 as RawBattleCommandCardExchangeHandCard;
			if (rawBattleCommandCardExchangeHandCard.ExecuteTime == 0L)
			{
				rawBattleCommandCardExchangeHandCard.ExecuteTime = DateTime.Now.Ticks;
			}
			return m_battle._0024tzC(rawBattleCommandCardExchangeHandCard._0024Mdd(), rawBattleCommandCardExchangeHandCard.InstanceCardIds, rawBattleCommandCardExchangeHandCard.ExecuteTime, out _1);
		}
		case BattleCommandType.CardPlayCard:
		{
			RawBattleCommandCardPlayCard rawBattleCommandCardPlayCard = _1 as RawBattleCommandCardPlayCard;
			if (rawBattleCommandCardPlayCard.FightStep != m_battle._0024GUC())
			{
				_1 = 1054;
				return false;
			}
			return m_battle._0024QWA(rawBattleCommandCardPlayCard._0024Mdd(), rawBattleCommandCardPlayCard.CardInstanceId, rawBattleCommandCardPlayCard.ExtraIntParam, rawBattleCommandCardPlayCard.Pos1, rawBattleCommandCardPlayCard.Pos2, out _1);
		}
		case BattleCommandType.CardEndTurn:
		{
			RawBattleCommandCardEndTurn rawBattleCommandCardEndTurn = _1 as RawBattleCommandCardEndTurn;
			if (rawBattleCommandCardEndTurn.FightStep != m_battle._0024GUC())
			{
				_1 = 1054;
				return false;
			}
			if (rawBattleCommandCardEndTurn.NextTurnInputTimeout > 0)
			{
				m_battle._0024PXA(rawBattleCommandCardEndTurn.NextTurnInputTimeout);
			}
			else
			{
				int num3 = m_battle._0024qXA(rawBattleCommandCardEndTurn._0024Mdd());
				if (num3 > 0)
				{
					rawBattleCommandCardEndTurn.NextTurnInputTimeout = num3;
					m_battle._0024PXA(rawBattleCommandCardEndTurn.NextTurnInputTimeout);
				}
			}
			if (rawBattleCommandCardEndTurn.ExecuteTime == 0L)
			{
				rawBattleCommandCardEndTurn.ExecuteTime = DateTime.Now.Ticks;
			}
			return m_battle._0024sWA(rawBattleCommandCardEndTurn._0024Mdd(), rawBattleCommandCardEndTurn.TeamId, out _1);
		}
		case BattleCommandType.CardCastMonsterRefinerSpell:
		{
			RawBattleCommandCardCastMonsterRefinerSpell rawBattleCommandCardCastMonsterRefinerSpell = _1 as RawBattleCommandCardCastMonsterRefinerSpell;
			if (rawBattleCommandCardCastMonsterRefinerSpell.FightStep != m_battle._0024GUC())
			{
				_1 = 1054;
				return false;
			}
			return m_battle._0024SWA(rawBattleCommandCardCastMonsterRefinerSpell._0024Mdd(), rawBattleCommandCardCastMonsterRefinerSpell.Pos1, rawBattleCommandCardCastMonsterRefinerSpell.Pos2, rawBattleCommandCardCastMonsterRefinerSpell.ExtraIntParam, out _1);
		}
		case BattleCommandType.GMCmd:
		{
			RawBattleCommandGMCmd rawBattleCommandGMCmd = _1 as RawBattleCommandGMCmd;
			if (rawBattleCommandGMCmd.FightStep != m_battle._0024GUC())
			{
				_1 = 1054;
				return false;
			}
			return m_battle._0024tWA(rawBattleCommandGMCmd._0024Mdd(), rawBattleCommandGMCmd.StrCmd, out _1);
		}
		case BattleCommandType.SetReInforceActorInFormation:
		{
			RawBattleCommandSetReInforceActorInFormation rawBattleCommandSetReInforceActorInFormation = _1 as RawBattleCommandSetReInforceActorInFormation;
			return m_battle._0024ntC(rawBattleCommandSetReInforceActorInFormation._0024Mdd(), rawBattleCommandSetReInforceActorInFormation.CharId, rawBattleCommandSetReInforceActorInFormation.SkillId, rawBattleCommandSetReInforceActorInFormation.SkinId, rawBattleCommandSetReInforceActorInFormation.Star, out _1);
		}
		case BattleCommandType.RemoveReInforceActorInFormation:
		{
			RawBattleCommandRemoveReInforceActorInFormation rawBattleCommandRemoveReInforceActorInFormation = _1 as RawBattleCommandRemoveReInforceActorInFormation;
			return m_battle._0024otC(rawBattleCommandRemoveReInforceActorInFormation._0024Mdd(), rawBattleCommandRemoveReInforceActorInFormation.CharId, rawBattleCommandRemoveReInforceActorInFormation.SkillId, out _1);
		}
		case BattleCommandType.MoveReInforceActorInFormation:
		{
			RawBattleCommandMoveReInforceActorInFormation rawBattleCommandMoveReInforceActorInFormation = _1 as RawBattleCommandMoveReInforceActorInFormation;
			return m_battle._0024ptC(rawBattleCommandMoveReInforceActorInFormation._0024Mdd(), rawBattleCommandMoveReInforceActorInFormation.SkillId1, rawBattleCommandMoveReInforceActorInFormation.SkillId2, out _1);
		}
		default:
			throw new ArgumentOutOfRangeException();
		}
	}
}
