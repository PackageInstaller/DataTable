using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_PetEditName : UIBaseData
{
	public Pet pet;

	public static UD_PetEditName Create(Pet pet)
	{
		UD_PetEditName uD_PetEditName = ClassPool<UD_PetEditName>.Get();
		uD_PetEditName.pet = pet;
		return uD_PetEditName;
	}

	public override void OnPoolReset()
	{
		pet = null;
	}
}
