using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_PetListSort : UIBaseData
{
	public PetSort sort;

	public static UD_PetListSort Create(PetSort sort)
	{
		UD_PetListSort uD_PetListSort = ClassPool<UD_PetListSort>.Get();
		uD_PetListSort.sort = sort;
		return uD_PetListSort;
	}

	public override void OnPoolReset()
	{
		sort = default;
	}
}
