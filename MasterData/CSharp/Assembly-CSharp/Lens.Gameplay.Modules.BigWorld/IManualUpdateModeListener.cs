namespace Lens.Gameplay.Modules.BigWorld;

public interface IManualUpdateModeListener
{
	int ManualUpdateModeListenerIndex { get; set; }

	void OnManualUpdateModeChanged(bool isOpen);
}
