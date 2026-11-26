using System;

namespace Lens.Gameplay.Modules.BigWorld;

public struct TimeScaleChangeData
{
	public bool syncCameraTimeScale;

	public bool isForever;

	public float timeScale;

	public ECampTypeFilter campTypeFilter;

	public EEntityTypeFilter entityTypeFilter;

	public TimeScalePriority priority;

	public float duration;

	public float remainTime;

	public MyCurve curves;

	public Action callback;

	public int entityId;

	public int index;
}
