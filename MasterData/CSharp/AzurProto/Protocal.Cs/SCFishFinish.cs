using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCFishFinish : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__fishId;

	private uint? __pbn__fishWeight;

	private uint? __pbn__fishStatus;

	private uint? __pbn__eventId;

	[ProtoMember(1, Name = "fish_id")]
	public uint fishId
	{
		get
		{
			return __pbn__fishId.GetValueOrDefault();
		}
		set
		{
			__pbn__fishId = value;
		}
	}

	[ProtoMember(2, Name = "fish_weight")]
	public uint fishWeight
	{
		get
		{
			return __pbn__fishWeight.GetValueOrDefault();
		}
		set
		{
			__pbn__fishWeight = value;
		}
	}

	[ProtoMember(3, Name = "fish_status")]
	public uint fishStatus
	{
		get
		{
			return __pbn__fishStatus.GetValueOrDefault();
		}
		set
		{
			__pbn__fishStatus = value;
		}
	}

	[ProtoMember(4, Name = "rewards")]
	public Rewards rewards { get; set; }

	[ProtoMember(5, Name = "event_id")]
	public uint eventId
	{
		get
		{
			return __pbn__eventId.GetValueOrDefault();
		}
		set
		{
			__pbn__eventId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetFishId(uint fishId)
	{
		if (!ProtoPoolBase.CheckDefault(fishId))
		{
			this.fishId = fishId;
		}
	}

	public bool ShouldSerializeFishId()
	{
		return __pbn__fishId.HasValue;
	}

	public void ResetFishId()
	{
		__pbn__fishId = null;
	}

	public void SetFishWeight(uint fishWeight)
	{
		if (!ProtoPoolBase.CheckDefault(fishWeight))
		{
			this.fishWeight = fishWeight;
		}
	}

	public bool ShouldSerializeFishWeight()
	{
		return __pbn__fishWeight.HasValue;
	}

	public void ResetFishWeight()
	{
		__pbn__fishWeight = null;
	}

	public void SetFishStatus(uint fishStatus)
	{
		if (!ProtoPoolBase.CheckDefault(fishStatus))
		{
			this.fishStatus = fishStatus;
		}
	}

	public bool ShouldSerializeFishStatus()
	{
		return __pbn__fishStatus.HasValue;
	}

	public void ResetFishStatus()
	{
		__pbn__fishStatus = null;
	}

	public void SetEventId(uint eventId)
	{
		if (!ProtoPoolBase.CheckDefault(eventId))
		{
			this.eventId = eventId;
		}
	}

	public bool ShouldSerializeEventId()
	{
		return __pbn__eventId.HasValue;
	}

	public void ResetEventId()
	{
		__pbn__eventId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetFishId();
		ResetFishWeight();
		ResetFishStatus();
		if (rewards != null)
		{
			ProtoFactory.Recycle(rewards);
			rewards = null;
		}
		ResetEventId();
	}
}
