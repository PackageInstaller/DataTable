using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Scene;

[ProtoContract]
public class SSCreatePubMapReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__lineId;

	private uint? __pbn__mapId;

	private string __pbn__fromGate;

	private uint? __pbn__dungeonId;

	private uint? __pbn__ownerPlayerId;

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

	[ProtoMember(3, Name = "from_gate")]
	[DefaultValue("")]
	public string fromGate
	{
		get
		{
			return __pbn__fromGate ?? "";
		}
		set
		{
			__pbn__fromGate = value;
		}
	}

	[ProtoMember(4, Name = "dungeon_id")]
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

	[ProtoMember(5, Name = "owner_player_id")]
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

	[ProtoMember(6, Name = "map_param")]
	public InitMapParam mapParam { get; set; }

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

	public void SetFromGate(string fromGate)
	{
		if (!ProtoPoolBase.CheckDefault(fromGate))
		{
			this.fromGate = fromGate;
		}
	}

	public bool ShouldSerializeFromGate()
	{
		return __pbn__fromGate != null;
	}

	public void ResetFromGate()
	{
		__pbn__fromGate = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetLineId();
		ResetMapId();
		ResetFromGate();
		ResetDungeonId();
		ResetOwnerPlayerId();
		if (mapParam != null)
		{
			ProtoFactory.Recycle(mapParam);
			mapParam = null;
		}
	}
}
