using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PVPLobbyRoomUpdateState
{
	[CompilerGenerated]
	private int _0024ONA;

	[CompilerGenerated]
	private ulong _0024pNA;

	[CompilerGenerated]
	private PVPLobbyRoomState _0024PNA;

	[CompilerGenerated]
	private string _0024qNA;

	[CompilerGenerated]
	private ulong _0024QNA;

	[CompilerGenerated]
	private bool _0024rNA;

	[CompilerGenerated]
	private Dictionary<string, bool> _0024RNA;

	[CompilerGenerated]
	private PVPLobbyRoomInitInfo _0024sNA;

	[CompilerGenerated]
	private string _0024SNA;

	[CompilerGenerated]
	private PVPLobbyRoomPlayerBaseInfo _0024tNA;

	[CompilerGenerated]
	private List<string> _0024TNA;

	public int RoomId
	{
		[CompilerGenerated]
		get
		{
			return _0024ONA;
		}
		[CompilerGenerated]
		set
		{
			_0024ONA = value;
		}
	}

	public ulong RoomSession
	{
		[CompilerGenerated]
		get
		{
			return _0024pNA;
		}
		[CompilerGenerated]
		set
		{
			_0024pNA = value;
		}
	}

	public PVPLobbyRoomState RoomState
	{
		[CompilerGenerated]
		get
		{
			return _0024PNA;
		}
		[CompilerGenerated]
		set
		{
			_0024PNA = value;
		}
	}

	public string HostUserId
	{
		[CompilerGenerated]
		get
		{
			return _0024qNA;
		}
		[CompilerGenerated]
		set
		{
			_0024qNA = value;
		}
	}

	public ulong GameSessionId
	{
		[CompilerGenerated]
		get
		{
			return _0024QNA;
		}
		[CompilerGenerated]
		set
		{
			_0024QNA = value;
		}
	}

	public bool RoomClosed
	{
		[CompilerGenerated]
		get
		{
			return _0024rNA;
		}
		[CompilerGenerated]
		set
		{
			_0024rNA = value;
		}
	}

	public Dictionary<string, bool> PlayerState
	{
		[CompilerGenerated]
		get
		{
			return _0024RNA;
		}
		[CompilerGenerated]
		set
		{
			_0024RNA = value;
		}
	}

	public PVPLobbyRoomInitInfo InitInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024sNA;
		}
		[CompilerGenerated]
		set
		{
			_0024sNA = value;
		}
	}

	public string RemoveUserId
	{
		[CompilerGenerated]
		get
		{
			return _0024SNA;
		}
		[CompilerGenerated]
		set
		{
			_0024SNA = value;
		}
	}

	public PVPLobbyRoomPlayerBaseInfo AddUserInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024tNA;
		}
		[CompilerGenerated]
		set
		{
			_0024tNA = value;
		}
	}

	public List<string> DisconnectUserIds
	{
		[CompilerGenerated]
		get
		{
			return _0024TNA;
		}
		[CompilerGenerated]
		set
		{
			_0024TNA = value;
		}
	}

	public PVPLobbyRoomUpdateState()
	{
		RoomClosed = false;
	}
}
