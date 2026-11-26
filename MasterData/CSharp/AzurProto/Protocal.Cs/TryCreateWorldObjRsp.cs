using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TryCreateWorldObjRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__guid;

	private ulong? __pbn__agentUid;

	private bool? __pbn__isNew;

	[ProtoMember(1, Name = "guid")]
	public ulong guid
	{
		get
		{
			return __pbn__guid.GetValueOrDefault();
		}
		set
		{
			__pbn__guid = value;
		}
	}

	[ProtoMember(2, Name = "agent_uid")]
	public ulong agentUid
	{
		get
		{
			return __pbn__agentUid.GetValueOrDefault();
		}
		set
		{
			__pbn__agentUid = value;
		}
	}

	[ProtoMember(3, Name = "is_new")]
	public bool isNew
	{
		get
		{
			return __pbn__isNew == true;
		}
		set
		{
			__pbn__isNew = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGuid(ulong guid)
	{
		if (!ProtoPoolBase.CheckDefault(guid))
		{
			this.guid = guid;
		}
	}

	public bool ShouldSerializeGuid()
	{
		return __pbn__guid.HasValue;
	}

	public void ResetGuid()
	{
		__pbn__guid = null;
	}

	public void SetAgentUid(ulong agentUid)
	{
		if (!ProtoPoolBase.CheckDefault(agentUid))
		{
			this.agentUid = agentUid;
		}
	}

	public bool ShouldSerializeAgentUid()
	{
		return __pbn__agentUid.HasValue;
	}

	public void ResetAgentUid()
	{
		__pbn__agentUid = null;
	}

	public void SetIsNew(bool isNew)
	{
		if (!ProtoPoolBase.CheckDefault(isNew))
		{
			this.isNew = isNew;
		}
	}

	public bool ShouldSerializeIsNew()
	{
		return __pbn__isNew.HasValue;
	}

	public void ResetIsNew()
	{
		__pbn__isNew = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		ResetAgentUid();
		ResetIsNew();
	}
}
