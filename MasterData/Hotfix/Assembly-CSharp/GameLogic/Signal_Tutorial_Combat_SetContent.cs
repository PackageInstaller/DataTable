using GameLogic.UI;

namespace GameLogic;

public delegate void Signal_Tutorial_Combat_SetContent(int id, MaskParams maskParam, DialogParams dialogParam, string tips, bool pause, int closeType, float duration, bool skip, string endGoto);
