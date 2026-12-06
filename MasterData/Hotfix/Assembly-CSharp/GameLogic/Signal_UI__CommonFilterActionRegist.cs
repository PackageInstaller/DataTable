using System;
using System.Collections.Generic;
using GameLogic.UI;

namespace GameLogic;

public delegate void Signal_UI__CommonFilterActionRegist(Action<byte, List<SortType>, SortOrder, byte> filterAction, Action resetAction, Action<bool, bool> hiddenAction);
