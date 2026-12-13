using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiZhanJiChallengeLevelInfo
{
	[CompilerGenerated]
	private int _0024dUA;

	[CompilerGenerated]
	private int _0024DUA;

	public List<int> AffixIds = new List<int>();

	[CompilerGenerated]
	private int _0024eUA;

	public TianDiZhanJiChallengeLevelDetailScoreInfo DetailScoreInfo = new TianDiZhanJiChallengeLevelDetailScoreInfo();

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024dUA;
		}
		[CompilerGenerated]
		set
		{
			_0024dUA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024DUA;
		}
		[CompilerGenerated]
		set
		{
			_0024DUA = value;
		}
	}

	public int BattleSceneLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024eUA;
		}
		[CompilerGenerated]
		set
		{
			_0024eUA = value;
		}
	}
}
