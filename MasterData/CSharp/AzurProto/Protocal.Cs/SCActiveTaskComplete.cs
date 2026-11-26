using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCActiveTaskComplete : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "task_infos")]
	public List<PlayerActiveTaskInfo> taskInfos { get; } = new List<PlayerActiveTaskInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (PlayerActiveTaskInfo taskInfo in taskInfos)
		{
			if (taskInfo != null)
			{
				ProtoFactory.Recycle(taskInfo);
			}
		}
		taskInfos.Clear();
	}
}
