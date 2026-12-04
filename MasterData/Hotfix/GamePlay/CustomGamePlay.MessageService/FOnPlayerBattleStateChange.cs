namespace CustomGamePlay.MessageService;

public struct FOnPlayerBattleStateChange
{
	public uint PlayerID;

	public EPlayerCombatState prevState;

	public EPlayerCombatState newState;
}
