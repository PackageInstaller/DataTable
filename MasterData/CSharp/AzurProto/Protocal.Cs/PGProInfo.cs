using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PGProInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__proId;

	private uint? __pbn__proLv;

	[ProtoMember(1, Name = "pro_id")]
	public uint proId
	{
		get
		{
			return __pbn__proId.GetValueOrDefault();
		}
		set
		{
			__pbn__proId = value;
		}
	}

	[ProtoMember(2, Name = "pro_lv")]
	public uint proLv
	{
		get
		{
			return __pbn__proLv.GetValueOrDefault();
		}
		set
		{
			__pbn__proLv = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetProId(uint proId)
	{
		if (!ProtoPoolBase.CheckDefault(proId))
		{
			this.proId = proId;
		}
	}

	public bool ShouldSerializeProId()
	{
		return __pbn__proId.HasValue;
	}

	public void ResetProId()
	{
		__pbn__proId = null;
	}

	public void SetProLv(uint proLv)
	{
		if (!ProtoPoolBase.CheckDefault(proLv))
		{
			this.proLv = proLv;
		}
	}

	public bool ShouldSerializeProLv()
	{
		return __pbn__proLv.HasValue;
	}

	public void ResetProLv()
	{
		__pbn__proLv = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetProId();
		ResetProLv();
	}
}
