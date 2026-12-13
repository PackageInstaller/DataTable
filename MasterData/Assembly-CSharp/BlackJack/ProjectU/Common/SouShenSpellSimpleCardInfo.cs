using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenSpellSimpleCardInfo : SouShenSimpleCardInfo
{
	private readonly ConfigDataSouShenSpellCardInfo _0024iSA;

	public SouShenSpellSimpleCardInfo(ConfigDataSouShenCardInfo _1)
		: base(_1)
	{
		_0024iSA = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(_1.ID);
	}

	public override int _0024YHd()
	{
		return 0;
	}

	public ConfigDataSouShenEffectInfo _0024imb()
	{
		foreach (int cardEffect in _0024iSA.CardEffects)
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
