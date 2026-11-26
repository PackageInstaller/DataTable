using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskOpenPageData : TaskActionBaseData
{
	[ProtoMember(2101)]
	public string pageName { get; set; }

	[ProtoMember(2102)]
	public int second { get; set; }
}
