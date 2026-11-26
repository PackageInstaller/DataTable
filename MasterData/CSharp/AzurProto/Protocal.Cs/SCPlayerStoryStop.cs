using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCPlayerStoryStop : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__storyId;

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

	[ProtoMember(2, Name = "stop_ops")]
	public uint[] stopOps { get; set; }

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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetStoryId();
		stopOps = null;
	}
}
