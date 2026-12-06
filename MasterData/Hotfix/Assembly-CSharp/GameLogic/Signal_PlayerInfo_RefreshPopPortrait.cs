using System.Collections.Generic;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic;

public delegate void Signal_PlayerInfo_RefreshPopPortrait(Player player, List<GameData_Portrait> listPortrait, List<GameData_Portrait> listBox, List<int> listOwn);
