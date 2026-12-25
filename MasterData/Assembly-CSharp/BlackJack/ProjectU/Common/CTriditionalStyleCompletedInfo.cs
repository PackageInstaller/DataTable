using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CTriditionalStyleCompletedInfo
{
	[CompilerGenerated]
	private int _0024BcA;

	[CompilerGenerated]
	private List<CharSimpleInfo> _0024ccA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024BcA;
		}
		[CompilerGenerated]
		set
		{
			_0024BcA = value;
		}
	}

	public List<CharSimpleInfo> CharInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024ccA;
		}
		[CompilerGenerated]
		set
		{
			_0024ccA = value;
		}
	}

	public CTriditionalStyleCompletedInfo(int p1)
	{
		EntryId = p1;
		CharInfos = new List<CharSimpleInfo>();
	}
}
