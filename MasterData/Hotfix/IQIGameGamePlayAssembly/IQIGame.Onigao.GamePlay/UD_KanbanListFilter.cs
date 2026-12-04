using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_KanbanListFilter : UIBaseData
{
	public KanbanSkinFilterData filterData;

	public static UD_KanbanListFilter Create(KanbanSkinFilterData filterData)
	{
		UD_KanbanListFilter uD_KanbanListFilter = ClassPool<UD_KanbanListFilter>.Get();
		uD_KanbanListFilter.filterData = filterData;
		return uD_KanbanListFilter;
	}

	public override void OnPoolReset()
	{
		filterData = null;
	}
}
