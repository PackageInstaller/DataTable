using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SwitchGroupControlBC : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__type;

	private ulong? __pbn__leaveUuid;

	private ulong? __pbn__enterUuid;

	private int? __pbn__angle;

	private int? __pbn__switchType;

	[ProtoMember(1, Name = "type")]
	public uint type
	{
		get
		{
			return __pbn__type.GetValueOrDefault();
		}
		set
		{
			__pbn__type = value;
		}
	}

	[ProtoMember(2, Name = "leave_uuid")]
	public ulong leaveUuid
	{
		get
		{
			return __pbn__leaveUuid.GetValueOrDefault();
		}
		set
		{
			__pbn__leaveUuid = value;
		}
	}

	[ProtoMember(3, Name = "enter_uuid")]
	public ulong enterUuid
	{
		get
		{
			return __pbn__enterUuid.GetValueOrDefault();
		}
		set
		{
			__pbn__enterUuid = value;
		}
	}

	[ProtoMember(4, Name = "pos")]
	public Position pos { get; set; }

	[ProtoMember(5, Name = "angle")]
	public int angle
	{
		get
		{
			return __pbn__angle.GetValueOrDefault();
		}
		set
		{
			__pbn__angle = value;
		}
	}

	[ProtoMember(6, Name = "player_info")]
	public MapViewOtherPlayerInfo playerInfo { get; set; }

	[ProtoMember(7, Name = "switch_type")]
	public int switchType
	{
		get
		{
			return __pbn__switchType.GetValueOrDefault();
		}
		set
		{
			__pbn__switchType = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetType(uint type)
	{
		if (!ProtoPoolBase.CheckDefault(type))
		{
			this.type = type;
		}
	}

	public bool ShouldSerializeType()
	{
		return __pbn__type.HasValue;
	}

	public void ResetType()
	{
		__pbn__type = null;
	}

	public void SetLeaveUuid(ulong leaveUuid)
	{
		if (!ProtoPoolBase.CheckDefault(leaveUuid))
		{
			this.leaveUuid = leaveUuid;
		}
	}

	public bool ShouldSerializeLeaveUuid()
	{
		return __pbn__leaveUuid.HasValue;
	}

	public void ResetLeaveUuid()
	{
		__pbn__leaveUuid = null;
	}

	public void SetEnterUuid(ulong enterUuid)
	{
		if (!ProtoPoolBase.CheckDefault(enterUuid))
		{
			this.enterUuid = enterUuid;
		}
	}

	public bool ShouldSerializeEnterUuid()
	{
		return __pbn__enterUuid.HasValue;
	}

	public void ResetEnterUuid()
	{
		__pbn__enterUuid = null;
	}

	public void SetAngle(int angle)
	{
		if (!ProtoPoolBase.CheckDefault(angle))
		{
			this.angle = angle;
		}
	}

	public bool ShouldSerializeAngle()
	{
		return __pbn__angle.HasValue;
	}

	public void ResetAngle()
	{
		__pbn__angle = null;
	}

	public void SetSwitchType(int switchType)
	{
		if (!ProtoPoolBase.CheckDefault(switchType))
		{
			this.switchType = switchType;
		}
	}

	public bool ShouldSerializeSwitchType()
	{
		return __pbn__switchType.HasValue;
	}

	public void ResetSwitchType()
	{
		__pbn__switchType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetType();
		ResetLeaveUuid();
		ResetEnterUuid();
		if (pos != null)
		{
			ProtoFactory.Recycle(pos);
			pos = null;
		}
		ResetAngle();
		if (playerInfo != null)
		{
			ProtoFactory.Recycle(playerInfo);
			playerInfo = null;
		}
		ResetSwitchType();
	}
}
