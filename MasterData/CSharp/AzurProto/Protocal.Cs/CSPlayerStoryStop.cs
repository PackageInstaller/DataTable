using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSPlayerStoryStop : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__storyId;

	private uint? __pbn__op;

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

	[ProtoMember(2, Name = "op")]
	public uint op
	{
		get
		{
			return __pbn__op.GetValueOrDefault();
		}
		set
		{
			__pbn__op = value;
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

	public void SetOp(uint op)
	{
		if (!ProtoPoolBase.CheckDefault(op))
		{
			this.op = op;
		}
	}

	public bool ShouldSerializeOp()
	{
		return __pbn__op.HasValue;
	}

	public void ResetOp()
	{
		__pbn__op = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetStoryId();
		ResetOp();
	}
}
