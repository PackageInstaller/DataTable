using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum MailCategory
{
	[ProtoEnum(Name = "MAIL_CATEGORY_UNSPECIFIED")]
	MailCategoryUnspecified,
	[ProtoEnum(Name = "MAIL_CATEGORY_PLAYER")]
	MailCategoryPlayer,
	[ProtoEnum(Name = "MAIL_CATEGORY_SYSTEM")]
	MailCategorySystem,
	[ProtoEnum(Name = "MAIL_CATEGORY_REWARD")]
	MailCategoryReward,
	[ProtoEnum(Name = "MAIL_CATEGORY_GIFTCODE")]
	MailCategoryGiftcode,
	[ProtoEnum(Name = "MAIL_CATEGORY_SHOP_REWARD")]
	MailCategoryShopReward,
	[ProtoEnum(Name = "MAIL_CATEGORY_EVENT_NOTIFY")]
	MailCategoryEventNotify
}
