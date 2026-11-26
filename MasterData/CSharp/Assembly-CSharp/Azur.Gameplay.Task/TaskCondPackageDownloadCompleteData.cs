using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondPackageDownloadCompleteData : TaskConditionBaseData
{
	[ProtoMember(16601)]
	public int createNpcId { get; set; }
}
