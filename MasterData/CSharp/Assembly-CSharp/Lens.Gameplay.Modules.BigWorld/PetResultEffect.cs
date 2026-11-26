using System;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.Tools.BattleConfig;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class PetResultEffect : ICatchEffectt
{
	[Rename("捕捉成功特效")]
	public GameObject successEffect;

	[Rename("捕捉成功特效Path")]
	public string successEffectGoPath;

	private EffectPool.EffectHandleRef successDynamicEffect;

	[Rename("相对目标偏移")]
	public Vector3 offset;

	[Rename("特效缩放")]
	public Vector3 scale = Vector3.one;

	public void Init()
	{
	}

	public void Stop()
	{
		if (successDynamicEffect.IsValid())
		{
			EffectManager.FreeEffectHandleRef(successDynamicEffect, 1);
			successDynamicEffect = default;
		}
	}

	public void Play(IModel target)
	{
		if (CameraManager.GetTactics() is PetCatchTacticsManager petCatchTacticsManager)
		{
			Vector3 petCatchLookAtPosNoOffset = petCatchTacticsManager.GetPetCatchLookAtPosNoOffset();
			successEffect.transform.position = petCatchLookAtPosNoOffset + offset;
			successEffect.transform.localScale = scale;
			successEffect.SetActive(value: true);
			PlayDynamicEffect();
		}
	}

	private void PlayDynamicEffect()
	{
		if (!successDynamicEffect.IsValid())
		{
			successDynamicEffect = EffectManager.GetEffectHandleRef(successEffectGoPath, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect effectGo, EffectPool.EffectHandleRef effectRef) =>
			{
				effectGo.transform.SetParent(successEffect.transform);
				effectGo.transform.localPosition = Vector3.zero;
				effectGo.transform.localRotation = Quaternion.identity;
				effectGo.Play();
			});
		}
	}
}
