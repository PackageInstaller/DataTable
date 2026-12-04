#define LOG_PUBLISH
#define LOG_WARNING
using System.Collections.Generic;
using System.Text;
using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
[Singleton]
public class SingletonPlayerStateComponent : BaseComponent
{
	public readonly HashSet<uint> _preCreatedAIPlayers = new HashSet<uint>();

	public readonly HashSet<uint> _preCreatedRealPlayers = new HashSet<uint>();

	public readonly HashSet<uint> _connectedRealPlayers = new HashSet<uint>();

	public readonly HashSet<uint> _connectedRealButAIPlayers = new HashSet<uint>();

	public readonly HashSet<uint> _connectedRealAFKWarnPlayers = new HashSet<uint>();

	public readonly HashSet<uint> _connectedRealAFKKickPlayers = new HashSet<uint>();

	public readonly HashSet<uint> _connectedAllPlayers = new HashSet<uint>();

	private SingletonGameStatisticDataComponent _statsComponent;

	public void Initialize(SingletonGameStatisticDataComponent statsComponent)
	{
		_statsComponent = statsComponent;
	}

	public void OnPreCreatePlayer(uint playerId)
	{
		if (!_connectedAllPlayers.Contains(playerId))
		{
			_preCreatedRealPlayers.Add(playerId);
			_connectedAllPlayers.Add(playerId);
			Log.Publish($"[PlayerAnalysis] Pre-created entity for REAL PLAYER {playerId}. Awaiting connection.");
		}
	}

	public void OnPlayerConnectSuccess(uint playerId)
	{
		if (!_connectedAllPlayers.Contains(playerId))
		{
			_connectedAllPlayers.Add(playerId);
		}
		if (!_preCreatedRealPlayers.Remove(playerId))
		{
			Log.Warning($"[PlayerAnalysis] Invalid reconnect attempt for player {playerId}, who was not in _preCreatedRealPlayers.");
		}
		if (!_connectedRealPlayers.Contains(playerId))
		{
			_connectedRealPlayers.Add(playerId);
		}
		Log.Publish($"[PlayerAnalysis] Pre-created player {playerId} successfully CONNECTED. State changed to Real Player.");
	}

	public void OnPreCreateConnectFail(uint playerId)
	{
		if (_preCreatedRealPlayers.Remove(playerId))
		{
			_connectedRealButAIPlayers.Add(playerId);
			Log.Publish($"[PlayerAnalysis] Pre-created player {playerId} FAILED to connect. State changed to AI-Takeover.");
			_statsComponent?.RecordServerDisconnect(playerId);
			_statsComponent?.RecordPlayerReplacedByAI(playerId, "Pre-create Connection Failed");
		}
	}

	public void OnPreCreateAIBot(uint botId)
	{
		if (!_connectedAllPlayers.Contains(botId))
		{
			_preCreatedAIPlayers.Add(botId);
			_connectedAllPlayers.Add(botId);
			Log.Publish($"[PlayerAnalysis] Pre-created entity for AI BOT {botId}. Awaiting activation.");
		}
	}

	public void OnPlayerDisconnect(uint playerId)
	{
		if (_connectedRealPlayers.Remove(playerId))
		{
			_connectedRealButAIPlayers.Add(playerId);
			_connectedRealAFKWarnPlayers.Remove(playerId);
			Log.Publish($"[PlayerAnalysis] Connected real player {playerId} disconnected. State changed to AI-Takeover.");
			_statsComponent?.RecordServerDisconnect(playerId);
			_statsComponent?.RecordPlayerReplacedByAI(playerId, "Network Timeout");
		}
	}

	public void OnPlayerReconnect(uint playerId)
	{
		if (!_connectedAllPlayers.Contains(playerId))
		{
			_connectedAllPlayers.Add(playerId);
		}
		if (!_connectedRealPlayers.Contains(playerId))
		{
			_connectedRealPlayers.Add(playerId);
		}
		if (!_connectedRealButAIPlayers.Remove(playerId))
		{
			Log.Warning($"[PlayerAnalysis] Invalid reconnect attempt for player {playerId}, who was not in AI-takeover state.");
		}
		Log.Publish($"[PlayerAnalysis] Player {playerId} RECONNECTED. State: Real Player.");
		_statsComponent?.RecordServerReconnect(playerId);
	}

	public void OnPlayerGoesAFKKick(uint playerId)
	{
		if (_connectedRealPlayers.Contains(playerId) && !_connectedRealAFKKickPlayers.Contains(playerId))
		{
			_connectedRealAFKKickPlayers.Add(playerId);
			Log.Publish($"[PlayerAnalysis] Player {playerId} is Kick By AFK.");
		}
	}

	public void OnPlayerGoesAFKWarn(uint playerId)
	{
		if (_connectedRealPlayers.Contains(playerId) && !_connectedRealAFKWarnPlayers.Contains(playerId))
		{
			_connectedRealAFKWarnPlayers.Add(playerId);
			Log.Publish($"[PlayerAnalysis] Player {playerId} is Warn By AFK.");
		}
	}

	public void OnPlayerReturnsFromAFK(uint playerId)
	{
		if (_connectedRealAFKWarnPlayers.Remove(playerId))
		{
			Log.Publish($"[PlayerAnalysis] Player {playerId} is no longer AFK.");
		}
	}

	public void OnPlayerKicked(uint playerId)
	{
		if (_connectedAllPlayers.Contains(playerId))
		{
			Log.Publish($"[PlayerAnalysis] Player {playerId} is being KICKED. Purging from all states.");
			RemovePlayerFromAllStates(playerId);
		}
	}

	public List<uint> GetPreCreatedRealPlayers()
	{
		return new List<uint>(_preCreatedRealPlayers);
	}

	public void EndGame()
	{
		Log.Publish("\n---[PlayerAnalysis] Game Ending: Cleaning up remaining pre-created players... ---");
		List<uint> preCreatedRealPlayers = GetPreCreatedRealPlayers();
		if (preCreatedRealPlayers.Count == 0)
		{
			Log.Publish("[PlayerAnalysis] No remaining pre-created players to clean up.");
		}
		else
		{
			foreach (uint item in preCreatedRealPlayers)
			{
				Log.Publish($"[PlayerAnalysis] Player {item} was still in pre-created state at game end.");
				OnPreCreateConnectFail(item);
			}
		}
		PrintCurrentState();
	}

	private void RemovePlayerFromAllStates(uint playerId)
	{
		_preCreatedRealPlayers.Remove(playerId);
		_preCreatedAIPlayers.Remove(playerId);
		_connectedRealPlayers.Remove(playerId);
		_connectedRealButAIPlayers.Remove(playerId);
		_connectedRealAFKWarnPlayers.Remove(playerId);
		_connectedRealAFKKickPlayers.Remove(playerId);
		_connectedAllPlayers.Remove(playerId);
	}

	public override void OnReset()
	{
		_preCreatedRealPlayers.Clear();
		_preCreatedAIPlayers.Clear();
		_connectedRealPlayers.Clear();
		_connectedRealButAIPlayers.Clear();
		_connectedRealAFKWarnPlayers.Clear();
		_connectedRealAFKKickPlayers.Clear();
		_connectedAllPlayers.Clear();
	}

	public void PrintCurrentState()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("\n--- Current Player States ---");
		stringBuilder.AppendLine(string.Format("  All Players ({0}): {1}", _connectedAllPlayers.Count, string.Join(", ", _connectedAllPlayers)));
		stringBuilder.AppendLine(string.Format("  [真人未成功进入]:Pre-Created REAL ({0}): {1}", _preCreatedRealPlayers.Count, string.Join(", ", _preCreatedRealPlayers)));
		stringBuilder.AppendLine(string.Format("  [---纯AI玩家--]:Pre-Created AI ({0}): {1}", _preCreatedAIPlayers.Count, string.Join(", ", _preCreatedAIPlayers)));
		stringBuilder.AppendLine(string.Format("  [-正常真人玩家-]:Connected REAL ({0}): {1}", _connectedRealPlayers.Count, string.Join(", ", _connectedRealPlayers)));
		stringBuilder.AppendLine(string.Format("  [-真人触发托管-]:AI-Takeover ({0}): {1}", _connectedRealButAIPlayers.Count, string.Join(", ", _connectedRealButAIPlayers)));
		stringBuilder.AppendLine(string.Format("  [-挂机警告玩家-]:AFK ({0}): {1}", _connectedRealAFKWarnPlayers.Count, string.Join(", ", _connectedRealAFKWarnPlayers)));
		stringBuilder.AppendLine(string.Format("  [-挂机被T玩家-]:({0}): {1}", _connectedRealAFKKickPlayers.Count, string.Join(", ", _connectedRealAFKKickPlayers)));
		stringBuilder.AppendLine("-----------------------------\n");
		Log.Publish(stringBuilder.ToString());
		_statsComponent?.GenerateAndPrintSummaryReport();
	}
}
