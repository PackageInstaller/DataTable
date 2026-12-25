using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PVPLobbyPlayerSimpleInfo : PlayerSimpleInfo
{
	[CompilerGenerated]
	private int _0024UNA;

	[CompilerGenerated]
	private int _0024vNA;

	[CompilerGenerated]
	private int _0024VNA;

	public List<int> AchieveTagIds = new List<int>();

	public int Grade
	{
		[CompilerGenerated]
		get
		{
			return _0024UNA;
		}
		[CompilerGenerated]
		set
		{
			_0024UNA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024vNA;
		}
		[CompilerGenerated]
		set
		{
			_0024vNA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024VNA;
		}
		[CompilerGenerated]
		set
		{
			_0024VNA = value;
		}
	}
}
