using System.Collections.Generic;
using GameLogic.Helper;

namespace Framework.Signal;

public delegate void Signal_ActionEvent_selfFrameJump(ActionData in_data, EnumFrameJumpCheckType in_checkType, List<VecStr2> in_condition, List<bool> in_consumeStamina);
