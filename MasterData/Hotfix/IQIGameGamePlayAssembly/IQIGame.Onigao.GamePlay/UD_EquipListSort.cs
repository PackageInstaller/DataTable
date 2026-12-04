using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_EquipListSort : UIBaseData
{
	public EquipSort sort;

	public static UD_EquipListSort Create(EquipSort sort)
	{
		UD_EquipListSort uD_EquipListSort = ClassPool<UD_EquipListSort>.Get();
		uD_EquipListSort.sort = sort;
		return uD_EquipListSort;
	}

	public override void OnPoolReset()
	{
		sort = default;
	}
}
