using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class DungeonUnlock : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private int? __pbn__campaignType;

	private uint? __pbn__dungeonSystemId;

	private bool? __pbn__unlock;

	[ProtoMember(1, Name = "campaign_type")]
	public int campaignType
	{
		get
		{
			return __pbn__campaignType.GetValueOrDefault();
		}
		set
		{
			__pbn__campaignType = value;
		}
	}

	[ProtoMember(2, Name = "dungeon_system_id")]
	public uint dungeonSystemId
	{
		get
		{
			return __pbn__dungeonSystemId.GetValueOrDefault();
		}
		set
		{
			__pbn__dungeonSystemId = value;
		}
	}

	[ProtoMember(3, Name = "unlock")]
	public bool unlock
	{
		get
		{
			return __pbn__unlock == true;
		}
		set
		{
			__pbn__unlock = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCampaignType(int campaignType)
	{
		if (!ProtoPoolBase.CheckDefault(campaignType))
		{
			this.campaignType = campaignType;
		}
	}

	public bool ShouldSerializeCampaignType()
	{
		return __pbn__campaignType.HasValue;
	}

	public void ResetCampaignType()
	{
		__pbn__campaignType = null;
	}

	public void SetDungeonSystemId(uint dungeonSystemId)
	{
		if (!ProtoPoolBase.CheckDefault(dungeonSystemId))
		{
			this.dungeonSystemId = dungeonSystemId;
		}
	}

	public bool ShouldSerializeDungeonSystemId()
	{
		return __pbn__dungeonSystemId.HasValue;
	}

	public void ResetDungeonSystemId()
	{
		__pbn__dungeonSystemId = null;
	}

	public void SetUnlock(bool unlock)
	{
		if (!ProtoPoolBase.CheckDefault(unlock))
		{
			this.unlock = unlock;
		}
	}

	public bool ShouldSerializeUnlock()
	{
		return __pbn__unlock.HasValue;
	}

	public void ResetUnlock()
	{
		__pbn__unlock = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCampaignType();
		ResetDungeonSystemId();
		ResetUnlock();
	}
}
