using Lens.Framework;

namespace Azur.Gameplay.Filter;

public abstract class BaseFilterTargetCreateData : IClass
{
	uint IClass.objIndex { get; set; }

	int IClass.version { get; set; }

	void IClass.OnReset()
	{
	}

	public BaseFilterTargetLogic CreateLogic()
	{
		return CreateLogicInternal();
	}

	protected abstract BaseFilterTargetLogic CreateLogicInternal();
}
