using Azur.Gameplay.Log;
using Azur.Gameplay.Table;

namespace Azur.Gameplay.SortFilter.Providers;

public class CommonItemSortValueProvider : ISortValueProvider
{
	public SortValue GetSortValue(int sortParaType, int subParam, int itemId, long guid)
	{
		switch (sortParaType)
		{
		case 9:
		{
			TDFood data = TDBaseTable<TDFoodTable, TDFood, int>.GetData(itemId);
			if (data.id != 0)
			{
				return SortValue.FromInt(data.satietyScore);
			}
			return SortValue.FromInt(0);
		}
		case 4:
			return SortValue.FromInt(itemId);
		case 5:
			return SortValue.FromLong((guid != 0L) ? guid : itemId);
		default:
			MJLog.LogError("排序参数类型{0}在commonItem代码未补充，优先找策划确认是否配置正确并找程序接入了", sortParaType, ELogModule.SortFilter);
			return SortValue.FromInt(0);
		}
	}
}
