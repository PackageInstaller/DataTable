using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class NodeData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__nodeUid;

	private uint? __pbn__nodeId;

	private uint? __pbn__dungeonId;

	private uint? __pbn__state;

	private RogueDungeonState? __pbn__dungeonState;

	private uint? __pbn__floorDuration;

	private uint? __pbn__biSign;

	private uint? __pbn__routeId;

	private uint? __pbn__nodeKey;

	private uint? __pbn__runtimeLevel;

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

	[ProtoMember(2, Name = "node_id")]
	public uint nodeId
	{
		get
		{
			return __pbn__nodeId.GetValueOrDefault();
		}
		set
		{
			__pbn__nodeId = value;
		}
	}

	[ProtoMember(3, Name = "dungeon_id")]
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

	[ProtoMember(4, Name = "pre_nodes")]
	public uint[] preNodes { get; set; }

	[ProtoMember(5, Name = "next_nodes")]
	public uint[] nextNodes { get; set; }

	[ProtoMember(6, Name = "state")]
	public uint state
	{
		get
		{
			return __pbn__state.GetValueOrDefault();
		}
		set
		{
			__pbn__state = value;
		}
	}

	[ProtoMember(7, Name = "dungeon_state")]
	[DefaultValue(RogueDungeonState.RdsNone)]
	public RogueDungeonState dungeonState
	{
		get
		{
			return __pbn__dungeonState.GetValueOrDefault();
		}
		set
		{
			__pbn__dungeonState = value;
		}
	}

	[ProtoMember(8, Name = "floor_duration")]
	public uint floorDuration
	{
		get
		{
			return __pbn__floorDuration.GetValueOrDefault();
		}
		set
		{
			__pbn__floorDuration = value;
		}
	}

	[ProtoMember(9, Name = "bi_sign")]
	public uint biSign
	{
		get
		{
			return __pbn__biSign.GetValueOrDefault();
		}
		set
		{
			__pbn__biSign = value;
		}
	}

	[ProtoMember(10, Name = "route_id")]
	public uint routeId
	{
		get
		{
			return __pbn__routeId.GetValueOrDefault();
		}
		set
		{
			__pbn__routeId = value;
		}
	}

	[ProtoMember(11, Name = "node_key")]
	public uint nodeKey
	{
		get
		{
			return __pbn__nodeKey.GetValueOrDefault();
		}
		set
		{
			__pbn__nodeKey = value;
		}
	}

	[ProtoMember(12, Name = "runtime_level")]
	public uint runtimeLevel
	{
		get
		{
			return __pbn__runtimeLevel.GetValueOrDefault();
		}
		set
		{
			__pbn__runtimeLevel = value;
		}
	}

	[ProtoMember(13, Name = "refresh_data")]
	public List<RefreshData> refreshDatas { get; } = new List<RefreshData>();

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

	public void SetNodeId(uint nodeId)
	{
		if (!ProtoPoolBase.CheckDefault(nodeId))
		{
			this.nodeId = nodeId;
		}
	}

	public bool ShouldSerializeNodeId()
	{
		return __pbn__nodeId.HasValue;
	}

	public void ResetNodeId()
	{
		__pbn__nodeId = null;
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

	public void SetState(uint state)
	{
		if (!ProtoPoolBase.CheckDefault(state))
		{
			this.state = state;
		}
	}

	public bool ShouldSerializeState()
	{
		return __pbn__state.HasValue;
	}

	public void ResetState()
	{
		__pbn__state = null;
	}

	public void SetDungeonState(RogueDungeonState dungeonState)
	{
		if (!ProtoPoolBase.CheckDefault(in dungeonState))
		{
			this.dungeonState = dungeonState;
		}
	}

	public bool ShouldSerializeDungeonState()
	{
		return __pbn__dungeonState.HasValue;
	}

	public void ResetDungeonState()
	{
		__pbn__dungeonState = null;
	}

	public void SetFloorDuration(uint floorDuration)
	{
		if (!ProtoPoolBase.CheckDefault(floorDuration))
		{
			this.floorDuration = floorDuration;
		}
	}

	public bool ShouldSerializeFloorDuration()
	{
		return __pbn__floorDuration.HasValue;
	}

	public void ResetFloorDuration()
	{
		__pbn__floorDuration = null;
	}

	public void SetBiSign(uint biSign)
	{
		if (!ProtoPoolBase.CheckDefault(biSign))
		{
			this.biSign = biSign;
		}
	}

	public bool ShouldSerializeBiSign()
	{
		return __pbn__biSign.HasValue;
	}

	public void ResetBiSign()
	{
		__pbn__biSign = null;
	}

	public void SetRouteId(uint routeId)
	{
		if (!ProtoPoolBase.CheckDefault(routeId))
		{
			this.routeId = routeId;
		}
	}

	public bool ShouldSerializeRouteId()
	{
		return __pbn__routeId.HasValue;
	}

	public void ResetRouteId()
	{
		__pbn__routeId = null;
	}

	public void SetNodeKey(uint nodeKey)
	{
		if (!ProtoPoolBase.CheckDefault(nodeKey))
		{
			this.nodeKey = nodeKey;
		}
	}

	public bool ShouldSerializeNodeKey()
	{
		return __pbn__nodeKey.HasValue;
	}

	public void ResetNodeKey()
	{
		__pbn__nodeKey = null;
	}

	public void SetRuntimeLevel(uint runtimeLevel)
	{
		if (!ProtoPoolBase.CheckDefault(runtimeLevel))
		{
			this.runtimeLevel = runtimeLevel;
		}
	}

	public bool ShouldSerializeRuntimeLevel()
	{
		return __pbn__runtimeLevel.HasValue;
	}

	public void ResetRuntimeLevel()
	{
		__pbn__runtimeLevel = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetNodeUid();
		ResetNodeId();
		ResetDungeonId();
		preNodes = null;
		nextNodes = null;
		ResetState();
		ResetDungeonState();
		ResetFloorDuration();
		ResetBiSign();
		ResetRouteId();
		ResetNodeKey();
		ResetRuntimeLevel();
		foreach (RefreshData refreshData in refreshDatas)
		{
			if (refreshData != null)
			{
				ProtoFactory.Recycle(refreshData);
			}
		}
		refreshDatas.Clear();
	}
}
