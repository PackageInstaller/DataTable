namespace Lens.Gameplay.Modules.BigWorld;

public class SetWeakReactionParamArgs : BaseTransmitArgs
{
	public float cd;

	public float radius;

	public override void OnReset()
	{
		cd = 0f;
		radius = 0f;
	}
}
