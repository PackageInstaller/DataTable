using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum MailClaimAllState
{
	[ProtoEnum(Name = "MAIL_CLAIM_ALL_STATE_UNSPECIFIED")]
	MailClaimAllStateUnspecified,
	[ProtoEnum(Name = "MAIL_CLAIM_ALL_STATE_RUNNING")]
	MailClaimAllStateRunning,
	[ProtoEnum(Name = "MAIL_CLAIM_ALL_STATE_FINISHED")]
	MailClaimAllStateFinished,
	[ProtoEnum(Name = "MAIL_CLAIM_ALL_STATE_INTERRUPTED")]
	MailClaimAllStateInterrupted
}
