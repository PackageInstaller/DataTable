using Lens.Framework;
using YooAsset.RuntimeCache;

namespace Lens.Gameplay.Modules.BigWorld;

public class LoadThrottleDegradeItem : IWorldDegradeItem
{
	private bool m_isDegrading;

	private bool m_unloadPaused;

	private double m_snapshotUnloadMaxTime;

	public string name => "D9-LoadThrottle";

	public Macro.EWorldDegradeSlot slot => Macro.EWorldDegradeSlot.LoadThrottle;

	public EWorldDegradeTiming timing => EWorldDegradeTiming.StartBattle;

	public bool isDegrading => m_isDegrading;

	public void EnterDegrade(int degradeParam)
	{
		if (m_isDegrading)
		{
			return;
		}
		m_snapshotUnloadMaxTime = YooRecord.UnloadOperationMaxTime;
		if (!(m_snapshotUnloadMaxTime <= 0.0))
		{
			int num = WorldDegradeParam.Clamp(degradeParam);
			bool flag = num == 0;
			AzurAssets.SetOperationSystemMaxTimeSlice(unloadOperationMaxTime: m_snapshotUnloadMaxTime * (double)num / 100.0, instantiateOperationMaxTime: YooRecord.InstantiateOperationMaxTime, loadOperationMaxTime: YooRecord.LoadOperationMaxTime, invokeOperationMaxTime: YooRecord.InvokeOperationMaxTime);
			if (flag)
			{
				AzurAssets.SetUnloadStatus(pause: true);
				m_unloadPaused = true;
			}
			m_isDegrading = true;
		}
	}

	public void ExitDegrade()
	{
		if (m_isDegrading)
		{
			m_isDegrading = false;
			AzurAssets.SetOperationSystemMaxTimeSlice(YooRecord.InstantiateOperationMaxTime, YooRecord.LoadOperationMaxTime, YooRecord.InvokeOperationMaxTime, m_snapshotUnloadMaxTime);
			if (m_unloadPaused)
			{
				m_unloadPaused = false;
				AzurAssets.SetUnloadStatus(pause: false);
			}
		}
	}
}
