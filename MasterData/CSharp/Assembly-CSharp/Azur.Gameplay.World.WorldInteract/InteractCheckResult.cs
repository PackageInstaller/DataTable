namespace Azur.Gameplay.World.WorldInteract;

internal readonly struct InteractCheckResult
{
	public static InteractCheckResult Allowed => new InteractCheckResult(InteractBlockReason.None);

	public bool IsAllowed => BlockReason == InteractBlockReason.None;

	public InteractBlockReason BlockReason { get; }

	public InteractCheckResult(InteractBlockReason blockReason)
	{
		BlockReason = blockReason;
	}
}
