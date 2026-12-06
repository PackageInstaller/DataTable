using System.Collections.Generic;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic;

public delegate void Signal_Flush_SkillUpgrade_UpdateBaseInfo(Buddy dataCharacter, List<Skill> skills);
