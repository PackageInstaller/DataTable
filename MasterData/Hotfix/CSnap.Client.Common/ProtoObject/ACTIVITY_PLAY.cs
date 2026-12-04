using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum ACTIVITY_PLAY
{
	[OriginalName("ACTIVITY_PLAY_NONE")]
	None,
	[OriginalName("AT_TASK")]
	AtTask,
	[OriginalName("AT_RANK")]
	AtRank,
	[OriginalName("AT_ONLINE_REWARD")]
	AtOnlineReward,
	[OriginalName("AT_BP")]
	AtBp,
	[OriginalName("AT_SHOP")]
	AtShop,
	[OriginalName("AT_SIGN")]
	AtSign,
	[OriginalName("AT_SUBSCRIBE")]
	AtSubscribe,
	[OriginalName("AT_CARD_COLLECT")]
	AtCardCollect,
	[OriginalName("AT_EXCLUSIVE_PROPS")]
	AtExclusiveProps,
	[OriginalName("AT_BATTLE_LIMIT_DROP")]
	AtBattleLimitDrop,
	[OriginalName("AT_SOCIAL_FISSION")]
	AtSocialFission
}
