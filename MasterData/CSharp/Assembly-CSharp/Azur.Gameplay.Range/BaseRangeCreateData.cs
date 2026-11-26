using Lens.Framework;
using UnityEngine;

namespace Azur.Gameplay.Range;

public abstract class BaseRangeCreateData : IClass
{
	uint IClass.objIndex { get; set; }

	int IClass.version { get; set; }

	public Vector3 position { get; set; }

	public Quaternion rotation { get; set; }

	void IClass.OnReset()
	{
	}

	public BaseRangeLogic CreateLogic()
	{
		BaseRangeLogic baseRangeLogic = CreateLogicInternal();
		baseRangeLogic.position = position;
		baseRangeLogic.rotation = rotation;
		return baseRangeLogic;
	}

	protected abstract BaseRangeLogic CreateLogicInternal();
}
