using System;
using System.Collections.Generic;
using Lens.Gameplay.Managers;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

[Serializable]
public class CharacterTimelineEffectAsset : PlayableBehaviour
{
	[Header("FaceGradient")]
	public Color gradientColor = Color.white;

	[Range(0f, 2f)]
	public float gradientValue;

	[Range(0.001f, 0.5f)]
	public float gradientSmoothness = 0.3f;

	[Header("Color Adjust")]
	[Range(0f, 1.5f)]
	public float saturation = 1f;

	[Range(0f, 1.5f)]
	public float contrast = 1f;

	[Range(0f, 2f)]
	public float brightness = 1f;

	private List<Material> allMat = new List<Material>();

	private int _UseTimelineEffect = Shader.PropertyToID("_UseTimelineEffect");

	private int _FaceGradientColor = Shader.PropertyToID("_FaceGradientColor");

	private int _GradientValue = Shader.PropertyToID("_GradientValue");

	private int _GradientSmoothness = Shader.PropertyToID("_GradientSmoothness");

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		DisableCharacterParam();
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		base.ProcessFrame(playable, info, playerData);
		if (playerData != null)
		{
			GameObject character = playerData as GameObject;
			GetAllMat(character);
			SetCharacterParam();
		}
	}

	public void SetCharacterParam()
	{
		foreach (Material item in allMat)
		{
			if (!(item == null))
			{
				item.SetFloat(_UseTimelineEffect, 1f);
				item.SetColor(_FaceGradientColor, gradientColor);
				item.SetFloat(_GradientValue, gradientValue);
				item.SetFloat(_GradientSmoothness, gradientSmoothness);
				EffectUtility.TimelineColorAdjustArgs args = new EffectUtility.TimelineColorAdjustArgs
				{
					saturation = saturation,
					contrast = contrast,
					brightness = brightness
				};
				EffectUtility.SetTimelineColorAdjust(item, in args);
			}
		}
	}

	public void DisableCharacterParam()
	{
		foreach (Material item in allMat)
		{
			if (!(item == null))
			{
				item.SetFloat(_UseTimelineEffect, 0f);
			}
		}
	}

	public void GetAllMat(GameObject character)
	{
		Renderer[] componentsInChildren = character.GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Material[] sharedMaterials = componentsInChildren[i].sharedMaterials;
			foreach (Material item in sharedMaterials)
			{
				if (!allMat.Contains(item))
				{
					allMat.Add(item);
				}
			}
		}
	}
}
