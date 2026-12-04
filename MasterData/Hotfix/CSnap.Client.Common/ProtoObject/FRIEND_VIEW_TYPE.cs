using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum FRIEND_VIEW_TYPE
{
	[OriginalName("VIEW_FRIEND")]
	ViewFriend,
	[OriginalName("VIEW_BLACK")]
	ViewBlack,
	[OriginalName("VIEW_RECOMMEND")]
	ViewRecommend,
	[OriginalName("VIEW_APPLY")]
	ViewApply,
	[OriginalName("VIEW_RECENT_BATTLE")]
	ViewRecentBattle
}
