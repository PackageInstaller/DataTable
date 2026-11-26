using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSTryCreateWorldObj : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "objs")]
	public ulong[] objs { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		objs = null;
	}

	public void RentObjs(int length)
	{
		ProtoArrayPool<ulong>.Return(objs);
		objs = ProtoArrayPool<ulong>.RentExact(length);
	}

	internal override void OnBeforeRecycle()
	{
		base.OnBeforeRecycle();
		ProtoArrayPool<ulong>.Return(objs);
		objs = null;
	}
}
