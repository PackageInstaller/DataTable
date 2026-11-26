using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum MailType
{
	[ProtoEnum(Name = "PLAYER")]
	Player,
	[ProtoEnum(Name = "SYSTEM")]
	System,
	[ProtoEnum(Name = "REWARD")]
	Reward,
	[ProtoEnum(Name = "GIFTCODE")]
	Giftcode,
	[ProtoEnum(Name = "SHOPREWARD")]
	Shopreward,
	[ProtoEnum(Name = "EVENT_NOTIFY")]
	EventNotify,
	[ProtoEnum(Name = "WEB_ACTIVITY_REWARD")]
	WebActivityReward
}
