using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_HeroEvolutionPop : UIBaseData
{
	public HeroData heroData;

	public static UD_HeroEvolutionPop Create(HeroData heroData)
	{
		UD_HeroEvolutionPop uD_HeroEvolutionPop = ClassPool<UD_HeroEvolutionPop>.Get();
		uD_HeroEvolutionPop.heroData = heroData;
		return uD_HeroEvolutionPop;
	}

	public override void OnPoolReset()
	{
		heroData = null;
	}
}
