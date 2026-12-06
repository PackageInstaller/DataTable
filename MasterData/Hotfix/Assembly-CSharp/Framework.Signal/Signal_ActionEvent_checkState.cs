using System.Collections.Generic;
using GameLogic.Helper;

namespace Framework.Signal;

public delegate void Signal_ActionEvent_checkState(ActionData in_data, EnumCheckType in_checkType, List<VecStr2> in_condition, string in_animName, int in_priority);
