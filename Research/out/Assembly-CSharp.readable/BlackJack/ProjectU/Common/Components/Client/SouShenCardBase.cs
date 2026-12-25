using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Client;

public abstract class SouShenCardBase
{
	[CompilerGenerated]
	private ConfigDataSouShenCardInfo _0024JFb;

	public int ID => CardBaseConf.ID;

	public ConfigDataSouShenCardInfo CardBaseConf
	{
		[CompilerGenerated]
		get
		{
			return _0024JFb;
		}
		[CompilerGenerated]
		set
		{
			_0024JFb = value;
		}
	}

	public SouShenCardBase(int p1)
	{
		CardBaseConf = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1);
	}

	public SouShenCardType _0024dkB()
	{
		return CardBaseConf.CardType;
	}

	public abstract int _0024RdD();

	public virtual int _0024sdD()
	{
		return 1;
	}

	public virtual int _0024SdD()
	{
		return CardBaseConf.InitCost;
	}

	public Rarity _0024DkB()
	{
		return CardBaseConf.Rarity;
	}
}
