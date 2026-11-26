using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

namespace Lens.Gameplay.Managers;

public class BehaviourSetterLink : ISetterLink<Behaviour>
{
	public void Execute<TVal>(Behaviour target, int propId, TVal val)
	{
		if (propId == 0)
		{
			SetEnable(target, UnsafeUtility.As<TVal, bool>(ref val));
		}
	}

	public void SetEnable(Behaviour target, bool val)
	{
		target.enabled = val;
	}
}
