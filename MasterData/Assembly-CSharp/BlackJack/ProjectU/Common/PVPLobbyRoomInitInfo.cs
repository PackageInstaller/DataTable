using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class PVPLobbyRoomInitInfo
{
	[CompilerGenerated]
	private string _0024NnA;

	[CompilerGenerated]
	private PVPLobbyRoomType _0024onA;

	[CompilerGenerated]
	private string _0024OnA;

	[CompilerGenerated]
	private int _0024pnA;

	[CompilerGenerated]
	private int _0024PnA;

	public Dictionary<GameInitParamType, int> GameInitParams = new Dictionary<GameInitParamType, int>();

	public List<int> IgnoreCharIds = new List<int>();

	public string RoomName
	{
		[CompilerGenerated]
		get
		{
			return _0024NnA;
		}
		[CompilerGenerated]
		set
		{
			_0024NnA = value;
		}
	}

	public PVPLobbyRoomType RoomType
	{
		[CompilerGenerated]
		get
		{
			return _0024onA;
		}
		[CompilerGenerated]
		set
		{
			_0024onA = value;
		}
	}

	public string RoomPwd
	{
		[CompilerGenerated]
		get
		{
			return _0024OnA;
		}
		[CompilerGenerated]
		set
		{
			_0024OnA = value;
		}
	}

	public int DanAtLeast
	{
		[CompilerGenerated]
		get
		{
			return _0024pnA;
		}
		[CompilerGenerated]
		set
		{
			_0024pnA = value;
		}
	}

	public int BattleSceneId
	{
		[CompilerGenerated]
		get
		{
			return _0024PnA;
		}
		[CompilerGenerated]
		set
		{
			_0024PnA = value;
		}
	}

	public PVPLobbyBattleModeType _0024ikb()
	{
		if (!GameInitParams.TryGetValue(GameInitParamType.PVPLobby_BattleMode, out var value))
		{
			return PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPNormal;
		}
		return (PVPLobbyBattleModeType)value;
	}

	public PVPLobbyRoomInitInfo _0024Ikb()
	{
		return new PVPLobbyRoomInitInfo
		{
			RoomName = RoomName,
			RoomType = RoomType,
			RoomPwd = RoomPwd,
			DanAtLeast = DanAtLeast,
			BattleSceneId = BattleSceneId,
			GameInitParams = new Dictionary<GameInitParamType, int>(GameInitParams),
			IgnoreCharIds = new List<int>()
		};
	}
}
