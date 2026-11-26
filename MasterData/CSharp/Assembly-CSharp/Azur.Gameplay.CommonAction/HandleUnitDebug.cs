using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.CommonAction;

public class HandleUnitDebug : BaseCommonAction
{
	private string extraDesc;

	protected override void OnExecute()
	{
		HandleUnitDebugData handleUnitDebugData = GetConfigData<HandleUnitDebugData>();
		if (handleUnitDebugData == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		extraDesc = handleUnitDebugData.extraDesc;
		if (m_CommonBlackBoard.GetValue<List<IAreaUint>>("listIAreaUnit", out var value) && value != null)
		{
			foreach (IAreaUint item in value)
			{
				_ = item;
			}
		}
		SetStatus(ECommonActionStatus.Success);
	}

	protected override void OnUpdate(float deltaTime)
	{
	}

	protected override void OnStop()
	{
	}
}
