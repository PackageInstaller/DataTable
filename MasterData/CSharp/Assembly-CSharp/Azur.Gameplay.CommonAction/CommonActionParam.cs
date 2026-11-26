using System;

namespace Azur.Gameplay.CommonAction;

[Serializable]
public struct CommonActionParam<T>
{
	public string name;

	public T value;
}
