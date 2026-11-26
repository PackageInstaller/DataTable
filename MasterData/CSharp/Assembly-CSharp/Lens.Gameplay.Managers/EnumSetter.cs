using System;

namespace Lens.Gameplay.Managers;

[Serializable]
public class EnumSetter<TVal, TLayer> : Setter<TVal, TLayer> where TLayer : Enum
{
	public ESetterStatus TryApply(TVal val, TLayer layer)
	{
		return TryApply(val, layer, layer.GetHashCode());
	}
}
