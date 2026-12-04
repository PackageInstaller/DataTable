namespace CustomGamePlay;

public struct client_event_disconnect
{
	public uint Frame;

	public uint battleID;

	public uint playerID;

	public uint max_ping;

	public int is_heartDelay;

	public uint reconnect_total_attempt_count;

	public uint reconnect_success_attempt_count;

	public uint reconnect_success_type;

	public uint reconnect_fail_attempt_count;

	public uint reconnect_total_duration_ms;

	public uint reconnect_reason;

	public bool event_app_state_backgroud;

	public uint event_app_state_changeFrame;

	public uint event_app_state_returntimes;

	public uint event_app_state_returntimesAll;

	public client_event_disconnect DeepCopy()
	{
		return new client_event_disconnect
		{
			battleID = battleID,
			max_ping = max_ping,
			is_heartDelay = is_heartDelay,
			reconnect_total_attempt_count = reconnect_total_attempt_count,
			reconnect_success_attempt_count = reconnect_success_attempt_count,
			reconnect_success_type = reconnect_success_type,
			reconnect_fail_attempt_count = reconnect_fail_attempt_count,
			reconnect_total_duration_ms = reconnect_total_duration_ms,
			reconnect_reason = reconnect_reason,
			event_app_state_backgroud = event_app_state_backgroud,
			event_app_state_changeFrame = event_app_state_changeFrame,
			event_app_state_returntimes = event_app_state_returntimes,
			event_app_state_returntimesAll = event_app_state_returntimesAll
		};
	}

	public override string ToString()
	{
		return $"client_event_disconnect {{\r\n                    battleID: {battleID},\r\n                    max_ping: {max_ping},\r\n                    is_heartDelay: {is_heartDelay},\r\n                    reconnect_total_attempt_count: {reconnect_total_attempt_count},\r\n                    reconnect_success_attempt_count: {reconnect_success_attempt_count},\r\n                    reconnect_success_type: {reconnect_success_type},\r\n                    reconnect_fail_attempt_count: {reconnect_fail_attempt_count},\r\n                    reconnect_total_duration_ms: {reconnect_total_duration_ms},\r\n                    reconnect_reason: {reconnect_reason},\r\n                    event_app_state_backgroud: {event_app_state_backgroud},\r\n                    event_app_state_changeFrame: {event_app_state_changeFrame},\r\n                    event_app_state_returntimes: {event_app_state_returntimes},\r\n                    event_app_state_returntimesAll: {event_app_state_returntimesAll}\r\n                }}";
	}
}
