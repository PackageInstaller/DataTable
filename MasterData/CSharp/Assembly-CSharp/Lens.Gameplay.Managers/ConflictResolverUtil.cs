using System;
using Lens.Framework;
using Lens.Framework.Utility;

namespace Lens.Gameplay.Managers;

public class ConflictResolverUtil
{
	public static EConflictResult Resolve<TValue, TLayer>(SetterData<TValue, TLayer> existInfo, SetterData<TValue, TLayer> comingInfo, EConflictStrategy strategy, Func<SetterData<TValue, TLayer>, SetterData<TValue, TLayer>, bool> compareFunc)
	{
		bool flag = CompareUtility.SafeEquals(existInfo.layer, comingInfo.layer);
		ECompareResult eCompareResult = ECompareResult.Greater;
		if (flag)
		{
			eCompareResult = (compareFunc(comingInfo, existInfo) ? ECompareResult.Greater : ECompareResult.Less);
			if (eCompareResult == ECompareResult.Less)
			{
				return EConflictResult.OverriderAndRecalculate;
			}
			strategy = EConflictStrategy.Exclusive;
		}
		else
		{
			eCompareResult = (compareFunc(comingInfo, existInfo) ? ECompareResult.Greater : ECompareResult.Less);
		}
		return (EConflictResult)((int)eCompareResult | (int)strategy);
	}

	public static bool CompareValueDesc<TVal, TLayer>(SetterData<TVal, TLayer> left, SetterData<TVal, TLayer> right) where TVal : IComparable<TVal>
	{
		int num = left.priority - right.priority;
		if (num != 0)
		{
			return num > 0;
		}
		ref TVal value = ref left.value;
		TVal value2 = right.value;
		return value.CompareTo(value2) <= 0;
	}

	public static bool CompareValue<TVal, TLayer>(SetterData<TVal, TLayer> left, SetterData<TVal, TLayer> right)
	{
		return left.priority - right.priority >= 0;
	}

	public static IConflictResolver<TVal, TLayer> CreateDefaultResolver<TVal, TLayer>(Func<SetterData<TVal, TLayer>, SetterData<TVal, TLayer>, bool> compareFunc)
	{
		ConflictResolver<TVal, TLayer> conflictResolver = ClassManager.Get<ConflictResolver<TVal, TLayer>>();
		conflictResolver.compareFunc = compareFunc ?? new Func<SetterData<TVal, TLayer>, SetterData<TVal, TLayer>, bool>(CompareValue);
		return conflictResolver;
	}
}
