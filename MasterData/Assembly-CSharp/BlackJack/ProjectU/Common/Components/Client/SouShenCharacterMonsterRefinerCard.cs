using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Client;

public class SouShenCharacterMonsterRefinerCard : SouShenCharacterCard
{
	[CompilerGenerated]
	private ConfigDataSouShenMonsterRefinerInfo _0024Qfb;

	public ConfigDataSouShenMonsterRefinerInfo MonsterRefinerConf
	{
		[CompilerGenerated]
		get
		{
			return _0024Qfb;
		}
		[CompilerGenerated]
		set
		{
			_0024Qfb = value;
		}
	}

	public SouShenCharacterMonsterRefinerCard(ConfigDataSouShenCharacterCardInfo _1)
		: base(_1)
	{
		MonsterRefinerConf = ConfigDataSouShenMonsterRefinerInfo.GetCharRefinerByCharId(_1.CharacterId);
	}

	public override int _0024QcD()
	{
		return MonsterRefinerConf.MonsterRefinerSpellCost;
	}
}
