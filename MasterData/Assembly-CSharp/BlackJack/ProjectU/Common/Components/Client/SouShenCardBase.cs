using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Client;

public abstract class SouShenCardBase
{
	[CompilerGenerated]
	private ConfigDataSouShenCardInfo _0024mfb;

	public int ID => CardBaseConf.ID;

	public ConfigDataSouShenCardInfo CardBaseConf
	{
		[CompilerGenerated]
		get
		{
			return _0024mfb;
		}
		[CompilerGenerated]
		set
		{
			_0024mfb = value;
		}
	}

	public SouShenCardBase(int _1)
	{
		CardBaseConf = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
	}

	public SouShenCardType _0024UjB()
	{
		return CardBaseConf.CardType;
	}

	public abstract int _0024PcD();

	public virtual int _0024qcD()
	{
		return 1;
	}

	public virtual int _0024QcD()
	{
		return CardBaseConf.InitCost;
	}

	public Rarity _0024vjB()
	{
		return CardBaseConf.Rarity;
	}
}
