using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiZhanJiChallengeLevelInfo
{
	[CompilerGenerated]
	private int _0024wUA;

	[CompilerGenerated]
	private int _0024WUA;

	public List<int> AffixIds = new List<int>();

	[CompilerGenerated]
	private int _0024xUA;

	public TianDiZhanJiChallengeLevelDetailScoreInfo DetailScoreInfo = new TianDiZhanJiChallengeLevelDetailScoreInfo();

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024wUA;
		}
		[CompilerGenerated]
		set
		{
			_0024wUA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024WUA;
		}
		[CompilerGenerated]
		set
		{
			_0024WUA = value;
		}
	}

	public int BattleSceneLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024xUA;
		}
		[CompilerGenerated]
		set
		{
			_0024xUA = value;
		}
	}
}
