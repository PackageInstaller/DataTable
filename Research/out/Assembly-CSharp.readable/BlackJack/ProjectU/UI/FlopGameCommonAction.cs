using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FlopGameCommonAction : FlopGameAction
{
	protected FlopGameUITask m_gameTask;

	public FlopGameUITask GameTask
	{
		get
		{
			if (m_gameTask != null)
			{
				return m_gameTask;
			}
			m_gameTask = UIUtility.FindUITaskWithType<FlopGameUITask>();
			return m_gameTask;
		}
	}

	protected override void OnStart()
	{
		End();
	}

	protected override void OnEnd()
	{
		m_gameTask = null;
	}
}
