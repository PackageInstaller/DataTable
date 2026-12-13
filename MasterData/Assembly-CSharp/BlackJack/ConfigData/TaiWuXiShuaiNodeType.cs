using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum TaiWuXiShuaiNodeType
{
	[OriginalName("TaiWuXiShuaiNodeType_Unknow")]
	TaiWuXiShuaiNodeType_Unknow,
	[OriginalName("TaiWuXiShuaiNodeType_Catch")]
	TaiWuXiShuaiNodeType_Catch,
	[OriginalName("TaiWuXiShuaiNodeType_Master")]
	TaiWuXiShuaiNodeType_Master,
	[OriginalName("TaiWuXiShuaiNodeType_Treasure")]
	TaiWuXiShuaiNodeType_Treasure
}
