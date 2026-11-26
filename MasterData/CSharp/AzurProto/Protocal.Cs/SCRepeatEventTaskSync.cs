using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCRepeatEventTaskSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "finished_task_data")]
	public List<RepeatEventTaskFinishedDataClient> finishedTaskDatas { get; } = new List<RepeatEventTaskFinishedDataClient>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (RepeatEventTaskFinishedDataClient finishedTaskData in finishedTaskDatas)
		{
			if (finishedTaskData != null)
			{
				ProtoFactory.Recycle(finishedTaskData);
			}
		}
		finishedTaskDatas.Clear();
	}
}
