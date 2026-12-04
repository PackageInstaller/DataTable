namespace CSnap.Client;

public enum eReportSource : short
{
	None = 0,
	BattleSettle = 1,
	LobbyChat = BattleSettle,
	Other = 2
}
