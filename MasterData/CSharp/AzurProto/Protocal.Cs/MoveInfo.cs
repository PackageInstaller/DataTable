using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MoveInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__moveStatus;

	private uint? __pbn__angle;

	private uint? __pbn__areaId;

	private int? __pbn__dirX;

	private int? __pbn__dirY;

	private uint? __pbn__isGround;

	private ulong? __pbn__timestamp;

	private int? __pbn__dirZ;

	private uint? __pbn__pitch;

	private int? __pbn__axisX;

	private int? __pbn__axisY;

	[ProtoMember(1, Name = "pos")]
	public Position pos { get; set; }

	[ProtoMember(2, Name = "move_status")]
	public uint moveStatus
	{
		get
		{
			return __pbn__moveStatus.GetValueOrDefault();
		}
		set
		{
			__pbn__moveStatus = value;
		}
	}

	[ProtoMember(3, Name = "angle")]
	public uint angle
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

	[ProtoMember(4, Name = "area_id")]
	public uint areaId
	{
		get
		{
			return __pbn__areaId.GetValueOrDefault();
		}
		set
		{
			__pbn__areaId = value;
		}
	}

	[ProtoMember(5, Name = "dir_x", DataFormat = DataFormat.ZigZag)]
	public int dirX
	{
		get
		{
			return __pbn__dirX.GetValueOrDefault();
		}
		set
		{
			__pbn__dirX = value;
		}
	}

	[ProtoMember(6, Name = "dir_y", DataFormat = DataFormat.ZigZag)]
	public int dirY
	{
		get
		{
			return __pbn__dirY.GetValueOrDefault();
		}
		set
		{
			__pbn__dirY = value;
		}
	}

	[ProtoMember(7, Name = "is_ground")]
	public uint isGround
	{
		get
		{
			return __pbn__isGround.GetValueOrDefault();
		}
		set
		{
			__pbn__isGround = value;
		}
	}

	[ProtoMember(8, Name = "velocity")]
	public Position velocity { get; set; }

	[ProtoMember(9, Name = "timestamp")]
	public ulong timestamp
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

	[ProtoMember(10, Name = "dir_z", DataFormat = DataFormat.ZigZag)]
	public int dirZ
	{
		get
		{
			return __pbn__dirZ.GetValueOrDefault();
		}
		set
		{
			__pbn__dirZ = value;
		}
	}

	[ProtoMember(11, Name = "pitch")]
	public uint pitch
	{
		get
		{
			return __pbn__pitch.GetValueOrDefault();
		}
		set
		{
			__pbn__pitch = value;
		}
	}

	[ProtoMember(12, Name = "axis_x", DataFormat = DataFormat.ZigZag)]
	public int axisX
	{
		get
		{
			return __pbn__axisX.GetValueOrDefault();
		}
		set
		{
			__pbn__axisX = value;
		}
	}

	[ProtoMember(13, Name = "axis_y", DataFormat = DataFormat.ZigZag)]
	public int axisY
	{
		get
		{
			return __pbn__axisY.GetValueOrDefault();
		}
		set
		{
			__pbn__axisY = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetMoveStatus(uint moveStatus)
	{
		if (!ProtoPoolBase.CheckDefault(moveStatus))
		{
			this.moveStatus = moveStatus;
		}
	}

	public bool ShouldSerializeMoveStatus()
	{
		return __pbn__moveStatus.HasValue;
	}

	public void ResetMoveStatus()
	{
		__pbn__moveStatus = null;
	}

	public void SetAngle(uint angle)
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

	public void SetAreaId(uint areaId)
	{
		if (!ProtoPoolBase.CheckDefault(areaId))
		{
			this.areaId = areaId;
		}
	}

	public bool ShouldSerializeAreaId()
	{
		return __pbn__areaId.HasValue;
	}

	public void ResetAreaId()
	{
		__pbn__areaId = null;
	}

	public void SetDirX(int dirX)
	{
		if (!ProtoPoolBase.CheckDefault(dirX))
		{
			this.dirX = dirX;
		}
	}

	public bool ShouldSerializeDirX()
	{
		return __pbn__dirX.HasValue;
	}

	public void ResetDirX()
	{
		__pbn__dirX = null;
	}

	public void SetDirY(int dirY)
	{
		if (!ProtoPoolBase.CheckDefault(dirY))
		{
			this.dirY = dirY;
		}
	}

	public bool ShouldSerializeDirY()
	{
		return __pbn__dirY.HasValue;
	}

	public void ResetDirY()
	{
		__pbn__dirY = null;
	}

	public void SetIsGround(uint isGround)
	{
		if (!ProtoPoolBase.CheckDefault(isGround))
		{
			this.isGround = isGround;
		}
	}

	public bool ShouldSerializeIsGround()
	{
		return __pbn__isGround.HasValue;
	}

	public void ResetIsGround()
	{
		__pbn__isGround = null;
	}

	public void SetTimestamp(ulong timestamp)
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

	public void SetDirZ(int dirZ)
	{
		if (!ProtoPoolBase.CheckDefault(dirZ))
		{
			this.dirZ = dirZ;
		}
	}

	public bool ShouldSerializeDirZ()
	{
		return __pbn__dirZ.HasValue;
	}

	public void ResetDirZ()
	{
		__pbn__dirZ = null;
	}

	public void SetPitch(uint pitch)
	{
		if (!ProtoPoolBase.CheckDefault(pitch))
		{
			this.pitch = pitch;
		}
	}

	public bool ShouldSerializePitch()
	{
		return __pbn__pitch.HasValue;
	}

	public void ResetPitch()
	{
		__pbn__pitch = null;
	}

	public void SetAxisX(int axisX)
	{
		if (!ProtoPoolBase.CheckDefault(axisX))
		{
			this.axisX = axisX;
		}
	}

	public bool ShouldSerializeAxisX()
	{
		return __pbn__axisX.HasValue;
	}

	public void ResetAxisX()
	{
		__pbn__axisX = null;
	}

	public void SetAxisY(int axisY)
	{
		if (!ProtoPoolBase.CheckDefault(axisY))
		{
			this.axisY = axisY;
		}
	}

	public bool ShouldSerializeAxisY()
	{
		return __pbn__axisY.HasValue;
	}

	public void ResetAxisY()
	{
		__pbn__axisY = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (pos != null)
		{
			ProtoFactory.Recycle(pos);
			pos = null;
		}
		ResetMoveStatus();
		ResetAngle();
		ResetAreaId();
		ResetDirX();
		ResetDirY();
		ResetIsGround();
		if (velocity != null)
		{
			ProtoFactory.Recycle(velocity);
			velocity = null;
		}
		ResetTimestamp();
		ResetDirZ();
		ResetPitch();
		ResetAxisX();
		ResetAxisY();
	}
}
