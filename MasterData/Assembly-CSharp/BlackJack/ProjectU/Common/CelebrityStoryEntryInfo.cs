using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CelebrityStoryEntryInfo
{
	[CompilerGenerated]
	private int _0024IBA;

	[CompilerGenerated]
	private CelebrityStoryGameInfo _0024jBA;

	public HashSet<int> UnlockOriginIds = new HashSet<int>();

	public Dictionary<int, int> EndingTimes = new Dictionary<int, int>();

	[CompilerGenerated]
	private int _0024JBA;

	public Dictionary<int, int> HisHighScore = new Dictionary<int, int>();

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024IBA;
		}
		[CompilerGenerated]
		set
		{
			_0024IBA = value;
		}
	}

	public CelebrityStoryGameInfo CurGameInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024jBA;
		}
		[CompilerGenerated]
		set
		{
			_0024jBA = value;
		}
	}

	public int GameTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024JBA;
		}
		[CompilerGenerated]
		set
		{
			_0024JBA = value;
		}
	}

	public bool _0024dFb()
	{
		if (CurGameInfo != null)
		{
			return CurGameInfo.IsGameOver;
		}
		return true;
	}
}
