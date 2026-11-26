using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum MailListType
{
	[ProtoEnum(Name = "MAIL_LIST_TYPE_UNSPECIFIED")]
	MailListTypeUnspecified,
	[ProtoEnum(Name = "MAIL_LIST_TYPE_ALL")]
	MailListTypeAll,
	[ProtoEnum(Name = "MAIL_LIST_TYPE_UNREAD")]
	MailListTypeUnread,
	[ProtoEnum(Name = "MAIL_LIST_TYPE_FAVORITE")]
	MailListTypeFavorite
}
