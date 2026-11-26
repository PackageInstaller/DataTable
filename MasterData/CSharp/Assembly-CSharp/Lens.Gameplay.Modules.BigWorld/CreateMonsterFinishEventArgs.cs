namespace Lens.Gameplay.Modules.BigWorld;

public class CreateMonsterFinishEventArgs : BaseEventArgs
{
	public new int entityId;

	public int waveId;

	public override void OnReset()
	{
		waveId = 0;
		entityId = 0;
		base.OnReset();
	}
}
