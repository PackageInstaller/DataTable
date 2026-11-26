using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GraphData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__rogueId;

	private uint? __pbn__graphId;

	private uint? __pbn__currUid;

	private uint? __pbn__beginUid;

	private uint? __pbn__endUid;

	private uint? __pbn__level;

	private uint? __pbn__rogueUid;

	private uint? __pbn__playId;

	[ProtoMember(1, Name = "rogue_id")]
	public uint rogueId
	{
		get
		{
			return __pbn__rogueId.GetValueOrDefault();
		}
		set
		{
			__pbn__rogueId = value;
		}
	}

	[ProtoMember(2, Name = "graph_id")]
	public uint graphId
	{
		get
		{
			return __pbn__graphId.GetValueOrDefault();
		}
		set
		{
			__pbn__graphId = value;
		}
	}

	[ProtoMember(3, Name = "curr_uid")]
	public uint currUid
	{
		get
		{
			return __pbn__currUid.GetValueOrDefault();
		}
		set
		{
			__pbn__currUid = value;
		}
	}

	[ProtoMember(4, Name = "begin_uid")]
	public uint beginUid
	{
		get
		{
			return __pbn__beginUid.GetValueOrDefault();
		}
		set
		{
			__pbn__beginUid = value;
		}
	}

	[ProtoMember(5, Name = "end_uid")]
	public uint endUid
	{
		get
		{
			return __pbn__endUid.GetValueOrDefault();
		}
		set
		{
			__pbn__endUid = value;
		}
	}

	[ProtoMember(6, Name = "node_datas")]
	public List<NodeData> nodeDatas { get; } = new List<NodeData>();

	[ProtoMember(7, Name = "level")]
	public uint level
	{
		get
		{
			return __pbn__level.GetValueOrDefault();
		}
		set
		{
			__pbn__level = value;
		}
	}

	[ProtoMember(8, Name = "rogue_uid")]
	public uint rogueUid
	{
		get
		{
			return __pbn__rogueUid.GetValueOrDefault();
		}
		set
		{
			__pbn__rogueUid = value;
		}
	}

	[ProtoMember(9, Name = "play_id")]
	public uint playId
	{
		get
		{
			return __pbn__playId.GetValueOrDefault();
		}
		set
		{
			__pbn__playId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetRogueId(uint rogueId)
	{
		if (!ProtoPoolBase.CheckDefault(rogueId))
		{
			this.rogueId = rogueId;
		}
	}

	public bool ShouldSerializeRogueId()
	{
		return __pbn__rogueId.HasValue;
	}

	public void ResetRogueId()
	{
		__pbn__rogueId = null;
	}

	public void SetGraphId(uint graphId)
	{
		if (!ProtoPoolBase.CheckDefault(graphId))
		{
			this.graphId = graphId;
		}
	}

	public bool ShouldSerializeGraphId()
	{
		return __pbn__graphId.HasValue;
	}

	public void ResetGraphId()
	{
		__pbn__graphId = null;
	}

	public void SetCurrUid(uint currUid)
	{
		if (!ProtoPoolBase.CheckDefault(currUid))
		{
			this.currUid = currUid;
		}
	}

	public bool ShouldSerializeCurrUid()
	{
		return __pbn__currUid.HasValue;
	}

	public void ResetCurrUid()
	{
		__pbn__currUid = null;
	}

	public void SetBeginUid(uint beginUid)
	{
		if (!ProtoPoolBase.CheckDefault(beginUid))
		{
			this.beginUid = beginUid;
		}
	}

	public bool ShouldSerializeBeginUid()
	{
		return __pbn__beginUid.HasValue;
	}

	public void ResetBeginUid()
	{
		__pbn__beginUid = null;
	}

	public void SetEndUid(uint endUid)
	{
		if (!ProtoPoolBase.CheckDefault(endUid))
		{
			this.endUid = endUid;
		}
	}

	public bool ShouldSerializeEndUid()
	{
		return __pbn__endUid.HasValue;
	}

	public void ResetEndUid()
	{
		__pbn__endUid = null;
	}

	public void SetLevel(uint level)
	{
		if (!ProtoPoolBase.CheckDefault(level))
		{
			this.level = level;
		}
	}

	public bool ShouldSerializeLevel()
	{
		return __pbn__level.HasValue;
	}

	public void ResetLevel()
	{
		__pbn__level = null;
	}

	public void SetRogueUid(uint rogueUid)
	{
		if (!ProtoPoolBase.CheckDefault(rogueUid))
		{
			this.rogueUid = rogueUid;
		}
	}

	public bool ShouldSerializeRogueUid()
	{
		return __pbn__rogueUid.HasValue;
	}

	public void ResetRogueUid()
	{
		__pbn__rogueUid = null;
	}

	public void SetPlayId(uint playId)
	{
		if (!ProtoPoolBase.CheckDefault(playId))
		{
			this.playId = playId;
		}
	}

	public bool ShouldSerializePlayId()
	{
		return __pbn__playId.HasValue;
	}

	public void ResetPlayId()
	{
		__pbn__playId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetRogueId();
		ResetGraphId();
		ResetCurrUid();
		ResetBeginUid();
		ResetEndUid();
		foreach (NodeData nodeData in nodeDatas)
		{
			if (nodeData != null)
			{
				ProtoFactory.Recycle(nodeData);
			}
		}
		nodeDatas.Clear();
		ResetLevel();
		ResetRogueUid();
		ResetPlayId();
	}
}
