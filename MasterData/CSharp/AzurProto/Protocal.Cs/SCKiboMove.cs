using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCKiboMove : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__uuid;

	private float? __pbn__precision;

	private uint? __pbn__moveActionType;

	private float? __pbn__angularVelocity;

	private float? __pbn__dirChangeSlerpTime;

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

	[ProtoMember(2, Name = "target")]
	public Position target { get; set; }

	[ProtoMember(3, Name = "precision")]
	public float precision
	{
		get
		{
			return __pbn__precision.GetValueOrDefault();
		}
		set
		{
			__pbn__precision = value;
		}
	}

	[ProtoMember(4, Name = "move_action_type")]
	public uint moveActionType
	{
		get
		{
			return __pbn__moveActionType.GetValueOrDefault();
		}
		set
		{
			__pbn__moveActionType = value;
		}
	}

	[ProtoMember(5, Name = "angular_velocity")]
	public float angularVelocity
	{
		get
		{
			return __pbn__angularVelocity.GetValueOrDefault();
		}
		set
		{
			__pbn__angularVelocity = value;
		}
	}

	[ProtoMember(6, Name = "dir_change_slerp_time")]
	public float dirChangeSlerpTime
	{
		get
		{
			return __pbn__dirChangeSlerpTime.GetValueOrDefault();
		}
		set
		{
			__pbn__dirChangeSlerpTime = value;
		}
	}

	[ProtoMember(7, Name = "target_uuid")]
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

	public void SetPrecision(float precision)
	{
		if (!ProtoPoolBase.CheckDefault(precision))
		{
			this.precision = precision;
		}
	}

	public bool ShouldSerializePrecision()
	{
		return __pbn__precision.HasValue;
	}

	public void ResetPrecision()
	{
		__pbn__precision = null;
	}

	public void SetMoveActionType(uint moveActionType)
	{
		if (!ProtoPoolBase.CheckDefault(moveActionType))
		{
			this.moveActionType = moveActionType;
		}
	}

	public bool ShouldSerializeMoveActionType()
	{
		return __pbn__moveActionType.HasValue;
	}

	public void ResetMoveActionType()
	{
		__pbn__moveActionType = null;
	}

	public void SetAngularVelocity(float angularVelocity)
	{
		if (!ProtoPoolBase.CheckDefault(angularVelocity))
		{
			this.angularVelocity = angularVelocity;
		}
	}

	public bool ShouldSerializeAngularVelocity()
	{
		return __pbn__angularVelocity.HasValue;
	}

	public void ResetAngularVelocity()
	{
		__pbn__angularVelocity = null;
	}

	public void SetDirChangeSlerpTime(float dirChangeSlerpTime)
	{
		if (!ProtoPoolBase.CheckDefault(dirChangeSlerpTime))
		{
			this.dirChangeSlerpTime = dirChangeSlerpTime;
		}
	}

	public bool ShouldSerializeDirChangeSlerpTime()
	{
		return __pbn__dirChangeSlerpTime.HasValue;
	}

	public void ResetDirChangeSlerpTime()
	{
		__pbn__dirChangeSlerpTime = null;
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
		if (target != null)
		{
			ProtoFactory.Recycle(target);
			target = null;
		}
		ResetPrecision();
		ResetMoveActionType();
		ResetAngularVelocity();
		ResetDirChangeSlerpTime();
		ResetTargetUuid();
	}
}
