using UnityEngine;

namespace Lens.Gameplay.Managers;

public static class BehaviourSetterExtension
{
	public static void AZInjectAllSetter(this Behaviour target)
	{
		SetterStorage.InjectAllSetter(target);
	}

	public static void AZInjectAllSetterByLayer<TLayer>(this Behaviour target, TLayer layer)
	{
		SetterStorage.InjectAllSetterByLayer(target, layer);
	}

	public static bool AZTryGetCurVal<TVal>(this Behaviour target, EGameObjectId id, out TVal val, TVal defVal = default(TVal))
	{
		return SetterStorage.TryGetCurVal(target, (int)id, out val, defVal);
	}

	public static bool AZTryGetVal<T, TVal>(this Behaviour target, EGameObjectId id, T layer, out TVal val, TVal defVal = default(TVal))
	{
		return SetterStorage.TryGetVal(target, (int)id, layer, out val, defVal);
	}

	private static bool AZCancel<T>(this Behaviour target, EBehaviourId id, T layer)
	{
		return SetterStorage.Cancel(target, (int)id, layer);
	}

	public static void AZCancelAll(this Behaviour target, EBehaviourId id)
	{
		SetterStorage.CancelAll(target, (int)id);
	}

	public static SetterHandle<T> AZSetEnable<T>(this Behaviour target, bool val, T layer, int priority, bool def = false)
	{
		if (SetterStorage.GetObjectSetter(target, 0, out ObjectSetter<Behaviour, bool, T> setter))
		{
			setter.defaultVal = def;
		}
		ESetterStatus applyStatus = setter.TryApply(val, layer, priority);
		return new SetterHandle<T>(setter.tokenId, layer, applyStatus);
	}

	public static bool AZCancelEnable<T>(this Behaviour target, T layer)
	{
		return SetterStorage.Cancel(target, 0, layer);
	}
}
