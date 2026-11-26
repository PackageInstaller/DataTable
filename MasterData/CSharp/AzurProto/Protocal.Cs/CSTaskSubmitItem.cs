using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSTaskSubmitItem : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__taskId;

	private uint? __pbn__nodeId;

	private uint? __pbn__nodeIndex;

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

	[ProtoMember(3, Name = "node_index")]
	public uint nodeIndex
	{
		get
		{
			return __pbn__nodeIndex.GetValueOrDefault();
		}
		set
		{
			__pbn__nodeIndex = value;
		}
	}

	[ProtoMember(4, Name = "items")]
	public List<TaskSubmitItem> items { get; } = new List<TaskSubmitItem>();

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

	public void SetNodeIndex(uint nodeIndex)
	{
		if (!ProtoPoolBase.CheckDefault(nodeIndex))
		{
			this.nodeIndex = nodeIndex;
		}
	}

	public bool ShouldSerializeNodeIndex()
	{
		return __pbn__nodeIndex.HasValue;
	}

	public void ResetNodeIndex()
	{
		__pbn__nodeIndex = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTaskId();
		ResetNodeId();
		ResetNodeIndex();
		foreach (TaskSubmitItem item in items)
		{
			if (item != null)
			{
				ProtoFactory.Recycle(item);
			}
		}
		items.Clear();
	}
}
