using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BossChallengeExResultLevelInfo
{
	[CompilerGenerated]
	private int _0024SaA;

	[CompilerGenerated]
	private int _0024taA;

	public List<CharSimpleInfo> UsedCharSimpleInfos = new List<CharSimpleInfo>();

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024SaA;
		}
		[CompilerGenerated]
		set
		{
			_0024SaA = value;
		}
	}

	public int RoundCount
	{
		[CompilerGenerated]
		get
		{
			return _0024taA;
		}
		[CompilerGenerated]
		set
		{
			_0024taA = value;
		}
	}
}
