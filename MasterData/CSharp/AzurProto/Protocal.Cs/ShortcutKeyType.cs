using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum ShortcutKeyType
{
	[ProtoEnum(Name = "SKT_Item")]
	SKTItem = 1
}
