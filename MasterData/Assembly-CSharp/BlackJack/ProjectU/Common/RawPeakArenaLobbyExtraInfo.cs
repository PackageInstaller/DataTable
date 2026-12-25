using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawPeakArenaLobbyExtraInfo
{
	public List<CharInstanceInfo> SelfPlayerBox = new List<CharInstanceInfo>();

	public List<int> AchieveTagIds = new List<int>();

	[CompilerGenerated]
	private int _0024KHA;

	[CompilerGenerated]
	private int _0024lHA;

	[CompilerGenerated]
	private int _0024LHA;

	public List<int> IgnoreCharIds = new List<int>();

	public int Grade
	{
		[CompilerGenerated]
		get
		{
			return _0024KHA;
		}
		[CompilerGenerated]
		set
		{
			_0024KHA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024lHA;
		}
		[CompilerGenerated]
		set
		{
			_0024lHA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024LHA;
		}
		[CompilerGenerated]
		set
		{
			_0024LHA = value;
		}
	}
}
