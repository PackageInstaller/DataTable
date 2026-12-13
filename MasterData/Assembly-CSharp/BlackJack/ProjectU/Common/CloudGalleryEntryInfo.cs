using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CloudGalleryEntryInfo
{
	[CompilerGenerated]
	private int _0024yDA;

	[CompilerGenerated]
	private int _0024YDA;

	[CompilerGenerated]
	private List<CloudGalleryLevelInfo> _0024zDA;

	[CompilerGenerated]
	private List<int> _0024ZDA;

	[CompilerGenerated]
	private int _0024aeA;

	[CompilerGenerated]
	private int _0024AeA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024yDA;
		}
		[CompilerGenerated]
		set
		{
			_0024yDA = value;
		}
	}

	public int DifficultyId
	{
		[CompilerGenerated]
		get
		{
			return _0024YDA;
		}
		[CompilerGenerated]
		set
		{
			_0024YDA = value;
		}
	}

	public List<CloudGalleryLevelInfo> LevelInfoList
	{
		[CompilerGenerated]
		get
		{
			return _0024zDA;
		}
		[CompilerGenerated]
		private set
		{
			_0024zDA = value;
		}
	}

	public List<int> CompletedDifficultyIdList
	{
		[CompilerGenerated]
		get
		{
			return _0024ZDA;
		}
		[CompilerGenerated]
		private set
		{
			_0024ZDA = value;
		}
	}

	public int ClaimedTopScoreRewardId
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

	public int TotalScore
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

	public CloudGalleryEntryInfo(int _1)
	{
		EntryId = _1;
		LevelInfoList = new List<CloudGalleryLevelInfo>();
		CompletedDifficultyIdList = new List<int>();
	}
}
