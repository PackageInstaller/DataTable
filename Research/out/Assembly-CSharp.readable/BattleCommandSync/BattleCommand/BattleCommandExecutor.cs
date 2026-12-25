using System;
using BlackJack.ProjectU.Common;

namespace BattleCommandSync.BattleCommand;

public class BattleCommandExecutor
{
	protected readonly BattleBase m_battle;

	public BattleCommandExecutor(BattleBase p1)
	{
		m_battle = p1;
	}

	public virtual bool CheckCommandExec(IRawBattleCommand p1, out int p2)
	{
		switch (p1._0024rId())
		{
		case BattleCommandType.Echo:
			p2 = 0;
			return true;
		case BattleCommandType.SetPlayerActorInFormation:
		{
			RawBattleCommandSetPlayerActorInFormation rawBattleCommandSetPlayerActorInFormation = p1 as RawBattleCommandSetPlayerActorInFormation;
			return m_battle._0024jYC(rawBattleCommandSetPlayerActorInFormation._0024QId(), rawBattleCommandSetPlayerActorInFormation.CharInstanceInfo, rawBattleCommandSetPlayerActorInFormation.Location, out p2);
		}
		case BattleCommandType.RemovePlayerActorInFormation:
		{
			RawBattleCommandRemovePlayerActorInFormation rawBattleCommandRemovePlayerActorInFormation = p1 as RawBattleCommandRemovePlayerActorInFormation;
			return m_battle._0024vWA(rawBattleCommandRemovePlayerActorInFormation._0024QId(), rawBattleCommandRemovePlayerActorInFormation.ActorId, Grid2D.Null, out p2);
		}
		case BattleCommandType.MovePlayerActorInFormation:
		{
			RawBattleCommandMovePlayerActorInFormation rawBattleCommandMovePlayerActorInFormation = p1 as RawBattleCommandMovePlayerActorInFormation;
			return m_battle._0024lYC(rawBattleCommandMovePlayerActorInFormation._0024QId(), rawBattleCommandMovePlayerActorInFormation.ActorId, rawBattleCommandMovePlayerActorInFormation.Location, out p2);
		}
		case BattleCommandType.FormationConfirm:
		{
			RawBattleCommandFormationConfirm rawBattleCommandFormationConfirm = p1 as RawBattleCommandFormationConfirm;
			if (rawBattleCommandFormationConfirm.ExecuteTime == 0L)
			{
				rawBattleCommandFormationConfirm.ExecuteTime = DateTime.Now.Ticks;
			}
			return m_battle._0024tYC(rawBattleCommandFormationConfirm._0024QId(), out p2);
		}
		case BattleCommandType.CancelFormationConfirm:
		{
			RawBattleCommandCancelFormationConfirm rawBattleCommandCancelFormationConfirm = p1 as RawBattleCommandCancelFormationConfirm;
			return m_battle._0024oyC(rawBattleCommandCancelFormationConfirm._0024QId(), out p2);
		}
		case BattleCommandType.SelectSkill:
		{
			p2 = 0;
			RawBattleCommandActorSelectSkill rawBattleCommandActorSelectSkill = p1 as RawBattleCommandActorSelectSkill;
			if (rawBattleCommandActorSelectSkill.SkillType == SkillTypeEnum.PositiveSkill)
			{
				if (rawBattleCommandActorSelectSkill.IsSelect)
				{
					m_battle._0024fxA(rawBattleCommandActorSelectSkill._0024QId(), rawBattleCommandActorSelectSkill.ActorId, rawBattleCommandActorSelectSkill.SkillId, out p2);
				}
				else
				{
					m_battle._0024gxA(rawBattleCommandActorSelectSkill._0024QId(), rawBattleCommandActorSelectSkill.ActorId, rawBattleCommandActorSelectSkill.SkillId, out p2);
				}
			}
			else if (rawBattleCommandActorSelectSkill.SkillType == SkillTypeEnum.PassiveSkill)
			{
				if (rawBattleCommandActorSelectSkill.IsSelect)
				{
					m_battle._0024GxA(rawBattleCommandActorSelectSkill._0024QId(), rawBattleCommandActorSelectSkill.ActorId, rawBattleCommandActorSelectSkill.SkillId, out p2);
				}
				else
				{
					m_battle._0024hxA(rawBattleCommandActorSelectSkill._0024QId(), rawBattleCommandActorSelectSkill.ActorId, rawBattleCommandActorSelectSkill.SkillId, out p2);
				}
			}
			return p2 == 0;
		}
		case BattleCommandType.CastSkill:
		{
			RawBattleCommandActorCastSkill rawBattleCommandActorCastSkill = p1 as RawBattleCommandActorCastSkill;
			if (rawBattleCommandActorCastSkill.FightStep != m_battle._0024Jad())
			{
				p2 = 1054;
				return false;
			}
			foreach (BattleActorChar item in m_battle._0024QVC())
			{
				if (item is BattleActorPlayer battleActorPlayer2 && battleActorPlayer2._0024NKC() && battleActorPlayer2._0024wgC() != rawBattleCommandActorCastSkill.ActorId)
				{
					m_battle._0024BxA(battleActorPlayer2._0024sKC(), battleActorPlayer2._0024wgC());
				}
			}
			if (!m_battle._0024AxA(rawBattleCommandActorCastSkill._0024QId(), rawBattleCommandActorCastSkill.ActorId))
			{
				p2 = 1009;
				return false;
			}
			m_battle._0024Ved(rawBattleCommandActorCastSkill.ActorId)?._0024EIC();
			if (rawBattleCommandActorCastSkill.UsedPublicInputTimeOut != 0)
			{
				m_battle._0024iyA(rawBattleCommandActorCastSkill._0024QId(), rawBattleCommandActorCastSkill.UsedPublicInputTimeOut);
			}
			else
			{
				uint num4 = m_battle._0024HyA(rawBattleCommandActorCastSkill._0024QId());
				if (num4 != 0)
				{
					rawBattleCommandActorCastSkill._0024Hjb(num4);
				}
			}
			if (rawBattleCommandActorCastSkill.ExecuteTime == 0L)
			{
				rawBattleCommandActorCastSkill.ExecuteTime = DateTime.Now.Ticks;
			}
			return m_battle._0024CxA(rawBattleCommandActorCastSkill._0024QId(), rawBattleCommandActorCastSkill.ActorId, rawBattleCommandActorCastSkill.SkillId, rawBattleCommandActorCastSkill.MoveLocation, rawBattleCommandActorCastSkill.CastLocation1, rawBattleCommandActorCastSkill.CastLocation2, out p2);
		}
		case BattleCommandType.Wait:
		{
			RawBattleCommandActorWait rawBattleCommandActorWait = p1 as RawBattleCommandActorWait;
			if (rawBattleCommandActorWait.FightStep != m_battle._0024Jad())
			{
				p2 = 1054;
				return false;
			}
			foreach (BattleActorChar item2 in m_battle._0024QVC())
			{
				if (item2 is BattleActorPlayer battleActorPlayer && battleActorPlayer._0024NKC() && battleActorPlayer._0024wgC() != rawBattleCommandActorWait.ActorId)
				{
					m_battle._0024BxA(battleActorPlayer._0024sKC(), battleActorPlayer._0024wgC());
				}
			}
			if (!m_battle._0024AxA(rawBattleCommandActorWait._0024QId(), rawBattleCommandActorWait.ActorId))
			{
				p2 = 1009;
				return false;
			}
			m_battle._0024Ved(rawBattleCommandActorWait.ActorId)?._0024EIC();
			if (rawBattleCommandActorWait.UsedPublicInputTimeOut != 0)
			{
				m_battle._0024iyA(rawBattleCommandActorWait._0024QId(), rawBattleCommandActorWait.UsedPublicInputTimeOut);
			}
			else
			{
				uint num = m_battle._0024HyA(rawBattleCommandActorWait._0024QId());
				if (num != 0)
				{
					rawBattleCommandActorWait._0024ijb(num);
				}
			}
			if (rawBattleCommandActorWait.ExecuteTime == 0L)
			{
				rawBattleCommandActorWait.ExecuteTime = DateTime.Now.Ticks;
			}
			return m_battle._0024dxA(rawBattleCommandActorWait._0024QId(), rawBattleCommandActorWait.ActorId, rawBattleCommandActorWait.MoveLocation, out p2);
		}
		case BattleCommandType.SetTrusteeship:
		{
			RawBattleCommandSetTrusteeship rawBattleCommandSetTrusteeship = p1 as RawBattleCommandSetTrusteeship;
			m_battle._0024ExA(rawBattleCommandSetTrusteeship._0024QId(), rawBattleCommandSetTrusteeship.IsTrusteeship);
			p2 = 0;
			return true;
		}
		case BattleCommandType.GiveUp:
		{
			RawBattleCommandGiveUp rawBattleCommandGiveUp = p1 as RawBattleCommandGiveUp;
			return m_battle._0024XEd(rawBattleCommandGiveUp._0024QId(), rawBattleCommandGiveUp.GiveUpType, out p2);
		}
		case BattleCommandType.SetBattleAssist:
		{
			RawBattleCommandSetBattleAssist rawBattleCommandSetBattleAssist = p1 as RawBattleCommandSetBattleAssist;
			ControllerId p3 = rawBattleCommandSetBattleAssist._0024QId();
			return m_battle._0024Sdd(p3, rawBattleCommandSetBattleAssist.BattleAssistId, out p2);
		}
		case BattleCommandType.ConnectStatusUpdate:
		{
			RawBattleCommandConnectStatusUpdate rawBattleCommandConnectStatusUpdate = p1 as RawBattleCommandConnectStatusUpdate;
			p2 = 0;
			m_battle._0024mEC(rawBattleCommandConnectStatusUpdate._0024QId(), rawBattleCommandConnectStatusUpdate.IsConnected);
			return true;
		}
		case BattleCommandType.StartTeamQuitVote:
		{
			RawBattleCommandStartTeamQuitVote rawBattleCommandStartTeamQuitVote = p1 as RawBattleCommandStartTeamQuitVote;
			p2 = 0;
			return m_battle._0024Rfd(rawBattleCommandStartTeamQuitVote._0024QId(), out p2);
		}
		case BattleCommandType.JoinTeamQuitVote:
		{
			RawBattleCommandJoinTeamQuitVote rawBattleCommandJoinTeamQuitVote = p1 as RawBattleCommandJoinTeamQuitVote;
			p2 = 0;
			return m_battle._0024Sfd(rawBattleCommandJoinTeamQuitVote._0024QId(), rawBattleCommandJoinTeamQuitVote.Status, out p2);
		}
		case BattleCommandType.GetReady:
		{
			RawBattleCommandGetReady rawBattleCommandGetReady = p1 as RawBattleCommandGetReady;
			if (rawBattleCommandGetReady.GetReadyTime == 0L)
			{
				rawBattleCommandGetReady._0024Ijb(DateTime.Now.Ticks);
			}
			return m_battle._0024nyA(rawBattleCommandGetReady._0024QId(), rawBattleCommandGetReady.GetReadyTime, out p2);
		}
		case BattleCommandType.BanPick:
		{
			RawBattleCommandBanPick rawBattleCommandBanPick = p1 as RawBattleCommandBanPick;
			if (rawBattleCommandBanPick.UsedPublicBanPickTimeOut != 0)
			{
				m_battle._0024kyA(rawBattleCommandBanPick._0024QId(), rawBattleCommandBanPick.UsedPublicBanPickTimeOut);
			}
			else
			{
				uint num2 = m_battle._0024JyA(rawBattleCommandBanPick._0024QId());
				if (num2 != 0)
				{
					rawBattleCommandBanPick._0024jjb(num2);
				}
			}
			if (rawBattleCommandBanPick.ExecuteTime == 0L)
			{
				rawBattleCommandBanPick.ExecuteTime = DateTime.Now.Ticks;
			}
			return m_battle._0024CyC(rawBattleCommandBanPick._0024QId(), rawBattleCommandBanPick.BanPickType, rawBattleCommandBanPick.TargetCharIds, rawBattleCommandBanPick.ExecuteTime, out p2, ref rawBattleCommandBanPick.PickedCharInfos);
		}
		case BattleCommandType.SetFirstAction:
		{
			RawBattleCommandSetFirstAction rawBattleCommandSetFirstAction = p1 as RawBattleCommandSetFirstAction;
			if (rawBattleCommandSetFirstAction.ExecuteTime == 0L)
			{
				rawBattleCommandSetFirstAction.ExecuteTime = DateTime.Now.Ticks;
			}
			return m_battle._0024fyC(rawBattleCommandSetFirstAction._0024QId(), rawBattleCommandSetFirstAction.IsFirstAction, rawBattleCommandSetFirstAction.ExecuteTime, out p2);
		}
		case BattleCommandType.UpdatePrepareTeam:
		{
			RawBattleCommandUpdatePrepareTeam rawBattleCommandUpdatePrepareTeam = p1 as RawBattleCommandUpdatePrepareTeam;
			if (rawBattleCommandUpdatePrepareTeam.ExecuteTime == 0L)
			{
				rawBattleCommandUpdatePrepareTeam.ExecuteTime = DateTime.Now.Ticks;
			}
			return m_battle._0024gyC(rawBattleCommandUpdatePrepareTeam._0024QId(), rawBattleCommandUpdatePrepareTeam.BoxCharIds, rawBattleCommandUpdatePrepareTeam.ExecuteTime, out p2);
		}
		case BattleCommandType.CardExchangeHandCard:
		{
			RawBattleCommandCardExchangeHandCard rawBattleCommandCardExchangeHandCard = p1 as RawBattleCommandCardExchangeHandCard;
			if (rawBattleCommandCardExchangeHandCard.ExecuteTime == 0L)
			{
				rawBattleCommandCardExchangeHandCard.ExecuteTime = DateTime.Now.Ticks;
			}
			return m_battle._0024xEd(rawBattleCommandCardExchangeHandCard._0024QId(), rawBattleCommandCardExchangeHandCard.InstanceCardIds, rawBattleCommandCardExchangeHandCard.ExecuteTime, out p2);
		}
		case BattleCommandType.CardPlayCard:
		{
			RawBattleCommandCardPlayCard rawBattleCommandCardPlayCard = p1 as RawBattleCommandCardPlayCard;
			if (rawBattleCommandCardPlayCard.FightStep != m_battle._0024Jad())
			{
				p2 = 1054;
				return false;
			}
			return m_battle._0024mxA(rawBattleCommandCardPlayCard._0024QId(), rawBattleCommandCardPlayCard.CardInstanceId, rawBattleCommandCardPlayCard.ExtraIntParam, rawBattleCommandCardPlayCard.Pos1, rawBattleCommandCardPlayCard.Pos2, out p2);
		}
		case BattleCommandType.CardEndTurn:
		{
			RawBattleCommandCardEndTurn rawBattleCommandCardEndTurn = p1 as RawBattleCommandCardEndTurn;
			if (rawBattleCommandCardEndTurn.FightStep != m_battle._0024Jad())
			{
				p2 = 1054;
				return false;
			}
			if (rawBattleCommandCardEndTurn.NextTurnInputTimeout > 0)
			{
				m_battle._0024lyA(rawBattleCommandCardEndTurn.NextTurnInputTimeout);
			}
			else
			{
				int num3 = m_battle._0024LyA(rawBattleCommandCardEndTurn._0024QId());
				if (num3 > 0)
				{
					rawBattleCommandCardEndTurn.NextTurnInputTimeout = num3;
					m_battle._0024lyA(rawBattleCommandCardEndTurn.NextTurnInputTimeout);
				}
			}
			if (rawBattleCommandCardEndTurn.ExecuteTime == 0L)
			{
				rawBattleCommandCardEndTurn.ExecuteTime = DateTime.Now.Ticks;
			}
			return m_battle._0024NxA(rawBattleCommandCardEndTurn._0024QId(), rawBattleCommandCardEndTurn.TeamId, out p2);
		}
		case BattleCommandType.CardCastMonsterRefinerSpell:
		{
			RawBattleCommandCardCastMonsterRefinerSpell rawBattleCommandCardCastMonsterRefinerSpell = p1 as RawBattleCommandCardCastMonsterRefinerSpell;
			if (rawBattleCommandCardCastMonsterRefinerSpell.FightStep != m_battle._0024Jad())
			{
				p2 = 1054;
				return false;
			}
			return m_battle._0024oxA(rawBattleCommandCardCastMonsterRefinerSpell._0024QId(), rawBattleCommandCardCastMonsterRefinerSpell.Pos1, rawBattleCommandCardCastMonsterRefinerSpell.Pos2, rawBattleCommandCardCastMonsterRefinerSpell.ExtraIntParam, out p2);
		}
		case BattleCommandType.GMCmd:
		{
			RawBattleCommandGMCmd rawBattleCommandGMCmd = p1 as RawBattleCommandGMCmd;
			if (rawBattleCommandGMCmd.FightStep != m_battle._0024Jad())
			{
				p2 = 1054;
				return false;
			}
			return m_battle._0024OxA(rawBattleCommandGMCmd._0024QId(), rawBattleCommandGMCmd.StrCmd, out p2);
		}
		case BattleCommandType.SetReInforceActorInFormation:
		{
			RawBattleCommandSetReInforceActorInFormation rawBattleCommandSetReInforceActorInFormation = p1 as RawBattleCommandSetReInforceActorInFormation;
			return m_battle._0024qYC(rawBattleCommandSetReInforceActorInFormation._0024QId(), rawBattleCommandSetReInforceActorInFormation.CharId, rawBattleCommandSetReInforceActorInFormation.SkillId, rawBattleCommandSetReInforceActorInFormation.SkinId, rawBattleCommandSetReInforceActorInFormation.Star, out p2);
		}
		case BattleCommandType.RemoveReInforceActorInFormation:
		{
			RawBattleCommandRemoveReInforceActorInFormation rawBattleCommandRemoveReInforceActorInFormation = p1 as RawBattleCommandRemoveReInforceActorInFormation;
			return m_battle._0024rYC(rawBattleCommandRemoveReInforceActorInFormation._0024QId(), rawBattleCommandRemoveReInforceActorInFormation.CharId, rawBattleCommandRemoveReInforceActorInFormation.SkillId, out p2);
		}
		case BattleCommandType.MoveReInforceActorInFormation:
		{
			RawBattleCommandMoveReInforceActorInFormation rawBattleCommandMoveReInforceActorInFormation = p1 as RawBattleCommandMoveReInforceActorInFormation;
			return m_battle._0024sYC(rawBattleCommandMoveReInforceActorInFormation._0024QId(), rawBattleCommandMoveReInforceActorInFormation.SkillId1, rawBattleCommandMoveReInforceActorInFormation.SkillId2, out p2);
		}
		default:
			throw new ArgumentOutOfRangeException();
		}
	}
}
