using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SwitchSvrInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__mapId;

	private uint? __pbn__creatorId;

	private int? __pbn__posX;

	private int? __pbn__posY;

	private int? __pbn__posZ;

	private int? __pbn__angle;

	private uint? __pbn__seqNo;

	private uint? __pbn__areaId;

	private uint? __pbn__areaLine;

	private uint? __pbn__entryType;

	[ProtoMember(1, Name = "map_id")]
	public uint mapId
	{
		get
		{
			return __pbn__mapId.GetValueOrDefault();
		}
		set
		{
			__pbn__mapId = value;
		}
	}

	[ProtoMember(2, Name = "creator_id")]
	public uint creatorId
	{
		get
		{
			return __pbn__creatorId.GetValueOrDefault();
		}
		set
		{
			__pbn__creatorId = value;
		}
	}

	[ProtoMember(4)]
	public int posX
	{
		get
		{
			return __pbn__posX.GetValueOrDefault();
		}
		set
		{
			__pbn__posX = value;
		}
	}

	[ProtoMember(5)]
	public int posY
	{
		get
		{
			return __pbn__posY.GetValueOrDefault();
		}
		set
		{
			__pbn__posY = value;
		}
	}

	[ProtoMember(6)]
	public int posZ
	{
		get
		{
			return __pbn__posZ.GetValueOrDefault();
		}
		set
		{
			__pbn__posZ = value;
		}
	}

	[ProtoMember(7, Name = "angle")]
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

	[ProtoMember(8)]
	public uint seqNo
	{
		get
		{
			return __pbn__seqNo.GetValueOrDefault();
		}
		set
		{
			__pbn__seqNo = value;
		}
	}

	[ProtoMember(9, Name = "area_id")]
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

	[ProtoMember(10, Name = "area_line")]
	public uint areaLine
	{
		get
		{
			return __pbn__areaLine.GetValueOrDefault();
		}
		set
		{
			__pbn__areaLine = value;
		}
	}

	[ProtoMember(12, Name = "entry_type")]
	public uint entryType
	{
		get
		{
			return __pbn__entryType.GetValueOrDefault();
		}
		set
		{
			__pbn__entryType = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetMapId(uint mapId)
	{
		if (!ProtoPoolBase.CheckDefault(mapId))
		{
			this.mapId = mapId;
		}
	}

	public bool ShouldSerializeMapId()
	{
		return __pbn__mapId.HasValue;
	}

	public void ResetMapId()
	{
		__pbn__mapId = null;
	}

	public void SetCreatorId(uint creatorId)
	{
		if (!ProtoPoolBase.CheckDefault(creatorId))
		{
			this.creatorId = creatorId;
		}
	}

	public bool ShouldSerializeCreatorId()
	{
		return __pbn__creatorId.HasValue;
	}

	public void ResetCreatorId()
	{
		__pbn__creatorId = null;
	}

	public void SetPosX(int posX)
	{
		if (!ProtoPoolBase.CheckDefault(posX))
		{
			this.posX = posX;
		}
	}

	public bool ShouldSerializePosX()
	{
		return __pbn__posX.HasValue;
	}

	public void ResetPosX()
	{
		__pbn__posX = null;
	}

	public void SetPosY(int posY)
	{
		if (!ProtoPoolBase.CheckDefault(posY))
		{
			this.posY = posY;
		}
	}

	public bool ShouldSerializePosY()
	{
		return __pbn__posY.HasValue;
	}

	public void ResetPosY()
	{
		__pbn__posY = null;
	}

	public void SetPosZ(int posZ)
	{
		if (!ProtoPoolBase.CheckDefault(posZ))
		{
			this.posZ = posZ;
		}
	}

	public bool ShouldSerializePosZ()
	{
		return __pbn__posZ.HasValue;
	}

	public void ResetPosZ()
	{
		__pbn__posZ = null;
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

	public void SetSeqNo(uint seqNo)
	{
		if (!ProtoPoolBase.CheckDefault(seqNo))
		{
			this.seqNo = seqNo;
		}
	}

	public bool ShouldSerializeSeqNo()
	{
		return __pbn__seqNo.HasValue;
	}

	public void ResetSeqNo()
	{
		__pbn__seqNo = null;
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

	public void SetAreaLine(uint areaLine)
	{
		if (!ProtoPoolBase.CheckDefault(areaLine))
		{
			this.areaLine = areaLine;
		}
	}

	public bool ShouldSerializeAreaLine()
	{
		return __pbn__areaLine.HasValue;
	}

	public void ResetAreaLine()
	{
		__pbn__areaLine = null;
	}

	public void SetEntryType(uint entryType)
	{
		if (!ProtoPoolBase.CheckDefault(entryType))
		{
			this.entryType = entryType;
		}
	}

	public bool ShouldSerializeEntryType()
	{
		return __pbn__entryType.HasValue;
	}

	public void ResetEntryType()
	{
		__pbn__entryType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMapId();
		ResetCreatorId();
		ResetPosX();
		ResetPosY();
		ResetPosZ();
		ResetAngle();
		ResetSeqNo();
		ResetAreaId();
		ResetAreaLine();
		ResetEntryType();
	}
}
