using System;

namespace Model;

[Flags]
public enum eChatCfgType
{
	All = 0,
	Private = 1,
	World = 2,
	Team = 4,
	Count = Private | World
}
