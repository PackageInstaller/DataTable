using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BuffShowType
{
	[OriginalName("BuffShowType_Hide")]
	BuffShowType_Hide,
	[OriginalName("BuffShowType_Normal")]
	BuffShowType_Normal,
	[OriginalName("BuffShowType_HideIcon")]
	BuffShowType_HideIcon
}
