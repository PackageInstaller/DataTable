namespace CSnap.UIFramework;

public interface IHudStateMaskInterface
{
	bool IsDirtyByHudStateChange { get; set; }

	void OnMonitoredHudStateChange();
}
