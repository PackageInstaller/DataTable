using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RspTeamCombineAttackBegin : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__targetUuid;

	private uint? __pbn__index;

	private bool? __pbn__success;

	private ulong? __pbn__uuid;

	[ProtoMember(1, Name = "target_uuid")]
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

	[ProtoMember(2, Name = "index")]
	public uint index
	{
		get
		{
			return __pbn__index.GetValueOrDefault();
		}
		set
		{
			__pbn__index = value;
		}
	}

	[ProtoMember(3, Name = "success")]
	public bool success
	{
		get
		{
			return __pbn__success == true;
		}
		set
		{
			__pbn__success = value;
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

	public void SetIndex(uint index)
	{
		if (!ProtoPoolBase.CheckDefault(index))
		{
			this.index = index;
		}
	}

	public bool ShouldSerializeIndex()
	{
		return __pbn__index.HasValue;
	}

	public void ResetIndex()
	{
		__pbn__index = null;
	}

	public void SetSuccess(bool success)
	{
		if (!ProtoPoolBase.CheckDefault(success))
		{
			this.success = success;
		}
	}

	public bool ShouldSerializeSuccess()
	{
		return __pbn__success.HasValue;
	}

	public void ResetSuccess()
	{
		__pbn__success = null;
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
		ResetTargetUuid();
		ResetIndex();
		ResetSuccess();
		ResetUuid();
	}
}
