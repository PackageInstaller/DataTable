using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RepeatEventInitData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__eventId;

	private uint? __pbn__chapterId;

	private uint? __pbn__levelId;

	private uint? __pbn__dungeonId;

	private uint? __pbn__mapId;

	private uint? __pbn__mode;

	[ProtoMember(1, Name = "event_id")]
	public uint eventId
	{
		get
		{
			return __pbn__eventId.GetValueOrDefault();
		}
		set
		{
			__pbn__eventId = value;
		}
	}

	[ProtoMember(2, Name = "chapter_id")]
	public uint chapterId
	{
		get
		{
			return __pbn__chapterId.GetValueOrDefault();
		}
		set
		{
			__pbn__chapterId = value;
		}
	}

	[ProtoMember(3, Name = "level_id")]
	public uint levelId
	{
		get
		{
			return __pbn__levelId.GetValueOrDefault();
		}
		set
		{
			__pbn__levelId = value;
		}
	}

	[ProtoMember(4, Name = "dungeon_id")]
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

	[ProtoMember(5, Name = "map_id")]
	public uint mapId
	{
		get
		{
			return __pbn__mapId.GetValueOrDefault();
		}
		set
		{
			__pbn__mapId = value;
		}
	}

	[ProtoMember(6, Name = "mode")]
	public uint mode
	{
		get
		{
			return __pbn__mode.GetValueOrDefault();
		}
		set
		{
			__pbn__mode = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetEventId(uint eventId)
	{
		if (!ProtoPoolBase.CheckDefault(eventId))
		{
			this.eventId = eventId;
		}
	}

	public bool ShouldSerializeEventId()
	{
		return __pbn__eventId.HasValue;
	}

	public void ResetEventId()
	{
		__pbn__eventId = null;
	}

	public void SetChapterId(uint chapterId)
	{
		if (!ProtoPoolBase.CheckDefault(chapterId))
		{
			this.chapterId = chapterId;
		}
	}

	public bool ShouldSerializeChapterId()
	{
		return __pbn__chapterId.HasValue;
	}

	public void ResetChapterId()
	{
		__pbn__chapterId = null;
	}

	public void SetLevelId(uint levelId)
	{
		if (!ProtoPoolBase.CheckDefault(levelId))
		{
			this.levelId = levelId;
		}
	}

	public bool ShouldSerializeLevelId()
	{
		return __pbn__levelId.HasValue;
	}

	public void ResetLevelId()
	{
		__pbn__levelId = null;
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

	public void SetMapId(uint mapId)
	{
		if (!ProtoPoolBase.CheckDefault(mapId))
		{
			this.mapId = mapId;
		}
	}

	public bool ShouldSerializeMapId()
	{
		return __pbn__mapId.HasValue;
	}

	public void ResetMapId()
	{
		__pbn__mapId = null;
	}

	public void SetMode(uint mode)
	{
		if (!ProtoPoolBase.CheckDefault(mode))
		{
			this.mode = mode;
		}
	}

	public bool ShouldSerializeMode()
	{
		return __pbn__mode.HasValue;
	}

	public void ResetMode()
	{
		__pbn__mode = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetEventId();
		ResetChapterId();
		ResetLevelId();
		ResetDungeonId();
		ResetMapId();
		ResetMode();
	}
}
