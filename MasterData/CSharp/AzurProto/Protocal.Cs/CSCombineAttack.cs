using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSCombineAttack : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__attackId;

	private ulong? __pbn__targetId;

	[ProtoMember(1, Name = "attack_id")]
	public ulong attackId
	{
		get
		{
			return __pbn__attackId.GetValueOrDefault();
		}
		set
		{
			__pbn__attackId = value;
		}
	}

	[ProtoMember(2, Name = "target_id")]
	public ulong targetId
	{
		get
		{
			return __pbn__targetId.GetValueOrDefault();
		}
		set
		{
			__pbn__targetId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetAttackId(ulong attackId)
	{
		if (!ProtoPoolBase.CheckDefault(attackId))
		{
			this.attackId = attackId;
		}
	}

	public bool ShouldSerializeAttackId()
	{
		return __pbn__attackId.HasValue;
	}

	public void ResetAttackId()
	{
		__pbn__attackId = null;
	}

	public void SetTargetId(ulong targetId)
	{
		if (!ProtoPoolBase.CheckDefault(targetId))
		{
			this.targetId = targetId;
		}
	}

	public bool ShouldSerializeTargetId()
	{
		return __pbn__targetId.HasValue;
	}

	public void ResetTargetId()
	{
		__pbn__targetId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetAttackId();
		ResetTargetId();
	}
}
