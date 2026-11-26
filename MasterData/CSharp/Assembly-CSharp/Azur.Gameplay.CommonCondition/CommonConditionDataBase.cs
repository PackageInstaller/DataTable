using System;
using Lens.Framework;

namespace Azur.Gameplay.CommonCondition;

[Serializable]
public abstract class CommonConditionDataBase : IClass
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		OnClear();
	}

	protected virtual void OnClear()
	{
	}

	public abstract int GetCondBase(Action<int> changeCallback);
}
