namespace Lens.Gameplay.Modules.BigWorld;

public class WorldPuzzleOperateArgs : BaseTransmitArgs
{
	public EWorldPuzzleOperateType operateType;

	public override void OnReset()
	{
		base.OnReset();
		operateType = EWorldPuzzleOperateType.None;
	}
}
