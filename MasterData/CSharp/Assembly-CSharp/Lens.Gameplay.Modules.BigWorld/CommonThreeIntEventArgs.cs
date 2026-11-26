namespace Lens.Gameplay.Modules.BigWorld;

public class CommonThreeIntEventArgs : CommonTwoIntEventArgs
{
	public int int3Arg;

	public override void OnReset()
	{
		base.OnReset();
		int3Arg = 0;
	}
}
