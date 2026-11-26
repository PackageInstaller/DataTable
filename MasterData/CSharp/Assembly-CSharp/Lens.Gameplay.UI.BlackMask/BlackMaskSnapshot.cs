namespace Lens.Gameplay.UI.BlackMask;

public sealed class BlackMaskSnapshot
{
	public BlackMaskHandle ActiveHandle;

	public BlackMaskSpec[] WaitingQueue;

	public EBlackMaskRuntimeState RuntimeState;

	public BlackMaskRecord[] RecentRecords;

	public bool IsInputLocked;

	public bool IsTimeLocked;

	public bool IsAIPaused;
}
