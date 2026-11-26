using System;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Utility;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

namespace Lens.Gameplay.Managers;

public class RendererSetterLink : ISetterLink<Renderer>
{
	public void Execute<TVal>(Renderer target, int v1, TVal val)
	{
		switch ((ERenderId)v1)
		{
		case ERenderId.Enable:
			SetEnable(target, UnsafeUtility.As<TVal, bool>(ref val));
			return;
		case ERenderId.DissolveConfig:
			SetDissolveConfig(target, UnsafeUtility.As<TVal, EffectUtility.DissolveArgs>(ref val));
			return;
		case ERenderId.Dissolve:
			SetDissolve(target, UnsafeUtility.As<TVal, float>(ref val));
			return;
		case ERenderId.Fade:
			SetFade(target, UnsafeUtility.As<TVal, float>(ref val));
			return;
		case ERenderId.FadeControl:
			SetFadeControl(target, UnsafeUtility.As<TVal, float>(ref val));
			return;
		case ERenderId.IceConfig:
			SetIceConfig(target, UnsafeUtility.As<TVal, BattleConfigData.FrozenControl>(ref val));
			return;
		case ERenderId.IceFade:
			SetIceFade(target, UnsafeUtility.As<TVal, float>(ref val));
			return;
		case ERenderId.IceOn:
			SetIceOn(target, UnsafeUtility.As<TVal, bool>(ref val));
			return;
		case ERenderId.OutlineFadeOn:
			SetOutlineFadeOn(target, UnsafeUtility.As<TVal, bool>(ref val));
			return;
		case ERenderId.OutlineFade:
			SetOutlineFade(target, UnsafeUtility.As<TVal, float>(ref val));
			return;
		case ERenderId.RimLightIntensity:
			SetRimLightIntensity(target, UnsafeUtility.As<TVal, EffectUtility.RimLightArgs>(ref val));
			return;
		case ERenderId.LayerIndex:
			SetLayerIndex(target, UnsafeUtility.As<TVal, int>(ref val));
			return;
		case ERenderId.UpdateWhenOffscreen:
			SetUpdateWhenOffscreen(target, UnsafeUtility.As<TVal, bool>(ref val));
			return;
		}
		Type typeFromHandle = typeof(TVal);
		if (typeFromHandle == typeof(NormalArgs<string, bool>))
		{
			ref NormalArgs<string, bool> reference = ref UnsafeUtility.As<TVal, NormalArgs<string, bool>>(ref val);
			SetKeyword(target, reference.v1, reference.v2);
		}
		else if (typeFromHandle == typeof(NormalArgs<string, bool, string>))
		{
			ref NormalArgs<string, bool, string> reference2 = ref UnsafeUtility.As<TVal, NormalArgs<string, bool, string>>(ref val);
			SetKeywordMask(target, reference2.v1, reference2.v3, reference2.v2);
		}
		else
		{
			MJLog.LogError("MaterialSetterLink- {0} : {1}", v1, val.ToString());
		}
	}

	public void SetEnable(Renderer target, bool val)
	{
		target.enabled = val;
	}

	public void SetFadeOn(Renderer target, NormalArgs<bool, bool> val)
	{
		bool v = val.v1;
		if (val.v2)
		{
			uint renderingLayerMask = target.renderingLayerMask;
			renderingLayerMask = ((!v) ? (renderingLayerMask | 4) : (renderingLayerMask & 0xFFFFFFFBu));
			target.renderingLayerMask = renderingLayerMask;
		}
	}

	public void SetFade(Renderer target, float val)
	{
		EffectUtility.SetFadeClip(target, val);
	}

	public void SetFadeControl(Renderer target, float val)
	{
		EffectUtility.SetFadeControl(target, val);
	}

	public void SetIceConfig(Renderer target, BattleConfigData.FrozenControl val)
	{
		EffectUtility.InitIceConfig(target, in val);
	}

	public void SetIceOn(Renderer target, bool val)
	{
		EffectUtility.SetIceOn(target, val);
	}

	public void SetIceFade(Renderer target, float val)
	{
		EffectUtility.SetIceFade(target, val);
	}

	public void SetOutlineFadeOn(Renderer target, bool val)
	{
		EffectUtility.SetOutlineOn(target, val);
	}

	public void SetOutlineFade(Renderer target, float val)
	{
		EffectUtility.SetOutlineFade(target, val);
	}

	public void SetDissolveConfig(Renderer target, EffectUtility.DissolveArgs val)
	{
		EffectUtility.InitDissolveConfig(target, in val, EffectUtility.DissolveValueMode.Character, initVal: false);
	}

	public void SetDissolve(Renderer target, float val)
	{
		EffectUtility.SetDissolveValue(target, val);
	}

	public void SetRimLightIntensity(Renderer target, EffectUtility.RimLightArgs val)
	{
		EffectUtility.SetRimLightIntensity(target, in val);
	}

	public void SetLayerIndex(Renderer target, int val)
	{
		target.gameObject.layer = val;
	}

	public void SetUpdateWhenOffscreen(Renderer target, bool val)
	{
		SkinnedMeshRenderer skinnedMeshRenderer = target as SkinnedMeshRenderer;
		if ((bool)skinnedMeshRenderer)
		{
			skinnedMeshRenderer.updateWhenOffscreen = val;
		}
	}

	public void SetKeyword(Renderer target, string v1, bool val)
	{
		Material[] sharedMaterials = target.sharedMaterials;
		foreach (Material material in sharedMaterials)
		{
			if ((bool)material)
			{
				if (val)
				{
					material.EnableKeyword(v1);
				}
				else
				{
					material.DisableKeyword(v1);
				}
			}
		}
	}

	public void SetKeywordMask(Renderer target, string v1, string v2, bool val)
	{
		Material[] materials = target.materials;
		foreach (Material material in materials)
		{
			if ((bool)material)
			{
				if (val)
				{
					material.EnableKeyword(v1, v2, 23);
				}
				else
				{
					material.DisableKeyword(v1, v2, 23);
				}
			}
		}
	}
}
