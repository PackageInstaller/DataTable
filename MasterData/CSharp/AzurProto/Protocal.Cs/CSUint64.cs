using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSUint64 : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__u64;

	[ProtoMember(1, Name = "u64")]
	public ulong u64
	{
		get
		{
			return __pbn__u64.GetValueOrDefault();
		}
		set
		{
			__pbn__u64 = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetU64(ulong u64)
	{
		if (!ProtoPoolBase.CheckDefault(u64))
		{
			this.u64 = u64;
		}
	}

	public bool ShouldSerializeU64()
	{
		return __pbn__u64.HasValue;
	}

	public void ResetU64()
	{
		__pbn__u64 = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetU64();
	}
}
