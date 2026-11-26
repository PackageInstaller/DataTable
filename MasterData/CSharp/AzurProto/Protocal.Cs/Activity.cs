using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class Activity : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private uint? __pbn__time;

	private uint? __pbn__quickUnlockStatus;

	private uint? __pbn__eventClosedStatus;

	private uint? __pbn__appShareRewardFetched;

	private uint? __pbn__statusFlags;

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

	[ProtoMember(2, Name = "time")]
	public uint time
	{
		get
		{
			return __pbn__time.GetValueOrDefault();
		}
		set
		{
			__pbn__time = value;
		}
	}

	[ProtoMember(3, Name = "data")]
	public ActivityData data { get; set; }

	[ProtoMember(4, Name = "rewards")]
	public List<ActivityReward> rewards { get; } = new List<ActivityReward>();

	[ProtoMember(5, Name = "quick_unlock_status")]
	public uint quickUnlockStatus
	{
		get
		{
			return __pbn__quickUnlockStatus.GetValueOrDefault();
		}
		set
		{
			__pbn__quickUnlockStatus = value;
		}
	}

	[ProtoMember(6, Name = "event_closed_status")]
	public uint eventClosedStatus
	{
		get
		{
			return __pbn__eventClosedStatus.GetValueOrDefault();
		}
		set
		{
			__pbn__eventClosedStatus = value;
		}
	}

	[ProtoMember(7, Name = "app_share_reward_fetched")]
	public uint appShareRewardFetched
	{
		get
		{
			return __pbn__appShareRewardFetched.GetValueOrDefault();
		}
		set
		{
			__pbn__appShareRewardFetched = value;
		}
	}

	[ProtoMember(8, Name = "status_flags")]
	public uint statusFlags
	{
		get
		{
			return __pbn__statusFlags.GetValueOrDefault();
		}
		set
		{
			__pbn__statusFlags = value;
		}
	}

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

	public void SetTime(uint time)
	{
		if (!ProtoPoolBase.CheckDefault(time))
		{
			this.time = time;
		}
	}

	public bool ShouldSerializeTime()
	{
		return __pbn__time.HasValue;
	}

	public void ResetTime()
	{
		__pbn__time = null;
	}

	public void SetQuickUnlockStatus(uint quickUnlockStatus)
	{
		if (!ProtoPoolBase.CheckDefault(quickUnlockStatus))
		{
			this.quickUnlockStatus = quickUnlockStatus;
		}
	}

	public bool ShouldSerializeQuickUnlockStatus()
	{
		return __pbn__quickUnlockStatus.HasValue;
	}

	public void ResetQuickUnlockStatus()
	{
		__pbn__quickUnlockStatus = null;
	}

	public void SetEventClosedStatus(uint eventClosedStatus)
	{
		if (!ProtoPoolBase.CheckDefault(eventClosedStatus))
		{
			this.eventClosedStatus = eventClosedStatus;
		}
	}

	public bool ShouldSerializeEventClosedStatus()
	{
		return __pbn__eventClosedStatus.HasValue;
	}

	public void ResetEventClosedStatus()
	{
		__pbn__eventClosedStatus = null;
	}

	public void SetAppShareRewardFetched(uint appShareRewardFetched)
	{
		if (!ProtoPoolBase.CheckDefault(appShareRewardFetched))
		{
			this.appShareRewardFetched = appShareRewardFetched;
		}
	}

	public bool ShouldSerializeAppShareRewardFetched()
	{
		return __pbn__appShareRewardFetched.HasValue;
	}

	public void ResetAppShareRewardFetched()
	{
		__pbn__appShareRewardFetched = null;
	}

	public void SetStatusFlags(uint statusFlags)
	{
		if (!ProtoPoolBase.CheckDefault(statusFlags))
		{
			this.statusFlags = statusFlags;
		}
	}

	public bool ShouldSerializeStatusFlags()
	{
		return __pbn__statusFlags.HasValue;
	}

	public void ResetStatusFlags()
	{
		__pbn__statusFlags = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetTime();
		if (data != null)
		{
			ProtoFactory.Recycle(data);
			data = null;
		}
		foreach (ActivityReward reward in rewards)
		{
			if (reward != null)
			{
				ProtoFactory.Recycle(reward);
			}
		}
		rewards.Clear();
		ResetQuickUnlockStatus();
		ResetEventClosedStatus();
		ResetAppShareRewardFetched();
		ResetStatusFlags();
	}
}
