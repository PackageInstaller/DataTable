using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSChangeFriendRemarkRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private byte[] __pbn__remark;

	[ProtoMember(1, Name = "id")]
	public uint id
	{
		get
		{
			return __pbn__id.GetValueOrDefault();
		}
		set
		{
			__pbn__id = value;
		}
	}

	[ProtoMember(2, Name = "remark")]
	public byte[] remark
	{
		get
		{
			return __pbn__remark;
		}
		set
		{
			__pbn__remark = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetId(uint id)
	{
		if (!ProtoPoolBase.CheckDefault(id))
		{
			this.id = id;
		}
	}

	public bool ShouldSerializeId()
	{
		return __pbn__id.HasValue;
	}

	public void ResetId()
	{
		__pbn__id = null;
	}

	public void SetRemark(byte[] remark)
	{
		if (!ProtoPoolBase.CheckDefault(remark))
		{
			this.remark = remark;
		}
	}

	public bool ShouldSerializeRemark()
	{
		return __pbn__remark != null;
	}

	public void ResetRemark()
	{
		__pbn__remark = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetRemark();
	}
}
