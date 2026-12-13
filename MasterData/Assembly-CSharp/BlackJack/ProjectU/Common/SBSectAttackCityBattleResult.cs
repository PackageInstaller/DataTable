using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectAttackCityBattleResult
{
	[CompilerGenerated]
	private bool _0024HPA;

	[CompilerGenerated]
	private bool _0024iPA;

	[CompilerGenerated]
	private int _0024IPA;

	[CompilerGenerated]
	private int _0024jPA;

	[CompilerGenerated]
	private int _0024JPA;

	[CompilerGenerated]
	private List<BagItem> _0024kPA;

	[CompilerGenerated]
	private ulong _0024KPA;

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024HPA;
		}
		[CompilerGenerated]
		set
		{
			_0024HPA = value;
		}
	}

	public bool IsTimeout
	{
		[CompilerGenerated]
		get
		{
			return _0024iPA;
		}
		[CompilerGenerated]
		set
		{
			_0024iPA = value;
		}
	}

	public int AddMorale
	{
		[CompilerGenerated]
		get
		{
			return _0024IPA;
		}
		[CompilerGenerated]
		set
		{
			_0024IPA = value;
		}
	}

	public int AddReputation
	{
		[CompilerGenerated]
		get
		{
			return _0024jPA;
		}
		[CompilerGenerated]
		set
		{
			_0024jPA = value;
		}
	}

	public int GetReputation
	{
		[CompilerGenerated]
		get
		{
			return _0024JPA;
		}
		[CompilerGenerated]
		set
		{
			_0024JPA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024kPA;
		}
		[CompilerGenerated]
		set
		{
			_0024kPA = value;
		}
	}

	public ulong BattleReportId
	{
		[CompilerGenerated]
		get
		{
			return _0024KPA;
		}
		[CompilerGenerated]
		set
		{
			_0024KPA = value;
		}
	}
}
