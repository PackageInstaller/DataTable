using System.ComponentModel;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskNpcBubbleController : TaskBaseCommonController
{
	public override ETaskEntityDataProto dataType => ETaskEntityDataProto.TaskNpcBubbleController;

	[ProtoMember(530401)]
	public int npcType { get; set; }

	[ProtoMember(530402)]
	public int mapId { get; set; }

	[ProtoMember(530403)]
	public int npcId { get; set; }

	[ProtoMember(530404)]
	public int textId { get; set; }

	[ProtoMember(530405)]
	public float duration { get; set; }

	[ProtoMember(530406)]
	public float triggerRange { get; set; }

	[ProtoMember(530407)]
	[DefaultValue(60f)]
	public float triggerCooldown { get; set; } = 60f;
}
