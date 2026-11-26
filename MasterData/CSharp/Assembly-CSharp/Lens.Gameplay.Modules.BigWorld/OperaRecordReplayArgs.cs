namespace Lens.Gameplay.Modules.BigWorld;

public class OperaRecordReplayArgs : BaseTransmitArgs
{
	public bool isStart;

	public int playbackId;

	public override void OnReset()
	{
		isStart = false;
		playbackId = 0;
	}
}
