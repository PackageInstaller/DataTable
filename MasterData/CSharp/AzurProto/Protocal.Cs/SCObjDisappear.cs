using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCObjDisappear : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__agentUid;

	private bool? __pbn__isClientCreate;

	[ProtoMember(3, Name = "agent_uid")]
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

	[ProtoMember(4, Name = "is_client_create")]
	public bool isClientCreate
	{
		get
		{
			return __pbn__isClientCreate == true;
		}
		set
		{
			__pbn__isClientCreate = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetIsClientCreate(bool isClientCreate)
	{
		if (!ProtoPoolBase.CheckDefault(isClientCreate))
		{
			this.isClientCreate = isClientCreate;
		}
	}

	public bool ShouldSerializeIsClientCreate()
	{
		return __pbn__isClientCreate.HasValue;
	}

	public void ResetIsClientCreate()
	{
		__pbn__isClientCreate = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetAgentUid();
		ResetIsClientCreate();
	}
}
