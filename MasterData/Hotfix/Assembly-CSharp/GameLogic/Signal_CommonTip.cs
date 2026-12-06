using System;

namespace GameLogic;

public delegate void Signal_CommonTip(string text, string title, Action sure, Action cancel, bool clickSpace, string sureStr, string cancelStr);
