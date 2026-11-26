using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Scene;

[ProtoContract]
public class GetGSSvrInfoRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__errCode;

	private string __pbn__gsId;

	private uint? __pbn__zoneId;

	private uint? __pbn__mapId;

	private uint? __pbn__creatorId;

	private string __pbn__realSvrId;

	[ProtoMember(1)]
	public uint errCode
	{
		get
		{
			return __pbn__errCode.GetValueOrDefault();
		}
		set
		{
			__pbn__errCode = value;
		}
	}

	[ProtoMember(2)]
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

	[ProtoMember(3)]
	public uint zoneId
	{
		get
		{
			return __pbn__zoneId.GetValueOrDefault();
		}
		set
		{
			__pbn__zoneId = value;
		}
	}

	[ProtoMember(4, Name = "map_id")]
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

	[ProtoMember(5, Name = "creator_id")]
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

	[ProtoMember(8)]
	[DefaultValue("")]
	public string realSvrId
	{
		get
		{
			return __pbn__realSvrId ?? "";
		}
		set
		{
			__pbn__realSvrId = value;
		}
	}

	[ProtoMember(9, Name = "point_info")]
	public PointInfo pointInfo { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetErrCode(uint errCode)
	{
		if (!ProtoPoolBase.CheckDefault(errCode))
		{
			this.errCode = errCode;
		}
	}

	public bool ShouldSerializeErrCode()
	{
		return __pbn__errCode.HasValue;
	}

	public void ResetErrCode()
	{
		__pbn__errCode = null;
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

	public void SetZoneId(uint zoneId)
	{
		if (!ProtoPoolBase.CheckDefault(zoneId))
		{
			this.zoneId = zoneId;
		}
	}

	public bool ShouldSerializeZoneId()
	{
		return __pbn__zoneId.HasValue;
	}

	public void ResetZoneId()
	{
		__pbn__zoneId = null;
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

	public void SetRealSvrId(string realSvrId)
	{
		if (!ProtoPoolBase.CheckDefault(realSvrId))
		{
			this.realSvrId = realSvrId;
		}
	}

	public bool ShouldSerializeRealSvrId()
	{
		return __pbn__realSvrId != null;
	}

	public void ResetRealSvrId()
	{
		__pbn__realSvrId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetErrCode();
		ResetGsId();
		ResetZoneId();
		ResetMapId();
		ResetCreatorId();
		ResetRealSvrId();
		if (pointInfo != null)
		{
			ProtoFactory.Recycle(pointInfo);
			pointInfo = null;
		}
	}
}
