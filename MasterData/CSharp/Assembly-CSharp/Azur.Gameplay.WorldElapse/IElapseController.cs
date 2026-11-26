namespace Azur.Gameplay.WorldElapse;

public interface IElapseController
{
	void Create(ElapseBox controllerBox);

	bool NeedUpdate();

	void Update(float deltaTime);

	void Translate(EElapseTranslateEvent translate);

	void Destroy();
}
