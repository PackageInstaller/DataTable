using Azur.Gameplay.Core;

namespace Lens.Gameplay.Modules.BigWorld;

public class SmartGCDegradeItem : IWorldDegradeItem
{
	private bool m_isDegrading;

	private bool m_snapshotJumpAutoGC;

	public string name => "D8-SmartGC";

	public Macro.EWorldDegradeSlot slot => Macro.EWorldDegradeSlot.SmartGC;

	public EWorldDegradeTiming timing => EWorldDegradeTiming.EnterBattle;

	public bool isDegrading => m_isDegrading;

	public void EnterDegrade(int degradeParam)
	{
		if (!m_isDegrading)
		{
			SmartGC instance = SmartGC.Instance;
			if (instance != null)
			{
				m_snapshotJumpAutoGC = instance.b_JumpAutoGC;
				instance.b_JumpAutoGC = true;
				m_isDegrading = true;
			}
		}
	}

	public void ExitDegrade()
	{
		if (m_isDegrading)
		{
			m_isDegrading = false;
			SmartGC instance = SmartGC.Instance;
			if (instance != null)
			{
				instance.b_JumpAutoGC = m_snapshotJumpAutoGC;
			}
		}
	}
}
