using System;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

namespace Lens.Gameplay.Managers;

public class GameObjectSetterLink : ISetterLink<GameObject>
{
	public void Execute<TVal>(GameObject target, int propId, TVal val)
	{
		Type typeFromHandle = typeof(TVal);
		switch (propId)
		{
		case 1003:
			if (typeFromHandle == typeof(bool))
			{
				SetActive(target, UnsafeUtility.As<TVal, bool>(ref val));
			}
			break;
		case 2004:
			if (typeFromHandle == typeof(int))
			{
				SetLayer(target, UnsafeUtility.As<TVal, int>(ref val));
			}
			break;
		case 3005:
			if (typeFromHandle == typeof(string))
			{
				SetTag(target, UnsafeUtility.As<TVal, string>(ref val));
			}
			break;
		}
	}

	public void SetActive(GameObject target, bool val)
	{
		target.SetActive(val);
	}

	public void SetLayer(GameObject target, int layer)
	{
		target.layer = layer;
	}

	public void SetTag(GameObject target, string tag)
	{
		target.tag = tag;
	}
}
