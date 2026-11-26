using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCStartMailClaimAll : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__requestSeq;

	private string __pbn__operationId;

	private MailClaimAllState? __pbn__state;

	private MailOperationCode? __pbn__code;

	[ProtoMember(1, Name = "request_seq")]
	public ulong requestSeq
	{
		get
		{
			return __pbn__requestSeq.GetValueOrDefault();
		}
		set
		{
			__pbn__requestSeq = value;
		}
	}

	[ProtoMember(2, Name = "operation_id")]
	[DefaultValue("")]
	public string operationId
	{
		get
		{
			return __pbn__operationId ?? "";
		}
		set
		{
			__pbn__operationId = value;
		}
	}

	[ProtoMember(3, Name = "state")]
	[DefaultValue(MailClaimAllState.MailClaimAllStateUnspecified)]
	public MailClaimAllState state
	{
		get
		{
			return __pbn__state.GetValueOrDefault();
		}
		set
		{
			__pbn__state = value;
		}
	}

	[ProtoMember(4, Name = "code")]
	[DefaultValue(MailOperationCode.MailOperationOk)]
	public MailOperationCode code
	{
		get
		{
			return __pbn__code.GetValueOrDefault();
		}
		set
		{
			__pbn__code = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetRequestSeq(ulong requestSeq)
	{
		if (!ProtoPoolBase.CheckDefault(requestSeq))
		{
			this.requestSeq = requestSeq;
		}
	}

	public bool ShouldSerializeRequestSeq()
	{
		return __pbn__requestSeq.HasValue;
	}

	public void ResetRequestSeq()
	{
		__pbn__requestSeq = null;
	}

	public void SetOperationId(string operationId)
	{
		if (!ProtoPoolBase.CheckDefault(operationId))
		{
			this.operationId = operationId;
		}
	}

	public bool ShouldSerializeOperationId()
	{
		return __pbn__operationId != null;
	}

	public void ResetOperationId()
	{
		__pbn__operationId = null;
	}

	public void SetState(MailClaimAllState state)
	{
		if (!ProtoPoolBase.CheckDefault(in state))
		{
			this.state = state;
		}
	}

	public bool ShouldSerializeState()
	{
		return __pbn__state.HasValue;
	}

	public void ResetState()
	{
		__pbn__state = null;
	}

	public void SetCode(MailOperationCode code)
	{
		if (!ProtoPoolBase.CheckDefault(in code))
		{
			this.code = code;
		}
	}

	public bool ShouldSerializeCode()
	{
		return __pbn__code.HasValue;
	}

	public void ResetCode()
	{
		__pbn__code = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetRequestSeq();
		ResetOperationId();
		ResetState();
		ResetCode();
	}
}
