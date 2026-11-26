using System;

namespace Lens.Gameplay.UI;

[Flags]
public enum PamiLetterTextFlag
{
	None = 0,
	NotRead = 1,
	NotReplied = 2,
	NotRewarded = 4
}
