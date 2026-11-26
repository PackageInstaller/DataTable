using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSExChangeBoxId : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__guid;

	private ulong? __pbn__targetGuid;

	[ProtoMember(1, Name = "guid")]
	public ulong guid
	{
		get
		{
			return __pbn__guid.GetValueOrDefault();
		}
		set
		{
			__pbn__guid = value;
		}
	}

	[ProtoMember(2, Name = "target_guid")]
	public ulong targetGuid
	{
		get
		{
			return __pbn__targetGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__targetGuid = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGuid(ulong guid)
	{
		if (!ProtoPoolBase.CheckDefault(guid))
		{
			this.guid = guid;
		}
	}

	public bool ShouldSerializeGuid()
	{
		return __pbn__guid.HasValue;
	}

	public void ResetGuid()
	{
		__pbn__guid = null;
	}

	public void SetTargetGuid(ulong targetGuid)
	{
		if (!ProtoPoolBase.CheckDefault(targetGuid))
		{
			this.targetGuid = targetGuid;
		}
	}

	public bool ShouldSerializeTargetGuid()
	{
		return __pbn__targetGuid.HasValue;
	}

	public void ResetTargetGuid()
	{
		__pbn__targetGuid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		ResetTargetGuid();
	}
}
