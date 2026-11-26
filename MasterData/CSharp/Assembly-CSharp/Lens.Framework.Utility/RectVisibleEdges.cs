using System;

namespace Lens.Framework.Utility;

[Flags]
public enum RectVisibleEdges
{
	None = 0,
	Top = 1,
	Bottom = 2,
	Left = 4,
	Right = 8,
	All = Top | Bottom | Left | Right
}
