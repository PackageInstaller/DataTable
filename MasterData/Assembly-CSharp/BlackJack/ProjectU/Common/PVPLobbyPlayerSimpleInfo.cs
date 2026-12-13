using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PVPLobbyPlayerSimpleInfo : PlayerSimpleInfo
{
	[CompilerGenerated]
	private int _0024rMA;

	[CompilerGenerated]
	private int _0024RMA;

	[CompilerGenerated]
	private int _0024sMA;

	public List<int> AchieveTagIds = new List<int>();

	public int Grade
	{
		[CompilerGenerated]
		get
		{
			return _0024rMA;
		}
		[CompilerGenerated]
		set
		{
			_0024rMA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024RMA;
		}
		[CompilerGenerated]
		set
		{
			_0024RMA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024sMA;
		}
		[CompilerGenerated]
		set
		{
			_0024sMA = value;
		}
	}
}
