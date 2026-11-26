using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum ChatInfoType
{
	[ProtoEnum(Name = "CHAT_NORMAL")]
	ChatNormal,
	[ProtoEnum(Name = "CHAT_COMMON")]
	ChatCommon,
	[ProtoEnum(Name = "CHAT_EMOJI")]
	ChatEmoji
}
