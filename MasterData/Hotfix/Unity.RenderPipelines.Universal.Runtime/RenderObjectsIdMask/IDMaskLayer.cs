using System;

namespace RenderObjectsIdMask;

[Serializable]
public enum IDMaskLayer
{
	Nothing = 0,
	ID_0 = 16777216,
	ID_1 = 33554432,
	ID_2 = 67108864,
	ID_3 = 134217728,
	ID_4 = 268435456,
	ID_5 = 536870912,
	ID_6 = 1073741824,
	ID_7 = int.MinValue
}
