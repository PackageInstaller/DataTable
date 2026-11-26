namespace Azur.Gameplay.UI;

public interface IBevSystem : IUISystem
{
	EUIStatus status { get; set; }

	bool bOpen { get; set; }

	bool bShow { get; set; }

	void OnPreOpen();

	void OnOpen();

	void OnShow();

	void OnHide();

	void OnClose();

	void OnTopChange();
}
