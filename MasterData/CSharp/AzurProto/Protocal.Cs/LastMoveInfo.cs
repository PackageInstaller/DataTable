using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class LastMoveInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__lastMapId;

	private uint? __pbn__lastType;

	private uint? __pbn__areaId;

	private uint? __pbn__areaLine;

	[ProtoMember(1, Name = "last_map_id")]
	public uint lastMapId
	{
		get
		{
			return __pbn__lastMapId.GetValueOrDefault();
		}
		set
		{
			__pbn__lastMapId = value;
		}
	}

	[ProtoMember(2, Name = "last_move_id")]
	public MoveInfo lastMoveId { get; set; }

	[ProtoMember(3, Name = "last_type")]
	public uint lastType
	{
		get
		{
			return __pbn__lastType.GetValueOrDefault();
		}
		set
		{
			__pbn__lastType = value;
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

	[ProtoMember(5, Name = "area_line")]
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetLastMapId(uint lastMapId)
	{
		if (!ProtoPoolBase.CheckDefault(lastMapId))
		{
			this.lastMapId = lastMapId;
		}
	}

	public bool ShouldSerializeLastMapId()
	{
		return __pbn__lastMapId.HasValue;
	}

	public void ResetLastMapId()
	{
		__pbn__lastMapId = null;
	}

	public void SetLastType(uint lastType)
	{
		if (!ProtoPoolBase.CheckDefault(lastType))
		{
			this.lastType = lastType;
		}
	}

	public bool ShouldSerializeLastType()
	{
		return __pbn__lastType.HasValue;
	}

	public void ResetLastType()
	{
		__pbn__lastType = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetLastMapId();
		if (lastMoveId != null)
		{
			ProtoFactory.Recycle(lastMoveId);
			lastMoveId = null;
		}
		ResetLastType();
		ResetAreaId();
		ResetAreaLine();
	}
}
