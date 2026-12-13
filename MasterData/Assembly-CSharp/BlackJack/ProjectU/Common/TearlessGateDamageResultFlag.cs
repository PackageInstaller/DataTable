using System;

namespace BlackJack.ProjectU.Common;

[Serializable]
[Flags]
public enum TearlessGateDamageResultFlag
{
	TearlessGateDamageResultFlag_Critical = 1,
	TearlessGateDamageResultFlag_Miss = 2,
	TearlessGateDamageResultFlag_Immune = 4,
	TearlessGateDamageResultFlag_TriggerDeadProtect = 8,
	TearlessGateDamageResultFlag_TriggerHpProtect = 0x10,
	TearlessGateDamageResultFlag_Death = 0x20,
	TearlessGateDamageResultFlag_TriggerDamageProtect = 0x40
}
