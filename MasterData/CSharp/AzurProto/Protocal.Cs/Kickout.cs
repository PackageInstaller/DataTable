using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class Kickout : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__uid;

	private uint? __pbn__timestamp;

	private string __pbn__reason;

	private ulong? __pbn__uuid;

	[ProtoMember(1, Name = "uid")]
	public uint uid
	{
		get
		{
			return __pbn__uid.GetValueOrDefault();
		}
		set
		{
			__pbn__uid = value;
		}
	}

	[ProtoMember(2, Name = "timestamp")]
	public uint timestamp
	{
		get
		{
			return __pbn__timestamp.GetValueOrDefault();
		}
		set
		{
			__pbn__timestamp = value;
		}
	}

	[ProtoMember(3, Name = "reason")]
	[DefaultValue("")]
	public string reason
	{
		get
		{
			return __pbn__reason ?? "";
		}
		set
		{
			__pbn__reason = value;
		}
	}

	[ProtoMember(4, Name = "uuid")]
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUid(uint uid)
	{
		if (!ProtoPoolBase.CheckDefault(uid))
		{
			this.uid = uid;
		}
	}

	public bool ShouldSerializeUid()
	{
		return __pbn__uid.HasValue;
	}

	public void ResetUid()
	{
		__pbn__uid = null;
	}

	public void SetTimestamp(uint timestamp)
	{
		if (!ProtoPoolBase.CheckDefault(timestamp))
		{
			this.timestamp = timestamp;
		}
	}

	public bool ShouldSerializeTimestamp()
	{
		return __pbn__timestamp.HasValue;
	}

	public void ResetTimestamp()
	{
		__pbn__timestamp = null;
	}

	public void SetReason(string reason)
	{
		if (!ProtoPoolBase.CheckDefault(reason))
		{
			this.reason = reason;
		}
	}

	public bool ShouldSerializeReason()
	{
		return __pbn__reason != null;
	}

	public void ResetReason()
	{
		__pbn__reason = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUid();
		ResetTimestamp();
		ResetReason();
		ResetUuid();
	}
}
