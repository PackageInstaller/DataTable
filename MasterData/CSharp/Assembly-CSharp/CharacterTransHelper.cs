using System.Collections.Generic;
using Lens.Framework.Avatar;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Utility;
using UnityEngine;

[ExecuteAlways]
public class CharacterTransHelper : SubEffectBase
{
	public bool trigger;

	public float duration = 0.5f;

	public AnimationCurve alpha = AnimationCurve.Linear(0f, 1f, 1f, 1f);

	public AnimationCurve outLineColorLerp = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	[GradientUsage(true)]
	public Gradient outLineColor = new Gradient();

	public bool isOutlineAlpha;

	public AnimationCurve outlineAlpha = AnimationCurve.Linear(0f, 1f, 1f, 1f);

	public AnimationCurve outlineWith = AnimationCurve.Linear(0f, 1f, 1f, 1f);

	[Space(8f)]
	public List<AvatarBehaviour> targets = new List<AvatarBehaviour>();

	[Range(0f, 1f)]
	public float visibility;

	private Renderer[] renderers;

	private readonly Dictionary<int, int> maskIndexs = new Dictionary<int, int>();

	private float timer;

	private float last_visibility = -114514f;

	protected override void OnEnable()
	{
		base.OnEnable();
		if (!Application.isPlaying)
		{
			timer = 0f;
			renderers = gameObject.GetComponentsInChildren<Renderer>();
			CharacterRoot(gameObject);
			trigger = true;
		}
	}

	private void OnDisable()
	{
		if (!Application.isPlaying)
		{
			ClearProps();
			trigger = false;
		}
	}

	private void Update()
	{
		if (trigger)
		{
			timer += Time.deltaTime;
			SetProps();
			BiologyDataFadeOn();
			if (timer >= duration)
			{
				ClearProps();
				visibility = 0f;
				trigger = false;
				timer = 0f;
			}
		}
	}

	private void SetPropsOnBind()
	{
		if (renderers == null)
		{
			return;
		}
		for (int i = 0; i < renderers.Length; i++)
		{
			Renderer renderer = renderers[i];
			if (renderer == null)
			{
				continue;
			}
			Material sharedMaterial = renderer.sharedMaterial;
			if (sharedMaterial == null)
			{
				continue;
			}
			CharacterShaderFlags flags = CharacterShaderUtility.GetFlags(sharedMaterial);
			if (CharacterShaderUtility.IsCharacterNonWeaponShader(flags))
			{
				renderer.sortingOrder = -1;
				if (CharacterShaderUtility.IsCharacterOpaqueNonWeaponShader(flags))
				{
					sharedMaterial.renderQueue = 2750;
					sharedMaterial.SetShaderPassEnabled("UniversalForward", enabled: false);
				}
			}
		}
	}

	private void SetProps()
	{
		if (renderers == null)
		{
			return;
		}
		float time = Mathf.Clamp01(timer / duration);
		Color outlineColor = outLineColor.Evaluate(time);
		float lerpEffectColor = outLineColorLerp.Evaluate(time);
		float outlineWidth = (isOutlineAlpha ? outlineAlpha.Evaluate(time) : outlineWith.Evaluate(time));
		Renderer[] array = renderers;
		foreach (Renderer renderer in array)
		{
			if (!(renderer == null))
			{
				Material sharedMaterial = renderer.sharedMaterial;
				if (!(sharedMaterial == null) && CharacterShaderUtility.IsCharacterNonWeaponShader(sharedMaterial) && !(sharedMaterial.shader == null))
				{
					EffectUtility.SetOutlineAnimOutline(sharedMaterial, outlineColor, lerpEffectColor, outlineWidth);
				}
			}
		}
	}

	private void ClearProps()
	{
		ClearFadeOn();
		if (renderers != null)
		{
			for (int i = 0; i < renderers.Length; i++)
			{
				Renderer renderer = renderers[i];
				if (!(renderer == null))
				{
					Material sharedMaterial = renderer.sharedMaterial;
					if (!(sharedMaterial == null) && CharacterShaderUtility.IsCharacterNonWeaponShader(sharedMaterial) && !(sharedMaterial.shader == null))
					{
						renderer.sortingOrder = 0;
						sharedMaterial.renderQueue = sharedMaterial.shader.renderQueue;
						EffectUtility.ClearOutlineAnimKeepFadeAlpha(sharedMaterial);
					}
				}
			}
		}
		renderers = null;
		targets?.Clear();
		last_visibility = -114514f;
	}

	private void SetFadeOn()
	{
		if (renderers == null)
		{
			return;
		}
		for (int i = 0; i < renderers.Length; i++)
		{
			Renderer renderer = renderers[i];
			if (!(renderer == null))
			{
				Material sharedMaterial = renderer.sharedMaterial;
				if (!(sharedMaterial == null) && CharacterShaderUtility.IsCharacterNonWeaponShader(sharedMaterial) && !(sharedMaterial.shader == null))
				{
					int value = sharedMaterial.EnableKeyword("_FADE_ON", "_FadeOnMask");
					maskIndexs.set_Item(i, value);
				}
			}
		}
	}

	private void ClearFadeOn()
	{
		if (renderers != null)
		{
			foreach (KeyValuePair<int, int> maskIndex in maskIndexs)
			{
				int key = maskIndex.Key;
				if (key >= 0 && key < renderers.Length)
				{
					Renderer renderer = renderers[key];
					if (!(renderer == null))
					{
						renderer.sharedMaterial?.DisableKeyword("_FADE_ON", MaterialPropId.FadeOnMask, maskIndex.Value);
					}
				}
			}
		}
		maskIndexs.Clear();
	}

	protected override void Bind(IModel model)
	{
		ClearProps();
		timer = 0f;
		renderers = model.gameObject.GetComponentsInChildren<Renderer>();
		CharacterRoot(model.gameObject);
		trigger = true;
	}

	protected override void UnBind()
	{
		if (timer > 0f)
		{
			timer = duration;
			BiologyDataFadeOn();
			timer = 0f;
		}
		ClearProps();
		trigger = false;
	}

	public bool SetFadeByParam(bool enabled, float alpha)
	{
		if (enabled)
		{
			ClearFadeOn();
			renderers = GetComponentsInChildren<Renderer>();
			maskIndexs.Clear();
			SetPropsOnBind();
			SetFadeOn();
			bool result = false;
			if (renderers != null)
			{
				Renderer[] array = renderers;
				foreach (Renderer renderer in array)
				{
					if (!(renderer == null))
					{
						Material sharedMaterial = renderer.sharedMaterial;
						if (!(sharedMaterial == null) && CharacterShaderUtility.IsCharacterNonWeaponShader(sharedMaterial))
						{
							EffectUtility.SetOutlineAnimFade(sharedMaterial, alpha, 1f, alpha);
							result = true;
						}
					}
				}
			}
			return result;
		}
		ClearProps();
		return true;
	}

	private void CharacterRoot(GameObject characterRoot)
	{
		if (!(characterRoot != null) || targets == null)
		{
			return;
		}
		AvatarBehaviour[] componentsInChildren = characterRoot.GetComponentsInChildren<AvatarBehaviour>();
		foreach (AvatarBehaviour avatarBehaviour in componentsInChildren)
		{
			if (avatarBehaviour != null && !targets.Contains(avatarBehaviour))
			{
				targets.Add(avatarBehaviour);
			}
		}
	}

	private void BiologyDataFadeOn()
	{
		if (!trigger || targets == null || targets.Count < 1)
		{
			return;
		}
		visibility = alpha.Evaluate(Mathf.Clamp01(timer / duration));
		foreach (AvatarBehaviour target in targets)
		{
			if ((bool)target)
			{
				target.renderBev.ApplyFade(visibility, ERenderLayer.CharacterTransHelper);
			}
		}
	}

	public bool SetFormationFadeByParam(bool enabled, float alpha, Color outlineColor, float effectColor)
	{
		if (enabled)
		{
			ClearFadeOn();
			renderers = GetComponentsInChildren<Renderer>();
			maskIndexs.Clear();
			SetFadeOn();
			bool result = false;
			if (renderers != null)
			{
				Renderer[] array = renderers;
				foreach (Renderer renderer in array)
				{
					if (!(renderer == null))
					{
						Material sharedMaterial = renderer.sharedMaterial;
						if (!(sharedMaterial == null) && CharacterShaderUtility.IsCharacterNonWeaponShader(sharedMaterial))
						{
							EffectUtility.OutlineAnimArgs args = new EffectUtility.OutlineAnimArgs
							{
								outlineColor = outlineColor,
								lerpEffectColor = effectColor,
								outlineWidth = 2f,
								fadeAlpha = alpha,
								outlineFadeAlphaLerp = 1f,
								outlineFadeAlpha = 1f
							};
							EffectUtility.SetOutlineAnim(sharedMaterial, in args);
							result = true;
						}
					}
				}
			}
			return result;
		}
		ClearProps();
		return true;
	}
}
