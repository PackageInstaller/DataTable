using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskKeepActiveNPCExportData : TaskActionBaseData
{
	[ProtoMember(1701)]
	public List<int> activeNpcList { get; set; }
}
