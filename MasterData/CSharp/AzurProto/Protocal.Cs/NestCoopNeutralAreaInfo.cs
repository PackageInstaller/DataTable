using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class NestCoopNeutralAreaInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__areaId;

	private uint? __pbn__blueProgress;

	private uint? __pbn__camp;

	private uint? __pbn__occupyCamp;

	private ulong? __pbn__updateTime;

	[ProtoMember(1, Name = "area_id")]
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

	[ProtoMember(2, Name = "blue_progress")]
	public uint blueProgress
	{
		get
		{
			return __pbn__blueProgress.GetValueOrDefault();
		}
		set
		{
			__pbn__blueProgress = value;
		}
	}

	[ProtoMember(3, Name = "camp")]
	public uint camp
	{
		get
		{
			return __pbn__camp.GetValueOrDefault();
		}
		set
		{
			__pbn__camp = value;
		}
	}

	[ProtoMember(5, Name = "occupy_camp")]
	public uint occupyCamp
	{
		get
		{
			return __pbn__occupyCamp.GetValueOrDefault();
		}
		set
		{
			__pbn__occupyCamp = value;
		}
	}

	[ProtoMember(4, Name = "update_time")]
	public ulong updateTime
	{
		get
		{
			return __pbn__updateTime.GetValueOrDefault();
		}
		set
		{
			__pbn__updateTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetBlueProgress(uint blueProgress)
	{
		if (!ProtoPoolBase.CheckDefault(blueProgress))
		{
			this.blueProgress = blueProgress;
		}
	}

	public bool ShouldSerializeBlueProgress()
	{
		return __pbn__blueProgress.HasValue;
	}

	public void ResetBlueProgress()
	{
		__pbn__blueProgress = null;
	}

	public void SetCamp(uint camp)
	{
		if (!ProtoPoolBase.CheckDefault(camp))
		{
			this.camp = camp;
		}
	}

	public bool ShouldSerializeCamp()
	{
		return __pbn__camp.HasValue;
	}

	public void ResetCamp()
	{
		__pbn__camp = null;
	}

	public void SetOccupyCamp(uint occupyCamp)
	{
		if (!ProtoPoolBase.CheckDefault(occupyCamp))
		{
			this.occupyCamp = occupyCamp;
		}
	}

	public bool ShouldSerializeOccupyCamp()
	{
		return __pbn__occupyCamp.HasValue;
	}

	public void ResetOccupyCamp()
	{
		__pbn__occupyCamp = null;
	}

	public void SetUpdateTime(ulong updateTime)
	{
		if (!ProtoPoolBase.CheckDefault(updateTime))
		{
			this.updateTime = updateTime;
		}
	}

	public bool ShouldSerializeUpdateTime()
	{
		return __pbn__updateTime.HasValue;
	}

	public void ResetUpdateTime()
	{
		__pbn__updateTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetAreaId();
		ResetBlueProgress();
		ResetCamp();
		ResetOccupyCamp();
		ResetUpdateTime();
	}
}
