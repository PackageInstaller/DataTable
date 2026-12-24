[ProtoContract]
public class LogTrackFrame
{
	[ProtoMember(1)]
	public int frameIndex;

	[ProtoMember(2)]
	public List<ushort> items = new List<ushort>();

	[ProtoMember(3)]
	public List<int> args = new List<int>();

	internal ILogTrackList<ushort> items_internal = new LogTrackListMarshal<ushort>(FSPDebuger.ListLogTrackCapacityStep, 5);

	internal ILogTrackList<int> args_internal = new LogTrackListMarshal<int>(FSPDebuger.ListLogTrackCapacityStep, 5);
}
