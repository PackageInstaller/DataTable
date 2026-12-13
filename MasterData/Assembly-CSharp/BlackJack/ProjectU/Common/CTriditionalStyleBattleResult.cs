using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CTriditionalStyleBattleResult
{
	[CompilerGenerated]
	private int _0024EBA;

	[CompilerGenerated]
	private bool _0024fBA;

	[CompilerGenerated]
	private readonly List<BagItem> _0024FBA;

	[CompilerGenerated]
	private BattleResultStatInfo _0024gBA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024EBA;
		}
		[CompilerGenerated]
		set
		{
			_0024EBA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024fBA;
		}
		[CompilerGenerated]
		set
		{
			_0024fBA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024FBA;
		}
	}

	public BattleResultStatInfo StatInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024gBA;
		}
		[CompilerGenerated]
		set
		{
			_0024gBA = value;
		}
	}

	public CTriditionalStyleBattleResult()
	{
		_0024FBA = new List<BagItem>();
	}
}
