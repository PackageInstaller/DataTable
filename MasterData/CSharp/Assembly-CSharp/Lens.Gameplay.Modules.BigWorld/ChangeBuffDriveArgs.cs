namespace Lens.Gameplay.Modules.BigWorld;

public class ChangeBuffDriveArgs : BaseDriveArgs
{
	public int caster;

	public int owner;

	public int buffId;

	public int guid;

	public int addTime;

	public int lastTime;

	public int overlay;

	public int hideTime;

	public bool isLocal;

	public bool isAll;

	public EBuffState buffState;

	public override void OnReset()
	{
		buffId = 0;
		buffState = EBuffState.None;
	}
}
