using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class StaminaBox : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__boxId;

	private uint? __pbn__upCount;

	private uint? __pbn__upTime;

	private uint? __pbn__finishTime;

	private uint? __pbn__boxCount;

	private uint? __pbn__boxCountTime;

	private uint? __pbn__totalPauseTime;

	private uint? __pbn__mapId;

	private uint? __pbn__stageType;

	private uint? __pbn__stageId;

	[ProtoMember(1, Name = "box_id")]
	public uint boxId
	{
		get
		{
			return __pbn__boxId.GetValueOrDefault();
		}
		set
		{
			__pbn__boxId = value;
		}
	}

	[ProtoMember(2, Name = "up_count")]
	public uint upCount
	{
		get
		{
			return __pbn__upCount.GetValueOrDefault();
		}
		set
		{
			__pbn__upCount = value;
		}
	}

	[ProtoMember(3, Name = "up_time")]
	public uint upTime
	{
		get
		{
			return __pbn__upTime.GetValueOrDefault();
		}
		set
		{
			__pbn__upTime = value;
		}
	}

	[ProtoMember(4, Name = "finish_time")]
	public uint finishTime
	{
		get
		{
			return __pbn__finishTime.GetValueOrDefault();
		}
		set
		{
			__pbn__finishTime = value;
		}
	}

	[ProtoMember(5, Name = "box_count")]
	public uint boxCount
	{
		get
		{
			return __pbn__boxCount.GetValueOrDefault();
		}
		set
		{
			__pbn__boxCount = value;
		}
	}

	[ProtoMember(7, Name = "box_count_time")]
	public uint boxCountTime
	{
		get
		{
			return __pbn__boxCountTime.GetValueOrDefault();
		}
		set
		{
			__pbn__boxCountTime = value;
		}
	}

	[ProtoMember(8, Name = "total_pause_time")]
	public uint totalPauseTime
	{
		get
		{
			return __pbn__totalPauseTime.GetValueOrDefault();
		}
		set
		{
			__pbn__totalPauseTime = value;
		}
	}

	[ProtoMember(9, Name = "map_id")]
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

	[ProtoMember(10, Name = "stage_type")]
	public uint stageType
	{
		get
		{
			return __pbn__stageType.GetValueOrDefault();
		}
		set
		{
			__pbn__stageType = value;
		}
	}

	[ProtoMember(11, Name = "stage_id")]
	public uint stageId
	{
		get
		{
			return __pbn__stageId.GetValueOrDefault();
		}
		set
		{
			__pbn__stageId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetBoxId(uint boxId)
	{
		if (!ProtoPoolBase.CheckDefault(boxId))
		{
			this.boxId = boxId;
		}
	}

	public bool ShouldSerializeBoxId()
	{
		return __pbn__boxId.HasValue;
	}

	public void ResetBoxId()
	{
		__pbn__boxId = null;
	}

	public void SetUpCount(uint upCount)
	{
		if (!ProtoPoolBase.CheckDefault(upCount))
		{
			this.upCount = upCount;
		}
	}

	public bool ShouldSerializeUpCount()
	{
		return __pbn__upCount.HasValue;
	}

	public void ResetUpCount()
	{
		__pbn__upCount = null;
	}

	public void SetUpTime(uint upTime)
	{
		if (!ProtoPoolBase.CheckDefault(upTime))
		{
			this.upTime = upTime;
		}
	}

	public bool ShouldSerializeUpTime()
	{
		return __pbn__upTime.HasValue;
	}

	public void ResetUpTime()
	{
		__pbn__upTime = null;
	}

	public void SetFinishTime(uint finishTime)
	{
		if (!ProtoPoolBase.CheckDefault(finishTime))
		{
			this.finishTime = finishTime;
		}
	}

	public bool ShouldSerializeFinishTime()
	{
		return __pbn__finishTime.HasValue;
	}

	public void ResetFinishTime()
	{
		__pbn__finishTime = null;
	}

	public void SetBoxCount(uint boxCount)
	{
		if (!ProtoPoolBase.CheckDefault(boxCount))
		{
			this.boxCount = boxCount;
		}
	}

	public bool ShouldSerializeBoxCount()
	{
		return __pbn__boxCount.HasValue;
	}

	public void ResetBoxCount()
	{
		__pbn__boxCount = null;
	}

	public void SetBoxCountTime(uint boxCountTime)
	{
		if (!ProtoPoolBase.CheckDefault(boxCountTime))
		{
			this.boxCountTime = boxCountTime;
		}
	}

	public bool ShouldSerializeBoxCountTime()
	{
		return __pbn__boxCountTime.HasValue;
	}

	public void ResetBoxCountTime()
	{
		__pbn__boxCountTime = null;
	}

	public void SetTotalPauseTime(uint totalPauseTime)
	{
		if (!ProtoPoolBase.CheckDefault(totalPauseTime))
		{
			this.totalPauseTime = totalPauseTime;
		}
	}

	public bool ShouldSerializeTotalPauseTime()
	{
		return __pbn__totalPauseTime.HasValue;
	}

	public void ResetTotalPauseTime()
	{
		__pbn__totalPauseTime = null;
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

	public void SetStageType(uint stageType)
	{
		if (!ProtoPoolBase.CheckDefault(stageType))
		{
			this.stageType = stageType;
		}
	}

	public bool ShouldSerializeStageType()
	{
		return __pbn__stageType.HasValue;
	}

	public void ResetStageType()
	{
		__pbn__stageType = null;
	}

	public void SetStageId(uint stageId)
	{
		if (!ProtoPoolBase.CheckDefault(stageId))
		{
			this.stageId = stageId;
		}
	}

	public bool ShouldSerializeStageId()
	{
		return __pbn__stageId.HasValue;
	}

	public void ResetStageId()
	{
		__pbn__stageId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBoxId();
		ResetUpCount();
		ResetUpTime();
		ResetFinishTime();
		ResetBoxCount();
		ResetBoxCountTime();
		ResetTotalPauseTime();
		ResetMapId();
		ResetStageType();
		ResetStageId();
	}
}
