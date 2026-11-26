using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSFightInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "objs")]
	public List<ObjGroupKey> objs { get; } = new List<ObjGroupKey>();

	[ProtoMember(2, Name = "obj_keys")]
	public List<ObjKey> objKeys { get; } = new List<ObjKey>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (ObjGroupKey obj in objs)
		{
			if (obj != null)
			{
				ProtoFactory.Recycle(obj);
			}
		}
		objs.Clear();
		foreach (ObjKey objKey in objKeys)
		{
			if (objKey != null)
			{
				ProtoFactory.Recycle(objKey);
			}
		}
		objKeys.Clear();
	}
}
