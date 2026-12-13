using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CTriditionalStyleExtCompletedInfo
{
	[CompilerGenerated]
	private int _0024HBA;

	[CompilerGenerated]
	private int _0024iBA;

	public List<CharSimpleInfo> CharInfos = new List<CharSimpleInfo>();

	public int EntryId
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

	public int SubCat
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

	public CTriditionalStyleExtCompletedInfo(int _1, int _1)
	{
		EntryId = _1;
		SubCat = _1;
	}

	public static int _0024BFb(int _1, int _1)
	{
		return _1 * 1000 + _1;
	}

	public static void _0024cFb(int _1, out int _1, out int _1)
	{
		_1 /= 1000;
		_1 -= _1 * 1000;
	}

	public int _0024CFb()
	{
		return _0024BFb(EntryId, SubCat);
	}
}
