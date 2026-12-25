using System;

namespace BlackJack.ProjectU.Common;

[Serializable]
public enum ChatChannelType
{
	Wisper = 1,
	Team,
	Guild,
	World,
	System,
	Danmaku,
	Recruit
}
