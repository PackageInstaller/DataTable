using System;

namespace CustomGamePlay;

[Flags]
public enum EGameHostileMode : byte
{
	None = 0,
	Camp = 2,
	Group = 4,
	All = Camp | Group
}
