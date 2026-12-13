using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CTriditionalStyleExtCompletedInfo
{
	[CompilerGenerated]
	private int _0024KBA;

	[CompilerGenerated]
	private int _0024lBA;

	public List<CharSimpleInfo> CharInfos = new List<CharSimpleInfo>();

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024KBA;
		}
		[CompilerGenerated]
		set
		{
			_0024KBA = value;
		}
	}

	public int SubCat
	{
		[CompilerGenerated]
		get
		{
			return _0024lBA;
		}
		[CompilerGenerated]
		set
		{
			_0024lBA = value;
		}
	}

	public CTriditionalStyleExtCompletedInfo(int _1, int _1)
	{
		EntryId = _1;
		SubCat = _1;
	}

	public static int _0024dFb(int _1, int _1)
	{
		return _1 * 1000 + _1;
	}

	public static void _0024DFb(int _1, out int _1, out int _1)
	{
		_1 /= 1000;
		_1 -= _1 * 1000;
	}

	public int _0024eFb()
	{
		return _0024dFb(EntryId, SubCat);
	}
}
