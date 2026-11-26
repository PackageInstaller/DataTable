using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskWriteBehaviorTreeBlackboardEntry
{
	[ProtoMember(602001)]
	public string key { get; set; }

	[ProtoMember(602002)]
	public int valueType { get; set; }

	[ProtoMember(602003)]
	public int intValue { get; set; }

	[ProtoMember(602004)]
	public float floatValue { get; set; }

	[ProtoMember(602005)]
	public bool boolValue { get; set; }

	[ProtoMember(602006)]
	public string stringValue { get; set; }

	[ProtoMember(602007)]
	public Vector3Data vectorValue { get; set; }
}
