using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class OfflineMsg : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__senderId;

	private uint? __pbn__szoneId;

	private byte[] __pbn__msg;

	private uint? __pbn__protoId;

	private uint? __pbn__innerOpId;

	private uint? __pbn__tzoneId;

	[ProtoMember(1, Name = "sender_id")]
	public uint senderId
	{
		get
		{
			return __pbn__senderId.GetValueOrDefault();
		}
		set
		{
			__pbn__senderId = value;
		}
	}

	[ProtoMember(2, Name = "szone_id")]
	public uint szoneId
	{
		get
		{
			return __pbn__szoneId.GetValueOrDefault();
		}
		set
		{
			__pbn__szoneId = value;
		}
	}

	[ProtoMember(3, Name = "msg")]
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

	[ProtoMember(4, Name = "proto_id")]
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

	[ProtoMember(5, Name = "inner_op_id")]
	public uint innerOpId
	{
		get
		{
			return __pbn__innerOpId.GetValueOrDefault();
		}
		set
		{
			__pbn__innerOpId = value;
		}
	}

	[ProtoMember(6, Name = "tzone_id")]
	public uint tzoneId
	{
		get
		{
			return __pbn__tzoneId.GetValueOrDefault();
		}
		set
		{
			__pbn__tzoneId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSenderId(uint senderId)
	{
		if (!ProtoPoolBase.CheckDefault(senderId))
		{
			this.senderId = senderId;
		}
	}

	public bool ShouldSerializeSenderId()
	{
		return __pbn__senderId.HasValue;
	}

	public void ResetSenderId()
	{
		__pbn__senderId = null;
	}

	public void SetSzoneId(uint szoneId)
	{
		if (!ProtoPoolBase.CheckDefault(szoneId))
		{
			this.szoneId = szoneId;
		}
	}

	public bool ShouldSerializeSzoneId()
	{
		return __pbn__szoneId.HasValue;
	}

	public void ResetSzoneId()
	{
		__pbn__szoneId = null;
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

	public void SetInnerOpId(uint innerOpId)
	{
		if (!ProtoPoolBase.CheckDefault(innerOpId))
		{
			this.innerOpId = innerOpId;
		}
	}

	public bool ShouldSerializeInnerOpId()
	{
		return __pbn__innerOpId.HasValue;
	}

	public void ResetInnerOpId()
	{
		__pbn__innerOpId = null;
	}

	public void SetTzoneId(uint tzoneId)
	{
		if (!ProtoPoolBase.CheckDefault(tzoneId))
		{
			this.tzoneId = tzoneId;
		}
	}

	public bool ShouldSerializeTzoneId()
	{
		return __pbn__tzoneId.HasValue;
	}

	public void ResetTzoneId()
	{
		__pbn__tzoneId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSenderId();
		ResetSzoneId();
		ResetMsg();
		ResetProtoId();
		ResetInnerOpId();
		ResetTzoneId();
	}
}
