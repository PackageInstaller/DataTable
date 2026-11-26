using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCBattlePassBatchTaskSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "one_task")]
	public List<BattlePassTaskInfo> oneTasks { get; } = new List<BattlePassTaskInfo>();

	[ProtoMember(2, Name = "info")]
	public SCBattlePassLevelExpPaySync info { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (BattlePassTaskInfo oneTask in oneTasks)
		{
			if (oneTask != null)
			{
				ProtoFactory.Recycle(oneTask);
			}
		}
		oneTasks.Clear();
		if (info != null)
		{
			ProtoFactory.Recycle(info);
			info = null;
		}
	}
}
