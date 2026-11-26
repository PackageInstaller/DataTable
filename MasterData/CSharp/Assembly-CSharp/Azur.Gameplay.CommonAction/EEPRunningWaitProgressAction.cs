using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.CommonAction;

public class EEPRunningWaitProgressAction : EEPCommonActionBase
{
	private int m_CallbackId = -1;

	protected override void OnExecute()
	{
		base.OnExecute();
		if (GetConfigEEPData<EEPRunningWaitProgressActionData>() == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		if (AzurWorld.EEPMgr == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		uint eEPUnitID = GetEEPUnitID();
		if (eEPUnitID == 0)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		if (AzurWorld.EEPMgr.TryConsumeEEPProgress(eEPUnitID))
		{
			SetStatus(ECommonActionStatus.Success);
			return;
		}
		m_CallbackId = AzurWorld.EEPMgr.RegisterEEPProgressCallback(eEPUnitID, OnProgress);
		if (m_CallbackId < 0)
		{
			SetStatus(ECommonActionStatus.Fail);
		}
		else
		{
			SetStatus(ECommonActionStatus.Running);
		}
	}

	private void OnProgress(uint uniqueId)
	{
		uint eEPUnitID = GetEEPUnitID();
		if (eEPUnitID == 0)
		{
			SetStatus(ECommonActionStatus.Fail);
		}
		else if (uniqueId == eEPUnitID)
		{
			m_CallbackId = -1;
			SetStatus(ECommonActionStatus.Success);
		}
	}

	protected override void OnStop()
	{
		if (m_CallbackId >= 0 && AzurWorld.EEPMgr != null)
		{
			AzurWorld.EEPMgr.UnregisterEEPProgressCallback(m_CallbackId);
			m_CallbackId = -1;
		}
		base.OnStop();
	}
}
