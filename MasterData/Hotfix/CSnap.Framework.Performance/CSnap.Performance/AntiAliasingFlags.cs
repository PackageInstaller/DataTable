using System;

namespace CSnap.Performance;

[Flags]
public enum AntiAliasingFlags
{
	Disable = 0,
	MSAA = 1,
	FXAA = 2
}
