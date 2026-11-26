using System;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Filter;

public abstract class BaseFilterCollectionCreateData : IClass
{
	uint IClass.objIndex { get; set; }

	int IClass.version { get; set; }

	void IClass.OnReset()
	{
	}

	public BaseFilterCollectionLogic CreateLogic(Func<EntityHandle, bool> checkTargetFunc)
	{
		BaseFilterCollectionLogic baseFilterCollectionLogic = CreateLogicInternal();
		baseFilterCollectionLogic.checkTargetFunc = checkTargetFunc;
		return baseFilterCollectionLogic;
	}

	protected abstract BaseFilterCollectionLogic CreateLogicInternal();
}
