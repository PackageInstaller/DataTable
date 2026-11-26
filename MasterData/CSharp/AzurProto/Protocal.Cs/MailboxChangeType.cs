using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum MailboxChangeType
{
	[ProtoEnum(Name = "MAILBOX_CHANGE_TYPE_UNSPECIFIED")]
	MailboxChangeTypeUnspecified,
	[ProtoEnum(Name = "MAILBOX_CHANGE_TYPE_UPSERT")]
	MailboxChangeTypeUpsert,
	[ProtoEnum(Name = "MAILBOX_CHANGE_TYPE_DELETE")]
	MailboxChangeTypeDelete
}
