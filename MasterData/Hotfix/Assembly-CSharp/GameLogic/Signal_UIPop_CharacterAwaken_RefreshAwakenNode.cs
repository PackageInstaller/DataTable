using System.Collections.Generic;
using GameLogic.Data;

namespace GameLogic;

public delegate void Signal_UIPop_CharacterAwaken_RefreshAwakenNode(List<GameData_CharacterAwaken> list, int awakenLevel, bool showRed, bool waitAnim);
