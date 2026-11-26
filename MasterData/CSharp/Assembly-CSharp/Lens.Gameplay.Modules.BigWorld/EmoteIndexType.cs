using System;
using System.ComponentModel;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public enum EmoteIndexType
{
	[Description("无(None)")]
	[InspectorName("无(None)")]
	None = -1,
	[Description("通常(Normal)")]
	[InspectorName("通常(Normal)")]
	Normal = 1,
	[Description("凶狠(Fierce)")]
	[InspectorName("凶狠(Fierce)")]
	Fierce = 2,
	[Description("警觉(Alertness)")]
	[InspectorName("警觉(Alertness)")]
	Alertness = 3,
	[Description("眩晕(Vertigo)")]
	[InspectorName("眩晕(Vertigo)")]
	Vertigo = 4,
	[Description("开心(Happy)")]
	[InspectorName("开心(Happy)")]
	Happy = 5,
	[Description("恐惧(Fear)")]
	[InspectorName("恐惧(Fear)")]
	Fear = 6,
	[Description("哭泣(Weep)")]
	[InspectorName("哭泣(Weep)")]
	Weep = 7,
	[Description("星星眼(LovelyWink)")]
	[InspectorName("星星眼(LovelyWink)")]
	LovelyWink = 8,
	[Description("喜悦(Joy)")]
	[InspectorName("喜悦(Joy)")]
	Joy = 9,
	[Description("痛苦(Pain)")]
	[InspectorName("痛苦(Pain)")]
	Pain = 10,
	[Description("睡觉(Sleep)")]
	[InspectorName("睡觉(Sleep)")]
	Sleep = 11,
	[Description("个性表情1(Personality1)")]
	[InspectorName("个性表情1(Personality1)")]
	Personality1 = 13,
	[Description("个性表情2(Personality2)")]
	[InspectorName("个性表情2(Personality2)")]
	Personality2 = 14,
	[Description("个性表情3(Personality3)")]
	[InspectorName("个性表情3(Personality3)")]
	Personality3 = 15
}
