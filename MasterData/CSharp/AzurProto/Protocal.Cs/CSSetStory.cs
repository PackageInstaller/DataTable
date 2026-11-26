using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSSetStory : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__storyId;

	private bool? __pbn__isSkip;

	private uint? __pbn__storyType;

	private uint? __pbn__param;

	private uint? __pbn__tag;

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

	[ProtoMember(2, Name = "is_skip")]
	public bool isSkip
	{
		get
		{
			return __pbn__isSkip == true;
		}
		set
		{
			__pbn__isSkip = value;
		}
	}

	[ProtoMember(3, Name = "story_type")]
	public uint storyType
	{
		get
		{
			return __pbn__storyType.GetValueOrDefault();
		}
		set
		{
			__pbn__storyType = value;
		}
	}

	[ProtoMember(4, Name = "param")]
	public uint param
	{
		get
		{
			return __pbn__param.GetValueOrDefault();
		}
		set
		{
			__pbn__param = value;
		}
	}

	[ProtoMember(5, Name = "tag")]
	public uint tag
	{
		get
		{
			return __pbn__tag.GetValueOrDefault();
		}
		set
		{
			__pbn__tag = value;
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

	public void SetIsSkip(bool isSkip)
	{
		if (!ProtoPoolBase.CheckDefault(isSkip))
		{
			this.isSkip = isSkip;
		}
	}

	public bool ShouldSerializeIsSkip()
	{
		return __pbn__isSkip.HasValue;
	}

	public void ResetIsSkip()
	{
		__pbn__isSkip = null;
	}

	public void SetStoryType(uint storyType)
	{
		if (!ProtoPoolBase.CheckDefault(storyType))
		{
			this.storyType = storyType;
		}
	}

	public bool ShouldSerializeStoryType()
	{
		return __pbn__storyType.HasValue;
	}

	public void ResetStoryType()
	{
		__pbn__storyType = null;
	}

	public void SetParam(uint param)
	{
		if (!ProtoPoolBase.CheckDefault(param))
		{
			this.param = param;
		}
	}

	public bool ShouldSerializeParam()
	{
		return __pbn__param.HasValue;
	}

	public void ResetParam()
	{
		__pbn__param = null;
	}

	public void SetTag(uint tag)
	{
		if (!ProtoPoolBase.CheckDefault(tag))
		{
			this.tag = tag;
		}
	}

	public bool ShouldSerializeTag()
	{
		return __pbn__tag.HasValue;
	}

	public void ResetTag()
	{
		__pbn__tag = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetStoryId();
		ResetIsSkip();
		ResetStoryType();
		ResetParam();
		ResetTag();
	}
}
