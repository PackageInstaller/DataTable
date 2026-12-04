namespace CSnap.Client;

public abstract class CommandGroupAvailabilityBase
{
	public abstract bool IsAvailable { get; }

	public virtual void OnAttach(CommandGroup group)
	{
	}

	public virtual void OnDetach()
	{
	}

	public virtual void OnRefresh()
	{
	}
}
