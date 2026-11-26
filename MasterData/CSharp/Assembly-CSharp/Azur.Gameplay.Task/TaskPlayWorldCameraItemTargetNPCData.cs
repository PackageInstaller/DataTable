using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskPlayWorldCameraItemTargetNPCData
{
	[ProtoMember(601001)]
	public int npcType { get; set; }

	[ProtoMember(601002)]
	public int worldmapId { get; set; }

	[ProtoMember(601003)]
	public long taskCreateNpcId { get; set; }

	[ProtoMember(601004)]
	public int sceneId { get; set; }
}
