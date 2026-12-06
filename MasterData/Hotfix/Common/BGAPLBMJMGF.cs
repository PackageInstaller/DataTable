public enum BGAPLBMJMGF
{
	DelaySkillInterruptType_MakerDie = 1,
	DelaySkillInterruptType_BuffBreak = 2,
	DelaySkillInterruptType_MakerHPReduce = 4,
	DelaySkillInterruptType_TargetDie = 8,
	DelaySkillInterruptType_MakerHurt = 0x10,
	DelaySkillInterruptType_MakerNoEntity = 0x20,
	DelaySkillInterruptType_TargetNoEntity = 0x40,
	DelaySkillInterruptType_MakerWillZero = 0x80,
	DelaySkillInterruptType_TargetWillZero = 0x100,
	DelaySkillInterruptType_MakerGetBuffID = 0x200,
	DelaySkillInterruptType_AnyGetBuffID = 0x400,
	DelaySkillInterruptType_MakerGetBuffType = 0x800,
	DelaySkillInterruptType_AnyGetBuffType = 0x1000
}
