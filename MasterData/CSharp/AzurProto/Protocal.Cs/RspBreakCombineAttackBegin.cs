using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RspBreakCombineAttackBegin : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__targetUuid;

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

	[ProtoMember(2, Name = "obj_info")]
	public MonsterBreakCombineTriggered objInfo { get; set; }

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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTargetUuid();
		if (objInfo != null)
		{
			ProtoFactory.Recycle(objInfo);
			objInfo = null;
		}
	}
}
