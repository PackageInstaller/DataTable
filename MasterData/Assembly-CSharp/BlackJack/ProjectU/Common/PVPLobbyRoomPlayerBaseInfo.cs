using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PVPLobbyRoomPlayerBaseInfo
{
	[CompilerGenerated]
	private PlayerSimpleInfo _0024MNA;

	[CompilerGenerated]
	private int _0024nNA;

	[CompilerGenerated]
	private int _0024NNA;

	[CompilerGenerated]
	private int _0024oNA;

	public List<int> AchieveTagIds = new List<int>();

	public PlayerSimpleInfo BaseInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024MNA;
		}
		[CompilerGenerated]
		set
		{
			_0024MNA = value;
		}
	}

	public int Grade
	{
		[CompilerGenerated]
		get
		{
			return _0024nNA;
		}
		[CompilerGenerated]
		set
		{
			_0024nNA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024NNA;
		}
		[CompilerGenerated]
		set
		{
			_0024NNA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024oNA;
		}
		[CompilerGenerated]
		set
		{
			_0024oNA = value;
		}
	}

	public string _0024vKb()
	{
		if (BaseInfo != null)
		{
			return BaseInfo.UserId;
		}
		return "";
	}
}
