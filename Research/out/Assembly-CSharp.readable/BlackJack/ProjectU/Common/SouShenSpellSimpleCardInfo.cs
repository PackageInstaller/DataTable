using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenSpellSimpleCardInfo : SouShenSimpleCardInfo
{
	private readonly ConfigDataSouShenSpellCardInfo _0024btA;

	public SouShenSpellSimpleCardInfo(ConfigDataSouShenCardInfo p1)
		: base(p1)
	{
		_0024btA = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(p1.ID);
	}

	public override int _0024Ajd()
	{
		return 0;
	}

	public ConfigDataSouShenEffectInfo _0024oMb()
	{
		foreach (int cardEffect in _0024btA.CardEffects)
		{
			ConfigDataSouShenEffectInfo configDataSouShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataSouShenEffectInfo(cardEffect);
			if (configDataSouShenEffectInfo != null && configDataSouShenEffectInfo.EffectType == SouShenEffectType.SouShenEffectType_Discover)
			{
				return configDataSouShenEffectInfo;
			}
		}
		return null;
	}
}
