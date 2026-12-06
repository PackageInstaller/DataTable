using System.Collections.Generic;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;

namespace GameLogic;

public delegate void Signal_Combat__SwitchSkills(DCombater in_combater, Dictionary<ControlButton, Skill> in_skills);
