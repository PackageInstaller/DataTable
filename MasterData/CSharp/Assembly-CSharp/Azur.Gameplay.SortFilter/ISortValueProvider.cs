namespace Azur.Gameplay.SortFilter;

public interface ISortValueProvider
{
	SortValue GetSortValue(int sortParaType, int subParam, int itemId, long guid);
}
