using System;

namespace Lens.Gameplay.Modules.BigWorld;

public sealed class EntityClock
{
	private EventListHandler OnTimeScaleChanged;

	public float selfTimeScale { get; private set; }

	public float deltaTime => TimeManager.localDeltaTime * selfTimeScale;

	public float timeScale => TimeManager.localTimeScale * selfTimeScale;

	public EntityClock()
	{
		selfTimeScale = 1f;
		OnTimeScaleChanged = new EventListHandler();
	}

	public void OnReset()
	{
		selfTimeScale = 1f;
		OnTimeScaleChanged.Clear();
	}

	public void OnGlobalTimeScaleChange()
	{
		OnTimeScaleChanged?.Invoke();
	}

	public void SetSelfTimeScale(MyFloat selfTimeScale)
	{
		if (this.selfTimeScale != selfTimeScale)
		{
			this.selfTimeScale = selfTimeScale;
			OnTimeScaleChanged?.Invoke();
		}
	}

	public void AddOnTimeScaleChangedEvent(Action action)
	{
		OnTimeScaleChanged.Add(action);
	}
}
