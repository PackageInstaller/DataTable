using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay.Param;

public class UD_UIPetFilter : UIBaseData
{
	public PetFilter filter;

	public bool affixOnly;

	public static UD_UIPetFilter Create(PetFilter filter, bool affixOnly = false)
	{
		UD_UIPetFilter uD_UIPetFilter = ClassPool<UD_UIPetFilter>.Get();
		uD_UIPetFilter.filter = filter;
		uD_UIPetFilter.affixOnly = affixOnly;
		return uD_UIPetFilter;
	}

	public override void OnPoolReset()
	{
		filter = default;
		affixOnly = false;
	}
}
