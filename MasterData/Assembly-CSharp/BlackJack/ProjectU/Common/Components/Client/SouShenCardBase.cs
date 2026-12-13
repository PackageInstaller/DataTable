using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Client;

public abstract class SouShenCardBase
{
	[CompilerGenerated]
	private ConfigDataSouShenCardInfo _0024Pdb;

	public int ID => CardBaseConf.ID;

	public ConfigDataSouShenCardInfo CardBaseConf
	{
		[CompilerGenerated]
		get
		{
			return _0024Pdb;
		}
		[CompilerGenerated]
		set
		{
			_0024Pdb = value;
		}
	}

	public SouShenCardBase(int _1)
	{
		CardBaseConf = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
	}

	public SouShenCardType _0024IIB()
	{
		return CardBaseConf.CardType;
	}

	public abstract int _0024FXd();

	public virtual int _0024gXd()
	{
		return 1;
	}

	public virtual int _0024GXd()
	{
		return CardBaseConf.InitCost;
	}

	public Rarity _0024jIB()
	{
		return CardBaseConf.Rarity;
	}
}
