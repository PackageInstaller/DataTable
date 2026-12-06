using System;

namespace RenderObjectsIdMask;

[Flags]
public enum RenderingLayerIDMask
{
	Nothing = 0,
	Everything = -1,
	ID_0 = 0x1000000,
	ID_1 = 0x2000000,
	ID_2 = 0x4000000,
	ID_3 = 0x8000000,
	ID_4 = 0x10000000,
	ID_5 = 0x20000000,
	ID_6 = 0x40000000,
	ID_7 = int.MinValue
}
