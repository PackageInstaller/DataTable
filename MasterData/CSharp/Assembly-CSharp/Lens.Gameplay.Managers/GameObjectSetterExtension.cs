using UnityEngine;

namespace Lens.Gameplay.Managers;

public static class GameObjectSetterExtension
{
	public static void AZInjectAllSetter(this GameObject target)
	{
		SetterStorage.InjectAllSetter(target);
	}

	public static void AZInjectAllSetterByLayer<TLayer>(this GameObject target, TLayer layer)
	{
		SetterStorage.InjectAllSetterByLayer(target, layer);
	}

	public static bool AZTryGetCurVal<TVal>(this GameObject target, EGameObjectId id, out TVal val)
	{
		return SetterStorage.TryGetCurVal<GameObject, TVal>(target, (int)id, out val);
	}

	public static bool AZTryGetVal<TVal, TLayer>(this GameObject target, EGameObjectId id, TLayer layer, out TVal val)
	{
		return SetterStorage.TryGetVal<GameObject, TVal, TLayer>(target, (int)id, layer, out val);
	}

	public static bool AZCancel<TLayer>(this GameObject target, EGameObjectId id, TLayer layer)
	{
		return SetterStorage.Cancel(target, (int)id, layer);
	}

	public static void AZCancelAll(this GameObject target, EGameObjectId id)
	{
		SetterStorage.CancelAll(target, (int)id);
	}

	public static SetterHandle<TLayer> AZSetActive<TLayer>(this GameObject target, bool val, TLayer layer, int priority = 0)
	{
		return SetterStorage.TryApply(target, 1003, val, layer, 0);
	}

	public static bool AZCancelActive<TLayer>(this GameObject target, TLayer layer)
	{
		return SetterStorage.Cancel(target, 1003, layer);
	}

	public static void AZCancelAllActive(this GameObject target)
	{
		SetterStorage.CancelAll(target, 1003);
	}

	public static SetterHandle<TLayer> AZSetLayer<TLayer>(this GameObject target, int layerVal, TLayer layer, int priority = 0)
	{
		return SetterStorage.TryApply(target, 2004, layerVal, layer, priority);
	}

	public static bool AZCancelLayer<TLayer>(this GameObject target, TLayer layer)
	{
		return SetterStorage.Cancel(target, 2004, layer);
	}

	public static SetterHandle<TLayer> AZSetTag<TLayer>(this GameObject target, string tag, TLayer layer, int priority = 0)
	{
		return SetterStorage.TryApply(target, 3005, tag, layer, priority);
	}

	public static bool AZCancelTag<TLayer>(this GameObject target, TLayer layer)
	{
		return SetterStorage.Cancel(target, 3005, layer);
	}
}
