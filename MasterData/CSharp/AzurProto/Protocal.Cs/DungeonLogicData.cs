using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class DungeonLogicData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "event_sync")]
	public SCRogueLikeEventSync eventSync { get; set; }

	[ProtoMember(2, Name = "event_select")]
	public SCRogueLikeEventSelectRsp eventSelect { get; set; }

	[ProtoMember(3, Name = "graph_data")]
	public GraphData graphData { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (eventSync != null)
		{
			ProtoFactory.Recycle(eventSync);
			eventSync = null;
		}
		if (eventSelect != null)
		{
			ProtoFactory.Recycle(eventSelect);
			eventSelect = null;
		}
		if (graphData != null)
		{
			ProtoFactory.Recycle(graphData);
			graphData = null;
		}
	}
}
