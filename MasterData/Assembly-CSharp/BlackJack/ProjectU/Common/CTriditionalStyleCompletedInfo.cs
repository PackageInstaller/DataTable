using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CTriditionalStyleCompletedInfo
{
	[CompilerGenerated]
	private int _0024GBA;

	[CompilerGenerated]
	private List<CharSimpleInfo> _0024hBA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024GBA;
		}
		[CompilerGenerated]
		set
		{
			_0024GBA = value;
		}
	}

	public List<CharSimpleInfo> CharInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024hBA;
		}
		[CompilerGenerated]
		set
		{
			_0024hBA = value;
		}
	}

	public CTriditionalStyleCompletedInfo(int _1)
	{
		EntryId = _1;
		CharInfos = new List<CharSimpleInfo>();
	}
}
