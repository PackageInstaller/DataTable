using System;
using System.Collections.Generic;
using Azur.Gameplay.CommonAction;
using Azur.Gameplay.Log;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("WorldUnit")]
[Name("WorldNpc 设置STP状态", 0)]
[Description("WorldNpc 设置STP状态")]
public class ExecuteWorldUnitSTPState : ActionTask
{
	private Action m_OnSTPStateComplete;

	public BBParameter<int> stpId;

	public BBParameter<List<CommonActionDataBase>> stpActions;

	public BBParameter<bool> isRandomAction;

	public BBParameter<float> stateDuration;

	protected override void OnExecute()
	{
		if (m_OnSTPStateComplete == null)
		{
			m_OnSTPStateComplete = OnSTPStateComplete;
		}
		if (!(AzurWorld.worldUnitMgr.GetWorldUnit(unitId) is WorldNpc worldNpc))
		{
			MJLog.LogError("设置STP状态 ExecuteWorldUnitSTPState: Target is null or not WorldNpc: unitId: {0}", unitId, ELogModule.Graph);
			EndAction();
		}
		else if (stpId.value == 0)
		{
			EndAction();
		}
		else
		{
			worldNpc.StartSTPState(stpId.value, stateDuration.value, stpActions.value, isRandomAction.value, m_OnSTPStateComplete);
		}
	}

	protected override void OnStop()
	{
		if (AzurWorld.worldUnitMgr.GetWorldUnit(unitId) is WorldNpc worldNpc)
		{
			worldNpc.PropertyVariable.SetRuntimeData("isFirstSpecialSTP", value: false);
			worldNpc.TryStopSTPState();
		}
	}

	private void OnSTPStateComplete()
	{
		EndAction();
	}
}
