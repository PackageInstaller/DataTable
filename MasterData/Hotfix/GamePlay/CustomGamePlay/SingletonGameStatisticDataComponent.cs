#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
[Singleton]
public class SingletonGameStatisticDataComponent : BaseComponent
{
	public client_event_disconnect client_struct_event_disconnect;

	public Dictionary<uint, client_event_disconnect> LatestClientReportByPlayer = new Dictionary<uint, client_event_disconnect>();

	public Dictionary<uint, List<client_event_disconnect>> ReportsByFrame = new Dictionary<uint, List<client_event_disconnect>>();

	public server_event_disconnectAll server_struct_event_disconnectAll;

	public Dictionary<uint, server_event_disconnect> ServerEventDisconnects = new Dictionary<uint, server_event_disconnect>();

	public void RecordServerDisconnect(uint playerId)
	{
		server_struct_event_disconnectAll.total_player_disconnect_events++;
		if (!ServerEventDisconnects.ContainsKey(playerId))
		{
			ServerEventDisconnects[playerId] = new server_event_disconnect
			{
				player_id = playerId
			};
		}
		server_event_disconnect value = ServerEventDisconnects[playerId];
		value.OnDisconnect((uint)DateTimeOffset.UtcNow.ToUnixTimeSeconds());
		ServerEventDisconnects[playerId] = value;
	}

	public void RecordServerReconnect(uint playerId)
	{
		server_struct_event_disconnectAll.total_player_reconnect_success_events++;
		if (!ServerEventDisconnects.ContainsKey(playerId))
		{
			ServerEventDisconnects[playerId] = new server_event_disconnect
			{
				player_id = playerId
			};
		}
		server_event_disconnect value = ServerEventDisconnects[playerId];
		value.OnReconnect((uint)DateTimeOffset.UtcNow.ToUnixTimeSeconds());
		ServerEventDisconnects[playerId] = value;
	}

	public void RecordPlayerReplacedByAI(uint playerId, string reason)
	{
		server_struct_event_disconnectAll.total_takeover_by_ai_events++;
		Log.Publish($"[Statistic] Player {playerId} replaced by AI. Reason: {reason}");
	}

	public void RecordPlayerKicked(uint kickedPlayerId, string reason)
	{
		server_struct_event_disconnectAll.total_kicked_players++;
		Log.Publish($"[Statistic] Player {kickedPlayerId} was kicked. Reason: {reason}");
	}

	public void GenerateAndPrintSummaryReport()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("\n==================================================");
		stringBuilder.AppendLine("======      Game Statistics Summary Report      ======");
		stringBuilder.AppendLine("==================================================");
		stringBuilder.AppendLine("\n---------- Server Global Statistics ----------");
		stringBuilder.AppendLine(server_struct_event_disconnectAll.ToString());
		HashSet<uint> hashSet = new HashSet<uint>(LatestClientReportByPlayer.Keys);
		foreach (uint key in ServerEventDisconnects.Keys)
		{
			hashSet.Add(key);
		}
		stringBuilder.AppendLine($"\n---------- Per-Player Detailed Statistics (Total {hashSet.Count} players) ----------");
		foreach (uint item in hashSet.OrderBy((uint id) => id))
		{
			stringBuilder.AppendLine($"\n--- Player ID: {item} ---");
			if (ServerEventDisconnects.TryGetValue(item, out var value))
			{
				stringBuilder.AppendLine("[Server-Side Data]");
				stringBuilder.AppendLine(value.ToString());
			}
			else
			{
				stringBuilder.AppendLine("[Server-Side Data]: No disconnect/reconnect events detected by server.");
			}
			if (LatestClientReportByPlayer.TryGetValue(item, out var value2))
			{
				stringBuilder.AppendLine("\n[Client-Side Data (Latest Report)]");
				stringBuilder.AppendLine(value2.ToString());
			}
			else
			{
				stringBuilder.AppendLine("\n[Client-Side Data (Latest Report)]: No data reported by client.");
			}
		}
		stringBuilder.AppendLine("\n---------- Client Historical Reports (Grouped by Frame) ----------");
		if (ReportsByFrame.Count == 0)
		{
			stringBuilder.AppendLine("No historical reports from clients were recorded.");
		}
		else
		{
			foreach (KeyValuePair<uint, List<client_event_disconnect>> item2 in ReportsByFrame.OrderBy((KeyValuePair<uint, List<client_event_disconnect>> kvp) => kvp.Key))
			{
				stringBuilder.AppendLine($"\n--- Frame: {item2.Key} ({item2.Value.Count} report(s)) ---");
				foreach (client_event_disconnect item3 in item2.Value)
				{
					stringBuilder.AppendLine($"  PlayerID: {item3.battleID}, Reconnect Attempts: {item3.reconnect_total_attempt_count}, Max Ping: {item3.max_ping}");
				}
			}
		}
		stringBuilder.AppendLine("\n==================================================");
		stringBuilder.AppendLine("======              End of Report             ======");
		stringBuilder.AppendLine("==================================================");
		Log.Publish(stringBuilder.ToString());
	}

	public override void OnReset()
	{
		LatestClientReportByPlayer.Clear();
		ReportsByFrame.Clear();
		ServerEventDisconnects.Clear();
		server_struct_event_disconnectAll = default;
	}
}
