using System;

namespace Lens.Gameplay.UI.BlackMask;

public sealed class BlackMaskHandle
{
	internal bool AppliedInputLock;

	internal bool AppliedTimeLock;

	internal bool AppliedCursorLock;

	internal bool AppliedAIPause;

	internal int TimeoutTimerId = -1;

	public long HandleId { get; internal set; }

	public EBlackMaskState State { get; internal set; }

	public int CreatedFrame { get; internal set; }

	public float CreatedRealtime { get; internal set; }

	public BlackMaskSpec Spec { get; internal set; }

	public EBlackMaskSource Source => Spec?.Source ?? EBlackMaskSource.Other;

	public EBlackMaskSlotType SlotType => Spec?.SlotType ?? EBlackMaskSlotType.Unified;

	public int Priority => Spec?.Priority ?? 0;

	public BlackMaskTiming ResolvedTiming => Spec?.Timing ?? BlackMaskTiming.Zero;

	public void Close(string reason = "Close", float? fadeOutOverride = null, Action<bool> onClosed = null, bool isContinuous = false)
	{
		BlackMaskManager.CloseHandle(this, reason, fadeOutOverride, onClosed, isContinuous);
	}
}
