using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ActiveDoorScene : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__doorObjId;

	private uint? __pbn__sceneId;

	private bool? __pbn__monsterSpawned;

	private uint? __pbn__worldLevel;

	private uint? __pbn__doorMapId;

	[ProtoMember(1, Name = "door_obj_id")]
	public uint doorObjId
	{
		get
		{
			return __pbn__doorObjId.GetValueOrDefault();
		}
		set
		{
			__pbn__doorObjId = value;
		}
	}

	[ProtoMember(2, Name = "scene_id")]
	public uint sceneId
	{
		get
		{
			return __pbn__sceneId.GetValueOrDefault();
		}
		set
		{
			__pbn__sceneId = value;
		}
	}

	[ProtoMember(3, Name = "monster_spawned")]
	public bool monsterSpawned
	{
		get
		{
			return __pbn__monsterSpawned == true;
		}
		set
		{
			__pbn__monsterSpawned = value;
		}
	}

	[ProtoMember(4, Name = "world_level")]
	public uint worldLevel
	{
		get
		{
			return __pbn__worldLevel.GetValueOrDefault();
		}
		set
		{
			__pbn__worldLevel = value;
		}
	}

	[ProtoMember(5, Name = "door_map_id")]
	public uint doorMapId
	{
		get
		{
			return __pbn__doorMapId.GetValueOrDefault();
		}
		set
		{
			__pbn__doorMapId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetDoorObjId(uint doorObjId)
	{
		if (!ProtoPoolBase.CheckDefault(doorObjId))
		{
			this.doorObjId = doorObjId;
		}
	}

	public bool ShouldSerializeDoorObjId()
	{
		return __pbn__doorObjId.HasValue;
	}

	public void ResetDoorObjId()
	{
		__pbn__doorObjId = null;
	}

	public void SetSceneId(uint sceneId)
	{
		if (!ProtoPoolBase.CheckDefault(sceneId))
		{
			this.sceneId = sceneId;
		}
	}

	public bool ShouldSerializeSceneId()
	{
		return __pbn__sceneId.HasValue;
	}

	public void ResetSceneId()
	{
		__pbn__sceneId = null;
	}

	public void SetMonsterSpawned(bool monsterSpawned)
	{
		if (!ProtoPoolBase.CheckDefault(monsterSpawned))
		{
			this.monsterSpawned = monsterSpawned;
		}
	}

	public bool ShouldSerializeMonsterSpawned()
	{
		return __pbn__monsterSpawned.HasValue;
	}

	public void ResetMonsterSpawned()
	{
		__pbn__monsterSpawned = null;
	}

	public void SetWorldLevel(uint worldLevel)
	{
		if (!ProtoPoolBase.CheckDefault(worldLevel))
		{
			this.worldLevel = worldLevel;
		}
	}

	public bool ShouldSerializeWorldLevel()
	{
		return __pbn__worldLevel.HasValue;
	}

	public void ResetWorldLevel()
	{
		__pbn__worldLevel = null;
	}

	public void SetDoorMapId(uint doorMapId)
	{
		if (!ProtoPoolBase.CheckDefault(doorMapId))
		{
			this.doorMapId = doorMapId;
		}
	}

	public bool ShouldSerializeDoorMapId()
	{
		return __pbn__doorMapId.HasValue;
	}

	public void ResetDoorMapId()
	{
		__pbn__doorMapId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetDoorObjId();
		ResetSceneId();
		ResetMonsterSpawned();
		ResetWorldLevel();
		ResetDoorMapId();
	}
}
