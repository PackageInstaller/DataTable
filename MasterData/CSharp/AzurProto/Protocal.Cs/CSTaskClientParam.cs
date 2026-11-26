using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSTaskClientParam : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "task_params")]
	public List<TaskClientParam> taskParams { get; } = new List<TaskClientParam>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (TaskClientParam taskParam in taskParams)
		{
			if (taskParam != null)
			{
				ProtoFactory.Recycle(taskParam);
			}
		}
		taskParams.Clear();
	}
}
