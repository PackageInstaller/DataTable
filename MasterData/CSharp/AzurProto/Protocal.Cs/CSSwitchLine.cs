using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSSwitchLine : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__lineId;

	private uint? __pbn__mapId;

	private int? __pbn__pointId;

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

	[ProtoMember(3, Name = "point_id")]
	public int pointId
	{
		get
		{
			return __pbn__pointId.GetValueOrDefault();
		}
		set
		{
			__pbn__pointId = value;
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

	public void SetPointId(int pointId)
	{
		if (!ProtoPoolBase.CheckDefault(pointId))
		{
			this.pointId = pointId;
		}
	}

	public bool ShouldSerializePointId()
	{
		return __pbn__pointId.HasValue;
	}

	public void ResetPointId()
	{
		__pbn__pointId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetLineId();
		ResetMapId();
		ResetPointId();
	}
}
