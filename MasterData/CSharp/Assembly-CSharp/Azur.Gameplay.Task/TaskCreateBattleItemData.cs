using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCreateBattleItemData : TaskActionBaseData
{
	[ProtoMember(3001)]
	public int configId { get; set; }

	[ProtoMember(3002)]
	public Vector3Data position { get; set; }

	[ProtoMember(3003)]
	public Vector3Data rotation { get; set; }

	[ProtoMember(3004)]
	public int campType { get; set; }

	[ProtoMember(3005)]
	public int sceneID { get; set; }
}
