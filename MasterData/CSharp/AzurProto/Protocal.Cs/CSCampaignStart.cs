using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSCampaignStart : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__groupId;

	private uint? __pbn__difficulty;

	[ProtoMember(1, Name = "group_id")]
	public uint groupId
	{
		get
		{
			return __pbn__groupId.GetValueOrDefault();
		}
		set
		{
			__pbn__groupId = value;
		}
	}

	[ProtoMember(2, Name = "difficulty")]
	public uint difficulty
	{
		get
		{
			return __pbn__difficulty.GetValueOrDefault();
		}
		set
		{
			__pbn__difficulty = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGroupId(uint groupId)
	{
		if (!ProtoPoolBase.CheckDefault(groupId))
		{
			this.groupId = groupId;
		}
	}

	public bool ShouldSerializeGroupId()
	{
		return __pbn__groupId.HasValue;
	}

	public void ResetGroupId()
	{
		__pbn__groupId = null;
	}

	public void SetDifficulty(uint difficulty)
	{
		if (!ProtoPoolBase.CheckDefault(difficulty))
		{
			this.difficulty = difficulty;
		}
	}

	public bool ShouldSerializeDifficulty()
	{
		return __pbn__difficulty.HasValue;
	}

	public void ResetDifficulty()
	{
		__pbn__difficulty = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGroupId();
		ResetDifficulty();
	}
}
