using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;

namespace GameLogic;

public delegate void Signal_Flush_TipSkill_RefreshUniSkillData(Skill skill, GameData_Character charData, bool active);
