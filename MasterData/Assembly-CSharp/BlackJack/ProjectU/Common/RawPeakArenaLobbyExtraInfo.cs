using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawPeakArenaLobbyExtraInfo
{
	public List<CharInstanceInfo> SelfPlayerBox = new List<CharInstanceInfo>();

	public List<int> AchieveTagIds = new List<int>();

	[CompilerGenerated]
	private int _0024PhA;

	[CompilerGenerated]
	private int _0024qhA;

	[CompilerGenerated]
	private int _0024QhA;

	public List<int> IgnoreCharIds = new List<int>();

	public int Grade
	{
		[CompilerGenerated]
		get
		{
			return _0024PhA;
		}
		[CompilerGenerated]
		set
		{
			_0024PhA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024qhA;
		}
		[CompilerGenerated]
		set
		{
			_0024qhA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024QhA;
		}
		[CompilerGenerated]
		set
		{
			_0024QhA = value;
		}
	}
}
