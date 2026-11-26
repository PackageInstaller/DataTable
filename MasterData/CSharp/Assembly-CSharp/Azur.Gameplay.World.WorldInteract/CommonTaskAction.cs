using Azur.Gameplay.FunctionJump;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.WorldElapse;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.World.WorldInteract;

public class CommonTaskAction : WorldInteractActionBase
{
	private readonly int m_FunctionId = 30001;

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		m_TarHandle = GetHostEntityHandle();
	}

	protected override void OnDestroy()
	{
		FunctionJumpManager.Instance.Close(m_FunctionId);
		base.OnDestroy();
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		if (base.CanTrigger(inRange, data) && !FunctionJumpManager.Instance.IsForbid(m_FunctionId))
		{
			return !AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.AzurWorld);
		}
		return false;
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if ((uint)(reason - 1) <= 1u)
		{
			FunctionJumpManager.Instance.Open(m_FunctionId, (FunctionJumpAction action) =>
			{
				action.OnOpen = ExecuteCommonTask;
				action.OnInterrupted = AbortCommonTask;
			});
		}
	}

	private void ExecuteCommonTask()
	{
		RegisterWorldEvent(m_TarHandle, EWorldEvent.OnRemoveInteract, OnCommonUnregister);
	}

	private void AbortCommonTask()
	{
		UnregisterWorldEvent(EWorldEvent.OnRemoveInteract);
		FunctionJumpManager.Instance.Close(m_FunctionId);
	}
}
