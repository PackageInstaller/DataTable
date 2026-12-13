using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PVPLobbyRoomUpdateState
{
	[CompilerGenerated]
	private int _0024VnA;

	[CompilerGenerated]
	private ulong _0024wnA;

	[CompilerGenerated]
	private PVPLobbyRoomState _0024WnA;

	[CompilerGenerated]
	private string _0024xnA;

	[CompilerGenerated]
	private ulong _0024XnA;

	[CompilerGenerated]
	private bool _0024ynA;

	[CompilerGenerated]
	private Dictionary<string, bool> _0024YnA;

	[CompilerGenerated]
	private PVPLobbyRoomInitInfo _0024znA;

	[CompilerGenerated]
	private string _0024ZnA;

	[CompilerGenerated]
	private PVPLobbyRoomPlayerBaseInfo _0024aNA;

	[CompilerGenerated]
	private List<string> _0024ANA;

	public int RoomId
	{
		[CompilerGenerated]
		get
		{
			return _0024VnA;
		}
		[CompilerGenerated]
		set
		{
			_0024VnA = value;
		}
	}

	public ulong RoomSession
	{
		[CompilerGenerated]
		get
		{
			return _0024wnA;
		}
		[CompilerGenerated]
		set
		{
			_0024wnA = value;
		}
	}

	public PVPLobbyRoomState RoomState
	{
		[CompilerGenerated]
		get
		{
			return _0024WnA;
		}
		[CompilerGenerated]
		set
		{
			_0024WnA = value;
		}
	}

	public string HostUserId
	{
		[CompilerGenerated]
		get
		{
			return _0024xnA;
		}
		[CompilerGenerated]
		set
		{
			_0024xnA = value;
		}
	}

	public ulong GameSessionId
	{
		[CompilerGenerated]
		get
		{
			return _0024XnA;
		}
		[CompilerGenerated]
		set
		{
			_0024XnA = value;
		}
	}

	public bool RoomClosed
	{
		[CompilerGenerated]
		get
		{
			return _0024ynA;
		}
		[CompilerGenerated]
		set
		{
			_0024ynA = value;
		}
	}

	public Dictionary<string, bool> PlayerState
	{
		[CompilerGenerated]
		get
		{
			return _0024YnA;
		}
		[CompilerGenerated]
		set
		{
			_0024YnA = value;
		}
	}

	public PVPLobbyRoomInitInfo InitInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024znA;
		}
		[CompilerGenerated]
		set
		{
			_0024znA = value;
		}
	}

	public string RemoveUserId
	{
		[CompilerGenerated]
		get
		{
			return _0024ZnA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZnA = value;
		}
	}

	public PVPLobbyRoomPlayerBaseInfo AddUserInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024aNA;
		}
		[CompilerGenerated]
		set
		{
			_0024aNA = value;
		}
	}

	public List<string> DisconnectUserIds
	{
		[CompilerGenerated]
		get
		{
			return _0024ANA;
		}
		[CompilerGenerated]
		set
		{
			_0024ANA = value;
		}
	}

	public PVPLobbyRoomUpdateState()
	{
		RoomClosed = false;
	}
}
