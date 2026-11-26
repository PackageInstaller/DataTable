using System.Collections.Generic;
using Azur.Gameplay.Table;

namespace Lens.Gameplay.Modules.BigWorld;

public static class StarLinkMealUtility
{
	public const string LuckyMealKey = "STAR_LINK_UI_QUICK_USE_MEAL_LUCKY";

	private static readonly List<int> EmptyFoodIds = new List<int>();

	public static IReadOnlyList<int> GetMealFoodIds(string configKey)
	{
		TDGame data = TDGameTable.GetData(configKey);
		if (data == null)
		{
			return EmptyFoodIds;
		}
		IReadOnlyList<int> listVal = data.listVal;
		if (listVal == null || listVal.Count == 0)
		{
			return EmptyFoodIds;
		}
		List<int> list = new List<int>(listVal.Count);
		for (int i = 0; i < listVal.Count; i++)
		{
			if (listVal.get_Item(i) > 0)
			{
				list.Add(listVal.get_Item(i));
			}
		}
		return list;
	}

	public static List<int> GetMealBuffElementIds(string configKey)
	{
		IReadOnlyList<int> mealFoodIds = GetMealFoodIds(configKey);
		List<int> list = new List<int>();
		for (int i = 0; i < mealFoodIds.Count; i++)
		{
			int buffElementIdByFoodId = TDFoodTable.GetBuffElementIdByFoodId(mealFoodIds.get_Item(i));
			if (buffElementIdByFoodId > 0 && !list.Contains(buffElementIdByFoodId))
			{
				list.Add(buffElementIdByFoodId);
			}
		}
		return list;
	}

	public static int GetFoodItemBuffFortuneVal(string configKey)
	{
		List<int> mealBuffElementIds = GetMealBuffElementIds(configKey);
		if (mealBuffElementIds.Count == 0)
		{
			return 0;
		}
		if (!(EntityManager.MainPlayer?.entity is AliveEntity aliveEntity))
		{
			return 0;
		}
		ElementProperty elementProperty = aliveEntity.data.elementProperty;
		if (elementProperty == null)
		{
			return 0;
		}
		for (int i = 0; i < mealBuffElementIds.Count; i++)
		{
			if (elementProperty.GetExistElement(mealBuffElementIds.get_Item(i)) != null)
			{
				TDGame data = TDGameTable.GetData("FOOD_FORTUNE_VALUE");
				if (data == null)
				{
					return 0;
				}
				return data.intVal;
			}
		}
		return 0;
	}
}
