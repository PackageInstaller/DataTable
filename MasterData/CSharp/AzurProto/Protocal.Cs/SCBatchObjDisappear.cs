using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCBatchObjDisappear : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "obj")]
	public List<SCObjDisappear> objs { get; } = new List<SCObjDisappear>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (SCObjDisappear obj in objs)
		{
			if (obj != null)
			{
				ProtoFactory.Recycle(obj);
			}
		}
		objs.Clear();
	}
}
