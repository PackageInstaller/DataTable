using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessInMainBattleScene : ActionProcess
{
	public ActionProcessInMainBattleScene(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_ProcessInMainBattleScene;
	}

	public override string ToString()
	{
		return $"{base.ToString()}";
	}
}
