using System;

namespace BlackJack.ProjectU.UI;

[Flags]
public enum BloodShowBit : byte
{
	Nothing = 0,
	SceneActorHide = 1,
	CastSkillHide = 2,
	TimelineHide = 4,
	BattleEventHide = 8,
	Drama = 0x10
}
