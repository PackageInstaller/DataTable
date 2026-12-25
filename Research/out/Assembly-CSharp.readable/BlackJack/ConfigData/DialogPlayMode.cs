using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum DialogPlayMode
{
	[OriginalName("DialogPlayMode_Unknow")]
	DialogPlayMode_Unknow,
	[OriginalName("DialogPlayMode_Automatic")]
	DialogPlayMode_Automatic,
	[OriginalName("DialogPlayMode_Manual")]
	DialogPlayMode_Manual,
	[OriginalName("DialogPlayMode_Semiautomatic")]
	DialogPlayMode_Semiautomatic
}
