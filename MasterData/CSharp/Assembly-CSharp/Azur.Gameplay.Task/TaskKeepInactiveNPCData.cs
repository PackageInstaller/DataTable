using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskKeepInactiveNPCData : TaskActionBaseData
{
	[ProtoMember(1901)]
	public List<int> inactiveNpcList;
}
