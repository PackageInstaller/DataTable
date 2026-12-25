using System;

namespace BlackJack.ProjectU.Common;

[Flags]
public enum LogicEventCategory
{
	LogicEventCategory_Invalid = 0,
	LogicEventCategory_Skill = 1,
	LogicEventCategory_Battle = 2,
	LogicEventCategory_SkillAndBattle = LogicEventCategory_Skill | LogicEventCategory_Battle
}
