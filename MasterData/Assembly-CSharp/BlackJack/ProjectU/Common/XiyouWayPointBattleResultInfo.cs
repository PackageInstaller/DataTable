using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class XiyouWayPointBattleResultInfo
{
	[CompilerGenerated]
	private int _0024xWA;

	[CompilerGenerated]
	private int _0024XWA;

	[CompilerGenerated]
	private bool _0024yWA;

	[CompilerGenerated]
	private List<BagItem> _0024YWA;

	[CompilerGenerated]
	private List<int> _0024zWA;

	[CompilerGenerated]
	private int _0024ZWA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024xWA;
		}
		[CompilerGenerated]
		set
		{
			_0024xWA = value;
		}
	}

	public int EventId
	{
		[CompilerGenerated]
		get
		{
			return _0024XWA;
		}
		[CompilerGenerated]
		set
		{
			_0024XWA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024yWA;
		}
		[CompilerGenerated]
		set
		{
			_0024yWA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024YWA;
		}
		[CompilerGenerated]
		set
		{
			_0024YWA = value;
		}
	}

	public List<int> AchievementIds
	{
		[CompilerGenerated]
		get
		{
			return _0024zWA;
		}
		[CompilerGenerated]
		set
		{
			_0024zWA = value;
		}
	}

	public int MosterRefinerCurHp
	{
		[CompilerGenerated]
		get
		{
			return _0024ZWA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZWA = value;
		}
	}

	public XiyouWayPointBattleResultInfo()
	{
		ErrCode = 0;
		Rewards = new List<BagItem>();
		AchievementIds = new List<int>();
	}
}
