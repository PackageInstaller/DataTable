using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlayerQueryReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__qtype;

	[ProtoMember(1, Name = "types")]
	public uint[] types { get; set; }

	[ProtoMember(2, Name = "player_ids")]
	public uint[] playerIds { get; set; }

	[ProtoMember(3, Name = "qtype")]
	public uint qtype
	{
		get
		{
			return __pbn__qtype.GetValueOrDefault();
		}
		set
		{
			__pbn__qtype = value;
		}
	}

	[ProtoMember(4, Name = "dungeon_query_list")]
	public List<QueryDungeonUnlock> dungeonQueryLists { get; } = new List<QueryDungeonUnlock>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetQtype(uint qtype)
	{
		if (!ProtoPoolBase.CheckDefault(qtype))
		{
			this.qtype = qtype;
		}
	}

	public bool ShouldSerializeQtype()
	{
		return __pbn__qtype.HasValue;
	}

	public void ResetQtype()
	{
		__pbn__qtype = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		types = null;
		playerIds = null;
		ResetQtype();
		foreach (QueryDungeonUnlock dungeonQueryList in dungeonQueryLists)
		{
			if (dungeonQueryList != null)
			{
				ProtoFactory.Recycle(dungeonQueryList);
			}
		}
		dungeonQueryLists.Clear();
	}
}
