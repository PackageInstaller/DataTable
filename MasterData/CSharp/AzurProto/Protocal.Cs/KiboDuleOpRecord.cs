using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class KiboDuleOpRecord : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__uuid;

	private uint? __pbn__confId;

	private ulong? __pbn__ts;

	[ProtoMember(1, Name = "uuid")]
	public ulong uuid
	{
		get
		{
			return __pbn__uuid.GetValueOrDefault();
		}
		set
		{
			__pbn__uuid = value;
		}
	}

	[ProtoMember(2, Name = "conf_id")]
	public uint confId
	{
		get
		{
			return __pbn__confId.GetValueOrDefault();
		}
		set
		{
			__pbn__confId = value;
		}
	}

	[ProtoMember(3, Name = "ts")]
	public ulong ts
	{
		get
		{
			return __pbn__ts.GetValueOrDefault();
		}
		set
		{
			__pbn__ts = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUuid(ulong uuid)
	{
		if (!ProtoPoolBase.CheckDefault(uuid))
		{
			this.uuid = uuid;
		}
	}

	public bool ShouldSerializeUuid()
	{
		return __pbn__uuid.HasValue;
	}

	public void ResetUuid()
	{
		__pbn__uuid = null;
	}

	public void SetConfId(uint confId)
	{
		if (!ProtoPoolBase.CheckDefault(confId))
		{
			this.confId = confId;
		}
	}

	public bool ShouldSerializeConfId()
	{
		return __pbn__confId.HasValue;
	}

	public void ResetConfId()
	{
		__pbn__confId = null;
	}

	public void SetTs(ulong ts)
	{
		if (!ProtoPoolBase.CheckDefault(ts))
		{
			this.ts = ts;
		}
	}

	public bool ShouldSerializeTs()
	{
		return __pbn__ts.HasValue;
	}

	public void ResetTs()
	{
		__pbn__ts = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUuid();
		ResetConfId();
		ResetTs();
	}
}
