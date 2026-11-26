using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HealTextInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__sourceUid;

	private ulong? __pbn__receiveUid;

	private uint? __pbn__value;

	[ProtoMember(1, Name = "source_uid")]
	public ulong sourceUid
	{
		get
		{
			return __pbn__sourceUid.GetValueOrDefault();
		}
		set
		{
			__pbn__sourceUid = value;
		}
	}

	[ProtoMember(2, Name = "receive_uid")]
	public ulong receiveUid
	{
		get
		{
			return __pbn__receiveUid.GetValueOrDefault();
		}
		set
		{
			__pbn__receiveUid = value;
		}
	}

	[ProtoMember(3, Name = "value")]
	public uint value
	{
		get
		{
			return __pbn__value.GetValueOrDefault();
		}
		set
		{
			__pbn__value = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSourceUid(ulong sourceUid)
	{
		if (!ProtoPoolBase.CheckDefault(sourceUid))
		{
			this.sourceUid = sourceUid;
		}
	}

	public bool ShouldSerializeSourceUid()
	{
		return __pbn__sourceUid.HasValue;
	}

	public void ResetSourceUid()
	{
		__pbn__sourceUid = null;
	}

	public void SetReceiveUid(ulong receiveUid)
	{
		if (!ProtoPoolBase.CheckDefault(receiveUid))
		{
			this.receiveUid = receiveUid;
		}
	}

	public bool ShouldSerializeReceiveUid()
	{
		return __pbn__receiveUid.HasValue;
	}

	public void ResetReceiveUid()
	{
		__pbn__receiveUid = null;
	}

	public void SetValue(uint value)
	{
		if (!ProtoPoolBase.CheckDefault(value))
		{
			this.value = value;
		}
	}

	public bool ShouldSerializeValue()
	{
		return __pbn__value.HasValue;
	}

	public void ResetValue()
	{
		__pbn__value = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSourceUid();
		ResetReceiveUid();
		ResetValue();
	}
}
