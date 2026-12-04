using System;

namespace cfg.AI;

[Flags]
public enum DetectFlag
{
	Enemy = 1,
	Neutral = 2,
	Friend = 4
}
