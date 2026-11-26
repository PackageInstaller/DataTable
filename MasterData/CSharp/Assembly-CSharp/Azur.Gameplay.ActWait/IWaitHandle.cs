namespace Azur.Gameplay.ActWait;

public interface IWaitHandle
{
	void OnCreate();

	void OnInit();

	void OnUpdate(float deltaTime);

	void OnDestroy();
}
