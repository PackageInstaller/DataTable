using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RepeatEventFirstPassReward : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__eventId;

	private uint? __pbn__levelId;

	[ProtoMember(1, Name = "event_id")]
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

	[ProtoMember(2, Name = "level_id")]
	public uint levelId
	{
		get
		{
			return __pbn__levelId.GetValueOrDefault();
		}
		set
		{
			__pbn__levelId = value;
		}
	}

	[ProtoMember(3, Name = "rewards")]
	public Rewards rewards { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetLevelId(uint levelId)
	{
		if (!ProtoPoolBase.CheckDefault(levelId))
		{
			this.levelId = levelId;
		}
	}

	public bool ShouldSerializeLevelId()
	{
		return __pbn__levelId.HasValue;
	}

	public void ResetLevelId()
	{
		__pbn__levelId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetEventId();
		ResetLevelId();
		if (rewards != null)
		{
			ProtoFactory.Recycle(rewards);
			rewards = null;
		}
	}
}
