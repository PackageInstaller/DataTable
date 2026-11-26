using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskOnLookTimelineData : TaskActionBaseData
{
	[ProtoMember(602101)]
	public long timelineID { get; set; }

	[ProtoMember(602102)]
	public int ctrlType { get; set; }

	[ProtoMember(602103)]
	public bool hideOnStop { get; set; }

	[ProtoMember(602104)]
	public bool isAsync { get; set; }
}
