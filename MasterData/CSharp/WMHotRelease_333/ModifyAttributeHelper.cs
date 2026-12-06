using System.Collections.Generic;
using UnityEngine;

public class ModifyAttributeHelper
{
	public static List<int> GetOppositeValList(List<int> changeValList)
	{
		if (changeValList == null)
		{
			return new List<int>();
		}
		List<int> list = new List<int>(changeValList.Count);
		for (int i = 0; i < changeValList.Count; i++)
		{
			list.Add(-changeValList.get_Item(i));
		}
		return list;
	}

	public static int CalcRealAddVal(BaseUnitModel model, AttributeType type, int changeVal)
	{
		int dynamic = model.GetDynamic(type);
		int num = 0;
		return type switch
		{
			AttributeType.Armor => RealAddChangeVal(model.MaxArmor, dynamic, changeVal), 
			AttributeType.Hp => RealAddChangeVal(model.MaxHp, dynamic, changeVal), 
			AttributeType.MoveValue => Mathf.RoundToInt(changeVal), 
			_ => changeVal, 
		};
	}

	public static int CalcRealSubVal(BaseUnitModel model, AttributeType type, int changeVal)
	{
		int dynamic = model.GetDynamic(type);
		int num = 0;
		if (CanBeNegativeAttr(type))
		{
			return changeVal;
		}
		return RealSubChangeVal(dynamic, changeVal);
	}

	public static int RealAddChangeVal(int max, int old, int change)
	{
		if (max > old + change)
		{
			return change;
		}
		return max - old;
	}

	public static int RealSubChangeVal(int old, int change)
	{
		if (old > change)
		{
			return change;
		}
		return old;
	}

	private static bool CanBeNegativeAttr(AttributeType type)
	{
		return false;
	}
}
