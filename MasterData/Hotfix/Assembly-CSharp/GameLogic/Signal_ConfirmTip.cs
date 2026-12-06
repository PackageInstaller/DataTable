using System;

namespace GameLogic;

public delegate void Signal_ConfirmTip(string text, string title, Action sure, bool clickSpace, string confirmStr);
