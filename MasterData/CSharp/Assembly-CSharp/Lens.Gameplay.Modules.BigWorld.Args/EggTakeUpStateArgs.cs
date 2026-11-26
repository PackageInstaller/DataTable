namespace Lens.Gameplay.Modules.BigWorld.Args;

public class EggTakeUpStateArgs : IFsmArgs
{
	public int eggEntityId;

	public void SetData(EggTakeUpStateArgs args)
	{
		eggEntityId = args.eggEntityId;
	}

	public override void OnReset()
	{
		eggEntityId = -1;
	}
}
