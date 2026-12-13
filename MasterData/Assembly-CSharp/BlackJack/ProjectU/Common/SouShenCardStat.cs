using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

public class SouShenCardStat
{
	[CompilerGenerated]
	private ControllerId _0024rZ;

	[CompilerGenerated]
	private int _0024RZ;

	[CompilerGenerated]
	private int _0024sZ;

	[CompilerGenerated]
	private int _0024SZ;

	[CompilerGenerated]
	private SouShenCardType _0024tZ;

	[CompilerGenerated]
	private int _0024TZ;

	[CompilerGenerated]
	private int _0024uZ;

	[CompilerGenerated]
	private int _0024UZ;

	[CompilerGenerated]
	private DamageSourceInfo _0024vZ;

	public List<SouShenCardDamageInfo> BeHitDamageInfoList = new List<SouShenCardDamageInfo>();

	public ControllerId ControllerId
	{
		[CompilerGenerated]
		get
		{
			return _0024rZ;
		}
		[CompilerGenerated]
		set
		{
			_0024rZ = value;
		}
	}

	public int CardInstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024RZ;
		}
		[CompilerGenerated]
		set
		{
			_0024RZ = value;
		}
	}

	public int PlayedTurn
	{
		[CompilerGenerated]
		get
		{
			return _0024sZ;
		}
		[CompilerGenerated]
		set
		{
			_0024sZ = value;
		}
	}

	public int CardId
	{
		[CompilerGenerated]
		get
		{
			return _0024SZ;
		}
		[CompilerGenerated]
		set
		{
			_0024SZ = value;
		}
	}

	public SouShenCardType CardType
	{
		[CompilerGenerated]
		get
		{
			return _0024tZ;
		}
		[CompilerGenerated]
		set
		{
			_0024tZ = value;
		}
	}

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024TZ;
		}
		[CompilerGenerated]
		set
		{
			_0024TZ = value;
		}
	}

	public int KilledTurn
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

	public int ManaCost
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

	public DamageSourceInfo KillSourceInfo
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

	public bool _0024vEb()
	{
		return KilledTurn != -1;
	}
}
