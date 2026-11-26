using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ExtWorldContext : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__extUint321;

	private ulong? __pbn__extUint641;

	private uint? __pbn__extType;

	[ProtoMember(1, Name = "ext_uint32_1")]
	public uint extUint321
	{
		get
		{
			return __pbn__extUint321.GetValueOrDefault();
		}
		set
		{
			__pbn__extUint321 = value;
		}
	}

	[ProtoMember(2, Name = "ext_uint64_1")]
	public ulong extUint641
	{
		get
		{
			return __pbn__extUint641.GetValueOrDefault();
		}
		set
		{
			__pbn__extUint641 = value;
		}
	}

	[ProtoMember(3, Name = "ext_type")]
	public uint extType
	{
		get
		{
			return __pbn__extType.GetValueOrDefault();
		}
		set
		{
			__pbn__extType = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetExtUint321(uint extUint321)
	{
		if (!ProtoPoolBase.CheckDefault(extUint321))
		{
			this.extUint321 = extUint321;
		}
	}

	public bool ShouldSerializeExtUint321()
	{
		return __pbn__extUint321.HasValue;
	}

	public void ResetExtUint321()
	{
		__pbn__extUint321 = null;
	}

	public void SetExtUint641(ulong extUint641)
	{
		if (!ProtoPoolBase.CheckDefault(extUint641))
		{
			this.extUint641 = extUint641;
		}
	}

	public bool ShouldSerializeExtUint641()
	{
		return __pbn__extUint641.HasValue;
	}

	public void ResetExtUint641()
	{
		__pbn__extUint641 = null;
	}

	public void SetExtType(uint extType)
	{
		if (!ProtoPoolBase.CheckDefault(extType))
		{
			this.extType = extType;
		}
	}

	public bool ShouldSerializeExtType()
	{
		return __pbn__extType.HasValue;
	}

	public void ResetExtType()
	{
		__pbn__extType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetExtUint321();
		ResetExtUint641();
		ResetExtType();
	}
}
