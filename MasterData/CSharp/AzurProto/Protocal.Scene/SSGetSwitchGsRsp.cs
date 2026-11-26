using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Scene;

[ProtoContract]
public class SSGetSwitchGsRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private string __pbn__gsId;

	private uint? __pbn__lineId;

	private uint? __pbn__mapId;

	private uint? __pbn__areaId;

	private uint? __pbn__areaLine;

	private uint? __pbn__err;

	private string __pbn__worldUidStr;

	[ProtoMember(1, Name = "gs_id")]
	[DefaultValue("")]
	public string gsId
	{
		get
		{
			return __pbn__gsId ?? "";
		}
		set
		{
			__pbn__gsId = value;
		}
	}

	[ProtoMember(2, Name = "line_id")]
	public uint lineId
	{
		get
		{
			return __pbn__lineId.GetValueOrDefault();
		}
		set
		{
			__pbn__lineId = value;
		}
	}

	[ProtoMember(3, Name = "map_id")]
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

	[ProtoMember(6, Name = "area_id")]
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

	[ProtoMember(4, Name = "err")]
	public uint err
	{
		get
		{
			return __pbn__err.GetValueOrDefault();
		}
		set
		{
			__pbn__err = value;
		}
	}

	[ProtoMember(7, Name = "world_uid_str")]
	[DefaultValue("")]
	public string worldUidStr
	{
		get
		{
			return __pbn__worldUidStr ?? "";
		}
		set
		{
			__pbn__worldUidStr = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGsId(string gsId)
	{
		if (!ProtoPoolBase.CheckDefault(gsId))
		{
			this.gsId = gsId;
		}
	}

	public bool ShouldSerializeGsId()
	{
		return __pbn__gsId != null;
	}

	public void ResetGsId()
	{
		__pbn__gsId = null;
	}

	public void SetLineId(uint lineId)
	{
		if (!ProtoPoolBase.CheckDefault(lineId))
		{
			this.lineId = lineId;
		}
	}

	public bool ShouldSerializeLineId()
	{
		return __pbn__lineId.HasValue;
	}

	public void ResetLineId()
	{
		__pbn__lineId = null;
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

	public void SetErr(uint err)
	{
		if (!ProtoPoolBase.CheckDefault(err))
		{
			this.err = err;
		}
	}

	public bool ShouldSerializeErr()
	{
		return __pbn__err.HasValue;
	}

	public void ResetErr()
	{
		__pbn__err = null;
	}

	public void SetWorldUidStr(string worldUidStr)
	{
		if (!ProtoPoolBase.CheckDefault(worldUidStr))
		{
			this.worldUidStr = worldUidStr;
		}
	}

	public bool ShouldSerializeWorldUidStr()
	{
		return __pbn__worldUidStr != null;
	}

	public void ResetWorldUidStr()
	{
		__pbn__worldUidStr = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGsId();
		ResetLineId();
		ResetMapId();
		ResetAreaId();
		ResetAreaLine();
		ResetErr();
		ResetWorldUidStr();
	}
}
