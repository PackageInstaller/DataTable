namespace CSnap.UIFramework;

public interface IWindowController : IUIScreenController
{
	bool HideOnForegroundLost { get; }

	bool IsPopup { get; }

	bool AlwaysPlayAnim { get; }

	bool SkipCloseEnStack { get; }

	bool IsUnique { get; }

	IParameterData Data { get; }

	WindowPriority WindowPriority { get; }
}
