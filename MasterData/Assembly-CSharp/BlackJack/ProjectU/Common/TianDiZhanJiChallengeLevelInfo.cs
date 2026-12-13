using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiZhanJiChallengeLevelInfo
{
	[CompilerGenerated]
	private int _0024STA;

	[CompilerGenerated]
	private int _0024tTA;

	public List<int> AffixIds = new List<int>();

	[CompilerGenerated]
	private int _0024TTA;

	public TianDiZhanJiChallengeLevelDetailScoreInfo DetailScoreInfo = new TianDiZhanJiChallengeLevelDetailScoreInfo();

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024STA;
		}
		[CompilerGenerated]
		set
		{
			_0024STA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024tTA;
		}
		[CompilerGenerated]
		set
		{
			_0024tTA = value;
		}
	}

	public int BattleSceneLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024TTA;
		}
		[CompilerGenerated]
		set
		{
			_0024TTA = value;
		}
	}
}
