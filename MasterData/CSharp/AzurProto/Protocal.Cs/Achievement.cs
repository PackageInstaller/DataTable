using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class Achievement : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private uint? __pbn__achievementId;

	private bool? __pbn__isReward;

	private ulong? __pbn__finishTime;

	[ProtoMember(1, Name = "id")]
	public uint id
	{
		get
		{
			return __pbn__id.GetValueOrDefault();
		}
		set
		{
			__pbn__id = value;
		}
	}

	[ProtoMember(2, Name = "achievement_id")]
	public uint achievementId
	{
		get
		{
			return __pbn__achievementId.GetValueOrDefault();
		}
		set
		{
			__pbn__achievementId = value;
		}
	}

	[ProtoMember(3, Name = "count")]
	public uint[] counts { get; set; }

	[ProtoMember(4, Name = "is_reward")]
	public bool isReward
	{
		get
		{
			return __pbn__isReward == true;
		}
		set
		{
			__pbn__isReward = value;
		}
	}

	[ProtoMember(5, Name = "finish_time")]
	public ulong finishTime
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

	[ProtoMember(6, Name = "sub_ach_id")]
	public uint[] subAchIds { get; set; }

	[ProtoMember(7, Name = "sub_ach_fini_time")]
	public ulong[] subAchFiniTimes { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetId(uint id)
	{
		if (!ProtoPoolBase.CheckDefault(id))
		{
			this.id = id;
		}
	}

	public bool ShouldSerializeId()
	{
		return __pbn__id.HasValue;
	}

	public void ResetId()
	{
		__pbn__id = null;
	}

	public void SetAchievementId(uint achievementId)
	{
		if (!ProtoPoolBase.CheckDefault(achievementId))
		{
			this.achievementId = achievementId;
		}
	}

	public bool ShouldSerializeAchievementId()
	{
		return __pbn__achievementId.HasValue;
	}

	public void ResetAchievementId()
	{
		__pbn__achievementId = null;
	}

	public void SetIsReward(bool isReward)
	{
		if (!ProtoPoolBase.CheckDefault(isReward))
		{
			this.isReward = isReward;
		}
	}

	public bool ShouldSerializeIsReward()
	{
		return __pbn__isReward.HasValue;
	}

	public void ResetIsReward()
	{
		__pbn__isReward = null;
	}

	public void SetFinishTime(ulong finishTime)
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetAchievementId();
		counts = null;
		ResetIsReward();
		ResetFinishTime();
		subAchIds = null;
		subAchFiniTimes = null;
	}
}
