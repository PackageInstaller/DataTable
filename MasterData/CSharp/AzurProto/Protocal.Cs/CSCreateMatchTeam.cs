using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSCreateMatchTeam : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__dungeonId;

	private uint? __pbn__sceneType;

	private uint? __pbn__dungeonSite;

	private bool? __pbn__random;

	private bool? __pbn__cancel;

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

	[ProtoMember(4, Name = "random")]
	public bool random
	{
		get
		{
			return __pbn__random == true;
		}
		set
		{
			__pbn__random = value;
		}
	}

	[ProtoMember(5, Name = "cancel")]
	public bool cancel
	{
		get
		{
			return __pbn__cancel == true;
		}
		set
		{
			__pbn__cancel = value;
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

	public void SetRandom(bool random)
	{
		if (!ProtoPoolBase.CheckDefault(random))
		{
			this.random = random;
		}
	}

	public bool ShouldSerializeRandom()
	{
		return __pbn__random.HasValue;
	}

	public void ResetRandom()
	{
		__pbn__random = null;
	}

	public void SetCancel(bool cancel)
	{
		if (!ProtoPoolBase.CheckDefault(cancel))
		{
			this.cancel = cancel;
		}
	}

	public bool ShouldSerializeCancel()
	{
		return __pbn__cancel.HasValue;
	}

	public void ResetCancel()
	{
		__pbn__cancel = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetDungeonId();
		ResetSceneType();
		ResetDungeonSite();
		ResetRandom();
		ResetCancel();
	}
}
