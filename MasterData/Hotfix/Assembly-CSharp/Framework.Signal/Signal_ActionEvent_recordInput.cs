using System.Collections.Generic;

namespace Framework.Signal;

public delegate void Signal_ActionEvent_recordInput(ActionData in_data, float in_recordSec, Dictionary<int, int> in_translateMap);
