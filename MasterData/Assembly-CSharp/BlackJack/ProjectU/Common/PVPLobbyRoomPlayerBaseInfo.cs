using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PVPLobbyRoomPlayerBaseInfo
{
	[CompilerGenerated]
	private PlayerSimpleInfo _0024TnA;

	[CompilerGenerated]
	private int _0024unA;

	[CompilerGenerated]
	private int _0024UnA;

	[CompilerGenerated]
	private int _0024vnA;

	public List<int> AchieveTagIds = new List<int>();

	public PlayerSimpleInfo BaseInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024TnA;
		}
		[CompilerGenerated]
		set
		{
			_0024TnA = value;
		}
	}

	public int Grade
	{
		[CompilerGenerated]
		get
		{
			return _0024unA;
		}
		[CompilerGenerated]
		set
		{
			_0024unA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024UnA;
		}
		[CompilerGenerated]
		set
		{
			_0024UnA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024vnA;
		}
		[CompilerGenerated]
		set
		{
			_0024vnA = value;
		}
	}

	public string _0024pkb()
	{
		if (BaseInfo != null)
		{
			return BaseInfo.UserId;
		}
		return "";
	}
}
