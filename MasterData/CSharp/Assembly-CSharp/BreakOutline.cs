using System.Collections.Generic;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

[ExecuteAlways]
public class BreakOutline : SubEffectBase, ISubEffect
{
	public bool trigger;

	[Header("Start")]
	public bool isStart;

	public float durationStart = 0.5f;

	public AnimationCurve outLineColorLerpStart = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	public AnimationCurve outLineWidthStart = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	[Header("Breath")]
	public bool isBreath;

	public float durationBreath = 0.5f;

	public AnimationCurve outLineColorLerpBreath = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	public AnimationCurve outLineWidthBreath = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	[Header("End")]
	public bool isEnd;

	public float durationEnd = 0.5f;

	public AnimationCurve outLineColorLerpEnd = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	public AnimationCurve outLineWidthEnd = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	[GradientUsage(true)]
	public Gradient outLineColor = new Gradient();

	public float outlineWidth = 3f;

	private float starLinkFxActive = 1f;

	private Renderer[] renderers;

	private BiologyAvatar biologyAvatar;

	private float timer;

	private readonly List<Material> matList = new List<Material>();

	protected override void OnEnable()
	{
		base.OnEnable();
		timer = 0f;
	}

	private void CacheMat()
	{
		matList.Clear();
		if (renderers == null)
		{
			return;
		}
		Renderer[] array = renderers;
		foreach (Renderer renderer in array)
		{
			if ((bool)renderer)
			{
				Material sharedMaterial = renderer.sharedMaterial;
				if (CharacterShaderUtility.IsCharacterNonWeaponShader(sharedMaterial))
				{
					matList.Add(sharedMaterial);
				}
			}
		}
	}

	private void ClearMat()
	{
		for (int i = 0; i < matList.Count; i++)
		{
			if (matList.get_Item(i) != null)
			{
				EffectUtility.ClearOutlineAnim(matList.get_Item(i));
			}
		}
		matList.Clear();
	}

	private void OnDisable()
	{
		ClearProps();
		SetBiologyAvatar(null);
		trigger = false;
	}

	public void BreakStart()
	{
		trigger = true;
		isStart = true;
		isBreath = false;
		isEnd = false;
		timer = 0f;
	}

	public void BreakEnd()
	{
		trigger = true;
		isStart = false;
		isBreath = false;
		isEnd = true;
	}

	private void Update()
	{
		if (!trigger)
		{
			return;
		}
		timer += Time.deltaTime;
		if (isStart)
		{
			SetPropsStart();
			if (timer >= durationStart)
			{
				timer = 0f;
				isStart = false;
				isBreath = true;
			}
		}
		else if (isBreath)
		{
			SetPropsBreath();
			if (timer >= durationBreath)
			{
				timer = 0f;
			}
		}
		else if (isEnd)
		{
			SetPropsEnd();
			if (timer >= durationEnd)
			{
				timer = 0f;
				isEnd = false;
				trigger = false;
			}
		}
	}

	private void SetPropsStart()
	{
		if (renderers == null)
		{
			return;
		}
		float time = Mathf.Clamp01(timer / durationStart);
		Color outlineColor = outLineColor.Evaluate(time);
		float lerpEffectColor = starLinkFxActive * outLineColorLerpStart.Evaluate(time);
		float num = outlineWidth * outLineWidthStart.Evaluate(time);
		foreach (Material mat in matList)
		{
			if (CharacterShaderUtility.IsCharacterNonWeaponShader(mat))
			{
				EffectUtility.SetOutlineAnimOutline(mat, outlineColor, lerpEffectColor, num);
			}
		}
	}

	private void SetPropsBreath()
	{
		if (renderers == null)
		{
			return;
		}
		float time = Mathf.Clamp01(timer / durationBreath);
		Color outlineColor = outLineColor.Evaluate(time);
		float lerpEffectColor = starLinkFxActive * outLineColorLerpBreath.Evaluate(time);
		float num = outlineWidth * outLineWidthBreath.Evaluate(time);
		foreach (Material mat in matList)
		{
			if (CharacterShaderUtility.IsCharacterNonWeaponShader(mat))
			{
				EffectUtility.SetOutlineAnimOutline(mat, outlineColor, lerpEffectColor, num);
			}
		}
	}

	private void SetPropsEnd()
	{
		if (renderers == null)
		{
			return;
		}
		float time = Mathf.Clamp01(timer / durationEnd);
		Color outlineColor = outLineColor.Evaluate(time);
		float lerpEffectColor = starLinkFxActive * outLineColorLerpEnd.Evaluate(time);
		float num = outlineWidth * outLineWidthEnd.Evaluate(time);
		foreach (Material mat in matList)
		{
			if (CharacterShaderUtility.IsCharacterNonWeaponShader(mat))
			{
				EffectUtility.SetOutlineAnimOutline(mat, outlineColor, lerpEffectColor, num);
			}
		}
	}

	private void ClearProps()
	{
		if (renderers != null)
		{
			for (int i = 0; i < renderers.Length; i++)
			{
				Renderer renderer = renderers[i];
				if (!renderer)
				{
					continue;
				}
				Material sharedMaterial = renderer.sharedMaterial;
				if ((bool)sharedMaterial && CharacterShaderUtility.IsCharacterNonWeaponShader(sharedMaterial))
				{
					renderer.sortingOrder = 0;
					if ((bool)sharedMaterial.shader)
					{
						sharedMaterial.renderQueue = sharedMaterial.shader.renderQueue;
					}
					sharedMaterial.SetShaderPassEnabled("UniversalForward", enabled: true);
					EffectUtility.ClearOutlineAnim(sharedMaterial);
				}
			}
		}
		ClearMat();
		renderers = null;
	}

	public override void Play()
	{
		base.Play();
		BreakStart();
	}

	public override void ToFree()
	{
		base.ToFree();
		BreakEnd();
	}

	protected override void Bind(IModel model)
	{
		UnBind();
		timer = 0f;
		Renderer[] componentsInChildren = model.gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
		renderers = componentsInChildren;
		trigger = true;
		SetBiologyAvatar(model.Get<BiologyAvatar>());
		CacheMat();
	}

	private void UpdateLodAction(PartAsset.PartType arg1, PartAsset.LodLv arg2)
	{
		ClearMat();
		CacheMat();
	}

	protected override void UnBind()
	{
		ClearProps();
		SetBiologyAvatar(null);
		trigger = false;
	}

	private void SetBiologyAvatar(BiologyAvatar avatar)
	{
		if (!(biologyAvatar == avatar))
		{
			biologyAvatar?.RemovePartUpdateListener(UpdateLodAction);
			biologyAvatar = avatar;
			biologyAvatar?.AddPartUpdateListener(UpdateLodAction);
		}
	}

	void ISubEffect.StarLinkFxShow()
	{
		starLinkFxActive = 1f;
	}

	void ISubEffect.StarLinkFxHidden()
	{
		starLinkFxActive = 0f;
	}
}
