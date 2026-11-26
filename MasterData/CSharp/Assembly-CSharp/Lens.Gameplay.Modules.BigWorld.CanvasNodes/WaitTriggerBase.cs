using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

public abstract class WaitTriggerBase : ActionTask
{
	[Name("显示UI", 999)]
	public bool ShowUI;

	[Name("阶段", 999)]
	[ShowIf("ShowUI", 1, false)]
	public int stage;

	[Name("引导ID", 999)]
	[ShowIf("ShowUI", 1, false)]
	public int id;

	[Name("需要执行次数", 999)]
	public int count;

	[Name("最大等待时间", 999)]
	public float maxWaitTime = -1f;

	private int m_counter;

	[Name("完成", 999)]
	public BBParameter<bool> result = new BBParameter<bool>
	{
		useBlackboard = true
	};

	protected sealed override void OnExecute()
	{
		m_counter = 0;
		if (ShowUI)
		{
			EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.DungeonConditionBattle, VarList.Get() < stage < id < count < m_counter);
		}
		OnRegister();
	}

	protected sealed override void OnStop()
	{
		OnUnregister();
	}

	protected override void OnUpdate()
	{
		if (maxWaitTime > 0f && elapsedTime >= maxWaitTime)
		{
			if (result.isDefined)
			{
				result.value = true;
			}
			EndAction(success: true);
		}
	}

	protected virtual void Trigger()
	{
		m_counter++;
		if (ShowUI)
		{
			EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.DungeonConditionBattle, VarList.Get() < stage < id < count < m_counter);
		}
		if (m_counter >= count)
		{
			if (result.isDefined)
			{
				result.value = true;
			}
			EndAction(success: true);
		}
	}

	protected abstract void OnRegister();

	protected abstract void OnUnregister();
}
