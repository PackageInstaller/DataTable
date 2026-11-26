using System;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

[Serializable]
public class AnimatorTimelineCountAudioEntry
{
	public string audioEventName = "";

	public string audioEventName_3P = "";

	public AnimatorTimelineBehaviorData.EEffectCompareType compareType = AnimatorTimelineBehaviorData.EEffectCompareType.Ignore;

	public int compareValue;

	public int compareRangeX;

	public int compareRangeY;

	public bool Pass(int value)
	{
		switch (compareType)
		{
		case AnimatorTimelineBehaviorData.EEffectCompareType.Ignore:
			return true;
		case AnimatorTimelineBehaviorData.EEffectCompareType.Greater:
			return value > compareValue;
		case AnimatorTimelineBehaviorData.EEffectCompareType.GreaterEqual:
			return value >= compareValue;
		case AnimatorTimelineBehaviorData.EEffectCompareType.Less:
			return value < compareValue;
		case AnimatorTimelineBehaviorData.EEffectCompareType.LessEqual:
			return value <= compareValue;
		case AnimatorTimelineBehaviorData.EEffectCompareType.InRangeEE:
			if (compareRangeX < value)
			{
				return value < compareRangeY;
			}
			return false;
		case AnimatorTimelineBehaviorData.EEffectCompareType.InRangeEI:
			if (compareRangeX < value)
			{
				return value <= compareRangeY;
			}
			return false;
		case AnimatorTimelineBehaviorData.EEffectCompareType.InRangeII:
			if (compareRangeX <= value)
			{
				return value <= compareRangeY;
			}
			return false;
		case AnimatorTimelineBehaviorData.EEffectCompareType.InRangeIE:
			if (compareRangeX <= value)
			{
				return value < compareRangeY;
			}
			return false;
		default:
			return false;
		}
	}
}
