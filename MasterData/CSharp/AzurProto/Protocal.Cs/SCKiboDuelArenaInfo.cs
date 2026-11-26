using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCKiboDuelArenaInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private KiboDuelArenaStatus? __pbn__status;

	private ulong? __pbn__statusEndtime;

	private ulong? __pbn__statusElapsedTime;

	private bool? __pbn__isCompetition;

	private bool? __pbn__inSpeedStage;

	private KiboDuelArenaPvpEnterType? __pbn__enterType;

	private bool? __pbn__costChange;

	[ProtoMember(1, Name = "status")]
	[DefaultValue(KiboDuelArenaStatus.KiboDuelArenaStatusNone)]
	public KiboDuelArenaStatus status
	{
		get
		{
			return __pbn__status.GetValueOrDefault();
		}
		set
		{
			__pbn__status = value;
		}
	}

	[ProtoMember(2, Name = "status_endtime")]
	public ulong statusEndtime
	{
		get
		{
			return __pbn__statusEndtime.GetValueOrDefault();
		}
		set
		{
			__pbn__statusEndtime = value;
		}
	}

	[ProtoMember(3)]
	public List<KiboDuelTrainerInfo> trainerInfos { get; } = new List<KiboDuelTrainerInfo>();

	[ProtoMember(4, Name = "status_elapsed_time")]
	public ulong statusElapsedTime
	{
		get
		{
			return __pbn__statusElapsedTime.GetValueOrDefault();
		}
		set
		{
			__pbn__statusElapsedTime = value;
		}
	}

	[ProtoMember(5, Name = "is_competition")]
	public bool isCompetition
	{
		get
		{
			return __pbn__isCompetition == true;
		}
		set
		{
			__pbn__isCompetition = value;
		}
	}

	[ProtoMember(6, Name = "in_speed_stage")]
	public bool inSpeedStage
	{
		get
		{
			return __pbn__inSpeedStage == true;
		}
		set
		{
			__pbn__inSpeedStage = value;
		}
	}

	[ProtoMember(7, Name = "enter_type")]
	[DefaultValue(KiboDuelArenaPvpEnterType.Normal)]
	public KiboDuelArenaPvpEnterType enterType
	{
		get
		{
			return __pbn__enterType.GetValueOrDefault();
		}
		set
		{
			__pbn__enterType = value;
		}
	}

	[ProtoMember(8, Name = "cost_change")]
	public bool costChange
	{
		get
		{
			return __pbn__costChange == true;
		}
		set
		{
			__pbn__costChange = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetStatus(KiboDuelArenaStatus status)
	{
		if (!ProtoPoolBase.CheckDefault(in status))
		{
			this.status = status;
		}
	}

	public bool ShouldSerializeStatus()
	{
		return __pbn__status.HasValue;
	}

	public void ResetStatus()
	{
		__pbn__status = null;
	}

	public void SetStatusEndtime(ulong statusEndtime)
	{
		if (!ProtoPoolBase.CheckDefault(statusEndtime))
		{
			this.statusEndtime = statusEndtime;
		}
	}

	public bool ShouldSerializeStatusEndtime()
	{
		return __pbn__statusEndtime.HasValue;
	}

	public void ResetStatusEndtime()
	{
		__pbn__statusEndtime = null;
	}

	public void SetStatusElapsedTime(ulong statusElapsedTime)
	{
		if (!ProtoPoolBase.CheckDefault(statusElapsedTime))
		{
			this.statusElapsedTime = statusElapsedTime;
		}
	}

	public bool ShouldSerializeStatusElapsedTime()
	{
		return __pbn__statusElapsedTime.HasValue;
	}

	public void ResetStatusElapsedTime()
	{
		__pbn__statusElapsedTime = null;
	}

	public void SetIsCompetition(bool isCompetition)
	{
		if (!ProtoPoolBase.CheckDefault(isCompetition))
		{
			this.isCompetition = isCompetition;
		}
	}

	public bool ShouldSerializeIsCompetition()
	{
		return __pbn__isCompetition.HasValue;
	}

	public void ResetIsCompetition()
	{
		__pbn__isCompetition = null;
	}

	public void SetInSpeedStage(bool inSpeedStage)
	{
		if (!ProtoPoolBase.CheckDefault(inSpeedStage))
		{
			this.inSpeedStage = inSpeedStage;
		}
	}

	public bool ShouldSerializeInSpeedStage()
	{
		return __pbn__inSpeedStage.HasValue;
	}

	public void ResetInSpeedStage()
	{
		__pbn__inSpeedStage = null;
	}

	public void SetEnterType(KiboDuelArenaPvpEnterType enterType)
	{
		if (!ProtoPoolBase.CheckDefault(in enterType))
		{
			this.enterType = enterType;
		}
	}

	public bool ShouldSerializeEnterType()
	{
		return __pbn__enterType.HasValue;
	}

	public void ResetEnterType()
	{
		__pbn__enterType = null;
	}

	public void SetCostChange(bool costChange)
	{
		if (!ProtoPoolBase.CheckDefault(costChange))
		{
			this.costChange = costChange;
		}
	}

	public bool ShouldSerializeCostChange()
	{
		return __pbn__costChange.HasValue;
	}

	public void ResetCostChange()
	{
		__pbn__costChange = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetStatus();
		ResetStatusEndtime();
		foreach (KiboDuelTrainerInfo trainerInfo in trainerInfos)
		{
			if (trainerInfo != null)
			{
				ProtoFactory.Recycle(trainerInfo);
			}
		}
		trainerInfos.Clear();
		ResetStatusElapsedTime();
		ResetIsCompetition();
		ResetInSpeedStage();
		ResetEnterType();
		ResetCostChange();
	}
}
