using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSWorldMapChat : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private byte[] __pbn__msg;

	private uint? __pbn__type;

	[ProtoMember(1, Name = "msg")]
	public byte[] msg
	{
		get
		{
			return __pbn__msg;
		}
		set
		{
			__pbn__msg = value;
		}
	}

	[ProtoMember(2, Name = "type")]
	public uint type
	{
		get
		{
			return __pbn__type.GetValueOrDefault();
		}
		set
		{
			__pbn__type = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetMsg(byte[] msg)
	{
		if (!ProtoPoolBase.CheckDefault(msg))
		{
			this.msg = msg;
		}
	}

	public bool ShouldSerializeMsg()
	{
		return __pbn__msg != null;
	}

	public void ResetMsg()
	{
		__pbn__msg = null;
	}

	public void SetType(uint type)
	{
		if (!ProtoPoolBase.CheckDefault(type))
		{
			this.type = type;
		}
	}

	public bool ShouldSerializeType()
	{
		return __pbn__type.HasValue;
	}

	public void ResetType()
	{
		__pbn__type = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMsg();
		ResetType();
	}
}
