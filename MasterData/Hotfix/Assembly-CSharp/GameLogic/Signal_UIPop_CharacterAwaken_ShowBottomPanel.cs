using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic;

public delegate void Signal_UIPop_CharacterAwaken_ShowBottomPanel(bool show, Buddy in_buddy, GameData_CharacterAwaken awakenData);
