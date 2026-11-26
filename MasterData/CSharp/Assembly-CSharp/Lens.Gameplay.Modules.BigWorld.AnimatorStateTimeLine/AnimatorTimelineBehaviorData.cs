using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

[Serializable]
[AzurConfigInterface(typeof(IConfigAnimatorTimelineBehaviorData))]
public class AnimatorTimelineBehaviorData : ScriptableObject
{
	public enum EEffectBlendType
	{
		StateName,
		Param
	}

	public enum EEffectCompareType
	{
		Ignore = -1,
		[InspectorName(">")]
		Greater,
		[InspectorName(">=")]
		GreaterEqual,
		[InspectorName("<")]
		Less,
		[InspectorName("<=")]
		LessEqual,
		[InspectorName("(x,y)")]
		InRangeEE,
		[InspectorName("(x,y]")]
		InRangeEI,
		[InspectorName("[x,y]")]
		InRangeII,
		[InspectorName("[x,y)")]
		InRangeIE
	}

	[Serializable]
	public struct EffectCondition
	{
		public EEffectCompareType compareType;

		public string compareName;

		public float compareValue;

		public Vector2 compareRange;

		public bool Pass(float value)
		{
			switch (compareType)
			{
			case EEffectCompareType.Ignore:
				return true;
			case EEffectCompareType.Greater:
				return value > compareValue;
			case EEffectCompareType.GreaterEqual:
				return value >= compareValue;
			case EEffectCompareType.Less:
				return value < compareValue;
			case EEffectCompareType.LessEqual:
				return value <= compareValue;
			case EEffectCompareType.InRangeEE:
				if (compareRange.x < value)
				{
					return value < compareRange.y;
				}
				return false;
			case EEffectCompareType.InRangeEI:
				if (compareRange.x < value)
				{
					return value <= compareRange.y;
				}
				return false;
			case EEffectCompareType.InRangeII:
				if (compareRange.x <= value)
				{
					return value <= compareRange.y;
				}
				return false;
			case EEffectCompareType.InRangeIE:
				if (compareRange.x <= value)
				{
					return value < compareRange.y;
				}
				return false;
			default:
				return true;
			}
		}
	}

	public string behaviorType;

	public int startFrame;

	public int frameCount;

	public float canStartWeight;

	public float canStopWeight;

	public int delayEffectFrame;

	public EEffectBlendType effectBlendType;

	public int childMotionMask = -1;

	public List<EffectCondition> effectConditions = new List<EffectCondition>();
}
