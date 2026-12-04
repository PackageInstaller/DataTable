using System;
using UnityEngine;

namespace IQIGame.Onigao.Logic;

[Flags]
public enum ETargetRelation
{
	None = 0,
	[InspectorName("自己")]
	Self = 1,
	[InspectorName("除自己外友军")]
	Friend = 2,
	[InspectorName("敌军")]
	Enemy = 4,
	[InspectorName("召唤者")]
	Summoner = 8,
	[InspectorName("己方队伍全体")]
	OurSide = Self | Friend
}
