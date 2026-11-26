using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum FriendOPVal
{
	[ProtoEnum(Name = "FOT_None")]
	FOTNone,
	[ProtoEnum(Name = "FOT_Add")]
	FOTAdd,
	[ProtoEnum(Name = "FOT_Del")]
	FOTDel,
	[ProtoEnum(Name = "FOT_AllAgree")]
	FOTAllAgree,
	[ProtoEnum(Name = "FOT_AllDel")]
	FOTAllDel
}
