using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CTriditionalStyleExtCompletedInfo
{
	[CompilerGenerated]
	private int _0024CcA;

	[CompilerGenerated]
	private int _0024dcA;

	public List<CharSimpleInfo> CharInfos = new List<CharSimpleInfo>();

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024CcA;
		}
		[CompilerGenerated]
		set
		{
			_0024CcA = value;
		}
	}

	public int SubCat
	{
		[CompilerGenerated]
		get
		{
			return _0024dcA;
		}
		[CompilerGenerated]
		set
		{
			_0024dcA = value;
		}
	}

	public CTriditionalStyleExtCompletedInfo(int p1, int p2)
	{
		EntryId = p1;
		SubCat = p2;
	}

	public static int _0024jgb(int p1, int p2)
	{
		return p1 * 1000 + p2;
	}

	public static void _0024Jgb(int p1, out int p2, out int p3)
	{
		p2 = p1 / 1000;
		p3 = p1 - p2 * 1000;
	}

	public int _0024kgb()
	{
		return _0024jgb(EntryId, SubCat);
	}
}
