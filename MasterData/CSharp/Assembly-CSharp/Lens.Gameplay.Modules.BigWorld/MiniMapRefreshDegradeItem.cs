using Lens.Gameplay.UI;

namespace Lens.Gameplay.Modules.BigWorld;

public class MiniMapRefreshDegradeItem : IWorldDegradeItem
{
	private bool m_isDegrading;

	private int m_snapshotInterval;

	public string name => "D10-MiniMapRefresh";

	public Macro.EWorldDegradeSlot slot => Macro.EWorldDegradeSlot.MiniMapRefresh;

	public EWorldDegradeTiming timing => EWorldDegradeTiming.EnterBattle;

	public bool isDegrading => m_isDegrading;

	public void EnterDegrade(int degradeParam)
	{
		if (!m_isDegrading)
		{
			m_snapshotInterval = MiniMapRefreshController.refreshInterval;
			MiniMapRefreshController.SetDegradeParam(degradeParam);
			m_isDegrading = true;
		}
	}

	public void ExitDegrade()
	{
		if (m_isDegrading)
		{
			m_isDegrading = false;
			MiniMapRefreshController.RestoreFullFrame();
		}
	}
}
