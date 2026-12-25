using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiZhanJiChallengeLevelDetailScoreInfo
{
	public List<TianDiZhanJiChallengeLevelCharacterScoreInfo> CharacterScoreInfos = new List<TianDiZhanJiChallengeLevelCharacterScoreInfo>();

	[CompilerGenerated]
	private int _0024zUA;

	[CompilerGenerated]
	private int _0024ZUA;

	public int KillMonsterScore
	{
		[CompilerGenerated]
		get
		{
			return _0024zUA;
		}
		[CompilerGenerated]
		set
		{
			_0024zUA = value;
		}
	}

	public int PickUpItemScore
	{
		[CompilerGenerated]
		get
		{
			return _0024ZUA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZUA = value;
		}
	}
}
