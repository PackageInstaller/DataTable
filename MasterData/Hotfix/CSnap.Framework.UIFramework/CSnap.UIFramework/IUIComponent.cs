namespace CSnap.UIFramework;

public interface IUIComponent
{
	IUIScreenController Window { get; }

	void Init();

	void Open();

	void Close();

	void UIUpdate();

	void UILateUpdate();

	void UIFixedUpdate();
}
