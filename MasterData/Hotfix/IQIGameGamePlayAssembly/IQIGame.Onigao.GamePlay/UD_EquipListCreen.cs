using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_EquipListCreen : UIBaseData
{
	public EquipFilter filter;

	public static UD_EquipListCreen Create(EquipFilter filter)
	{
		UD_EquipListCreen uD_EquipListCreen = ClassPool<UD_EquipListCreen>.Get();
		uD_EquipListCreen.filter = filter;
		return uD_EquipListCreen;
	}

	public override void OnPoolReset()
	{
		filter = default;
	}
}
