using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiZhanJiChallengeLevelDetailScoreInfo
{
	public List<TianDiZhanJiChallengeLevelCharacterScoreInfo> CharacterScoreInfos = new List<TianDiZhanJiChallengeLevelCharacterScoreInfo>();

	[CompilerGenerated]
	private int _0024gUA;

	[CompilerGenerated]
	private int _0024GUA;

	public int KillMonsterScore
	{
		[CompilerGenerated]
		get
		{
			return _0024gUA;
		}
		[CompilerGenerated]
		set
		{
			_0024gUA = value;
		}
	}

	public int PickUpItemScore
	{
		[CompilerGenerated]
		get
		{
			return _0024GUA;
		}
		[CompilerGenerated]
		set
		{
			_0024GUA = value;
		}
	}
}
