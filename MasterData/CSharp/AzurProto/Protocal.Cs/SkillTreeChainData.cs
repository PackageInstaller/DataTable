using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SkillTreeChainData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__headNodeId;

	private uint? __pbn__curNodeId;

	[ProtoMember(1, Name = "head_node_id")]
	public uint headNodeId
	{
		get
		{
			return __pbn__headNodeId.GetValueOrDefault();
		}
		set
		{
			__pbn__headNodeId = value;
		}
	}

	[ProtoMember(2, Name = "cur_node_id")]
	public uint curNodeId
	{
		get
		{
			return __pbn__curNodeId.GetValueOrDefault();
		}
		set
		{
			__pbn__curNodeId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetHeadNodeId(uint headNodeId)
	{
		if (!ProtoPoolBase.CheckDefault(headNodeId))
		{
			this.headNodeId = headNodeId;
		}
	}

	public bool ShouldSerializeHeadNodeId()
	{
		return __pbn__headNodeId.HasValue;
	}

	public void ResetHeadNodeId()
	{
		__pbn__headNodeId = null;
	}

	public void SetCurNodeId(uint curNodeId)
	{
		if (!ProtoPoolBase.CheckDefault(curNodeId))
		{
			this.curNodeId = curNodeId;
		}
	}

	public bool ShouldSerializeCurNodeId()
	{
		return __pbn__curNodeId.HasValue;
	}

	public void ResetCurNodeId()
	{
		__pbn__curNodeId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetHeadNodeId();
		ResetCurNodeId();
	}
}
