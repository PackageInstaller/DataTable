using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskBeforSystemData
{
	[ProtoMember(512201)]
	public List<BeforBaseData> conditionDic = new List<BeforBaseData>();
}
