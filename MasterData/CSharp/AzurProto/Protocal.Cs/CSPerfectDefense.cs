using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSPerfectDefense : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__uuid;

	private ulong? __pbn__targetUuid;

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

	[ProtoMember(2, Name = "target_uuid")]
	public ulong targetUuid
	{
		get
		{
			return __pbn__targetUuid.GetValueOrDefault();
		}
		set
		{
			__pbn__targetUuid = value;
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

	public void SetTargetUuid(ulong targetUuid)
	{
		if (!ProtoPoolBase.CheckDefault(targetUuid))
		{
			this.targetUuid = targetUuid;
		}
	}

	public bool ShouldSerializeTargetUuid()
	{
		return __pbn__targetUuid.HasValue;
	}

	public void ResetTargetUuid()
	{
		__pbn__targetUuid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUuid();
		ResetTargetUuid();
	}
}
