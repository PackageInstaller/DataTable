namespace Lens.Gameplay.Modules.BigWorld;

public class ReplayInputKeyArgs : BaseTransmitArgs
{
	public RecordInputManager.FrameOperaRecordInfo recordInfo;

	public override void OnReset()
	{
		recordInfo = null;
		base.OnReset();
	}
}
