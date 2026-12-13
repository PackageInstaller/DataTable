using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenMonsterSimpleCardInfo : SouShenSimpleCardInfo
{
	private readonly ConfigDataSouShenMonsterCardInfo _0024xRA;

	public SouShenMonsterSimpleCardInfo(ConfigDataSouShenCardInfo _1)
		: base(_1)
	{
		_0024xRA = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(_1.ID);
	}

	public override int _0024Wdd()
	{
		return _0024xRA.CharacterId;
	}
}
