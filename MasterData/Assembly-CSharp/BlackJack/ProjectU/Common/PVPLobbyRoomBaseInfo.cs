using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class PVPLobbyRoomBaseInfo
{
	[CompilerGenerated]
	private int _0024qnA;

	[CompilerGenerated]
	private ulong _0024QnA;

	[CompilerGenerated]
	private ulong _0024rnA;

	[CompilerGenerated]
	private PVPLobbyRoomInitInfo _0024RnA;

	[CompilerGenerated]
	private PVPLobbyRoomState _0024snA;

	public Dictionary<string, PVPLobbyRoomPlayerBaseInfo> PlayerInfos = new Dictionary<string, PVPLobbyRoomPlayerBaseInfo>();

	[CompilerGenerated]
	private string _0024SnA;

	public Dictionary<string, bool> PlayerState = new Dictionary<string, bool>();

	public List<string> DisconnectUserIds = new List<string>();

	[CompilerGenerated]
	private DateTime _0024tnA;

	public int RoomId
	{
		[CompilerGenerated]
		get
		{
			return _0024qnA;
		}
		[CompilerGenerated]
		set
		{
			_0024qnA = value;
		}
	}

	public ulong RoomSession
	{
		[CompilerGenerated]
		get
		{
			return _0024QnA;
		}
		[CompilerGenerated]
		set
		{
			_0024QnA = value;
		}
	}

	public ulong GameSessionId
	{
		[CompilerGenerated]
		get
		{
			return _0024rnA;
		}
		[CompilerGenerated]
		set
		{
			_0024rnA = value;
		}
	}

	public PVPLobbyRoomInitInfo InitInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024RnA;
		}
		[CompilerGenerated]
		set
		{
			_0024RnA = value;
		}
	}

	public PVPLobbyRoomState RoomState
	{
		[CompilerGenerated]
		get
		{
			return _0024snA;
		}
		[CompilerGenerated]
		set
		{
			_0024snA = value;
		}
	}

	public string HostUserId
	{
		[CompilerGenerated]
		get
		{
			return _0024SnA;
		}
		[CompilerGenerated]
		set
		{
			_0024SnA = value;
		}
	}

	public DateTime CreateTime
	{
		[CompilerGenerated]
		get
		{
			return _0024tnA;
		}
		[CompilerGenerated]
		set
		{
			_0024tnA = value;
		}
	}

	public PVPLobbyRoomBaseInfo()
	{
		RoomId = 0;
		GameSessionId = 0uL;
		RoomState = PVPLobbyRoomState.Opening;
		HostUserId = "";
	}

	public Dictionary<string, object> _0024jkb(string _1)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("rank", (object)InitInfo.DanAtLeast);
		switch (InitInfo._0024ikb())
		{
		case PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPPlus:
			dictionary.set_Item("mode", (object)2);
			dictionary.set_Item("bp", (object)1);
			break;
		case PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPBanPic:
			dictionary.set_Item("mode", (object)1);
			dictionary.set_Item("bp", (object)1);
			break;
		default:
			dictionary.set_Item("mode", (object)1);
			dictionary.set_Item("bp", (object)0);
			break;
		}
		int value = 0;
		InitInfo.GameInitParams.TryGetValue(GameInitParamType.PVPLobby_FormationCharNum, out value);
		dictionary.set_Item("heroes", (object)value);
		value = 0;
		InitInfo.GameInitParams.TryGetValue(GameInitParamType.PVPLobby_RoundTime, out value);
		dictionary.set_Item("roundtime", (object)value);
		value = 0;
		InitInfo.GameInitParams.TryGetValue(GameInitParamType.PVPLobby_BackupTime, out value);
		dictionary.set_Item("preparetime", (object)value);
		value = 0;
		InitInfo.GameInitParams.TryGetValue(GameInitParamType.PVPLobby_RoundNumMax, out value);
		dictionary.set_Item("rounds", (object)value);
		dictionary.set_Item("chanllenger", (object)((HostUserId == _1) ? 1 : 0));
		dictionary.set_Item("ignorecharids", (object)InitInfo.IgnoreCharIds.ToList());
		return dictionary;
	}

	public void _0024Jkb(PVPLobbyRoomPlayerBaseInfo _1, bool _1)
	{
		if (_1 != null)
		{
			PlayerInfos.set_Item(_1._0024pkb(), _1);
			PlayerState.set_Item(_1._0024pkb(), false);
			if (_1)
			{
				HostUserId = _1._0024pkb();
			}
		}
	}

	public void _0024kkb(string _1)
	{
		if (!PlayerInfos.ContainsKey(_1))
		{
			return;
		}
		PlayerInfos.Remove(_1);
		PlayerState.Remove(_1);
		if (!(HostUserId == _1))
		{
			return;
		}
		HostUserId = null;
		using (Dictionary<string, PVPLobbyRoomPlayerBaseInfo>.KeyCollection.Enumerator enumerator = PlayerInfos.Keys.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				HostUserId = current;
			}
		}
		if (!string.IsNullOrEmpty(HostUserId))
		{
			PlayerState.set_Item(HostUserId, false);
		}
	}

	public bool _0024Kkb(int _1)
	{
		if (InitInfo.IgnoreCharIds == null)
		{
			return false;
		}
		return InitInfo.IgnoreCharIds.Contains(_1);
	}

	public List<int> _0024lkb()
	{
		if (InitInfo.IgnoreCharIds == null)
		{
			return new List<int>();
		}
		return InitInfo.IgnoreCharIds.ToList();
	}

	public bool _0024Lkb()
	{
		if (RoomState != PVPLobbyRoomState.Opening && RoomState != PVPLobbyRoomState.Matched)
		{
			return RoomState == PVPLobbyRoomState.CanBattle;
		}
		return true;
	}

	public bool _0024mkb()
	{
		return RoomState == PVPLobbyRoomState.CanBattle;
	}

	public bool _0024Mkb()
	{
		return RoomState == PVPLobbyRoomState.Battle;
	}

	public bool _0024nkb()
	{
		return PlayerState.Count == ConfigDataPVPLobbySetupInfo.Default.RoomUserNum;
	}

	public bool _0024Nkb(string _1)
	{
		if (!PlayerState.TryGetValue(_1, out var value))
		{
			return false;
		}
		return value;
	}

	public bool _0024okb(string _1)
	{
		foreach (KeyValuePair<string, bool> item in PlayerState)
		{
			if ((string.IsNullOrEmpty(_1) || !(item.Key == _1)) && !item.Value)
			{
				return false;
			}
		}
		return true;
	}

	public PVPLobbyBattleModeType _0024Okb()
	{
		return InitInfo._0024ikb();
	}
}
