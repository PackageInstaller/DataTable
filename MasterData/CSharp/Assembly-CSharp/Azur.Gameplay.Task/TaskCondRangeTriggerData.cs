using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondRangeTriggerData : TaskConditionBaseData
{
	[ProtoMember(16371)]
	public int listenObject { get; set; }

	[ProtoMember(16372)]
	public int shapeType { get; set; }

	[ProtoMember(16373)]
	public int areaId { get; set; }

	[ProtoMember(16374)]
	public Vector3Data position { get; set; }

	[ProtoMember(16375)]
	public Vector3Data scale { get; set; }

	[ProtoMember(16376)]
	public int count { get; set; }

	[ProtoMember(16377)]
	public int createNpcId { get; set; }

	[ProtoMember(16378)]
	public bool listenOnlyOnceIN { get; set; }

	[ProtoMember(16379)]
	public bool listenOnlyOnceOut { get; set; }

	[ProtoMember(16380)]
	public int destroyNodeType { get; set; }

	[ProtoMember(16381)]
	public int destroyNodeId { get; set; }

	[ProtoMember(16382)]
	public bool notifyBlueprint { get; set; }

	[ProtoMember(16383)]
	public int softLockNotify { get; set; }
}
