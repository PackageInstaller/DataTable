using System;

namespace BlackJack.ProjectU.UI;

[Flags]
public enum YiJianLuLevelNodeConnectorDir : byte
{
	None = 0,
	Left = 1,
	Right = 2,
	Bottom = 4
}
