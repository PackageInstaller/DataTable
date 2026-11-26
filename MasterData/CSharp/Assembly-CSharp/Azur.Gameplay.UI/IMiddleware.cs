namespace Azur.Gameplay.UI;

public interface IMiddleware
{
	void Initialize();

	void OnPreTrigger(EUIStatus eve, Page p);

	void OnPostTrigger(EUIStatus eve, Page p);
}
