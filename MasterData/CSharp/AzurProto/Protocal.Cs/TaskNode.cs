using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TaskNode : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__nodeId;

	private bool? __pbn__clientBefore;

	private uint? __pbn__targetWaypointId;

	[ProtoMember(1, Name = "node_values")]
	public uint[] nodeValues { get; set; }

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

	[ProtoMember(3, Name = "client_before")]
	public bool clientBefore
	{
		get
		{
			return __pbn__clientBefore == true;
		}
		set
		{
			__pbn__clientBefore = value;
		}
	}

	[ProtoMember(4, Name = "client_cond_after")]
	public bool[] clientCondAfters { get; set; }

	[ProtoMember(5, Name = "target_waypoint_id")]
	public uint targetWaypointId
	{
		get
		{
			return __pbn__targetWaypointId.GetValueOrDefault();
		}
		set
		{
			__pbn__targetWaypointId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetClientBefore(bool clientBefore)
	{
		if (!ProtoPoolBase.CheckDefault(clientBefore))
		{
			this.clientBefore = clientBefore;
		}
	}

	public bool ShouldSerializeClientBefore()
	{
		return __pbn__clientBefore.HasValue;
	}

	public void ResetClientBefore()
	{
		__pbn__clientBefore = null;
	}

	public void SetTargetWaypointId(uint targetWaypointId)
	{
		if (!ProtoPoolBase.CheckDefault(targetWaypointId))
		{
			this.targetWaypointId = targetWaypointId;
		}
	}

	public bool ShouldSerializeTargetWaypointId()
	{
		return __pbn__targetWaypointId.HasValue;
	}

	public void ResetTargetWaypointId()
	{
		__pbn__targetWaypointId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		nodeValues = null;
		ResetNodeId();
		ResetClientBefore();
		clientCondAfters = null;
		ResetTargetWaypointId();
	}
}
