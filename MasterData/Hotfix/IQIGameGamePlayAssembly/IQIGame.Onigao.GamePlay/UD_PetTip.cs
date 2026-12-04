using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_PetTip : UIBaseData
{
	public Pet petData { get; private set; }

	public HeroData heroData { get; private set; }

	private void Init(Pet petData, HeroData heroData)
	{
		this.petData = petData;
		this.heroData = heroData;
	}

	public static UD_PetTip Create(Pet petData, HeroData heroData)
	{
		UD_PetTip uD_PetTip = ClassPool<UD_PetTip>.Get();
		uD_PetTip.Init(petData, heroData);
		return uD_PetTip;
	}

	public override void OnPoolReset()
	{
		petData = null;
		heroData = null;
	}
}
