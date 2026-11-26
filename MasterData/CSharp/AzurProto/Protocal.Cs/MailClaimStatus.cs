using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum MailClaimStatus
{
	[ProtoEnum(Name = "MAIL_CLAIM_STATUS_UNSPECIFIED")]
	MailClaimStatusUnspecified,
	[ProtoEnum(Name = "MAIL_CLAIM_STATUS_PREPARED")]
	MailClaimStatusPrepared,
	[ProtoEnum(Name = "MAIL_CLAIM_STATUS_PROCESSING")]
	MailClaimStatusProcessing,
	[ProtoEnum(Name = "MAIL_CLAIM_STATUS_SUCCEEDED")]
	MailClaimStatusSucceeded,
	[ProtoEnum(Name = "MAIL_CLAIM_STATUS_FAILED")]
	MailClaimStatusFailed
}
