using System;

namespace IQIGame.Onigao.GamePlay;

[Flags]
public enum GameplayVisibilityOwner
{
	None = 0,
	Battle = 1,
	Story = 2,
	Lottery = 4,
	MiniGame = 8,
	EntityInteraction = 0x10
}
