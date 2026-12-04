using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_PetWarehouse : UIBaseData
{
	public Pet pet;

	public static UD_PetWarehouse Create(Pet pet)
	{
		UD_PetWarehouse uD_PetWarehouse = ClassPool<UD_PetWarehouse>.Get();
		uD_PetWarehouse.pet = pet;
		return uD_PetWarehouse;
	}

	public override void OnPoolReset()
	{
		pet = null;
	}
}
