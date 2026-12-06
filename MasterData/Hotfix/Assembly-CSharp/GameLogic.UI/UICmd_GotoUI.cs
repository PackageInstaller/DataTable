using System;

namespace GameLogic.UI;

public delegate void UICmd_GotoUI(UIOpenOption option, Action finish, string[] uiList);
