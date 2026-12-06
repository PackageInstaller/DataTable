using System;

namespace GameLogic;

public delegate void Signal_FlashScreen_NeedDownload(bool need, bool fix, float size, Action confirm, Action cancel);
