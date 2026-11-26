using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondCompletePlayableData : TaskConditionBaseData
{
	[ProtoMember(16201)]
	public string checkNameType { get; set; }

	[ProtoMember(16202)]
	public int playableId { get; set; }

	[ProtoMember(16203)]
	public float posX { get; set; }

	[ProtoMember(16204)]
	public float posY { get; set; }

	[ProtoMember(16205)]
	public float posZ { get; set; }

	[ProtoMember(16206)]
	public int count { get; set; }

	[ProtoMember(16207)]
	public TaskPlayableOverrideData playableData { get; set; }

	[ProtoMember(16208)]
	public bool isHidePalyableTrace { get; set; }

	[ProtoMember(16209)]
	public bool hideGuidePointDuringPlayable { get; set; }
}
