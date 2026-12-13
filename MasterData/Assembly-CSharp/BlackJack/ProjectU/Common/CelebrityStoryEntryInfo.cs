using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CelebrityStoryEntryInfo
{
	[CompilerGenerated]
	private int _0024LBA;

	[CompilerGenerated]
	private CelebrityStoryGameInfo _0024mBA;

	public HashSet<int> UnlockOriginIds = new HashSet<int>();

	public Dictionary<int, int> EndingTimes = new Dictionary<int, int>();

	[CompilerGenerated]
	private int _0024MBA;

	public Dictionary<int, int> HisHighScore = new Dictionary<int, int>();

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024LBA;
		}
		[CompilerGenerated]
		set
		{
			_0024LBA = value;
		}
	}

	public CelebrityStoryGameInfo CurGameInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024mBA;
		}
		[CompilerGenerated]
		set
		{
			_0024mBA = value;
		}
	}

	public int GameTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024MBA;
		}
		[CompilerGenerated]
		set
		{
			_0024MBA = value;
		}
	}

	public bool _0024EFb()
	{
		if (CurGameInfo != null)
		{
			return CurGameInfo.IsGameOver;
		}
		return true;
	}
}
