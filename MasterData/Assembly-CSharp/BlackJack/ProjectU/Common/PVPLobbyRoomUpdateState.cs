using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PVPLobbyRoomUpdateState
{
	[CompilerGenerated]
	private int _0024lMA;

	[CompilerGenerated]
	private ulong _0024LMA;

	[CompilerGenerated]
	private PVPLobbyRoomState _0024mMA;

	[CompilerGenerated]
	private string _0024MMA;

	[CompilerGenerated]
	private ulong _0024nMA;

	[CompilerGenerated]
	private bool _0024NMA;

	[CompilerGenerated]
	private Dictionary<string, bool> _0024oMA;

	[CompilerGenerated]
	private PVPLobbyRoomInitInfo _0024OMA;

	[CompilerGenerated]
	private string _0024pMA;

	[CompilerGenerated]
	private PVPLobbyRoomPlayerBaseInfo _0024PMA;

	[CompilerGenerated]
	private List<string> _0024qMA;

	public int RoomId
	{
		[CompilerGenerated]
		get
		{
			return _0024lMA;
		}
		[CompilerGenerated]
		set
		{
			_0024lMA = value;
		}
	}

	public ulong RoomSession
	{
		[CompilerGenerated]
		get
		{
			return _0024LMA;
		}
		[CompilerGenerated]
		set
		{
			_0024LMA = value;
		}
	}

	public PVPLobbyRoomState RoomState
	{
		[CompilerGenerated]
		get
		{
			return _0024mMA;
		}
		[CompilerGenerated]
		set
		{
			_0024mMA = value;
		}
	}

	public string HostUserId
	{
		[CompilerGenerated]
		get
		{
			return _0024MMA;
		}
		[CompilerGenerated]
		set
		{
			_0024MMA = value;
		}
	}

	public ulong GameSessionId
	{
		[CompilerGenerated]
		get
		{
			return _0024nMA;
		}
		[CompilerGenerated]
		set
		{
			_0024nMA = value;
		}
	}

	public bool RoomClosed
	{
		[CompilerGenerated]
		get
		{
			return _0024NMA;
		}
		[CompilerGenerated]
		set
		{
			_0024NMA = value;
		}
	}

	public Dictionary<string, bool> PlayerState
	{
		[CompilerGenerated]
		get
		{
			return _0024oMA;
		}
		[CompilerGenerated]
		set
		{
			_0024oMA = value;
		}
	}

	public PVPLobbyRoomInitInfo InitInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024OMA;
		}
		[CompilerGenerated]
		set
		{
			_0024OMA = value;
		}
	}

	public string RemoveUserId
	{
		[CompilerGenerated]
		get
		{
			return _0024pMA;
		}
		[CompilerGenerated]
		set
		{
			_0024pMA = value;
		}
	}

	public PVPLobbyRoomPlayerBaseInfo AddUserInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024PMA;
		}
		[CompilerGenerated]
		set
		{
			_0024PMA = value;
		}
	}

	public List<string> DisconnectUserIds
	{
		[CompilerGenerated]
		get
		{
			return _0024qMA;
		}
		[CompilerGenerated]
		set
		{
			_0024qMA = value;
		}
	}

	public PVPLobbyRoomUpdateState()
	{
		RoomClosed = false;
	}
}
