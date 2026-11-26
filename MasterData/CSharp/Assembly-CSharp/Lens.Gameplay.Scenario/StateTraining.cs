using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Lens.Gameplay.Scenario;

public class StateTraining : StateBase
{
	private int timerTrainingState_1;

	private int trainResult;

	public override void OnEnter()
	{
		MJLog.LogError("Training id not found", ELogModule.Scenario);
		machine.ChangeState(EStateType.StateMain);
	}

	public override void OnEnter(VarList varList)
	{
		SCActivityGrowUpTrainRsp sCActivityGrowUpTrainRsp = varList.GetObject(0) as SCActivityGrowUpTrainRsp;
		AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.CVTrainChoose, varList);
		trainResult = (int)sCActivityGrowUpTrainRsp.trainProbResult;
		timerTrainingState_1 = TimerMgr.instance.Once(OnTimerPending, 0.01f);
	}

	public override void OnExit()
	{
		TimerMgr.instance.Stop(timerTrainingState_1);
	}

	private void OnTimerPending(float t)
	{
		AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.CVTrainResult, VarList.Get().AddInt(trainResult));
	}
}
