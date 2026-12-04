namespace CustomGamePlay;

public struct server_event_disconnectAll
{
	public uint total_player_disconnect_events;

	public uint total_player_reconnect_success_events;

	public uint total_kicked_players;

	public uint total_takeover_by_ai_events;

	public override string ToString()
	{
		return $"server_event_disconnectAll (Global Stats) {{\r\n    total_player_disconnect_events: {total_player_disconnect_events},\r\n    total_player_reconnect_success_events: {total_player_reconnect_success_events},\r\n    total_kicked_players: {total_kicked_players},\r\n    total_takeover_by_ai_events: {total_takeover_by_ai_events}\r\n}}";
	}
}
