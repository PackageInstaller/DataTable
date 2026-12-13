using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawPeakArenaLobbyExtraInfo
{
	public List<CharInstanceInfo> SelfPlayerBox = new List<CharInstanceInfo>();

	public List<int> AchieveTagIds = new List<int>();

	[CompilerGenerated]
	private int _0024ShA;

	[CompilerGenerated]
	private int _0024thA;

	[CompilerGenerated]
	private int _0024ThA;

	public List<int> IgnoreCharIds = new List<int>();

	public int Grade
	{
		[CompilerGenerated]
		get
		{
			return _0024ShA;
		}
		[CompilerGenerated]
		set
		{
			_0024ShA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024thA;
		}
		[CompilerGenerated]
		set
		{
			_0024thA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024ThA;
		}
		[CompilerGenerated]
		set
		{
			_0024ThA = value;
		}
	}
}
