using Lens.Framework.Managers;

namespace Azur.Gameplay.PlayerModule;

public abstract class RideStateBase
{
	public abstract EMountRideState StateType { get; }

	protected abstract bool ShouldForbidInput { get; }

	public virtual void OnEnter(MountComponent owner, bool isForced = false)
	{
		SetForbidInput(ShouldForbidInput);
	}

	public virtual void OnExit(MountComponent owner)
	{
	}

	public abstract bool CanTransitionTo(EMountRideState target);

	protected static void SetForbidInput(bool forbid)
	{
		InputManager.ForbidInput(forbid, InputManager.EForbidInputReason.MountRequest);
		InputManager.SetUIActionEnabled(!forbid);
	}
}
