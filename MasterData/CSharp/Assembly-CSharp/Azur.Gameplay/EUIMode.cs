using System;

namespace Azur.Gameplay;

[Flags]
public enum EUIMode
{
	Coexist = 1,
	Exclusive = 2,
	Replace = 4,
	Simple = 8
}
