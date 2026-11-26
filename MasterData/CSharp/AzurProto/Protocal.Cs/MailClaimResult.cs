using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MailClaimResult : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__mailId;

	private byte[] __pbn__claimId;

	private MailOperationCode? __pbn__code;

	private MailClaimStatus? __pbn__status;

	private byte[] __pbn__detail;

	[ProtoMember(1, Name = "mail_id")]
	public ulong mailId
	{
		get
		{
			return __pbn__mailId.GetValueOrDefault();
		}
		set
		{
			__pbn__mailId = value;
		}
	}

	[ProtoMember(2, Name = "claim_id")]
	public byte[] claimId
	{
		get
		{
			return __pbn__claimId;
		}
		set
		{
			__pbn__claimId = value;
		}
	}

	[ProtoMember(3, Name = "code")]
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

	[ProtoMember(4, Name = "status")]
	[DefaultValue(MailClaimStatus.MailClaimStatusUnspecified)]
	public MailClaimStatus status
	{
		get
		{
			return __pbn__status.GetValueOrDefault();
		}
		set
		{
			__pbn__status = value;
		}
	}

	[ProtoMember(5, Name = "rewards")]
	public Rewards rewards { get; set; }

	[ProtoMember(6, Name = "detail")]
	public byte[] detail
	{
		get
		{
			return __pbn__detail;
		}
		set
		{
			__pbn__detail = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetMailId(ulong mailId)
	{
		if (!ProtoPoolBase.CheckDefault(mailId))
		{
			this.mailId = mailId;
		}
	}

	public bool ShouldSerializeMailId()
	{
		return __pbn__mailId.HasValue;
	}

	public void ResetMailId()
	{
		__pbn__mailId = null;
	}

	public void SetClaimId(byte[] claimId)
	{
		if (!ProtoPoolBase.CheckDefault(claimId))
		{
			this.claimId = claimId;
		}
	}

	public bool ShouldSerializeClaimId()
	{
		return __pbn__claimId != null;
	}

	public void ResetClaimId()
	{
		__pbn__claimId = null;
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

	public void SetStatus(MailClaimStatus status)
	{
		if (!ProtoPoolBase.CheckDefault(in status))
		{
			this.status = status;
		}
	}

	public bool ShouldSerializeStatus()
	{
		return __pbn__status.HasValue;
	}

	public void ResetStatus()
	{
		__pbn__status = null;
	}

	public void SetDetail(byte[] detail)
	{
		if (!ProtoPoolBase.CheckDefault(detail))
		{
			this.detail = detail;
		}
	}

	public bool ShouldSerializeDetail()
	{
		return __pbn__detail != null;
	}

	public void ResetDetail()
	{
		__pbn__detail = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMailId();
		ResetClaimId();
		ResetCode();
		ResetStatus();
		if (rewards != null)
		{
			ProtoFactory.Recycle(rewards);
			rewards = null;
		}
		ResetDetail();
	}
}
