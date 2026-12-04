using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_EquipList : UIBaseData
{
	public UIEquipListType viewType { get; set; }

	public EquipFilter filter { get; set; } = EquipFilter.Default;

	public EquipSort sort { get; set; } = EquipSort.Default;

	public bool IsFilterDefault => filter == EquipFilter.Default;

	public UD_EquipList Sync(UIEquipListType viewType, EquipFilter filter, EquipSort sort)
	{
		this.viewType = viewType;
		this.filter = filter;
		this.sort = sort;
		return this;
	}

	public void Clear()
	{
		viewType = UIEquipListType.None;
		sort = EquipSort.Default;
		filter = EquipFilter.Default;
	}

	public void SetDefaultFilter()
	{
		filter = EquipFilter.Default;
	}

	public override void OnPoolReset()
	{
		Clear();
	}

	public static UD_EquipList NewFromPool()
	{
		return ClassPool<UD_EquipList>.Get();
	}
}
