using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondPhotoSceneData : TaskConditionBaseData
{
	[ProtoMember(15956)]
	public int sceneId;

	[ProtoMember(15001)]
	public long npcId { get; set; }

	[ProtoMember(15002)]
	public int targetRange { get; set; }

	[ProtoMember(15003)]
	public long targetNpcId { get; set; }

	[ProtoMember(15954)]
	public TaskBaseOverrideData interactNpcData { get; set; }

	[ProtoMember(15955)]
	public TaskBaseOverrideData targetNpcData { get; set; }

	[ProtoMember(15957)]
	public int interactNpcSourceType { get; set; }

	[ProtoMember(15958)]
	public int targetNpcSourceType { get; set; }

	[ProtoMember(15959)]
	public bool hideInteractNpc { get; set; }
}
