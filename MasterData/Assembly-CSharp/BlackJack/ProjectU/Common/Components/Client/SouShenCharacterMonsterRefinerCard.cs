using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Client;

public class SouShenCharacterMonsterRefinerCard : SouShenCharacterCard
{
	[CompilerGenerated]
	private ConfigDataSouShenMonsterRefinerInfo _0024udb;

	public ConfigDataSouShenMonsterRefinerInfo MonsterRefinerConf
	{
		[CompilerGenerated]
		get
		{
			return _0024udb;
		}
		[CompilerGenerated]
		set
		{
			_0024udb = value;
		}
	}

	public SouShenCharacterMonsterRefinerCard(ConfigDataSouShenCharacterCardInfo _1)
		: base(_1)
	{
		MonsterRefinerConf = ConfigDataSouShenMonsterRefinerInfo.GetCharRefinerByCharId(_1.CharacterId);
	}

	public override int _0024GXd()
	{
		return MonsterRefinerConf.MonsterRefinerSpellCost;
	}
}
