using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum TaiWuXiShuaiCricketType
{
	[OriginalName("TaiWuXiShuaiCricketType_Unknow")]
	TaiWuXiShuaiCricketType_Unknow,
	[OriginalName("TaiWuXiShuaiCricketType_Normal")]
	TaiWuXiShuaiCricketType_Normal,
	[OriginalName("TaiWuXiShuaiCricketType_TrueColor")]
	TaiWuXiShuaiCricketType_TrueColor,
	[OriginalName("TaiWuXiShuaiCricketType_Rare")]
	TaiWuXiShuaiCricketType_Rare
}
