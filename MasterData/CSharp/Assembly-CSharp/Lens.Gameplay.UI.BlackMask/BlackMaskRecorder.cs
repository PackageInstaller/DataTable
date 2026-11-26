namespace Lens.Gameplay.UI.BlackMask;

internal sealed class BlackMaskRecorder
{
	internal void Record(string eventType, BlackMaskSpec spec, string reason, EBlackMaskSource? sourceOverride = null)
	{
	}

	internal BlackMaskRecord MakeRecord(string eventType, BlackMaskSpec spec, string reason, EBlackMaskSource? sourceOverride = null)
	{
		return null;
	}

	internal BlackMaskRecord[] GetRecentRecords()
	{
		return null;
	}

	internal void Clear()
	{
	}
}
