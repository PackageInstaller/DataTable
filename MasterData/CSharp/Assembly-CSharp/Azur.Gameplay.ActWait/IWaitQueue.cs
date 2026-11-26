namespace Azur.Gameplay.ActWait;

public interface IWaitQueue
{
	void OnCreate(EActWaitCreateOrigin origin = EActWaitCreateOrigin.Common);

	void OnInit();

	void OnStart();

	void OnUpdate(float deltaTime);

	void OnInsetWait(IWait wait);

	void OnStopQueue();

	bool IsComplete();

	void OnComplete(bool needShow);

	int GetQueueHot();

	bool OnDelete(bool force = false);

	void OnClear();

	void OnDestroy();

	void SetEndData(ActWaitQueEnd queEnd);
}
