using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class WorldMapArea : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__mapId;

	private ulong? __pbn__specialRefreshTime;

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

	[ProtoMember(2, Name = "area_ids")]
	public uint[] areaIds { get; set; }

	[ProtoMember(3, Name = "pet_group_ids")]
	public uint[] petGroupIds { get; set; }

	[ProtoMember(4, Name = "special_refresh_time")]
	public ulong specialRefreshTime
	{
		get
		{
			return __pbn__specialRefreshTime.GetValueOrDefault();
		}
		set
		{
			__pbn__specialRefreshTime = value;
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

	public void SetSpecialRefreshTime(ulong specialRefreshTime)
	{
		if (!ProtoPoolBase.CheckDefault(specialRefreshTime))
		{
			this.specialRefreshTime = specialRefreshTime;
		}
	}

	public bool ShouldSerializeSpecialRefreshTime()
	{
		return __pbn__specialRefreshTime.HasValue;
	}

	public void ResetSpecialRefreshTime()
	{
		__pbn__specialRefreshTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMapId();
		areaIds = null;
		petGroupIds = null;
		ResetSpecialRefreshTime();
	}
}
