using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class QuestInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__questId;

	private bool? __pbn__isRewarded;

	[ProtoMember(1, Name = "quest_vals")]
	public uint[] questVals { get; set; }

	[ProtoMember(2, Name = "quest_id")]
	public uint questId
	{
		get
		{
			return __pbn__questId.GetValueOrDefault();
		}
		set
		{
			__pbn__questId = value;
		}
	}

	[ProtoMember(3, Name = "is_rewarded")]
	public bool isRewarded
	{
		get
		{
			return __pbn__isRewarded == true;
		}
		set
		{
			__pbn__isRewarded = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetQuestId(uint questId)
	{
		if (!ProtoPoolBase.CheckDefault(questId))
		{
			this.questId = questId;
		}
	}

	public bool ShouldSerializeQuestId()
	{
		return __pbn__questId.HasValue;
	}

	public void ResetQuestId()
	{
		__pbn__questId = null;
	}

	public void SetIsRewarded(bool isRewarded)
	{
		if (!ProtoPoolBase.CheckDefault(isRewarded))
		{
			this.isRewarded = isRewarded;
		}
	}

	public bool ShouldSerializeIsRewarded()
	{
		return __pbn__isRewarded.HasValue;
	}

	public void ResetIsRewarded()
	{
		__pbn__isRewarded = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		questVals = null;
		ResetQuestId();
		ResetIsRewarded();
	}
}
