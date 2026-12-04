using System;

namespace CSnap.Client;

[Flags]
public enum EHitType
{
	None = 0,
	LightHit = 2,
	HeavyHit = 4,
	WeakShot = 8
}
