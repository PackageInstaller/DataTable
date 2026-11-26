using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HomeHeroStoryInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__heorId;

	private uint? __pbn__storyId;

	[ProtoMember(1, Name = "heor_id")]
	public uint heorId
	{
		get
		{
			return __pbn__heorId.GetValueOrDefault();
		}
		set
		{
			__pbn__heorId = value;
		}
	}

	[ProtoMember(2, Name = "story_id")]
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetHeorId(uint heorId)
	{
		if (!ProtoPoolBase.CheckDefault(heorId))
		{
			this.heorId = heorId;
		}
	}

	public bool ShouldSerializeHeorId()
	{
		return __pbn__heorId.HasValue;
	}

	public void ResetHeorId()
	{
		__pbn__heorId = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetHeorId();
		ResetStoryId();
	}
}
