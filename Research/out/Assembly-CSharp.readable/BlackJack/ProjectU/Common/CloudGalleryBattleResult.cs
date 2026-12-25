using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CloudGalleryBattleResult
{
	[CompilerGenerated]
	private int _0024UeA;

	[CompilerGenerated]
	private int _0024veA;

	[CompilerGenerated]
	private int _0024VeA;

	[CompilerGenerated]
	private List<int> _0024weA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024UeA;
		}
		[CompilerGenerated]
		set
		{
			_0024UeA = value;
		}
	}

	public int DifficultyId
	{
		[CompilerGenerated]
		get
		{
			return _0024veA;
		}
		[CompilerGenerated]
		set
		{
			_0024veA = value;
		}
	}

	public int ScoreRewardCount
	{
		[CompilerGenerated]
		get
		{
			return _0024VeA;
		}
		[CompilerGenerated]
		set
		{
			_0024VeA = value;
		}
	}

	public List<int> CompleteCharIdList
	{
		[CompilerGenerated]
		get
		{
			return _0024weA;
		}
		[CompilerGenerated]
		private set
		{
			_0024weA = value;
		}
	}

	public CloudGalleryBattleResult()
	{
		CompleteCharIdList = new List<int>();
	}
}
