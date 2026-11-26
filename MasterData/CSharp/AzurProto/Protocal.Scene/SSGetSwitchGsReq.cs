using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Scene;

[ProtoContract]
public class SSGetSwitchGsReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__lineId;

	private uint? __pbn__mapId;

	private string __pbn__fromGs;

	private uint? __pbn__type;

	private uint? __pbn__dungeonId;

	private uint? __pbn__ownerPlayerId;

	private bool? __pbn__create;

	private uint? __pbn__areaId;

	private uint? __pbn__areaLine;

	private bool? __pbn__areaLineExplicit;

	[ProtoMember(1, Name = "line_id")]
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

	[ProtoMember(3, Name = "from_gs")]
	[DefaultValue("")]
	public string fromGs
	{
		get
		{
			return __pbn__fromGs ?? "";
		}
		set
		{
			__pbn__fromGs = value;
		}
	}

	[ProtoMember(4, Name = "type")]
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

	[ProtoMember(5, Name = "dungeon_id")]
	public uint dungeonId
	{
		get
		{
			return __pbn__dungeonId.GetValueOrDefault();
		}
		set
		{
			__pbn__dungeonId = value;
		}
	}

	[ProtoMember(6, Name = "owner_player_id")]
	public uint ownerPlayerId
	{
		get
		{
			return __pbn__ownerPlayerId.GetValueOrDefault();
		}
		set
		{
			__pbn__ownerPlayerId = value;
		}
	}

	[ProtoMember(7, Name = "map_param")]
	public InitMapParam mapParam { get; set; }

	[ProtoMember(8, Name = "create")]
	public bool create
	{
		get
		{
			return __pbn__create == true;
		}
		set
		{
			__pbn__create = value;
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

	[ProtoMember(11, Name = "area_line_explicit")]
	public bool areaLineExplicit
	{
		get
		{
			return __pbn__areaLineExplicit == true;
		}
		set
		{
			__pbn__areaLineExplicit = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetFromGs(string fromGs)
	{
		if (!ProtoPoolBase.CheckDefault(fromGs))
		{
			this.fromGs = fromGs;
		}
	}

	public bool ShouldSerializeFromGs()
	{
		return __pbn__fromGs != null;
	}

	public void ResetFromGs()
	{
		__pbn__fromGs = null;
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

	public void SetDungeonId(uint dungeonId)
	{
		if (!ProtoPoolBase.CheckDefault(dungeonId))
		{
			this.dungeonId = dungeonId;
		}
	}

	public bool ShouldSerializeDungeonId()
	{
		return __pbn__dungeonId.HasValue;
	}

	public void ResetDungeonId()
	{
		__pbn__dungeonId = null;
	}

	public void SetOwnerPlayerId(uint ownerPlayerId)
	{
		if (!ProtoPoolBase.CheckDefault(ownerPlayerId))
		{
			this.ownerPlayerId = ownerPlayerId;
		}
	}

	public bool ShouldSerializeOwnerPlayerId()
	{
		return __pbn__ownerPlayerId.HasValue;
	}

	public void ResetOwnerPlayerId()
	{
		__pbn__ownerPlayerId = null;
	}

	public void SetCreate(bool create)
	{
		if (!ProtoPoolBase.CheckDefault(create))
		{
			this.create = create;
		}
	}

	public bool ShouldSerializeCreate()
	{
		return __pbn__create.HasValue;
	}

	public void ResetCreate()
	{
		__pbn__create = null;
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

	public void SetAreaLineExplicit(bool areaLineExplicit)
	{
		if (!ProtoPoolBase.CheckDefault(areaLineExplicit))
		{
			this.areaLineExplicit = areaLineExplicit;
		}
	}

	public bool ShouldSerializeAreaLineExplicit()
	{
		return __pbn__areaLineExplicit.HasValue;
	}

	public void ResetAreaLineExplicit()
	{
		__pbn__areaLineExplicit = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetLineId();
		ResetMapId();
		ResetFromGs();
		ResetType();
		ResetDungeonId();
		ResetOwnerPlayerId();
		if (mapParam != null)
		{
			ProtoFactory.Recycle(mapParam);
			mapParam = null;
		}
		ResetCreate();
		ResetAreaId();
		ResetAreaLine();
		ResetAreaLineExplicit();
	}
}
