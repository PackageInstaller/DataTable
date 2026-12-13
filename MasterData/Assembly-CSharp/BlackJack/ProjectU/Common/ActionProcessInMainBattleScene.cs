using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessInMainBattleScene : ActionProcess
{
	public ActionProcessInMainBattleScene(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_ProcessInMainBattleScene;
	}

	public override string ToString()
	{
		return $"{base.ToString()}";
	}
}
