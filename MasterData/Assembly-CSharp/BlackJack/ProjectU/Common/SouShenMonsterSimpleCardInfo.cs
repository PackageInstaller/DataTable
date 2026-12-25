using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenMonsterSimpleCardInfo : SouShenSimpleCardInfo
{
	private readonly ConfigDataSouShenMonsterCardInfo _0024AtA;

	public SouShenMonsterSimpleCardInfo(ConfigDataSouShenCardInfo p1)
		: base(p1)
	{
		_0024AtA = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(p1.ID);
	}

	public override int _0024Ajd()
	{
		return _0024AtA.CharacterId;
	}
}
