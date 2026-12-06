using System;
using BProto.V;
using BProto.V.Combat;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic.GameModules.MessageModule;

public class MultiPlayerManager : IDisposable
{
	private bool _connected;

	private string _roomToken;

	private Player[] _players = new Player[2];

	private int _randomSeed;

	private uint _serialBase;

	public Player[] Players => _players;

	public int RandomSeed => _randomSeed;

	public uint SerialBase => _serialBase;

	public void Dispose()
	{
		Logout();
	}

	public void Login(string token, string ip, int port)
	{
	}

	public void Logout()
	{
		_roomToken = string.Empty;
		for (int i = 0; i < _players.Length; i++)
		{
			_players[i] = null;
		}
		if (_connected)
		{
			_connected = false;
			Singleton<GameOnlineManager>.Get().UnsubscribeMsg<COMBAT_SC_Login>(Cmd.BattleScLogin, Network_Login);
			Singleton<GameOnlineManager>.Get().UnsubscribeMsg<COMBAT_SC_SyncStart>(Cmd.BattleScSyncstart, Network_SyncStart);
			Singleton<GameOnlineManager>.Get().UnsubscribeMsg<COMBAT_SC_PackedFrame>(Cmd.BattleScPackedframe, Network_FrameResponse);
			Singleton<GameOnlineManager>.Get().DestorySocket(SocketType.Gate);
		}
	}

	public void Join(int index, int userId)
	{
		if ((_players[index]?.UserID ?? 0) != userId)
		{
			Singleton<PlayerManager>.Get().GetPlayerAsync(userId, (Player player) =>
			{
				SetPlayer(index, player);
				Singleton<SignalManager>.Get().Find<Signal_Play_OnlinePK__PlayerJoin>()?.Invoke(player);
			}, 1, force: true);
		}
	}

	public void Quit(int index, int userId)
	{
		Player player = _players[index];
		if ((player?.UserID ?? 0) == userId)
		{
			SetPlayer(index, null);
			Singleton<SignalManager>.Get().Find<Signal_Play_OnlinePK__PlayerQuit>()?.Invoke(player);
		}
	}

	public void Start()
	{
		Singleton<GameOnlineManager>.Get().SendMsg(Cmd.BattleCsReadytostart, new COMBAT_CS_ReadyToStart
		{
			Start = true
		});
	}

	private MultiPlayerManager()
	{
	}

	private void SetPlayer(int index, Player player)
	{
		_players[index] = player;
	}

	private void Network_Login(COMBAT_SC_Login body)
	{
		_randomSeed = body.RandomSeed;
		_serialBase = body.SerialBase;
	}

	private void Network_SyncStart(COMBAT_SC_SyncStart body)
	{
		if (body.Start && MonoSingleton<DCombatFramePlayer>.Valid())
		{
			MonoSingleton<DCombatFramePlayer>.Get().SetStartTime(body.FrameTime / 1000);
		}
	}

	private void Network_FrameResponse(COMBAT_SC_PackedFrame body)
	{
		if (MonoSingleton<DCombatFramePlayer>.Valid())
		{
			if (body.FrameInfo.FrameId == MonoSingleton<DCombatFramePlayer>.Get().ServerFrameReceived + 1)
			{
				MonoSingleton<DCombatFramePlayer>.Get().SubmitServerFrameInfo(body.FrameInfo);
			}
			else
			{
				Debug.LogError("Wrong frame number received");
			}
		}
	}
}
