using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskChangeTeamMain : TaskActionBaseData
{
	[ProtoMember(2601)]
	public int mainId { get; set; }
}
