namespace Lens.Gameplay.UI.BlackMask;

public sealed class BlackMaskRecord
{
	public long SeqId;

	public int Frame;

	public float Realtime;

	public string EventType;

	public EBlackMaskSource Source;

	public EBlackMaskSlotType SlotType;

	public int Priority;

	public BlackMaskTiming RequestedTiming;

	public BlackMaskTiming ResolvedTiming;

	public string Reason;

	public bool CallbackSuccess;
}
