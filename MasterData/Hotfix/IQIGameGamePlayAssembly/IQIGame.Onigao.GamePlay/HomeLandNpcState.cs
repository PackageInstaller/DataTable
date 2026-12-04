using System;

namespace IQIGame.Onigao.GamePlay;

[Flags]
public enum HomeLandNpcState
{
	Normal = 0,
	Exhausted = 2,
	Hungry = 4,
	UnHappy = 8
}
