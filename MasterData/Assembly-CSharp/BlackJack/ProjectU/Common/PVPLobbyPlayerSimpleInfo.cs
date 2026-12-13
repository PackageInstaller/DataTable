using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PVPLobbyPlayerSimpleInfo : PlayerSimpleInfo
{
	[CompilerGenerated]
	private int _0024BNA;

	[CompilerGenerated]
	private int _0024cNA;

	[CompilerGenerated]
	private int _0024CNA;

	public List<int> AchieveTagIds = new List<int>();

	public int Grade
	{
		[CompilerGenerated]
		get
		{
			return _0024BNA;
		}
		[CompilerGenerated]
		set
		{
			_0024BNA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024cNA;
		}
		[CompilerGenerated]
		set
		{
			_0024cNA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024CNA;
		}
		[CompilerGenerated]
		set
		{
			_0024CNA = value;
		}
	}
}
