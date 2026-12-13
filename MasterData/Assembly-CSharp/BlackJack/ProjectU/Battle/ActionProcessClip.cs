using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ActionProcessClip : ProcessClip
{
	protected ActionProcess m_actionProcess;

	public bool isScenePerformance = true;

	public ActionProcess diagnosticProcess => m_actionProcess;

	public void SetActionProcess(ActionProcess _1)
	{
		m_actionProcess = _1;
	}

	public override void OnRelease()
	{
		isScenePerformance = true;
		base.OnRelease();
		m_actionProcess = null;
	}
}
