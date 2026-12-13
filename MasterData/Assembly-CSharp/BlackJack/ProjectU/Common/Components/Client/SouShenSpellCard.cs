using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Client;

public class SouShenSpellCard : SouShenOriginalCard
{
	[CompilerGenerated]
	private ConfigDataSouShenSpellCardInfo _0024Tdb;

	public ConfigDataSouShenSpellCardInfo SpellCardConf
	{
		[CompilerGenerated]
		get
		{
			return _0024Tdb;
		}
		[CompilerGenerated]
		set
		{
			_0024Tdb = value;
		}
	}

	public SouShenSpellCard(ConfigDataSouShenSpellCardInfo _1, int _1)
		: base(_1.ID, _1)
	{
		SpellCardConf = _1;
	}

	public override int _0024FXd()
	{
		return 0;
	}
}
