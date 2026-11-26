using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MapMarkInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__guid;

	private uint? __pbn__mapId;

	private uint? __pbn__markId;

	private string __pbn__pos;

	private string __pbn__notes;

	private int? __pbn__posX;

	private int? __pbn__posY;

	private uint? __pbn__state;

	private int? __pbn__posZ;

	private uint? __pbn__areaId;

	private bool? __pbn__isSetPosY;

	[ProtoMember(1, Name = "guid")]
	public uint guid
	{
		get
		{
			return __pbn__guid.GetValueOrDefault();
		}
		set
		{
			__pbn__guid = value;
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

	[ProtoMember(3, Name = "mark_id")]
	public uint markId
	{
		get
		{
			return __pbn__markId.GetValueOrDefault();
		}
		set
		{
			__pbn__markId = value;
		}
	}

	[ProtoMember(4, Name = "pos")]
	[DefaultValue("")]
	public string pos
	{
		get
		{
			return __pbn__pos ?? "";
		}
		set
		{
			__pbn__pos = value;
		}
	}

	[ProtoMember(5, Name = "notes")]
	[DefaultValue("")]
	public string notes
	{
		get
		{
			return __pbn__notes ?? "";
		}
		set
		{
			__pbn__notes = value;
		}
	}

	[ProtoMember(6, Name = "pos_x")]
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

	[ProtoMember(7, Name = "pos_y")]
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

	[ProtoMember(8, Name = "state")]
	public uint state
	{
		get
		{
			return __pbn__state.GetValueOrDefault();
		}
		set
		{
			__pbn__state = value;
		}
	}

	[ProtoMember(9, Name = "pos_z")]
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

	[ProtoMember(10, Name = "area_id")]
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

	[ProtoMember(11, Name = "is_set_pos_y")]
	public bool isSetPosY
	{
		get
		{
			return __pbn__isSetPosY == true;
		}
		set
		{
			__pbn__isSetPosY = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGuid(uint guid)
	{
		if (!ProtoPoolBase.CheckDefault(guid))
		{
			this.guid = guid;
		}
	}

	public bool ShouldSerializeGuid()
	{
		return __pbn__guid.HasValue;
	}

	public void ResetGuid()
	{
		__pbn__guid = null;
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

	public void SetMarkId(uint markId)
	{
		if (!ProtoPoolBase.CheckDefault(markId))
		{
			this.markId = markId;
		}
	}

	public bool ShouldSerializeMarkId()
	{
		return __pbn__markId.HasValue;
	}

	public void ResetMarkId()
	{
		__pbn__markId = null;
	}

	public void SetPos(string pos)
	{
		if (!ProtoPoolBase.CheckDefault(pos))
		{
			this.pos = pos;
		}
	}

	public bool ShouldSerializePos()
	{
		return __pbn__pos != null;
	}

	public void ResetPos()
	{
		__pbn__pos = null;
	}

	public void SetNotes(string notes)
	{
		if (!ProtoPoolBase.CheckDefault(notes))
		{
			this.notes = notes;
		}
	}

	public bool ShouldSerializeNotes()
	{
		return __pbn__notes != null;
	}

	public void ResetNotes()
	{
		__pbn__notes = null;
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

	public void SetState(uint state)
	{
		if (!ProtoPoolBase.CheckDefault(state))
		{
			this.state = state;
		}
	}

	public bool ShouldSerializeState()
	{
		return __pbn__state.HasValue;
	}

	public void ResetState()
	{
		__pbn__state = null;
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

	public void SetIsSetPosY(bool isSetPosY)
	{
		if (!ProtoPoolBase.CheckDefault(isSetPosY))
		{
			this.isSetPosY = isSetPosY;
		}
	}

	public bool ShouldSerializeIsSetPosY()
	{
		return __pbn__isSetPosY.HasValue;
	}

	public void ResetIsSetPosY()
	{
		__pbn__isSetPosY = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		ResetMapId();
		ResetMarkId();
		ResetPos();
		ResetNotes();
		ResetPosX();
		ResetPosY();
		ResetState();
		ResetPosZ();
		ResetAreaId();
		ResetIsSetPosY();
	}
}
