using System;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class BulletActionActuator : IClass
{
	public BulletHitResult bulletHitResult;

	protected EventListHandler<BulletActionActuator> onActionActuator = new EventListHandler<BulletActionActuator>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public int delayTime { get; private set; }

	public float curTime { get; private set; }

	public bool free { get; private set; }

	public void Init()
	{
		curTime = 0f;
		free = false;
	}

	public void SetDelayTime(int _delayTime)
	{
		delayTime = _delayTime;
	}

	public void RegisterActuator(Action<BulletActionActuator> _onActionActuator, BulletHitResult bulletHitResult)
	{
		this.bulletHitResult = bulletHitResult;
		onActionActuator.Add(_onActionActuator);
	}

	public void Update(float deltaTime)
	{
		if (curTime >= (float)delayTime)
		{
			onActionActuator?.Invoke(this);
			free = true;
		}
		curTime += deltaTime * 1000f;
	}

	public void OnReset()
	{
		onActionActuator?.Clear();
		curTime = 0f;
		if (bulletHitResult != null)
		{
			ClassManager.Free(bulletHitResult);
			bulletHitResult = null;
		}
	}
}
