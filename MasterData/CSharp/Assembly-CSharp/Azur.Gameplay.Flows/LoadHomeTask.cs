using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Flows;

public class LoadHomeTask : FlowTask
{
	private int m_loadCount;

	private int m_loadedCount;

	protected override void OnStart()
	{
		m_loadCount = AzurWorld.HomeMgr.InitHome();
	}

	protected override void OnUpdate()
	{
		m_loadedCount = AzurWorld.HomeMgr.GetLoadCount();
	}

	public override float GetTaskProgress()
	{
		if (m_loadedCount >= m_loadCount)
		{
			return 1f;
		}
		return (float)m_loadedCount / (float)m_loadCount;
	}

	public override bool IsTaskComplete()
	{
		return m_loadedCount >= m_loadCount;
	}

	protected override void ResetTask()
	{
		m_loadCount = 0;
		m_loadedCount = 0;
	}

	protected override void OnEnd()
	{
	}
}
