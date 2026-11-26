using Lens.Framework;

namespace Azur.Gameplay.PhysicsSimulation;

public abstract class RangeItemInitDataBase : IClass
{
	public EDetectorType availableDetectors;

	public bool isStatic;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual ERangeType rangeType => ERangeType.None;

	public virtual void OnReset()
	{
		availableDetectors = EDetectorType.None;
		isStatic = false;
	}

	public override string ToString()
	{
		return $"{GetType()}: detectorTypes:{availableDetectors}-rangeType:{rangeType}";
	}
}
