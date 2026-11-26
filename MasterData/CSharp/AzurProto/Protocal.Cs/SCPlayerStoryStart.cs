using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCPlayerStoryStart : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__storyId;

	private uint? __pbn__startTime;

	private uint? __pbn__targetId;

	[ProtoMember(1, Name = "story_id")]
	public uint storyId
	{
		get
		{
			return __pbn__storyId.GetValueOrDefault();
		}
		set
		{
			__pbn__storyId = value;
		}
	}

	[ProtoMember(2, Name = "start_time")]
	public uint startTime
	{
		get
		{
			return __pbn__startTime.GetValueOrDefault();
		}
		set
		{
			__pbn__startTime = value;
		}
	}

	[ProtoMember(3, Name = "target_id")]
	public uint targetId
	{
		get
		{
			return __pbn__targetId.GetValueOrDefault();
		}
		set
		{
			__pbn__targetId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetStoryId(uint storyId)
	{
		if (!ProtoPoolBase.CheckDefault(storyId))
		{
			this.storyId = storyId;
		}
	}

	public bool ShouldSerializeStoryId()
	{
		return __pbn__storyId.HasValue;
	}

	public void ResetStoryId()
	{
		__pbn__storyId = null;
	}

	public void SetStartTime(uint startTime)
	{
		if (!ProtoPoolBase.CheckDefault(startTime))
		{
			this.startTime = startTime;
		}
	}

	public bool ShouldSerializeStartTime()
	{
		return __pbn__startTime.HasValue;
	}

	public void ResetStartTime()
	{
		__pbn__startTime = null;
	}

	public void SetTargetId(uint targetId)
	{
		if (!ProtoPoolBase.CheckDefault(targetId))
		{
			this.targetId = targetId;
		}
	}

	public bool ShouldSerializeTargetId()
	{
		return __pbn__targetId.HasValue;
	}

	public void ResetTargetId()
	{
		__pbn__targetId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetStoryId();
		ResetStartTime();
		ResetTargetId();
	}
}
