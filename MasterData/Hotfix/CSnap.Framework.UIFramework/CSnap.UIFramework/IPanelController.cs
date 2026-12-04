namespace CSnap.UIFramework;

public interface IPanelController : IUIScreenController
{
	bool AlwaysPlayAnim { get; }

	IParameterData Data { get; }

	PanelPriority Priority { get; }

	InGameUILayer InGameUILayer { get; }

	void SetParentUI(string parentIds);
}
