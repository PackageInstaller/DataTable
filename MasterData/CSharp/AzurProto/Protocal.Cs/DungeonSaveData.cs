using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class DungeonSaveData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__dungeonId;

	private uint? __pbn__mapId;

	private uint? __pbn__timestamp;

	private DungeonStatus? __pbn__status;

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

	[ProtoMember(2, Name = "map_id")]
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

	[ProtoMember(3, Name = "timestamp")]
	public uint timestamp
	{
		get
		{
			return __pbn__timestamp.GetValueOrDefault();
		}
		set
		{
			__pbn__timestamp = value;
		}
	}

	[ProtoMember(4, Name = "status")]
	[DefaultValue(DungeonStatus.DungeonStatusInit)]
	public DungeonStatus status
	{
		get
		{
			return __pbn__status.GetValueOrDefault();
		}
		set
		{
			__pbn__status = value;
		}
	}

	[ProtoMember(5, Name = "player_pos")]
	public Position playerPos { get; set; }

	[ProtoMember(6, Name = "entity_states")]
	public List<EntityState> entityStates { get; } = new List<EntityState>();

	[ProtoMember(7, Name = "event_states")]
	public List<EventState> eventStates { get; } = new List<EventState>();

	[ProtoMember(8, Name = "item_states")]
	public List<ItemState> itemStates { get; } = new List<ItemState>();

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

	public void SetTimestamp(uint timestamp)
	{
		if (!ProtoPoolBase.CheckDefault(timestamp))
		{
			this.timestamp = timestamp;
		}
	}

	public bool ShouldSerializeTimestamp()
	{
		return __pbn__timestamp.HasValue;
	}

	public void ResetTimestamp()
	{
		__pbn__timestamp = null;
	}

	public void SetStatus(DungeonStatus status)
	{
		if (!ProtoPoolBase.CheckDefault(in status))
		{
			this.status = status;
		}
	}

	public bool ShouldSerializeStatus()
	{
		return __pbn__status.HasValue;
	}

	public void ResetStatus()
	{
		__pbn__status = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetDungeonId();
		ResetMapId();
		ResetTimestamp();
		ResetStatus();
		if (playerPos != null)
		{
			ProtoFactory.Recycle(playerPos);
			playerPos = null;
		}
		foreach (EntityState entityState in entityStates)
		{
			if (entityState != null)
			{
				ProtoFactory.Recycle(entityState);
			}
		}
		entityStates.Clear();
		foreach (EventState eventState in eventStates)
		{
			if (eventState != null)
			{
				ProtoFactory.Recycle(eventState);
			}
		}
		eventStates.Clear();
		foreach (ItemState itemState in itemStates)
		{
			if (itemState != null)
			{
				ProtoFactory.Recycle(itemState);
			}
		}
		itemStates.Clear();
	}
}
