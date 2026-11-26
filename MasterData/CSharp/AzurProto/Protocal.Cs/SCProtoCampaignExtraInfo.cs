using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCProtoCampaignExtraInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__dungeonId;

	private uint? __pbn__dungeonInstanceId;

	[ProtoMember(1, Name = "dungeon_id")]
	public uint dungeonId
	{
		get
		{
			return __pbn__dungeonId.GetValueOrDefault();
		}
		set
		{
			__pbn__dungeonId = value;
		}
	}

	[ProtoMember(2, Name = "dungeon_instance_id")]
	public uint dungeonInstanceId
	{
		get
		{
			return __pbn__dungeonInstanceId.GetValueOrDefault();
		}
		set
		{
			__pbn__dungeonInstanceId = value;
		}
	}

	[ProtoMember(3, Name = "extra_info")]
	public CampaignExtraInfo extraInfo { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetDungeonId(uint dungeonId)
	{
		if (!ProtoPoolBase.CheckDefault(dungeonId))
		{
			this.dungeonId = dungeonId;
		}
	}

	public bool ShouldSerializeDungeonId()
	{
		return __pbn__dungeonId.HasValue;
	}

	public void ResetDungeonId()
	{
		__pbn__dungeonId = null;
	}

	public void SetDungeonInstanceId(uint dungeonInstanceId)
	{
		if (!ProtoPoolBase.CheckDefault(dungeonInstanceId))
		{
			this.dungeonInstanceId = dungeonInstanceId;
		}
	}

	public bool ShouldSerializeDungeonInstanceId()
	{
		return __pbn__dungeonInstanceId.HasValue;
	}

	public void ResetDungeonInstanceId()
	{
		__pbn__dungeonInstanceId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetDungeonId();
		ResetDungeonInstanceId();
		if (extraInfo != null)
		{
			ProtoFactory.Recycle(extraInfo);
			extraInfo = null;
		}
	}
}
