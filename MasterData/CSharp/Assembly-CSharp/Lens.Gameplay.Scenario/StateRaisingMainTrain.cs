using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Scenario;

public class StateRaisingMainTrain : StateBase
{
	private bool m_listener;

	public override void OnEnter()
	{
		if (!m_listener)
		{
			AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.VCRestGo, OnRestGo);
		}
		m_listener = true;
	}

	public override void OnExit()
	{
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.VCRestGo, OnRestGo);
		m_listener = false;
	}

	private void OnRestGo(EScenarioEvent id, VarList args)
	{
		machine.ChangeState(EStateType.StateResting);
	}
}
