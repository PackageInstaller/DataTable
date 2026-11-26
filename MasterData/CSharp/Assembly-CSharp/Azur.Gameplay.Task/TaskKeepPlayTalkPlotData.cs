using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskKeepPlayTalkPlotData : TaskActionBaseData
{
	[ProtoMember(2001)]
	public int storyId { get; set; }

	[ProtoMember(2002)]
	public int npcId { get; set; }

	[ProtoMember(2003)]
	public long btnTextId { get; set; }
}
