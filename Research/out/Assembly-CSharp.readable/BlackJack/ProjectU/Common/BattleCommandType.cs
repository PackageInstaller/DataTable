namespace BlackJack.ProjectU.Common;

public enum BattleCommandType
{
	Echo,
	SetPlayerActorInFormation,
	RemovePlayerActorInFormation,
	MovePlayerActorInFormation,
	FormationConfirm,
	SelectSkill,
	CastSkill,
	Wait,
	SetTrusteeship,
	GiveUp,
	SetBattleAssist,
	ConnectStatusUpdate,
	CancelFormationConfirm,
	StartTeamQuitVote,
	JoinTeamQuitVote,
	GetReady,
	BanPick,
	SetFirstAction,
	UpdatePrepareTeam,
	CardExchangeHandCard,
	CardPlayCard,
	CardEndTurn,
	CardCastMonsterRefinerSpell,
	GMCmd,
	SetReInforceActorInFormation,
	RemoveReInforceActorInFormation,
	MoveReInforceActorInFormation
}
