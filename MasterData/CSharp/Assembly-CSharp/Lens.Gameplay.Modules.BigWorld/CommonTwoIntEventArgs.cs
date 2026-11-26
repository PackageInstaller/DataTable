namespace Lens.Gameplay.Modules.BigWorld;

public class CommonTwoIntEventArgs : BaseEventArgs
{
	public int int1Arg;

	public int int2Arg;

	public override void OnReset()
	{
		int1Arg = 0;
		int2Arg = 0;
		base.OnReset();
	}
}
