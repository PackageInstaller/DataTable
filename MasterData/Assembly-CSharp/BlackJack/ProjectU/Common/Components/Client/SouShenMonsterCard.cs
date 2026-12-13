using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Client;

public class SouShenMonsterCard : SouShenOriginalCard
{
	[CompilerGenerated]
	private ConfigDataSouShenMonsterCardInfo _0024tdb;

	public ConfigDataSouShenMonsterCardInfo MonsterCardConf
	{
		[CompilerGenerated]
		get
		{
			return _0024tdb;
		}
		[CompilerGenerated]
		set
		{
			_0024tdb = value;
		}
	}

	public SouShenMonsterCard(ConfigDataSouShenMonsterCardInfo _1, int _1)
		: base(_1.ID, _1)
	{
		MonsterCardConf = _1;
	}

	public override int _0024FXd()
	{
		return MonsterCardConf.CharacterId;
	}
}
