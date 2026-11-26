using System;

namespace Lens.Gameplay.Managers;

[Flags]
public enum ECompareResult
{
	Equal = 0,
	Greater = 0x400,
	Less = 0x800
}
