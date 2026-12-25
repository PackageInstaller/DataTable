using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Client;

public class SouShenSpellCard : SouShenOriginalCard
{
	[CompilerGenerated]
	private ConfigDataSouShenSpellCardInfo _0024NFb;

	public ConfigDataSouShenSpellCardInfo SpellCardConf
	{
		[CompilerGenerated]
		get
		{
			return _0024NFb;
		}
		[CompilerGenerated]
		set
		{
			_0024NFb = value;
		}
	}

	public SouShenSpellCard(ConfigDataSouShenSpellCardInfo p1, int p2)
		: base(p1.ID, p2)
	{
		SpellCardConf = p1;
	}

	public override int _0024RdD()
	{
		return 0;
	}
}
