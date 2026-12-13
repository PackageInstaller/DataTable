using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CloudGalleryEntryInfo
{
	[CompilerGenerated]
	private int _0024vDA;

	[CompilerGenerated]
	private int _0024VDA;

	[CompilerGenerated]
	private List<CloudGalleryLevelInfo> _0024wDA;

	[CompilerGenerated]
	private List<int> _0024WDA;

	[CompilerGenerated]
	private int _0024xDA;

	[CompilerGenerated]
	private int _0024XDA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024vDA;
		}
		[CompilerGenerated]
		set
		{
			_0024vDA = value;
		}
	}

	public int DifficultyId
	{
		[CompilerGenerated]
		get
		{
			return _0024VDA;
		}
		[CompilerGenerated]
		set
		{
			_0024VDA = value;
		}
	}

	public List<CloudGalleryLevelInfo> LevelInfoList
	{
		[CompilerGenerated]
		get
		{
			return _0024wDA;
		}
		[CompilerGenerated]
		private set
		{
			_0024wDA = value;
		}
	}

	public List<int> CompletedDifficultyIdList
	{
		[CompilerGenerated]
		get
		{
			return _0024WDA;
		}
		[CompilerGenerated]
		private set
		{
			_0024WDA = value;
		}
	}

	public int ClaimedTopScoreRewardId
	{
		[CompilerGenerated]
		get
		{
			return _0024xDA;
		}
		[CompilerGenerated]
		set
		{
			_0024xDA = value;
		}
	}

	public int TotalScore
	{
		[CompilerGenerated]
		get
		{
			return _0024XDA;
		}
		[CompilerGenerated]
		set
		{
			_0024XDA = value;
		}
	}

	public CloudGalleryEntryInfo(int _1)
	{
		EntryId = _1;
		LevelInfoList = new List<CloudGalleryLevelInfo>();
		CompletedDifficultyIdList = new List<int>();
	}
}
