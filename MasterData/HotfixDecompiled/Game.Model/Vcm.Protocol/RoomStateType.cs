namespace Vcm.Protocol
{
	public enum RoomStateType
	{
		[OriginalName("ROOM_STATE_TYPE_NONE")]
		None,
		[OriginalName("ROOM_STATE_TYPE_OWNER")]
		Owner,
		[OriginalName("ROOM_STATE_TYPE_GUEST")]
		Guest,
		[OriginalName("ROOM_STATE_TYPE_OBSERVE")]
		Observe
	}
}
