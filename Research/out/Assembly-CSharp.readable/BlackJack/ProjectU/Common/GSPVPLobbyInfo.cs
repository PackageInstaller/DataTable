using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GSPVPLobbyInfo
{
	[CompilerGenerated]
	private PVPLobbyRoomBaseInfo _0024uNA;

	public Dictionary<int, List<int>> TeamBoxInfos = new Dictionary<int, List<int>>();

	public Dictionary<int, List<int>> TeamBoxReInforceIds = new Dictionary<int, List<int>>();

	public PVPLobbyRoomBaseInfo CurRoomInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024uNA;
		}
		[CompilerGenerated]
		set
		{
			_0024uNA = value;
		}
	}

	public List<int> _0024VKb(int p1)
	{
		if (!TeamBoxInfos.TryGetValue(p1, out var value) || value == null)
		{
			return new List<int>();
		}
		return new List<int>(value);
	}

	public List<int> _0024wKb(int p1)
	{
		if (!TeamBoxReInforceIds.TryGetValue(p1, out var value) || value == null)
		{
			return new List<int>();
		}
		return new List<int>(value);
	}
}
