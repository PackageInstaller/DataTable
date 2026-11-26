using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum MailDeleteSelector
{
	[ProtoEnum(Name = "MAIL_DELETE_SELECTOR_UNSPECIFIED")]
	MailDeleteSelectorUnspecified,
	[ProtoEnum(Name = "MAIL_DELETE_SELECTOR_MAIL_IDS")]
	MailDeleteSelectorMailIds,
	[ProtoEnum(Name = "MAIL_DELETE_SELECTOR_ALL_READ")]
	MailDeleteSelectorAllRead
}
