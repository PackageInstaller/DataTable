using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_HeroListFilter : UIBaseData
{
	public HeroFilterData filterData;

	public override void OnPoolReset()
	{
		filterData = null;
	}

	public static UD_HeroListFilter Create(HeroFilterData filterData)
	{
		UD_HeroListFilter uD_HeroListFilter = ClassPool<UD_HeroListFilter>.Get();
		uD_HeroListFilter.filterData = filterData;
		return uD_HeroListFilter;
	}
}
