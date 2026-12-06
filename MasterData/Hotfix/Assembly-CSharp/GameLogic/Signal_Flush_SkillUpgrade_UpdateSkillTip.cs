using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;

namespace GameLogic;

public delegate void Signal_Flush_SkillUpgrade_UpdateSkillTip(GameData_Skill rootSkill, Skill skill, bool isOut);
