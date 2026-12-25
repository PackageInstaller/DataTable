using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Client;

public class SouShenMonsterCard : SouShenOriginalCard
{
	[CompilerGenerated]
	private ConfigDataSouShenMonsterCardInfo _0024nFb;

	public ConfigDataSouShenMonsterCardInfo MonsterCardConf
	{
		[CompilerGenerated]
		get
		{
			return _0024nFb;
		}
		[CompilerGenerated]
		set
		{
			_0024nFb = value;
		}
	}

	public SouShenMonsterCard(ConfigDataSouShenMonsterCardInfo p1, int p2)
		: base(p1.ID, p2)
	{
		MonsterCardConf = p1;
	}

	public override int _0024RdD()
	{
		return MonsterCardConf.CharacterId;
	}
}
