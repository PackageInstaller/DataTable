using System.Collections.Generic;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic;

public delegate void Signal_Flush_Character__buddyList(List<GameData_CharacterPlayer> in_listAllBuddy, Buddy[] in_arrBuddy, GameData_CharacterPlayer in_defaultBuddyData);
