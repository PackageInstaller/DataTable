using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskAudioControlData : TaskActionBaseData
{
	[ProtoMember(3461)]
	public bool isPlay { get; set; }

	[ProtoMember(3462)]
	public bool isBlocking { get; set; }

	[ProtoMember(3463)]
	public List<string> audioEventNames { get; set; }
}
