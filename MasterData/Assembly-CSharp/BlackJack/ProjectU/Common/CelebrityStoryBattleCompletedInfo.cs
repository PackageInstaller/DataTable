using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CelebrityStoryBattleCompletedInfo
{
	[CompilerGenerated]
	private int _0024SBA;

	[CompilerGenerated]
	private int _0024tBA;

	[CompilerGenerated]
	private int _0024TBA;

	[CompilerGenerated]
	private int _0024uBA;

	[CompilerGenerated]
	private int _0024UBA;

	public Dictionary<int, int> CelebrityProps = new Dictionary<int, int>();

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024SBA;
		}
		[CompilerGenerated]
		set
		{
			_0024SBA = value;
		}
	}

	public int SubRank
	{
		[CompilerGenerated]
		get
		{
			return _0024tBA;
		}
		[CompilerGenerated]
		set
		{
			_0024tBA = value;
		}
	}

	public int BackgroupPic
	{
		[CompilerGenerated]
		get
		{
			return _0024TBA;
		}
		[CompilerGenerated]
		set
		{
			_0024TBA = value;
		}
	}

	public int CurAge
	{
		[CompilerGenerated]
		get
		{
			return _0024uBA;
		}
		[CompilerGenerated]
		set
		{
			_0024uBA = value;
		}
	}

	public int SpineId
	{
		[CompilerGenerated]
		get
		{
			return _0024UBA;
		}
		[CompilerGenerated]
		set
		{
			_0024UBA = value;
		}
	}

	public static int _0024kFb(int _1, int _1)
	{
		return _1 * 1000 + _1;
	}

	public static void _0024KFb(int _1, out int _1, out CelebrifyStoryOriginPropType _1)
	{
		_1 /= 1000;
		_1 = (CelebrifyStoryOriginPropType)(_1 - _1 * 1000);
	}

	public int _0024lFb()
	{
		return _0024kFb(EntryId, SubRank);
	}
}
