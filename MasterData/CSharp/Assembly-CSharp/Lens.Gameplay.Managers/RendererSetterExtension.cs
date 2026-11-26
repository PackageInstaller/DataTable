using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.Managers;

public static class RendererSetterExtension
{
	private const float FadeDefaultValue = 1f;

	public static void AZInjectAllSetter(this Renderer target)
	{
		SetterStorage.InjectAllSetter(target);
	}

	public static void AZInjectAllSetterByLayer<TLayer>(this Renderer target, TLayer layer)
	{
		SetterStorage.InjectAllSetterByLayer(target, layer);
	}

	public static bool AZTryGetCurVal<TVal>(this Renderer target, ERenderId id, out TVal val, TVal defVal = default(TVal))
	{
		return SetterStorage.TryGetCurVal(target, (int)id, out val, defVal);
	}

	public static bool AZTryGetVal<TVal, TLayer>(this Renderer target, ERenderId id, TLayer layer, out TVal val, TVal defVal = default(TVal))
	{
		return SetterStorage.TryGetVal(target, (int)id, layer, out val, defVal);
	}

	public static SetterHandle<ERenderLayer> AZSetEnable(this Renderer target, bool val, ERenderLayer layer)
	{
		if (SetterStorage.GetObjectSetter(target, 0, out ObjectSetter<Renderer, bool, ERenderLayer> setter))
		{
			setter.defaultVal = target.enabled;
		}
		ESetterStatus applyStatus = setter.TryApply(val, layer, layer.GetPriority());
		return new SetterHandle<ERenderLayer>(setter.tokenId, layer, applyStatus);
	}

	public static bool AZCancelEnable(this Renderer target, ERenderLayer layer)
	{
		return SetterStorage.Cancel(target, 0, layer);
	}

	public static SetterHandle<ERenderLayer> AZSetFade(this Renderer target, float val, ERenderLayer layer, int p)
	{
		if (SetterStorage.GetObjectSetter(target, 11, out ObjectSetter<Renderer, float, ERenderLayer> setter))
		{
			ConfigureFadeSetter(setter);
		}
		ESetterStatus applyStatus = setter.TryApply(val, layer, p);
		return new SetterHandle<ERenderLayer>(setter.tokenId, layer, applyStatus);
	}

	public static SetterHandle<ERenderLayer> AZSetFade(this Renderer target, float val, ERenderLayer layer)
	{
		int priority = layer.GetPriority();
		return target.AZSetFade(val, layer, priority);
	}

	public static bool AZCancelFade(this Renderer target, ERenderLayer layer)
	{
		return SetterStorage.Cancel(target, 11, layer);
	}

	public static SetterHandle<ERenderLayer> AZSetFadeControl(this Renderer target, float val, ERenderLayer layer)
	{
		if (SetterStorage.GetObjectSetter(target, 12, out ObjectSetter<Renderer, float, ERenderLayer> setter))
		{
			ConfigureFadeSetter(setter);
		}
		ESetterStatus applyStatus = setter.TryApply(val, layer, layer.GetPriority());
		return new SetterHandle<ERenderLayer>(setter.tokenId, layer, applyStatus);
	}

	public static bool AZCancelFadeControl(this Renderer target, ERenderLayer layer)
	{
		return SetterStorage.Cancel(target, 12, layer);
	}

	private static void ConfigureFadeSetter(ObjectSetter<Renderer, float, ERenderLayer> setter)
	{
		setter.defaultVal = 1f;
		setter.AttachValueComparablePriority(EPriority.HighPriorityAndValueDesc);
	}

	public static SetterHandle<ERenderLayer> AZSetIceConfig(this Renderer target, BattleConfigData.FrozenControl val, ERenderLayer layer)
	{
		return SetterStorage.TryApply(target, 13, val, layer, layer.GetPriority());
	}

	public static bool AZCancelIceConfig(this Renderer target, ERenderLayer layer)
	{
		return SetterStorage.Cancel(target, 13, layer);
	}

	public static SetterHandle<ERenderLayer> AZSetIceFade(this Renderer target, float val, ERenderLayer layer)
	{
		if (SetterStorage.GetObjectSetter(target, 15, out ObjectSetter<Renderer, float, ERenderLayer> setter))
		{
			setter.defaultVal = 1f;
		}
		ESetterStatus applyStatus = setter.TryApply(val, layer, layer.GetPriority());
		return new SetterHandle<ERenderLayer>(setter.tokenId, layer, applyStatus);
	}

	public static bool AZCancelIceFade(this Renderer target, ERenderLayer layer)
	{
		return SetterStorage.Cancel(target, 15, layer);
	}

	public static void AZBitmapIceOn(this Renderer target, bool val, ERenderLayer layer)
	{
		if (val)
		{
			SetterStorage.TryApply(target, 14, val, layer, layer.GetPriority());
		}
		else
		{
			SetterStorage.Cancel(target, 14, layer);
		}
	}

	public static SetterHandle<ERenderLayer> AZSetDissolveConfig(this Renderer target, EffectUtility.DissolveArgs val, ERenderLayer layer)
	{
		return SetterStorage.TryApply(target, 9, val, layer, layer.GetPriority());
	}

	public static bool AZCancelDissolveConfig(this Renderer target, ERenderLayer layer)
	{
		return SetterStorage.Cancel(target, 9, layer);
	}

	public static SetterHandle<ERenderLayer> AZSetDissolve(this Renderer target, float val, ERenderLayer layer)
	{
		return target.AZSetDissolve(val, layer, layer.GetPriority());
	}

	public static SetterHandle<ERenderLayer> AZSetDissolve(this Renderer target, float val, ERenderLayer layer, int priority)
	{
		return SetterStorage.TryApply(target, 10, val, layer, priority);
	}

	public static bool AZCancelDissolve(this Renderer target, ERenderLayer layer)
	{
		return SetterStorage.Cancel(target, 10, layer);
	}

	public static SetterHandle<ERenderLayer> AZSetOutlineFadeOn(this Renderer target, bool val, ERenderLayer layer)
	{
		return SetterStorage.TryApply(target, 16, val, layer, layer.GetPriority());
	}

	public static bool AZCancelOutlineFadeOn(this Renderer target, ERenderLayer layer)
	{
		return SetterStorage.Cancel(target, 16, layer);
	}

	public static SetterHandle<ERenderLayer> AZSetOutlineFade(this Renderer target, float val, ERenderLayer layer)
	{
		return SetterStorage.TryApply(target, 17, val, layer, layer.GetPriority());
	}

	public static bool AZCancelOutlineFade(this Renderer target, ERenderLayer layer)
	{
		return SetterStorage.Cancel(target, 17, layer);
	}

	public static SetterHandle<ERenderLayer> AZSetRimLightIntensity(this Renderer target, EffectUtility.RimLightArgs val, ERenderLayer layer)
	{
		return SetterStorage.TryApply(target, 18, val, layer, layer.GetPriority());
	}

	public static bool AZCancelRimLightIntensity(this Renderer target, ERenderLayer layer)
	{
		return SetterStorage.Cancel(target, 18, layer);
	}

	public static SetterHandle<ERenderLayer> AZSetLayerIndex(this Renderer target, int val, ERenderLayer layer)
	{
		if (SetterStorage.GetObjectSetter(target, 19, out ObjectSetter<Renderer, int, ERenderLayer> setter))
		{
			setter.defaultVal = target.gameObject.layer;
		}
		ESetterStatus applyStatus = setter.TryApply(val, layer, layer.GetPriority());
		return new SetterHandle<ERenderLayer>(setter.tokenId, layer, applyStatus);
	}

	public static bool AZCancelLayerIndex(this Renderer target, ERenderLayer layer)
	{
		return SetterStorage.Cancel(target, 19, layer);
	}

	public static void AZSetUpdateWhenOffscreen(this Renderer target, bool val, EUpdateWhenOffscreenLayer layer)
	{
		SetterStorage.TryApply(target, 21, val, layer, (int)layer);
	}

	public static void AZCancelUpdateWhenOffscreen(this Renderer target, EUpdateWhenOffscreenLayer layer)
	{
		SetterStorage.Cancel(target, 21, layer);
	}
}
