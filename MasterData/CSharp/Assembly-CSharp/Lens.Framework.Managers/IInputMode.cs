namespace Lens.Framework.Managers;

public interface IInputMode
{
	void Initialize();

	void OnInputControlMouse(bool bShowMouse);

	MouseControlToken OnInputControlCamera(bool isFollow, MouseControlSource eSource, object oOwner);

	void OnInputControlMove(bool isControl);
}
