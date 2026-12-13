using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CTriditionalStyleCompletedInfo
{
	[CompilerGenerated]
	private int _0024JBA;

	[CompilerGenerated]
	private List<CharSimpleInfo> _0024kBA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024JBA;
		}
		[CompilerGenerated]
		set
		{
			_0024JBA = value;
		}
	}

	public List<CharSimpleInfo> CharInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024kBA;
		}
		[CompilerGenerated]
		set
		{
			_0024kBA = value;
		}
	}

	public CTriditionalStyleCompletedInfo(int _1)
	{
		EntryId = _1;
		CharInfos = new List<CharSimpleInfo>();
	}
}
