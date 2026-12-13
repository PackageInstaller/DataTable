using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PVPLobbyRoomPlayerBaseInfo
{
	[CompilerGenerated]
	private PlayerSimpleInfo _0024jMA;

	[CompilerGenerated]
	private int _0024JMA;

	[CompilerGenerated]
	private int _0024kMA;

	[CompilerGenerated]
	private int _0024KMA;

	public List<int> AchieveTagIds = new List<int>();

	public PlayerSimpleInfo BaseInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024jMA;
		}
		[CompilerGenerated]
		set
		{
			_0024jMA = value;
		}
	}

	public int Grade
	{
		[CompilerGenerated]
		get
		{
			return _0024JMA;
		}
		[CompilerGenerated]
		set
		{
			_0024JMA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024kMA;
		}
		[CompilerGenerated]
		set
		{
			_0024kMA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024KMA;
		}
		[CompilerGenerated]
		set
		{
			_0024KMA = value;
		}
	}

	public string _0024Lkb()
	{
		if (BaseInfo != null)
		{
			return BaseInfo.UserId;
		}
		return "";
	}
}
