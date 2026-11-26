using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class BulletActionInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__unitId;

	private ulong? __pbn__bulletId;

	private uint? __pbn__actionType;

	private uint? __pbn__actionId;

	private ulong? __pbn__targetId;

	[ProtoMember(1, Name = "unit_id")]
	public ulong unitId
	{
		get
		{
			return __pbn__unitId.GetValueOrDefault();
		}
		set
		{
			__pbn__unitId = value;
		}
	}

	[ProtoMember(2, Name = "bullet_id")]
	public ulong bulletId
	{
		get
		{
			return __pbn__bulletId.GetValueOrDefault();
		}
		set
		{
			__pbn__bulletId = value;
		}
	}

	[ProtoMember(3, Name = "action_type")]
	public uint actionType
	{
		get
		{
			return __pbn__actionType.GetValueOrDefault();
		}
		set
		{
			__pbn__actionType = value;
		}
	}

	[ProtoMember(4, Name = "action_id")]
	public uint actionId
	{
		get
		{
			return __pbn__actionId.GetValueOrDefault();
		}
		set
		{
			__pbn__actionId = value;
		}
	}

	[ProtoMember(5, Name = "target_id")]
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

	[ProtoMember(6, Name = "dir")]
	public Position dir { get; set; }

	[ProtoMember(7, Name = "pos")]
	public Position pos { get; set; }

	[ProtoMember(8, Name = "verify_info")]
	public BattleVerifyInfo verifyInfo { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUnitId(ulong unitId)
	{
		if (!ProtoPoolBase.CheckDefault(unitId))
		{
			this.unitId = unitId;
		}
	}

	public bool ShouldSerializeUnitId()
	{
		return __pbn__unitId.HasValue;
	}

	public void ResetUnitId()
	{
		__pbn__unitId = null;
	}

	public void SetBulletId(ulong bulletId)
	{
		if (!ProtoPoolBase.CheckDefault(bulletId))
		{
			this.bulletId = bulletId;
		}
	}

	public bool ShouldSerializeBulletId()
	{
		return __pbn__bulletId.HasValue;
	}

	public void ResetBulletId()
	{
		__pbn__bulletId = null;
	}

	public void SetActionType(uint actionType)
	{
		if (!ProtoPoolBase.CheckDefault(actionType))
		{
			this.actionType = actionType;
		}
	}

	public bool ShouldSerializeActionType()
	{
		return __pbn__actionType.HasValue;
	}

	public void ResetActionType()
	{
		__pbn__actionType = null;
	}

	public void SetActionId(uint actionId)
	{
		if (!ProtoPoolBase.CheckDefault(actionId))
		{
			this.actionId = actionId;
		}
	}

	public bool ShouldSerializeActionId()
	{
		return __pbn__actionId.HasValue;
	}

	public void ResetActionId()
	{
		__pbn__actionId = null;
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
		ResetUnitId();
		ResetBulletId();
		ResetActionType();
		ResetActionId();
		ResetTargetId();
		if (dir != null)
		{
			ProtoFactory.Recycle(dir);
			dir = null;
		}
		if (pos != null)
		{
			ProtoFactory.Recycle(pos);
			pos = null;
		}
		if (verifyInfo != null)
		{
			ProtoFactory.Recycle(verifyInfo);
			verifyInfo = null;
		}
	}
}
