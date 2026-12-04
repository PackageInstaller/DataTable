namespace CustomGamePlay;

public struct server_event_disconnect
{
	public uint player_id;

	public uint disconnect_count;

	public uint reconnect_success_count;

	public uint total_disconnect_duration_sec;

	private uint last_disconnect_timestamp;

	public void OnDisconnect(uint timestamp)
	{
		disconnect_count++;
		last_disconnect_timestamp = timestamp;
	}

	public void OnReconnect(uint timestamp)
	{
		reconnect_success_count++;
		if (last_disconnect_timestamp != 0)
		{
			total_disconnect_duration_sec += timestamp - last_disconnect_timestamp;
			last_disconnect_timestamp = 0u;
		}
	}

	public override string ToString()
	{
		return $"server_event_disconnect {{\r\n    player_id: {player_id},\r\n    disconnect_count: {disconnect_count},\r\n    reconnect_success_count: {reconnect_success_count},\r\n    total_disconnect_duration_sec: {total_disconnect_duration_sec}\r\n}}";
	}
}
