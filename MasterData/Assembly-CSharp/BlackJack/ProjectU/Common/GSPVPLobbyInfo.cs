using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GSPVPLobbyInfo
{
	[CompilerGenerated]
	private PVPLobbyRoomBaseInfo _0024bNA;

	public Dictionary<int, List<int>> TeamBoxInfos = new Dictionary<int, List<int>>();

	public Dictionary<int, List<int>> TeamBoxReInforceIds = new Dictionary<int, List<int>>();

	public PVPLobbyRoomBaseInfo CurRoomInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024bNA;
		}
		[CompilerGenerated]
		set
		{
			_0024bNA = value;
		}
	}

	public List<int> _0024Pkb(int _1)
	{
		if (!TeamBoxInfos.TryGetValue(_1, out var value) || value == null)
		{
			return new List<int>();
		}
		return new List<int>(value);
	}

	public List<int> _0024qkb(int _1)
	{
		if (!TeamBoxReInforceIds.TryGetValue(_1, out var value) || value == null)
		{
			return new List<int>();
		}
		return new List<int>(value);
	}
}
