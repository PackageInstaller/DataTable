using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SpecialRefreshTime : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__mapId;

	private uint? __pbn__nextRefreshTime;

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

	[ProtoMember(2, Name = "next_refresh_time")]
	public uint nextRefreshTime
	{
		get
		{
			return __pbn__nextRefreshTime.GetValueOrDefault();
		}
		set
		{
			__pbn__nextRefreshTime = value;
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

	public void SetNextRefreshTime(uint nextRefreshTime)
	{
		if (!ProtoPoolBase.CheckDefault(nextRefreshTime))
		{
			this.nextRefreshTime = nextRefreshTime;
		}
	}

	public bool ShouldSerializeNextRefreshTime()
	{
		return __pbn__nextRefreshTime.HasValue;
	}

	public void ResetNextRefreshTime()
	{
		__pbn__nextRefreshTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMapId();
		ResetNextRefreshTime();
	}
}
