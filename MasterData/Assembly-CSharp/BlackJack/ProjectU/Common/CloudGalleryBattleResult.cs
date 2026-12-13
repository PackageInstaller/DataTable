using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CloudGalleryBattleResult
{
	[CompilerGenerated]
	private int _0024CeA;

	[CompilerGenerated]
	private int _0024deA;

	[CompilerGenerated]
	private int _0024DeA;

	[CompilerGenerated]
	private List<int> _0024eeA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024CeA;
		}
		[CompilerGenerated]
		set
		{
			_0024CeA = value;
		}
	}

	public int DifficultyId
	{
		[CompilerGenerated]
		get
		{
			return _0024deA;
		}
		[CompilerGenerated]
		set
		{
			_0024deA = value;
		}
	}

	public int ScoreRewardCount
	{
		[CompilerGenerated]
		get
		{
			return _0024DeA;
		}
		[CompilerGenerated]
		set
		{
			_0024DeA = value;
		}
	}

	public List<int> CompleteCharIdList
	{
		[CompilerGenerated]
		get
		{
			return _0024eeA;
		}
		[CompilerGenerated]
		private set
		{
			_0024eeA = value;
		}
	}

	public CloudGalleryBattleResult()
	{
		CompleteCharIdList = new List<int>();
	}
}
