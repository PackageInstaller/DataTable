using System;

namespace BlackJack.ProjectU.UI;

[Flags]
public enum MessageBoxShowingBtn
{
	None = 0,
	Ensure = 1,
	Cancel = 2,
	Toggle = 4
}
