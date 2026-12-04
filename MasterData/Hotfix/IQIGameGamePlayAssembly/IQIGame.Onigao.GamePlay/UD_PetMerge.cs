using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_PetMerge : UIBaseData
{
	public Pet pet;

	public static UD_PetMerge Create(Pet pet)
	{
		UD_PetMerge uD_PetMerge = ClassPool<UD_PetMerge>.Get();
		uD_PetMerge.pet = pet;
		return uD_PetMerge;
	}

	public override void OnPoolReset()
	{
		pet = null;
	}
}
