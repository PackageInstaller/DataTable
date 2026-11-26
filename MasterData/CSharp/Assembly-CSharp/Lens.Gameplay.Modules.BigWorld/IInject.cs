namespace Lens.Gameplay.Modules.BigWorld;

public interface IInject
{
	void OnInject(IElement element);

	void OnExecute(IElement element);

	void OnInjectClear();
}
