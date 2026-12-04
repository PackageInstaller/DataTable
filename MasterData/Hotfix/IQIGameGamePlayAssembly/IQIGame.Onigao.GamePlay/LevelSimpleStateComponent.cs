using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class LevelSimpleStateComponent : LevelEntityBaseComponent
{
	public EntityParamSwitchState switchState { get; private set; }

	public CfgLevelEntityState cfgEntityState { get; private set; }

	public int currentStateIndex { get; private set; }

	public float currentTimer { get; private set; }

	public float curStateTotalTime { get; private set; }

	public override uint MaxStore => 10u;

	public void InitSimpleStateEntity(EntityParamSwitchState switchState)
	{
		this.switchState = switchState;
		cfgEntityState = TableCenter.levelEntityState.Get(switchState.stateCid);
		if (cfgEntityState == null)
		{
			LogGame.LogError("[LevelSimpleStateComponent] entityState cfg is null,id:" + switchState.stateCid);
			return;
		}
		if (cfgEntityState.InitialState >= cfgEntityState.AnimAction.Count)
		{
			LogGame.LogError("[LevelSimpleStateComponent] init state over flow,id:" + switchState.stateCid);
		}
		currentStateIndex = cfgEntityState.InitialState;
		currentTimer = cfgEntityState.ElapsedTimeOnInit.MillisecToSec();
		SwitchState(cfgEntityState.InitialState);
	}

	private void SwitchState(int index)
	{
		curStateTotalTime = cfgEntityState.ActionDuration.get_Item(currentStateIndex).MillisecToSec();
		float normalizedTime = currentTimer / curStateTotalTime;
		PlayCurrentState(normalizedTime);
		MsgDispatcher.Broadcast(MsgEventType.Level_EntityStateChanged, entity, switchState, currentStateIndex);
	}

	private void PlayCurrentState(float normalizedTime)
	{
		entity.GetAnimationComponent()?.StartAnimAction(cfgEntityState.AnimAction.get_Item(currentStateIndex), -1f, normalizedTime, ignoreStateNotExistErr: false);
	}

	public override void OnUpdate(float deltaTime)
	{
		currentTimer += deltaTime;
		if (currentTimer >= curStateTotalTime)
		{
			currentStateIndex++;
			if (currentStateIndex >= cfgEntityState.AnimAction.Count)
			{
				currentStateIndex = 0;
			}
			currentTimer = 0f;
			SwitchState(currentStateIndex);
		}
	}

	public override void OnPoolReset()
	{
		entity = null;
		switchState = null;
		cfgEntityState = null;
		currentStateIndex = 0;
		currentTimer = 0f;
		curStateTotalTime = 0f;
	}
}
