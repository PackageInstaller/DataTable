using System;

namespace Azur.Gameplay.ActWait;

public interface IFractalQueue
{
	void Create(long sid);

	void Init();

	void Start();

	void Update(float deltaTime);

	void InsetWait(IWait wait);

	void StopQueue();

	void OnComplete(Action<bool> callback);

	void Destroy();
}
