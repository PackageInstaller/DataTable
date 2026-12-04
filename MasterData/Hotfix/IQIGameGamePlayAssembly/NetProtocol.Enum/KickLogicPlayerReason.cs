namespace NetProtocol.Enum;

public enum KickLogicPlayerReason : sbyte
{
	Default = 0,
	LogIn = 1,
	LogOut = 2,
	ServerDisconnect = 3,
	ServerStop = 4,
	EnterLevel = 10,
	ExitLevel = 11,
	EnterBattle = 20,
	ExitBattle = 21
}
