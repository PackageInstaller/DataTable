using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MountItemInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__confId;

	private uint? __pbn__mountStatus;

	private ulong? __pbn__mountUid;

	[ProtoMember(1, Name = "conf_id")]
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

	[ProtoMember(2, Name = "mount_status")]
	public uint mountStatus
	{
		get
		{
			return __pbn__mountStatus.GetValueOrDefault();
		}
		set
		{
			__pbn__mountStatus = value;
		}
	}

	[ProtoMember(3, Name = "mount_uid")]
	public ulong mountUid
	{
		get
		{
			return __pbn__mountUid.GetValueOrDefault();
		}
		set
		{
			__pbn__mountUid = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetMountStatus(uint mountStatus)
	{
		if (!ProtoPoolBase.CheckDefault(mountStatus))
		{
			this.mountStatus = mountStatus;
		}
	}

	public bool ShouldSerializeMountStatus()
	{
		return __pbn__mountStatus.HasValue;
	}

	public void ResetMountStatus()
	{
		__pbn__mountStatus = null;
	}

	public void SetMountUid(ulong mountUid)
	{
		if (!ProtoPoolBase.CheckDefault(mountUid))
		{
			this.mountUid = mountUid;
		}
	}

	public bool ShouldSerializeMountUid()
	{
		return __pbn__mountUid.HasValue;
	}

	public void ResetMountUid()
	{
		__pbn__mountUid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetConfId();
		ResetMountStatus();
		ResetMountUid();
	}
}
