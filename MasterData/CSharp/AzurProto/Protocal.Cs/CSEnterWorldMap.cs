using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSEnterWorldMap : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__mapId;

	private uint? __pbn__creatorId;

	private int? __pbn__pointId;

	private int? __pbn__gateId;

	private uint? __pbn__transType;

	private uint? __pbn__clientTransData;

	private bool? __pbn__reconnect;

	private uint? __pbn__areaId;

	private uint? __pbn__areaLine;

	private EnterWorldMapAction? __pbn__action;

	private uint? __pbn__biReason;

	private uint? __pbn__taskId;

	private uint? __pbn__nodeId;

	[ProtoMember(1, Name = "map_id")]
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

	[ProtoMember(2, Name = "creator_id")]
	public uint creatorId
	{
		get
		{
			return __pbn__creatorId.GetValueOrDefault();
		}
		set
		{
			__pbn__creatorId = value;
		}
	}

	[ProtoMember(3, Name = "point_id")]
	public int pointId
	{
		get
		{
			return __pbn__pointId.GetValueOrDefault();
		}
		set
		{
			__pbn__pointId = value;
		}
	}

	[ProtoMember(4, Name = "gate_id")]
	public int gateId
	{
		get
		{
			return __pbn__gateId.GetValueOrDefault();
		}
		set
		{
			__pbn__gateId = value;
		}
	}

	[ProtoMember(5, Name = "trans_type")]
	public uint transType
	{
		get
		{
			return __pbn__transType.GetValueOrDefault();
		}
		set
		{
			__pbn__transType = value;
		}
	}

	[ProtoMember(6, Name = "client_trans_data")]
	public uint clientTransData
	{
		get
		{
			return __pbn__clientTransData.GetValueOrDefault();
		}
		set
		{
			__pbn__clientTransData = value;
		}
	}

	[ProtoMember(7, Name = "reconnect")]
	public bool reconnect
	{
		get
		{
			return __pbn__reconnect == true;
		}
		set
		{
			__pbn__reconnect = value;
		}
	}

	[ProtoMember(8, Name = "area_id")]
	public uint areaId
	{
		get
		{
			return __pbn__areaId.GetValueOrDefault();
		}
		set
		{
			__pbn__areaId = value;
		}
	}

	[ProtoMember(9, Name = "area_line")]
	public uint areaLine
	{
		get
		{
			return __pbn__areaLine.GetValueOrDefault();
		}
		set
		{
			__pbn__areaLine = value;
		}
	}

	[ProtoMember(10, Name = "action")]
	[DefaultValue(EnterWorldMapAction.EwmaInvalid)]
	public EnterWorldMapAction action
	{
		get
		{
			return __pbn__action.GetValueOrDefault();
		}
		set
		{
			__pbn__action = value;
		}
	}

	[ProtoMember(11, Name = "bi_reason")]
	public uint biReason
	{
		get
		{
			return __pbn__biReason.GetValueOrDefault();
		}
		set
		{
			__pbn__biReason = value;
		}
	}

	[ProtoMember(12, Name = "task_id")]
	public uint taskId
	{
		get
		{
			return __pbn__taskId.GetValueOrDefault();
		}
		set
		{
			__pbn__taskId = value;
		}
	}

	[ProtoMember(13, Name = "node_id")]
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetCreatorId(uint creatorId)
	{
		if (!ProtoPoolBase.CheckDefault(creatorId))
		{
			this.creatorId = creatorId;
		}
	}

	public bool ShouldSerializeCreatorId()
	{
		return __pbn__creatorId.HasValue;
	}

	public void ResetCreatorId()
	{
		__pbn__creatorId = null;
	}

	public void SetPointId(int pointId)
	{
		if (!ProtoPoolBase.CheckDefault(pointId))
		{
			this.pointId = pointId;
		}
	}

	public bool ShouldSerializePointId()
	{
		return __pbn__pointId.HasValue;
	}

	public void ResetPointId()
	{
		__pbn__pointId = null;
	}

	public void SetGateId(int gateId)
	{
		if (!ProtoPoolBase.CheckDefault(gateId))
		{
			this.gateId = gateId;
		}
	}

	public bool ShouldSerializeGateId()
	{
		return __pbn__gateId.HasValue;
	}

	public void ResetGateId()
	{
		__pbn__gateId = null;
	}

	public void SetTransType(uint transType)
	{
		if (!ProtoPoolBase.CheckDefault(transType))
		{
			this.transType = transType;
		}
	}

	public bool ShouldSerializeTransType()
	{
		return __pbn__transType.HasValue;
	}

	public void ResetTransType()
	{
		__pbn__transType = null;
	}

	public void SetClientTransData(uint clientTransData)
	{
		if (!ProtoPoolBase.CheckDefault(clientTransData))
		{
			this.clientTransData = clientTransData;
		}
	}

	public bool ShouldSerializeClientTransData()
	{
		return __pbn__clientTransData.HasValue;
	}

	public void ResetClientTransData()
	{
		__pbn__clientTransData = null;
	}

	public void SetReconnect(bool reconnect)
	{
		if (!ProtoPoolBase.CheckDefault(reconnect))
		{
			this.reconnect = reconnect;
		}
	}

	public bool ShouldSerializeReconnect()
	{
		return __pbn__reconnect.HasValue;
	}

	public void ResetReconnect()
	{
		__pbn__reconnect = null;
	}

	public void SetAreaId(uint areaId)
	{
		if (!ProtoPoolBase.CheckDefault(areaId))
		{
			this.areaId = areaId;
		}
	}

	public bool ShouldSerializeAreaId()
	{
		return __pbn__areaId.HasValue;
	}

	public void ResetAreaId()
	{
		__pbn__areaId = null;
	}

	public void SetAreaLine(uint areaLine)
	{
		if (!ProtoPoolBase.CheckDefault(areaLine))
		{
			this.areaLine = areaLine;
		}
	}

	public bool ShouldSerializeAreaLine()
	{
		return __pbn__areaLine.HasValue;
	}

	public void ResetAreaLine()
	{
		__pbn__areaLine = null;
	}

	public void SetAction(EnterWorldMapAction action)
	{
		if (!ProtoPoolBase.CheckDefault(in action))
		{
			this.action = action;
		}
	}

	public bool ShouldSerializeAction()
	{
		return __pbn__action.HasValue;
	}

	public void ResetAction()
	{
		__pbn__action = null;
	}

	public void SetBiReason(uint biReason)
	{
		if (!ProtoPoolBase.CheckDefault(biReason))
		{
			this.biReason = biReason;
		}
	}

	public bool ShouldSerializeBiReason()
	{
		return __pbn__biReason.HasValue;
	}

	public void ResetBiReason()
	{
		__pbn__biReason = null;
	}

	public void SetTaskId(uint taskId)
	{
		if (!ProtoPoolBase.CheckDefault(taskId))
		{
			this.taskId = taskId;
		}
	}

	public bool ShouldSerializeTaskId()
	{
		return __pbn__taskId.HasValue;
	}

	public void ResetTaskId()
	{
		__pbn__taskId = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMapId();
		ResetCreatorId();
		ResetPointId();
		ResetGateId();
		ResetTransType();
		ResetClientTransData();
		ResetReconnect();
		ResetAreaId();
		ResetAreaLine();
		ResetAction();
		ResetBiReason();
		ResetTaskId();
		ResetNodeId();
	}
}
