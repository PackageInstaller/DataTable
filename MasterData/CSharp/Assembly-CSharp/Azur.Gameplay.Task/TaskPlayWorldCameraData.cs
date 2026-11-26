using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskPlayWorldCameraData : TaskActionBaseData
{
	[ProtoMember(3201)]
	public bool autoExitCamera { get; set; }

	[ProtoMember(3202)]
	public float exitCameraBlendTime { get; set; }

	[ProtoMember(3203)]
	public List<TaskPlayWorldCameraItemData> itemDatas { get; set; }

	[ProtoMember(3204)]
	public bool isForbidInput { get; set; }

	[ProtoMember(3205)]
	public int stepOverIndex { get; set; }

	[ProtoMember(3206)]
	public float autoExitDuration { get; set; }
}
