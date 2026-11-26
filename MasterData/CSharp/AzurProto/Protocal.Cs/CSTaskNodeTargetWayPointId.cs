using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSTaskNodeTargetWayPointId : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__taskId;

	private uint? __pbn__nodeId;

	private uint? __pbn__waypointId;

	[ProtoMember(1, Name = "task_id")]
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

	[ProtoMember(3, Name = "waypoint_id")]
	public uint waypointId
	{
		get
		{
			return __pbn__waypointId.GetValueOrDefault();
		}
		set
		{
			__pbn__waypointId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetWaypointId(uint waypointId)
	{
		if (!ProtoPoolBase.CheckDefault(waypointId))
		{
			this.waypointId = waypointId;
		}
	}

	public bool ShouldSerializeWaypointId()
	{
		return __pbn__waypointId.HasValue;
	}

	public void ResetWaypointId()
	{
		__pbn__waypointId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTaskId();
		ResetNodeId();
		ResetWaypointId();
	}
}
