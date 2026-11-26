using System;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Flags]
public enum EBiologyOrder
{
	Base = 0,
	Part = 1,
	Material = 2,
	Shadow = Part | Material,
	Addition = 4,
	Lowest = Part | Addition
}
