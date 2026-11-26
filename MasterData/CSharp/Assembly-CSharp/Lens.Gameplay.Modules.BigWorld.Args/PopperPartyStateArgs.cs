namespace Lens.Gameplay.Modules.BigWorld.Args;

public class PopperPartyStateArgs : IFsmArgs
{
	public ulong uniqueId;

	public void SetData(PopperPartyStateArgs args)
	{
		uniqueId = args.uniqueId;
	}

	public override void OnReset()
	{
		uniqueId = 0uL;
	}
}
