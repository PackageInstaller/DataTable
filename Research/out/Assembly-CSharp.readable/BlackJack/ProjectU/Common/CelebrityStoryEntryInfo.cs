using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CelebrityStoryEntryInfo
{
	[CompilerGenerated]
	private int _0024DcA;

	[CompilerGenerated]
	private CelebrityStoryGameInfo _0024ecA;

	public HashSet<int> UnlockOriginIds = new HashSet<int>();

	public Dictionary<int, int> EndingTimes = new Dictionary<int, int>();

	[CompilerGenerated]
	private int _0024EcA;

	public Dictionary<int, int> HisHighScore = new Dictionary<int, int>();

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024DcA;
		}
		[CompilerGenerated]
		set
		{
			_0024DcA = value;
		}
	}

	public CelebrityStoryGameInfo CurGameInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024ecA;
		}
		[CompilerGenerated]
		set
		{
			_0024ecA = value;
		}
	}

	public int GameTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024EcA;
		}
		[CompilerGenerated]
		set
		{
			_0024EcA = value;
		}
	}

	public bool _0024Kgb()
	{
		if (CurGameInfo != null)
		{
			return CurGameInfo.IsGameOver;
		}
		return true;
	}
}
