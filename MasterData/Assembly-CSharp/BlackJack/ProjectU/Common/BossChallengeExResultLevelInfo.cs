using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BossChallengeExResultLevelInfo
{
	[CompilerGenerated]
	private int _0024PaA;

	[CompilerGenerated]
	private int _0024qaA;

	public List<CharSimpleInfo> UsedCharSimpleInfos = new List<CharSimpleInfo>();

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024PaA;
		}
		[CompilerGenerated]
		set
		{
			_0024PaA = value;
		}
	}

	public int RoundCount
	{
		[CompilerGenerated]
		get
		{
			return _0024qaA;
		}
		[CompilerGenerated]
		set
		{
			_0024qaA = value;
		}
	}
}
