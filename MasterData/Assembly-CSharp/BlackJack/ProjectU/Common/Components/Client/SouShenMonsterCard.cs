using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Client;

public class SouShenMonsterCard : SouShenOriginalCard
{
	[CompilerGenerated]
	private ConfigDataSouShenMonsterCardInfo _0024Pfb;

	public ConfigDataSouShenMonsterCardInfo MonsterCardConf
	{
		[CompilerGenerated]
		get
		{
			return _0024Pfb;
		}
		[CompilerGenerated]
		set
		{
			_0024Pfb = value;
		}
	}

	public SouShenMonsterCard(ConfigDataSouShenMonsterCardInfo _1, int _1)
		: base(_1.ID, _1)
	{
		MonsterCardConf = _1;
	}

	public override int _0024PcD()
	{
		return MonsterCardConf.CharacterId;
	}
}
