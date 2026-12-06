using System.Collections.Generic;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic;

public delegate void Signal_Flush_Talent_RefreshTalentAttr(CharacterAttribute attrs, List<Skill> skills);
