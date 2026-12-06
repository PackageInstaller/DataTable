using System.Collections.Generic;
using GameLogic.Helper;

namespace GameLogic;

public delegate void Signal_UI_UpgradeResult_RefreshPanel(string title, string desc, int levelBefore, int levelAfter, List<VecInt2> attrBefore, List<VecInt2> attrAfter);
