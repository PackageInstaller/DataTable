using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Flags]
public enum EDetectWorldType
{
	[InspectorName("大世界")]
	World = 2,
	[InspectorName("肉鸽")]
	Rogue = 0x20,
	[InspectorName("奇波对战")]
	KiboDuel = 0x2000,
	[InspectorName("巢穴玩法场景")]
	NestCoop = 0x400000
}
