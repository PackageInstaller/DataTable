using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class Ops : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__protoId;

	private byte[] __pbn__msg;

	[ProtoMember(1, Name = "proto_id")]
	public uint protoId
	{
		get
		{
			return __pbn__protoId.GetValueOrDefault();
		}
		set
		{
			__pbn__protoId = value;
		}
	}

	[ProtoMember(2, Name = "msg")]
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetProtoId(uint protoId)
	{
		if (!ProtoPoolBase.CheckDefault(protoId))
		{
			this.protoId = protoId;
		}
	}

	public bool ShouldSerializeProtoId()
	{
		return __pbn__protoId.HasValue;
	}

	public void ResetProtoId()
	{
		__pbn__protoId = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetProtoId();
		ResetMsg();
	}
}
