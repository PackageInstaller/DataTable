using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CloudGalleryEntryInfo
{
	[CompilerGenerated]
	private int _0024qeA;

	[CompilerGenerated]
	private int _0024QeA;

	[CompilerGenerated]
	private List<CloudGalleryLevelInfo> _0024reA;

	[CompilerGenerated]
	private List<int> _0024ReA;

	[CompilerGenerated]
	private int _0024seA;

	[CompilerGenerated]
	private int _0024SeA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024qeA;
		}
		[CompilerGenerated]
		set
		{
			_0024qeA = value;
		}
	}

	public int DifficultyId
	{
		[CompilerGenerated]
		get
		{
			return _0024QeA;
		}
		[CompilerGenerated]
		set
		{
			_0024QeA = value;
		}
	}

	public List<CloudGalleryLevelInfo> LevelInfoList
	{
		[CompilerGenerated]
		get
		{
			return _0024reA;
		}
		[CompilerGenerated]
		private set
		{
			_0024reA = value;
		}
	}

	public List<int> CompletedDifficultyIdList
	{
		[CompilerGenerated]
		get
		{
			return _0024ReA;
		}
		[CompilerGenerated]
		private set
		{
			_0024ReA = value;
		}
	}

	public int ClaimedTopScoreRewardId
	{
		[CompilerGenerated]
		get
		{
			return _0024seA;
		}
		[CompilerGenerated]
		set
		{
			_0024seA = value;
		}
	}

	public int TotalScore
	{
		[CompilerGenerated]
		get
		{
			return _0024SeA;
		}
		[CompilerGenerated]
		set
		{
			_0024SeA = value;
		}
	}

	public CloudGalleryEntryInfo(int p1)
	{
		EntryId = p1;
		LevelInfoList = new List<CloudGalleryLevelInfo>();
		CompletedDifficultyIdList = new List<int>();
	}
}
