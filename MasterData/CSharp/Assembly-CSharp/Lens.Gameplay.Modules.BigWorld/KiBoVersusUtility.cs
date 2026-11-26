using System.Collections.Generic;
using Azur.Gameplay.Table;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Modules.BigWorld;

public static class KiBoVersusUtility
{
	public enum EElementSingleRestraintType
	{
		NoneRestraint,
		RestraintAll,
		RestraintSingle,
		BeRestraint
	}

	public const string CGrowID = "PETGROW_ID";

	public static bool IsNoneRestraint(int targetEntityElementType, List<int> elementTypes)
	{
		if (elementTypes.Count == 0)
		{
			return true;
		}
		for (int i = 0; i < elementTypes.Count; i++)
		{
			if (GetKiBoRestraintType(targetEntityElementType, elementTypes.get_Item(i)) != EElementSingleRestraintType.NoneRestraint)
			{
				return false;
			}
		}
		return true;
	}

	public static EElementSingleRestraintType GetKiBoRestraintType(int targetEntityElementType, int elementType)
	{
		TDElementType data = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(elementType);
		List<int> list = ListPool<int>.Get();
		for (int i = 0; i < data.kiboRestraint.Count; i++)
		{
			int num = data.kiboRestraint.get_Item(i).get_Item(0);
			if ((targetEntityElementType & (1 << num)) != 0)
			{
				int item = data.kiboRestraint.get_Item(i).get_Item(1);
				list.Add(item);
			}
		}
		if (list.Count == 0)
		{
			return EElementSingleRestraintType.NoneRestraint;
		}
		if (ArrayCompareTargetAllGreaterValue(list, 0))
		{
			return EElementSingleRestraintType.RestraintAll;
		}
		if (ArrayCompareTargetGreaterValue(list, 0))
		{
			return EElementSingleRestraintType.RestraintSingle;
		}
		if (ArrayCompareTargetEqualsValue(list, 0))
		{
			return EElementSingleRestraintType.NoneRestraint;
		}
		list.Clear();
		ListPool<int>.Release(list);
		return EElementSingleRestraintType.BeRestraint;
	}

	private static bool ArrayCompareTargetEqualsValue(List<int> arrayValue, int targetValue)
	{
		for (int i = 0; i < arrayValue.Count; i++)
		{
			if (arrayValue.get_Item(i) != targetValue)
			{
				return false;
			}
		}
		return true;
	}

	private static bool ArrayCompareTargetGreaterValue(List<int> arrayValue, int targetValue)
	{
		for (int i = 0; i < arrayValue.Count; i++)
		{
			if (arrayValue.get_Item(i) > targetValue)
			{
				return true;
			}
		}
		return false;
	}

	private static bool ArrayCompareTargetAllGreaterValue(List<int> arrayValue, int targetValue)
	{
		for (int i = 0; i < arrayValue.Count; i++)
		{
			if (arrayValue.get_Item(i) <= targetValue)
			{
				return false;
			}
		}
		return true;
	}
}
