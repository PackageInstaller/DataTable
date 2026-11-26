using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ServerBTTreeState : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__uuid;

	[ProtoMember(1, Name = "uuid")]
	public ulong uuid
	{
		get
		{
			return __pbn__uuid.GetValueOrDefault();
		}
		set
		{
			__pbn__uuid = value;
		}
	}

	[ProtoMember(2, Name = "blackboard")]
	public List<BlackboardValue> blackboards { get; } = new List<BlackboardValue>();

	[ProtoMember(3, Name = "node_state")]
	public List<BTTreeNodeState> nodeStates { get; } = new List<BTTreeNodeState>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUuid(ulong uuid)
	{
		if (!ProtoPoolBase.CheckDefault(uuid))
		{
			this.uuid = uuid;
		}
	}

	public bool ShouldSerializeUuid()
	{
		return __pbn__uuid.HasValue;
	}

	public void ResetUuid()
	{
		__pbn__uuid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUuid();
		foreach (BlackboardValue blackboard in blackboards)
		{
			if (blackboard != null)
			{
				ProtoFactory.Recycle(blackboard);
			}
		}
		blackboards.Clear();
		foreach (BTTreeNodeState nodeState in nodeStates)
		{
			if (nodeState != null)
			{
				ProtoFactory.Recycle(nodeState);
			}
		}
		nodeStates.Clear();
	}
}
