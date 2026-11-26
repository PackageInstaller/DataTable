using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskNpcBubbleListController : TaskBaseCommonController
{
	public override ETaskEntityDataProto dataType => ETaskEntityDataProto.TaskNpcBubbleListController;

	[ProtoMember(530451)]
	public int mapId { get; set; }

	[ProtoMember(530452)]
	public float triggerRange { get; set; }

	[ProtoMember(530453)]
	public List<TaskNpcBubbleItem> bubbles { get; set; }

	[ProtoMember(530454)]
	[DefaultValue(60f)]
	public float triggerCooldown { get; set; } = 60f;
}
