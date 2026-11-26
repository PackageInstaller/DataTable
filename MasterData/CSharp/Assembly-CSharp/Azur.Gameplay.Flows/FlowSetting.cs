using System;
using System.Collections.Generic;

namespace Azur.Gameplay.Flows;

[Serializable]
public struct FlowSetting
{
	public EFlowType flowType;

	public List<EFlowTaskType> loadingTask;
}
