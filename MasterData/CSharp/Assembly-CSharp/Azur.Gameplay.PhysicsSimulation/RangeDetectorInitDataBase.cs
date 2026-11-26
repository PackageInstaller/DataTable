using System;
using Lens.Framework;

namespace Azur.Gameplay.PhysicsSimulation;

public abstract class RangeDetectorInitDataBase : IClass
{
	public bool active;

	public EDetectorType detectorType;

	public float checkRadius;

	public Action<IRangeItem> onEnterRange;

	public Action<IRangeItem> onExitRange;

	public Action<IRangeItem> onStayInRange;

	public int checkFrameInterval;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual void OnReset()
	{
		active = false;
		detectorType = EDetectorType.None;
		checkRadius = 0f;
		onEnterRange = null;
		onExitRange = null;
		onStayInRange = null;
		checkFrameInterval = 0;
	}

	public override string ToString()
	{
		return $"{GetType()}:{detectorType}";
	}
}
