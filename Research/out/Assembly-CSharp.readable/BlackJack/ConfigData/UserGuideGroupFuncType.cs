using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum UserGuideGroupFuncType
{
	[OriginalName("UserGuideGroupFuncType_Normal")]
	UserGuideGroupFuncType_Normal,
	[OriginalName("UserGuideGroupFuncType_Branch")]
	UserGuideGroupFuncType_Branch,
	[OriginalName("UserGuideGroupFuncType_NeverEnd")]
	UserGuideGroupFuncType_NeverEnd,
	[OriginalName("UserGuideGroupFuncType_Chapter")]
	UserGuideGroupFuncType_Chapter,
	[OriginalName("UserGuideGroupFuncType_SuperBranch")]
	UserGuideGroupFuncType_SuperBranch
}
