using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenMonsterSimpleCardInfo : SouShenSimpleCardInfo
{
	private readonly ConfigDataSouShenMonsterCardInfo _0024HSA;

	public SouShenMonsterSimpleCardInfo(ConfigDataSouShenCardInfo _1)
		: base(_1)
	{
		_0024HSA = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(_1.ID);
	}

	public override int _0024YHd()
	{
		return _0024HSA.CharacterId;
	}
}
