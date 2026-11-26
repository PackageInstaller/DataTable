using System;

namespace Azur.Gameplay.ActWait;

public interface IWait
{
	void Create();

	void OnInit(ActWaitGroupData initData = null);

	void Start();

	void OnRefresh(ActWaitGroupData refData = null);

	void RegisterComplete(Action complete);

	void OnUpdate(float deltaTime);

	void OnPause();

	void OnResume();

	void Clear();

	void Destroy();

	bool IsComplete();

	bool NeedShowEnd();
}
