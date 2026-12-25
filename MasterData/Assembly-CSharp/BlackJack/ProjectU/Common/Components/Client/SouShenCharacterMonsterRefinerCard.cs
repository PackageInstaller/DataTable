using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Client;

public class SouShenCharacterMonsterRefinerCard : SouShenCharacterCard
{
	[CompilerGenerated]
	private ConfigDataSouShenMonsterRefinerInfo _0024oFb;

	public ConfigDataSouShenMonsterRefinerInfo MonsterRefinerConf
	{
		[CompilerGenerated]
		get
		{
			return _0024oFb;
		}
		[CompilerGenerated]
		set
		{
			_0024oFb = value;
		}
	}

	public SouShenCharacterMonsterRefinerCard(ConfigDataSouShenCharacterCardInfo p1)
		: base(p1)
	{
		MonsterRefinerConf = ConfigDataSouShenMonsterRefinerInfo.GetCharRefinerByCharId(p1.CharacterId);
	}

	public override int _0024SdD()
	{
		return MonsterRefinerConf.MonsterRefinerSpellCost;
	}
}
