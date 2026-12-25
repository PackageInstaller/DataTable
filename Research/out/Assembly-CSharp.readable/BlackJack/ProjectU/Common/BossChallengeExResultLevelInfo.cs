using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BossChallengeExResultLevelInfo
{
	[CompilerGenerated]
	private int _0024KAA;

	[CompilerGenerated]
	private int _0024lAA;

	public List<CharSimpleInfo> UsedCharSimpleInfos = new List<CharSimpleInfo>();

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024KAA;
		}
		[CompilerGenerated]
		set
		{
			_0024KAA = value;
		}
	}

	public int RoundCount
	{
		[CompilerGenerated]
		get
		{
			return _0024lAA;
		}
		[CompilerGenerated]
		set
		{
			_0024lAA = value;
		}
	}
}
