using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CTriditionalStyleBattleResult
{
	[CompilerGenerated]
	private int _0024HBA;

	[CompilerGenerated]
	private bool _0024iBA;

	[CompilerGenerated]
	private readonly List<BagItem> _0024IBA;

	[CompilerGenerated]
	private BattleResultStatInfo _0024jBA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024HBA;
		}
		[CompilerGenerated]
		set
		{
			_0024HBA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024iBA;
		}
		[CompilerGenerated]
		set
		{
			_0024iBA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024IBA;
		}
	}

	public BattleResultStatInfo StatInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024jBA;
		}
		[CompilerGenerated]
		set
		{
			_0024jBA = value;
		}
	}

	public CTriditionalStyleBattleResult()
	{
		_0024IBA = new List<BagItem>();
	}
}
