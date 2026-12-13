using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiZhanJiChallengeLevelDetailScoreInfo
{
	public List<TianDiZhanJiChallengeLevelCharacterScoreInfo> CharacterScoreInfos = new List<TianDiZhanJiChallengeLevelCharacterScoreInfo>();

	[CompilerGenerated]
	private int _0024VTA;

	[CompilerGenerated]
	private int _0024wTA;

	public int KillMonsterScore
	{
		[CompilerGenerated]
		get
		{
			return _0024VTA;
		}
		[CompilerGenerated]
		set
		{
			_0024VTA = value;
		}
	}

	public int PickUpItemScore
	{
		[CompilerGenerated]
		get
		{
			return _0024wTA;
		}
		[CompilerGenerated]
		set
		{
			_0024wTA = value;
		}
	}
}
