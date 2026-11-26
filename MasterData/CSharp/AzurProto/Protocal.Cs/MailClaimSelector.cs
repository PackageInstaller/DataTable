using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum MailClaimSelector
{
	[ProtoEnum(Name = "MAIL_CLAIM_SELECTOR_UNSPECIFIED")]
	MailClaimSelectorUnspecified,
	[ProtoEnum(Name = "MAIL_CLAIM_SELECTOR_MAIL_IDS")]
	MailClaimSelectorMailIds
}
