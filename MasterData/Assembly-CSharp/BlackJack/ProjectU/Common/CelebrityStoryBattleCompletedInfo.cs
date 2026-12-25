using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CelebrityStoryBattleCompletedInfo
{
	[CompilerGenerated]
	private int _0024KcA;

	[CompilerGenerated]
	private int _0024lcA;

	[CompilerGenerated]
	private int _0024LcA;

	[CompilerGenerated]
	private int _0024mcA;

	[CompilerGenerated]
	private int _0024McA;

	public Dictionary<int, int> CelebrityProps = new Dictionary<int, int>();

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024KcA;
		}
		[CompilerGenerated]
		set
		{
			_0024KcA = value;
		}
	}

	public int SubRank
	{
		[CompilerGenerated]
		get
		{
			return _0024lcA;
		}
		[CompilerGenerated]
		set
		{
			_0024lcA = value;
		}
	}

	public int BackgroupPic
	{
		[CompilerGenerated]
		get
		{
			return _0024LcA;
		}
		[CompilerGenerated]
		set
		{
			_0024LcA = value;
		}
	}

	public int CurAge
	{
		[CompilerGenerated]
		get
		{
			return _0024mcA;
		}
		[CompilerGenerated]
		set
		{
			_0024mcA = value;
		}
	}

	public int SpineId
	{
		[CompilerGenerated]
		get
		{
			return _0024McA;
		}
		[CompilerGenerated]
		set
		{
			_0024McA = value;
		}
	}

	public static int _0024qgb(int p1, int p2)
	{
		return p1 * 1000 + p2;
	}

	public static void _0024Qgb(int p1, out int p2, out CelebrifyStoryOriginPropType p3)
	{
		p2 = p1 / 1000;
		p3 = (CelebrifyStoryOriginPropType)(p1 - p2 * 1000);
	}

	public int _0024rgb()
	{
		return _0024qgb(EntryId, SubRank);
	}
}
