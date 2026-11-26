namespace Lens.Gameplay.Modules.BigWorld;

public struct EffectLoadHandler
{
	public int requestHandle;

	public EStreamLoadPriority streamLoadPriority;

	public static EffectLoadHandler s_no_handler = new EffectLoadHandler
	{
		requestHandle = -1,
		streamLoadPriority = EStreamLoadPriority.PriorityLow
	};

	public bool IsValid()
	{
		return requestHandle > 0;
	}
}
