using System.Collections.Generic;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;

namespace GameLogic;

public delegate void Signal_Flush_SuitReroll_UpdateSuitAttrOri(CharacterAttribute total, List<VecStr2> attr);
