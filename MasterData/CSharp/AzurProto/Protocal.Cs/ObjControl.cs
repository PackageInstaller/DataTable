using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ObjControl : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "add_obj_ids")]
	public uint[] addObjIds { get; set; }

	[ProtoMember(2, Name = "del_obj_ids")]
	public uint[] delObjIds { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		addObjIds = null;
		delObjIds = null;
	}
}
