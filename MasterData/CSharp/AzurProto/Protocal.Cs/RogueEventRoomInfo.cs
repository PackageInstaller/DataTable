using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RogueEventRoomInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__nodeUid;

	private uint? __pbn__dungeonId;

	[ProtoMember(1, Name = "node_uid")]
	public uint nodeUid
	{
		get
		{
			return __pbn__nodeUid.GetValueOrDefault();
		}
		set
		{
			__pbn__nodeUid = value;
		}
	}

	[ProtoMember(2, Name = "dungeon_id")]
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

	[ProtoMember(3, Name = "events")]
	public List<RogueEventResultInfo> events { get; } = new List<RogueEventResultInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetNodeUid(uint nodeUid)
	{
		if (!ProtoPoolBase.CheckDefault(nodeUid))
		{
			this.nodeUid = nodeUid;
		}
	}

	public bool ShouldSerializeNodeUid()
	{
		return __pbn__nodeUid.HasValue;
	}

	public void ResetNodeUid()
	{
		__pbn__nodeUid = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetNodeUid();
		ResetDungeonId();
		foreach (RogueEventResultInfo @event in events)
		{
			if (@event != null)
			{
				ProtoFactory.Recycle(@event);
			}
		}
		events.Clear();
	}
}
