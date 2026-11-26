using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCEnterWorldAreaLineResult : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__errorCode;

	private uint? __pbn__mapId;

	private uint? __pbn__areaId;

	private uint? __pbn__areaLine;

	[ProtoMember(1, Name = "error_code")]
	public uint errorCode
	{
		get
		{
			return __pbn__errorCode.GetValueOrDefault();
		}
		set
		{
			__pbn__errorCode = value;
		}
	}

	[ProtoMember(2, Name = "map_id")]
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

	[ProtoMember(3, Name = "area_id")]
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

	[ProtoMember(4, Name = "area_line")]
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

	public void SetErrorCode(uint errorCode)
	{
		if (!ProtoPoolBase.CheckDefault(errorCode))
		{
			this.errorCode = errorCode;
		}
	}

	public bool ShouldSerializeErrorCode()
	{
		return __pbn__errorCode.HasValue;
	}

	public void ResetErrorCode()
	{
		__pbn__errorCode = null;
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
		ResetErrorCode();
		ResetMapId();
		ResetAreaId();
		ResetAreaLine();
	}
}
