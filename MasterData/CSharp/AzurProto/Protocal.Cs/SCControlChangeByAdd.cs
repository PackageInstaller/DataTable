using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCControlChangeByAdd : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__agentUid;

	[ProtoMember(1, Name = "agent_uid")]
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

	[ProtoMember(2, Name = "cli_data")]
	public ClientControlData cliData { get; set; }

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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetAgentUid();
		if (cliData != null)
		{
			ProtoFactory.Recycle(cliData);
			cliData = null;
		}
	}
}
