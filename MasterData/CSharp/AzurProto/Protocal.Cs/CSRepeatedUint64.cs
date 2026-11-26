using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSRepeatedUint64 : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "u64s")]
	public ulong[] u64s { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		u64s = null;
	}

	public void RentU64s(int length)
	{
		ProtoArrayPool<ulong>.Return(u64s);
		u64s = ProtoArrayPool<ulong>.RentExact(length);
	}

	internal override void OnBeforeRecycle()
	{
		base.OnBeforeRecycle();
		ProtoArrayPool<ulong>.Return(u64s);
		u64s = null;
	}
}
