using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ChasmNodeType
{
	[OriginalName("ChasmNodeType_None")]
	ChasmNodeType_None,
	[OriginalName("ChasmNodeType_Information")]
	ChasmNodeType_Information,
	[OriginalName("ChasmNodeType_Reward")]
	ChasmNodeType_Reward,
	[OriginalName("ChasmNodeType_Funciton")]
	ChasmNodeType_Funciton,
	[OriginalName("ChasmNodeType_BossReward")]
	ChasmNodeType_BossReward
}
