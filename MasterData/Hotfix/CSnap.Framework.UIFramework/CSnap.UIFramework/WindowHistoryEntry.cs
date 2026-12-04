namespace CSnap.UIFramework;

public struct WindowHistoryEntry(IWindowController screen, IWindowProperties properties, bool playAnim)
{
	public readonly IWindowController Screen = screen;

	public readonly IWindowProperties Properties = properties;

	public bool needPlayAnim = playAnim;

	public bool isUnique = screen.IsUnique;

	public bool isOpenInHistory = false;

	public void Open(bool playAnim)
	{
		Screen.Open(playAnim, Properties);
	}

	public void OpenInHistory(bool playAnim)
	{
		Screen.OpenInHistory(playAnim, Properties);
	}
}
