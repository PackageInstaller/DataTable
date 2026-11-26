using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCoverTBPData
{
	[ProtoMember(600701)]
	public int npcId { get; set; }

	[ProtoMember(600702)]
	public int sceneId { get; set; }

	[ProtoMember(600703)]
	public int npcFindType { get; set; }

	[ProtoMember(600704)]
	public int overrideAI { get; set; }

	[ProtoMember(600705)]
	public int overrideBP { get; set; }

	[ProtoMember(600706)]
	public bool adaptivePlayerMoveSpeed { get; set; }

	[ProtoMember(600707)]
	public float adaptiveRadius { get; set; }
}
