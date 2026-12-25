using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

public class SouShenCardStat
{
	[CompilerGenerated]
	private ControllerId _0024maA;

	[CompilerGenerated]
	private int _0024MaA;

	[CompilerGenerated]
	private int _0024naA;

	[CompilerGenerated]
	private int _0024NaA;

	[CompilerGenerated]
	private SouShenCardType _0024oaA;

	[CompilerGenerated]
	private int _0024OaA;

	[CompilerGenerated]
	private int _0024paA;

	[CompilerGenerated]
	private int _0024PaA;

	[CompilerGenerated]
	private DamageSourceInfo _0024qaA;

	public List<SouShenCardDamageInfo> BeHitDamageInfoList = new List<SouShenCardDamageInfo>();

	public ControllerId ControllerId
	{
		[CompilerGenerated]
		get
		{
			return _0024maA;
		}
		[CompilerGenerated]
		set
		{
			_0024maA = value;
		}
	}

	public int CardInstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024MaA;
		}
		[CompilerGenerated]
		set
		{
			_0024MaA = value;
		}
	}

	public int PlayedTurn
	{
		[CompilerGenerated]
		get
		{
			return _0024naA;
		}
		[CompilerGenerated]
		set
		{
			_0024naA = value;
		}
	}

	public int CardId
	{
		[CompilerGenerated]
		get
		{
			return _0024NaA;
		}
		[CompilerGenerated]
		set
		{
			_0024NaA = value;
		}
	}

	public SouShenCardType CardType
	{
		[CompilerGenerated]
		get
		{
			return _0024oaA;
		}
		[CompilerGenerated]
		set
		{
			_0024oaA = value;
		}
	}

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024OaA;
		}
		[CompilerGenerated]
		set
		{
			_0024OaA = value;
		}
	}

	public int KilledTurn
	{
		[CompilerGenerated]
		get
		{
			return _0024paA;
		}
		[CompilerGenerated]
		set
		{
			_0024paA = value;
		}
	}

	public int ManaCost
	{
		[CompilerGenerated]
		get
		{
			return _0024PaA;
		}
		[CompilerGenerated]
		set
		{
			_0024PaA = value;
		}
	}

	public DamageSourceInfo KillSourceInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024qaA;
		}
		[CompilerGenerated]
		set
		{
			_0024qaA = value;
		}
	}

	public override bool Equals(object p1)
	{
		if (!(p1 is SouShenCardStat souShenCardStat))
		{
			return false;
		}
		if (ControllerId != souShenCardStat.ControllerId)
		{
			return false;
		}
		if (CardInstanceId != souShenCardStat.CardInstanceId)
		{
			return false;
		}
		if (PlayedTurn != souShenCardStat.PlayedTurn)
		{
			return false;
		}
		if (CardId != souShenCardStat.CardId)
		{
			return false;
		}
		if (CardType != souShenCardStat.CardType)
		{
			return false;
		}
		if (CharId != souShenCardStat.CharId)
		{
			return false;
		}
		if (KilledTurn != souShenCardStat.KilledTurn)
		{
			return false;
		}
		if (ManaCost != souShenCardStat.ManaCost)
		{
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public override string ToString()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	public SouShenCardStat()
	{
		KilledTurn = -1;
	}

	public bool _0024CFb()
	{
		return KilledTurn != -1;
	}
}
