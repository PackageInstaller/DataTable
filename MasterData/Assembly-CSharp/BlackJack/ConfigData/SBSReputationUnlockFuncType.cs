using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SBSReputationUnlockFuncType
{
	[OriginalName("SBSReputationUnlockFuncType_Unknow")]
	SBSReputationUnlockFuncType_Unknow,
	[OriginalName("SBSReputationUnlockFuncType_City")]
	SBSReputationUnlockFuncType_City,
	[OriginalName("SBSReputationUnlockFuncType_OrganSurgery")]
	SBSReputationUnlockFuncType_OrganSurgery,
	[OriginalName("SBSReputationUnlockFuncType_TuDiSlot")]
	SBSReputationUnlockFuncType_TuDiSlot,
	[OriginalName("SBSReputationUnlockFuncType_HuanShou")]
	SBSReputationUnlockFuncType_HuanShou
}
