using System;

namespace Lens.UIOutline.UIFX;

[Flags]
public enum PerformanceHint
{
	Default = 0,
	UseLessPrecision = 1,
	UseMorePrecision = 2,
	AllowDownsampling = 4
}
