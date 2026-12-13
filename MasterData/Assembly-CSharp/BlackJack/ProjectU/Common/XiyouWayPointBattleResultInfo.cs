using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class XiyouWayPointBattleResultInfo
{
	[CompilerGenerated]
	private int _0024KUA;

	[CompilerGenerated]
	private int _0024lUA;

	[CompilerGenerated]
	private bool _0024LUA;

	[CompilerGenerated]
	private List<BagItem> _0024mUA;

	[CompilerGenerated]
	private List<int> _0024MUA;

	[CompilerGenerated]
	private int _0024nUA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024KUA;
		}
		[CompilerGenerated]
		set
		{
			_0024KUA = value;
		}
	}

	public int EventId
	{
		[CompilerGenerated]
		get
		{
			return _0024lUA;
		}
		[CompilerGenerated]
		set
		{
			_0024lUA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024LUA;
		}
		[CompilerGenerated]
		set
		{
			_0024LUA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024mUA;
		}
		[CompilerGenerated]
		set
		{
			_0024mUA = value;
		}
	}

	public List<int> AchievementIds
	{
		[CompilerGenerated]
		get
		{
			return _0024MUA;
		}
		[CompilerGenerated]
		set
		{
			_0024MUA = value;
		}
	}

	public int MosterRefinerCurHp
	{
		[CompilerGenerated]
		get
		{
			return _0024nUA;
		}
		[CompilerGenerated]
		set
		{
			_0024nUA = value;
		}
	}

	public XiyouWayPointBattleResultInfo()
	{
		ErrCode = 0;
		Rewards = new List<BagItem>();
		AchievementIds = new List<int>();
	}
}
