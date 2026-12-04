using System;

namespace CSnap.Client;

[Flags]
public enum AssetType
{
	None = 0,
	Role = 1,
	Monster = 2,
	Interact = 4,
	Scene = 8,
	VFX = 0x10
}
