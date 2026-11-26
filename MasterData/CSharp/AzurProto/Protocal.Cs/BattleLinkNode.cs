using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class BattleLinkNode : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__nodeId;

	[ProtoMember(1, Name = "node_id")]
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

	[ProtoMember(2, Name = "data")]
	public BattleLinkNodeData data { get; set; }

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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetNodeId();
		if (data != null)
		{
			ProtoFactory.Recycle(data);
			data = null;
		}
	}
}
