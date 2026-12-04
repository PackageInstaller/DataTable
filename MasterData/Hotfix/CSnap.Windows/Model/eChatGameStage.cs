using System;

namespace Model;

[Flags]
public enum eChatGameStage
{
	All = 0,
	InLobby = 1,
	InTeam = 2,
	InGame = 4
}
