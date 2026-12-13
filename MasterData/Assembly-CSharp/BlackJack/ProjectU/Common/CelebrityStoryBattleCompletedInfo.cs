using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CelebrityStoryBattleCompletedInfo
{
	[CompilerGenerated]
	private int _0024PBA;

	[CompilerGenerated]
	private int _0024qBA;

	[CompilerGenerated]
	private int _0024QBA;

	[CompilerGenerated]
	private int _0024rBA;

	[CompilerGenerated]
	private int _0024RBA;

	public Dictionary<int, int> CelebrityProps = new Dictionary<int, int>();

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024PBA;
		}
		[CompilerGenerated]
		set
		{
			_0024PBA = value;
		}
	}

	public int SubRank
	{
		[CompilerGenerated]
		get
		{
			return _0024qBA;
		}
		[CompilerGenerated]
		set
		{
			_0024qBA = value;
		}
	}

	public int BackgroupPic
	{
		[CompilerGenerated]
		get
		{
			return _0024QBA;
		}
		[CompilerGenerated]
		set
		{
			_0024QBA = value;
		}
	}

	public int CurAge
	{
		[CompilerGenerated]
		get
		{
			return _0024rBA;
		}
		[CompilerGenerated]
		set
		{
			_0024rBA = value;
		}
	}

	public int SpineId
	{
		[CompilerGenerated]
		get
		{
			return _0024RBA;
		}
		[CompilerGenerated]
		set
		{
			_0024RBA = value;
		}
	}

	public static int _0024IFb(int _1, int _1)
	{
		return _1 * 1000 + _1;
	}

	public static void _0024jFb(int _1, out int _1, out CelebrifyStoryOriginPropType _1)
	{
		_1 /= 1000;
		_1 = (CelebrifyStoryOriginPropType)(_1 - _1 * 1000);
	}

	public int _0024JFb()
	{
		return _0024IFb(EntryId, SubRank);
	}
}
