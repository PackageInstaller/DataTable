namespace Lens.Gameplay.Modules.BigWorld;

public class SceneBorderTransferCountdownArgs : BaseEventArgs
{
	public int posId;

	public bool isTransfer;

	public float countdown;

	public override void OnReset()
	{
		posId = 0;
		isTransfer = false;
		countdown = 0f;
		base.OnReset();
	}
}
