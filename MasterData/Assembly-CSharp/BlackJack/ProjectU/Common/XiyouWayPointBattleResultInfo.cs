using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class XiyouWayPointBattleResultInfo
{
	[CompilerGenerated]
	private int _0024BWA;

	[CompilerGenerated]
	private int _0024cWA;

	[CompilerGenerated]
	private bool _0024CWA;

	[CompilerGenerated]
	private List<BagItem> _0024dWA;

	[CompilerGenerated]
	private List<int> _0024DWA;

	[CompilerGenerated]
	private int _0024eWA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024BWA;
		}
		[CompilerGenerated]
		set
		{
			_0024BWA = value;
		}
	}

	public int EventId
	{
		[CompilerGenerated]
		get
		{
			return _0024cWA;
		}
		[CompilerGenerated]
		set
		{
			_0024cWA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024CWA;
		}
		[CompilerGenerated]
		set
		{
			_0024CWA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024dWA;
		}
		[CompilerGenerated]
		set
		{
			_0024dWA = value;
		}
	}

	public List<int> AchievementIds
	{
		[CompilerGenerated]
		get
		{
			return _0024DWA;
		}
		[CompilerGenerated]
		set
		{
			_0024DWA = value;
		}
	}

	public int MosterRefinerCurHp
	{
		[CompilerGenerated]
		get
		{
			return _0024eWA;
		}
		[CompilerGenerated]
		set
		{
			_0024eWA = value;
		}
	}

	public XiyouWayPointBattleResultInfo()
	{
		ErrCode = 0;
		Rewards = new List<BagItem>();
		AchievementIds = new List<int>();
	}
}
