using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RogueLikeSelectRewardCache : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__isEventRunning;

	private uint? __pbn__eventEffectId;

	[ProtoMember(1, Name = "add_rewards")]
	public List<CarpDragonRewardCell> addRewards { get; } = new List<CarpDragonRewardCell>();

	[ProtoMember(2, Name = "remove_rewards")]
	public List<CarpDragonRewardCell> removeRewards { get; } = new List<CarpDragonRewardCell>();

	[ProtoMember(3, Name = "is_event_running")]
	public bool isEventRunning
	{
		get
		{
			return __pbn__isEventRunning == true;
		}
		set
		{
			__pbn__isEventRunning = value;
		}
	}

	[ProtoMember(4, Name = "event_effect_id")]
	public uint eventEffectId
	{
		get
		{
			return __pbn__eventEffectId.GetValueOrDefault();
		}
		set
		{
			__pbn__eventEffectId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetIsEventRunning(bool isEventRunning)
	{
		if (!ProtoPoolBase.CheckDefault(isEventRunning))
		{
			this.isEventRunning = isEventRunning;
		}
	}

	public bool ShouldSerializeIsEventRunning()
	{
		return __pbn__isEventRunning.HasValue;
	}

	public void ResetIsEventRunning()
	{
		__pbn__isEventRunning = null;
	}

	public void SetEventEffectId(uint eventEffectId)
	{
		if (!ProtoPoolBase.CheckDefault(eventEffectId))
		{
			this.eventEffectId = eventEffectId;
		}
	}

	public bool ShouldSerializeEventEffectId()
	{
		return __pbn__eventEffectId.HasValue;
	}

	public void ResetEventEffectId()
	{
		__pbn__eventEffectId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (CarpDragonRewardCell addReward in addRewards)
		{
			if (addReward != null)
			{
				ProtoFactory.Recycle(addReward);
			}
		}
		addRewards.Clear();
		foreach (CarpDragonRewardCell removeReward in removeRewards)
		{
			if (removeReward != null)
			{
				ProtoFactory.Recycle(removeReward);
			}
		}
		removeRewards.Clear();
		ResetIsEventRunning();
		ResetEventEffectId();
	}
}
