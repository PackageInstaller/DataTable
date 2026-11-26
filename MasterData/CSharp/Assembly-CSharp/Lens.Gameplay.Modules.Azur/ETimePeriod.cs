using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Flags]
public enum ETimePeriod
{
	None = 0,
	[InspectorName("早上（6-10点）")]
	Morning = 1,
	[InspectorName("中午（10-14点）")]
	Noon = 2,
	[InspectorName("下午（14-18点）")]
	Afternoon = 4,
	[InspectorName("傍晚（18-20点）")]
	Evening = 8,
	[InspectorName("晚上（20-次日6点）")]
	Night = 0x10
}
