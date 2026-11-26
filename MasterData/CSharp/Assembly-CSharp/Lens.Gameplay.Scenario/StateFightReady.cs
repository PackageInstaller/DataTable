using Azur.Gameplay.Core.Net;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.Scenario;

public class StateFightReady : StateBase
{
	private int timerID;

	public override void OnEnter()
	{
		AzurWorld.scenarioManager.RuntimeData.SetRealTimeScore(0);
		int activityID = AzurWorld.scenarioManager.RuntimeData.ActivityID;
		int curTrialID = AzurWorld.scenarioManager.RuntimeData.GetCurTrialID();
		CSEnterCultTrial cSEnterCultTrial = ProtoFactory.Get<CSEnterCultTrial>();
		cSEnterCultTrial.activityId = (uint)activityID;
		cSEnterCultTrial.trialId = (uint)curTrialID;
		NetManager.SendMessage(CSProtoIDType.CSProtoEnterCultTrial, cSEnterCultTrial, (int id, object args) =>
		{
			if (id == 0)
			{
				machine.ChangeState(EStateType.StateFighting);
			}
			else
			{
				machine.ChangeState(EStateType.StateRaisingMainTrial);
			}
		});
	}

	public override void OnExit()
	{
	}
}
