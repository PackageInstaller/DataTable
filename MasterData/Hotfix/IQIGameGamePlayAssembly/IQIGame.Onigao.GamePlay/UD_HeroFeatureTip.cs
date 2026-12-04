using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_HeroFeatureTip : UIBaseData
{
	public HeroData heroData;

	public static UD_HeroFeatureTip Create(HeroData heroData)
	{
		UD_HeroFeatureTip uD_HeroFeatureTip = ClassPool<UD_HeroFeatureTip>.Get();
		uD_HeroFeatureTip.heroData = heroData;
		return uD_HeroFeatureTip;
	}

	public override void OnPoolReset()
	{
		heroData = null;
	}
}
