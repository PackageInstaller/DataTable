using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCMailClaimAllUpdate : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private string __pbn__operationId;

	private ulong? __pbn__updateSeq;

	private MailClaimAllState? __pbn__state;

	private MailOperationCode? __pbn__summaryCode;

	private bool? __pbn__hasPending;

	[ProtoMember(1, Name = "operation_id")]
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

	[ProtoMember(2, Name = "update_seq")]
	public ulong updateSeq
	{
		get
		{
			return __pbn__updateSeq.GetValueOrDefault();
		}
		set
		{
			__pbn__updateSeq = value;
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

	[ProtoMember(4, Name = "results")]
	public List<MailClaimResult> results { get; } = new List<MailClaimResult>();

	[ProtoMember(5, Name = "skipped_results")]
	public List<MailOperationResult> skippedResults { get; } = new List<MailOperationResult>();

	[ProtoMember(6, Name = "delta")]
	public MailboxDelta delta { get; set; }

	[ProtoMember(7, Name = "summary_code")]
	[DefaultValue(MailOperationCode.MailOperationOk)]
	public MailOperationCode summaryCode
	{
		get
		{
			return __pbn__summaryCode.GetValueOrDefault();
		}
		set
		{
			__pbn__summaryCode = value;
		}
	}

	[ProtoMember(8, Name = "has_pending")]
	public bool hasPending
	{
		get
		{
			return __pbn__hasPending == true;
		}
		set
		{
			__pbn__hasPending = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetUpdateSeq(ulong updateSeq)
	{
		if (!ProtoPoolBase.CheckDefault(updateSeq))
		{
			this.updateSeq = updateSeq;
		}
	}

	public bool ShouldSerializeUpdateSeq()
	{
		return __pbn__updateSeq.HasValue;
	}

	public void ResetUpdateSeq()
	{
		__pbn__updateSeq = null;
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

	public void SetSummaryCode(MailOperationCode summaryCode)
	{
		if (!ProtoPoolBase.CheckDefault(in summaryCode))
		{
			this.summaryCode = summaryCode;
		}
	}

	public bool ShouldSerializeSummaryCode()
	{
		return __pbn__summaryCode.HasValue;
	}

	public void ResetSummaryCode()
	{
		__pbn__summaryCode = null;
	}

	public void SetHasPending(bool hasPending)
	{
		if (!ProtoPoolBase.CheckDefault(hasPending))
		{
			this.hasPending = hasPending;
		}
	}

	public bool ShouldSerializeHasPending()
	{
		return __pbn__hasPending.HasValue;
	}

	public void ResetHasPending()
	{
		__pbn__hasPending = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetOperationId();
		ResetUpdateSeq();
		ResetState();
		foreach (MailClaimResult result in results)
		{
			if (result != null)
			{
				ProtoFactory.Recycle(result);
			}
		}
		results.Clear();
		foreach (MailOperationResult skippedResult in skippedResults)
		{
			if (skippedResult != null)
			{
				ProtoFactory.Recycle(skippedResult);
			}
		}
		skippedResults.Clear();
		if (delta != null)
		{
			ProtoFactory.Recycle(delta);
			delta = null;
		}
		ResetSummaryCode();
		ResetHasPending();
	}
}
