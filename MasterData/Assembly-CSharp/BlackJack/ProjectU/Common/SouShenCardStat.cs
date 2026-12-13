using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

public class SouShenCardStat
{
	[CompilerGenerated]
	private ControllerId _0024uZ;

	[CompilerGenerated]
	private int _0024UZ;

	[CompilerGenerated]
	private int _0024vZ;

	[CompilerGenerated]
	private int _0024VZ;

	[CompilerGenerated]
	private SouShenCardType _0024wZ;

	[CompilerGenerated]
	private int _0024WZ;

	[CompilerGenerated]
	private int _0024xZ;

	[CompilerGenerated]
	private int _0024XZ;

	[CompilerGenerated]
	private DamageSourceInfo _0024yZ;

	public List<SouShenCardDamageInfo> BeHitDamageInfoList = new List<SouShenCardDamageInfo>();

	public ControllerId ControllerId
	{
		[CompilerGenerated]
		get
		{
			return _0024uZ;
		}
		[CompilerGenerated]
		set
		{
			_0024uZ = value;
		}
	}

	public int CardInstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024UZ;
		}
		[CompilerGenerated]
		set
		{
			_0024UZ = value;
		}
	}

	public int PlayedTurn
	{
		[CompilerGenerated]
		get
		{
			return _0024vZ;
		}
		[CompilerGenerated]
		set
		{
			_0024vZ = value;
		}
	}

	public int CardId
	{
		[CompilerGenerated]
		get
		{
			return _0024VZ;
		}
		[CompilerGenerated]
		set
		{
			_0024VZ = value;
		}
	}

	public SouShenCardType CardType
	{
		[CompilerGenerated]
		get
		{
			return _0024wZ;
		}
		[CompilerGenerated]
		set
		{
			_0024wZ = value;
		}
	}

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024WZ;
		}
		[CompilerGenerated]
		set
		{
			_0024WZ = value;
		}
	}

	public int KilledTurn
	{
		[CompilerGenerated]
		get
		{
			return _0024xZ;
		}
		[CompilerGenerated]
		set
		{
			_0024xZ = value;
		}
	}

	public int ManaCost
	{
		[CompilerGenerated]
		get
		{
			return _0024XZ;
		}
		[CompilerGenerated]
		set
		{
			_0024XZ = value;
		}
	}

	public DamageSourceInfo KillSourceInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024yZ;
		}
		[CompilerGenerated]
		set
		{
			_0024yZ = value;
		}
	}

	public override bool Equals(object _1)
	{
		if (!(_1 is SouShenCardStat souShenCardStat))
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

	public bool _0024WEb()
	{
		return KilledTurn != -1;
	}
}
