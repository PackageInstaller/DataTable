using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur.CommonUnitState;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class WorldItemStateInfo
{
	public ECommonUnitStateType StateType;

	public List<WorldItemPerformInfo> PerformInfoList = new List<WorldItemPerformInfo>();

	public List<WorldItemTransitionPerformInfo> TransitionPerformInfoList = new List<WorldItemTransitionPerformInfo>();
}
