using System;

namespace IQIGame.Onigao.Game;

public interface IUpdatableUIList : IUIList, IDisposable
{
	bool needUpdate { get; }

	void OnUpdate(float deltaTime, float unscaledDeltaTime);
}
