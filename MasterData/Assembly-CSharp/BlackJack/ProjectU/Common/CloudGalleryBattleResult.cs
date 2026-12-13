using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CloudGalleryBattleResult
{
	[CompilerGenerated]
	private int _0024ZDA;

	[CompilerGenerated]
	private int _0024aeA;

	[CompilerGenerated]
	private int _0024AeA;

	[CompilerGenerated]
	private List<int> _0024beA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024ZDA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZDA = value;
		}
	}

	public int DifficultyId
	{
		[CompilerGenerated]
		get
		{
			return _0024aeA;
		}
		[CompilerGenerated]
		set
		{
			_0024aeA = value;
		}
	}

	public int ScoreRewardCount
	{
		[CompilerGenerated]
		get
		{
			return _0024AeA;
		}
		[CompilerGenerated]
		set
		{
			_0024AeA = value;
		}
	}

	public List<int> CompleteCharIdList
	{
		[CompilerGenerated]
		get
		{
			return _0024beA;
		}
		[CompilerGenerated]
		private set
		{
			_0024beA = value;
		}
	}

	public CloudGalleryBattleResult()
	{
		CompleteCharIdList = new List<int>();
	}
}
