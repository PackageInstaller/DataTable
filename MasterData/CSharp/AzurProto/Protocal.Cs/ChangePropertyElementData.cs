using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ChangePropertyElementData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "arr_objs")]
	public List<ChangePropertyElementConditionArrayObject> arrObjs { get; } = new List<ChangePropertyElementConditionArrayObject>();

	[ProtoMember(2, Name = "del_obj_indexs")]
	public uint[] delObjIndexs { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (ChangePropertyElementConditionArrayObject arrObj in arrObjs)
		{
			if (arrObj != null)
			{
				ProtoFactory.Recycle(arrObj);
			}
		}
		arrObjs.Clear();
		delObjIndexs = null;
	}
}
