namespace CSnap.UIFramework;

public interface IWindowProperties : IScreenProperties
{
	WindowPriority WindowQueuePriority { get; set; }

	bool HideOnForegroundLost { get; set; }

	bool IsPopup { get; set; }

	bool SuppressPrefabProperties { get; set; }

	bool IsUnique { get; set; }

	bool SkipCloseEnStack { get; set; }
}
