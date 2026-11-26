using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSRogueLikeEnterRoom : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__nodeUid;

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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetNodeUid();
	}
}
