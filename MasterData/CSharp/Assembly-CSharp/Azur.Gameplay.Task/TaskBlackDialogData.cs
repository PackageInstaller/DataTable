using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskBlackDialogData : TaskActionBaseData
{
	[ProtoMember(2531)]
	public float fadeInTime { get; set; }

	[ProtoMember(2532)]
	public float fadeOutTime { get; set; }

	[ProtoMember(2533)]
	public float writerInterval { get; set; }

	[ProtoMember(2534)]
	public bool isSkip { get; set; }

	[ProtoMember(2535)]
	public bool isClick { get; set; }

	[ProtoMember(2536)]
	public List<BlackDialogInfo> dialogData { get; set; }

	[ProtoMember(2537)]
	public int dialogType { get; set; }

	[ProtoMember(2538)]
	public bool isWhite { get; set; }

	[ProtoMember(2539)]
	public bool isContinuous { get; set; }
}
