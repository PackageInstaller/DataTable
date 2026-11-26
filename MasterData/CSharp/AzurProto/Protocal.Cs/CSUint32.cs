using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSUint32 : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__u32;

	[ProtoMember(1, Name = "u32")]
	public uint u32
	{
		get
		{
			return __pbn__u32.GetValueOrDefault();
		}
		set
		{
			__pbn__u32 = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetU32(uint u32)
	{
		if (!ProtoPoolBase.CheckDefault(u32))
		{
			this.u32 = u32;
		}
	}

	public bool ShouldSerializeU32()
	{
		return __pbn__u32.HasValue;
	}

	public void ResetU32()
	{
		__pbn__u32 = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetU32();
	}
}
