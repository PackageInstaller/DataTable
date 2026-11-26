namespace Lens.Gameplay.Modules.Story.NpcDialog;

public abstract class NpcDialogProcess
{
	private bool _isApplyComplete;

	private bool _isRevertComplete;

	public bool IsApplied { get; private set; }

	public bool IsReverted { get; private set; }

	public bool IsApplyComplete
	{
		get
		{
			return _isApplyComplete;
		}
		protected set
		{
			_ = !_isApplyComplete & value;
			_isApplyComplete = value;
		}
	}

	public bool IsRevertComplete
	{
		get
		{
			return _isRevertComplete;
		}
		protected set
		{
			_ = !_isRevertComplete & value;
			_isRevertComplete = value;
		}
	}

	public void Apply(NpcDialogController controller)
	{
		IsApplied = true;
		IsApplyComplete = false;
		OnApply(controller);
	}

	public void ApplyUpdate(NpcDialogController controller, float deltaTime)
	{
		OnApplyUpdate(controller, deltaTime);
	}

	protected abstract void OnApply(NpcDialogController controller);

	protected virtual void OnApplyUpdate(NpcDialogController controller, float deltaTime)
	{
		IsApplyComplete = true;
	}

	public void Revert(NpcDialogController controller)
	{
		IsReverted = true;
		IsRevertComplete = false;
		OnRevert(controller);
	}

	public void RevertUpdate(NpcDialogController controller, float deltaTime)
	{
		OnRevertUpdate(controller, deltaTime);
	}

	protected abstract void OnRevert(NpcDialogController controller);

	protected virtual void OnRevertUpdate(NpcDialogController controller, float deltaTime)
	{
		IsRevertComplete = true;
	}

	public void ForceRevert(NpcDialogController controller)
	{
		if (IsApplied && !IsReverted)
		{
			Revert(controller);
			IsRevertComplete = true;
		}
	}
}
