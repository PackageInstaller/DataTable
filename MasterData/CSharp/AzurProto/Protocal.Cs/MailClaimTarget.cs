using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MailClaimTarget : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__mailId;

	private byte[] __pbn__claimId;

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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMailId();
		ResetClaimId();
	}
}
