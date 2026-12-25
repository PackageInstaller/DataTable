using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum PassiveMoveType
{
	[OriginalName("PassiveMoveType_None")]
	PassiveMoveType_None,
	[OriginalName("PassiveMoveType_Push")]
	PassiveMoveType_Push,
	[OriginalName("PassiveMoveType_Draw")]
	PassiveMoveType_Draw,
	[OriginalName("PassiveMoveType_AttractNearby")]
	PassiveMoveType_AttractNearby,
	[OriginalName("PassiveMoveType_RandomShift")]
	PassiveMoveType_RandomShift,
	[OriginalName("PassiveMoveType_Exchange")]
	PassiveMoveType_Exchange,
	[OriginalName("PassiveMoveType_CrossPushBySkillSelectGrid")]
	PassiveMoveType_CrossPushBySkillSelectGrid,
	[OriginalName("PassiveMoveType_PushByGuardAttack")]
	PassiveMoveType_PushByGuardAttack,
	[OriginalName("PassiveMoveType_PushBySkillDirection")]
	PassiveMoveType_PushBySkillDirection,
	[OriginalName("PassiveMoveType_DrawBySkillDirection")]
	PassiveMoveType_DrawBySkillDirection,
	[OriginalName("PassiveMoveType_PushBothSidesX")]
	PassiveMoveType_PushBothSidesX,
	[OriginalName("PassiveMoveType_PushBothSidesY")]
	PassiveMoveType_PushBothSidesY,
	[OriginalName("PassiveMoveType_RepulseDirectionShift")]
	PassiveMoveType_RepulseDirectionShift,
	[OriginalName("PassiveMoveType_AttractDirectionShift")]
	PassiveMoveType_AttractDirectionShift,
	[OriginalName("PassiveMoveType_PushUpFromTargetPos")]
	PassiveMoveType_PushUpFromTargetPos,
	[OriginalName("PassiveMoveType_PushDownFromTargetPos")]
	PassiveMoveType_PushDownFromTargetPos,
	[OriginalName("PassiveMoveType_PushLeftFromTargetPos")]
	PassiveMoveType_PushLeftFromTargetPos,
	[OriginalName("PassiveMoveType_PushRightFromTargetPos")]
	PassiveMoveType_PushRightFromTargetPos,
	[OriginalName("PassiveMoveType_PushByVerticalDirection")]
	PassiveMoveType_PushByVerticalDirection,
	[OriginalName("PassiveMoveType_DrawByVerticalDirection")]
	PassiveMoveType_DrawByVerticalDirection,
	[OriginalName("PassiveMoveType_ReverseDirectionRepulseShift")]
	PassiveMoveType_ReverseDirectionRepulseShift,
	[OriginalName("PassiveMoveType_PushByVerticalDirectionVersion2")]
	PassiveMoveType_PushByVerticalDirectionVersion2,
	[OriginalName("PassiveMoveType_PushByStoredDir")]
	PassiveMoveType_PushByStoredDir,
	[OriginalName("PassiveMoveType_PushByRemainedDistance")]
	PassiveMoveType_PushByRemainedDistance
}
