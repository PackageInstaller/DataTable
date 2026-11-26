using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSMultiCampaignStart : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__dungeonId;

	private uint? __pbn__sceneType;

	private uint? __pbn__dungeonSite;

	private uint? __pbn__stageId;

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

	[ProtoMember(2, Name = "scene_type")]
	public uint sceneType
	{
		get
		{
			return __pbn__sceneType.GetValueOrDefault();
		}
		set
		{
			__pbn__sceneType = value;
		}
	}

	[ProtoMember(3, Name = "dungeon_site")]
	public uint dungeonSite
	{
		get
		{
			return __pbn__dungeonSite.GetValueOrDefault();
		}
		set
		{
			__pbn__dungeonSite = value;
		}
	}

	[ProtoMember(4, Name = "stage_id")]
	public uint stageId
	{
		get
		{
			return __pbn__stageId.GetValueOrDefault();
		}
		set
		{
			__pbn__stageId = value;
		}
	}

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

	public void SetSceneType(uint sceneType)
	{
		if (!ProtoPoolBase.CheckDefault(sceneType))
		{
			this.sceneType = sceneType;
		}
	}

	public bool ShouldSerializeSceneType()
	{
		return __pbn__sceneType.HasValue;
	}

	public void ResetSceneType()
	{
		__pbn__sceneType = null;
	}

	public void SetDungeonSite(uint dungeonSite)
	{
		if (!ProtoPoolBase.CheckDefault(dungeonSite))
		{
			this.dungeonSite = dungeonSite;
		}
	}

	public bool ShouldSerializeDungeonSite()
	{
		return __pbn__dungeonSite.HasValue;
	}

	public void ResetDungeonSite()
	{
		__pbn__dungeonSite = null;
	}

	public void SetStageId(uint stageId)
	{
		if (!ProtoPoolBase.CheckDefault(stageId))
		{
			this.stageId = stageId;
		}
	}

	public bool ShouldSerializeStageId()
	{
		return __pbn__stageId.HasValue;
	}

	public void ResetStageId()
	{
		__pbn__stageId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetDungeonId();
		ResetSceneType();
		ResetDungeonSite();
		ResetStageId();
	}
}
