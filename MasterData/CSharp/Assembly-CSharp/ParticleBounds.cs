using System;
using System.Collections;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Pool;

[ExecuteInEditMode]
public class ParticleBounds : SubEffectBase
{
	[Serializable]
	public class ParticleParam
	{
		public ParticleSystem.MinMaxCurve oriStartSize;

		public ParticleSystem.MinMaxCurve oriStartSizeX;

		public ParticleSystem.MinMaxCurve oriStartSizeY;

		public ParticleSystem.MinMaxCurve oriStartSizeZ;

		public ParticleSystem.MinMaxCurve oriStartSpeed;

		public ParticleSystem.MinMaxCurve oriEmissionRate;

		public float oriStartSizeMultiplier;

		public float oriStartSizeXMultiplier;

		public float oriStartSizeYMultiplier;

		public float oriStartSizeZMultiplier;

		public float oriStartSpeedMultiplier;

		public float oriEmissionRateMultiplier;

		public ParticleParam(ParticleSystem p)
		{
			oriStartSize = p.main.startSize;
			oriStartSize.constantMin = p.main.startSize.constantMin;
			oriStartSize.constantMax = p.main.startSizeMultiplier;
			oriStartSizeX = p.main.startSizeX;
			oriStartSizeX.constantMin = p.main.startSizeX.constantMin;
			oriStartSizeX.constantMax = p.main.startSizeXMultiplier;
			oriStartSizeY = p.main.startSizeY;
			oriStartSizeY.constantMin = p.main.startSizeY.constantMin;
			oriStartSizeY.constantMax = p.main.startSizeYMultiplier;
			oriStartSizeZ = p.main.startSizeZ;
			oriStartSizeZ.constantMin = p.main.startSizeZ.constantMin;
			oriStartSizeZ.constantMax = p.main.startSizeZMultiplier;
			oriStartSpeed = p.main.startSpeed;
			oriStartSpeed.constantMin = p.main.startSpeed.constantMin;
			oriStartSpeed.constantMax = p.main.startSpeedMultiplier;
			oriEmissionRate = p.emission.rateOverTime;
			oriEmissionRate.constantMin = p.emission.rateOverTime.constantMin;
			oriEmissionRate.constantMax = p.emission.rateOverTimeMultiplier;
			oriStartSizeMultiplier = p.main.startSizeMultiplier;
			oriStartSizeXMultiplier = p.main.startSizeXMultiplier;
			oriStartSizeYMultiplier = p.main.startSizeYMultiplier;
			oriStartSizeZMultiplier = p.main.startSizeZMultiplier;
			oriStartSpeedMultiplier = p.main.startSpeedMultiplier;
			oriEmissionRateMultiplier = p.emission.rateOverTimeMultiplier;
		}
	}

	public class ParticleParam02
	{
		public ParticleSystem.MinMaxCurve oriEmissionBurstsCount;

		public int oriEmissionBurstsListCount;

		public ParticleParam02(ParticleSystem p)
		{
			oriEmissionBurstsListCount = p.emission.burstCount;
		}
	}

	[Header("影响：大小，速度，数量")]
	public List<ParticleSystem> particles = new List<ParticleSystem>();

	[Header("标准高度: 根据BaseSkinMeshRenderer计算")]
	public float baseHeight = 1f;

	[Header("当前高度: 根据SelfSkinMeshRenderer计算")]
	public SkinnedMeshRenderer selfSkinMeshRenderer;

	public float curHeight = 1f;

	public bool setSkinMeshRenderer;

	public bool autoSkinMeshRenderer = true;

	[Header("大小 相关参数")]
	public AnimationCurve sizeRate = new AnimationCurve(new Keyframe(0f, 0f, 1f, 1f), new Keyframe(10f, 10f, 1f, 1f));

	public float sizeRateMin = 0.1f;

	public float sizeRateMax = 10f;

	[Header("体型适配: 大体型放大粒子 小体型缩小粒子, 最终大小限制在上下限内")]
	public bool clampFinalParticleSize = true;

	public float finalParticleSizeMin = 0.05f;

	public float finalParticleSizeMax = 2f;

	[Header("速度 相关参数")]
	public AnimationCurve speedRate = new AnimationCurve(new Keyframe(0f, 0f, 1f, 1f), new Keyframe(10f, 10f, 1f, 1f));

	public float speedRateMin = 0.1f;

	public float speedRateMax = 10f;

	[Header("数量 相关参数")]
	public AnimationCurve emissionRate = new AnimationCurve(new Keyframe(0f, 0f, 1f, 1f), new Keyframe(10f, 10f, 1f, 1f));

	public float emissionRateMin = 0.1f;

	public float emissionRateMax = 10f;

	[Header("爆发粒子数量 相关参数")]
	public AnimationCurve burstCount = new AnimationCurve(new Keyframe(0f, 0f, 1f, 1f), new Keyframe(10f, 10f, 1f, 1f));

	public float burstCountMin = 0.1f;

	public float burstCountMax = 10f;

	[Header("Debug使用")]
	public bool updateAdaption;

	public bool autoBaseSkinMeshRenderer;

	public bool UseSafeBaseValue;

	public float baseSkinHeight = 1f;

	public SkinnedMeshRenderer baseSkinMeshRenderer;

	public List<ParticleParam> particleParams;

	public List<ParticleParam02> particleParams02;

	private bool forceRatio;

	private bool needUpdateForSetShape = true;

	private bool hasSetSkinMeshRenderer;

	private Vector3 lastScale = Vector3.one;

	private int fxLayer = -1;

	private ParticleSystem.Burst[] burstBuffer = Array.Empty<ParticleSystem.Burst>();

	private int FxLayer
	{
		get
		{
			if (fxLayer < 0)
			{
				fxLayer = LayerMask.NameToLayer("Fx");
			}
			return fxLayer;
		}
	}

	private new void OnEnable()
	{
		if (setSkinMeshRenderer)
		{
			StartCoroutine(SetParticleShapeWithDelay());
		}
		SetAdaption(selfSkinMeshRenderer);
		if (Application.isPlaying)
		{
			updateAdaption = false;
			lastScale = transform.lossyScale;
		}
		if (UseSafeBaseValue)
		{
			baseHeight = baseSkinHeight;
		}
	}

	private void OnDisable()
	{
		Free();
	}

	private void Update()
	{
		if (updateAdaption || lastScale != transform.lossyScale)
		{
			SetAdaption(selfSkinMeshRenderer);
			lastScale = transform.lossyScale;
		}
		if (autoSkinMeshRenderer)
		{
			if (selfSkinMeshRenderer == null)
			{
				GetRenderers();
			}
			else
			{
				SetAdaption(selfSkinMeshRenderer);
			}
		}
		if (autoBaseSkinMeshRenderer)
		{
			if (baseSkinMeshRenderer == null)
			{
				GetBaseRenderers();
			}
			else
			{
				baseHeight = baseSkinMeshRenderer.bounds.size.y;
			}
		}
		if (UseSafeBaseValue)
		{
			if (baseHeight != 0f)
			{
				baseHeight = baseSkinHeight;
			}
			else
			{
				UseSafeBaseValue = false;
			}
		}
		if (Application.isPlaying && needUpdateForSetShape && selfSkinMeshRenderer != null && selfSkinMeshRenderer.sharedMesh != null)
		{
			SetParticleShapeSkinMeshRenderer();
		}
	}

	protected override void Bind(IModel model)
	{
		if (gameObject.activeSelf)
		{
			GetRenderers(model.gameObject.transform);
			GetBaseRenderers(model.gameObject.transform);
			SetAdaption(selfSkinMeshRenderer);
			if (autoBaseSkinMeshRenderer)
			{
				SetBaseSkinMeshRenderer();
			}
			if (UseSafeBaseValue)
			{
				baseHeight = baseSkinHeight;
			}
		}
	}

	protected override void UnBind()
	{
		selfSkinMeshRenderer = null;
		baseSkinMeshRenderer = null;
	}

	public void GetRenderers(Transform trs = null)
	{
		Transform transform;
		if (trs == null)
		{
			transform = ((base.transform.gameObject.layer == FxLayer) ? base.transform.parent : base.transform);
		}
		else
		{
			transform = trs;
		}
		if (!(transform != null))
		{
			return;
		}
		CollectRenderer(transform);
		if (selfSkinMeshRenderer == null)
		{
			if (transform.parent != null)
			{
				transform = transform.parent;
			}
			if (transform != null)
			{
				CollectRenderer(transform);
			}
		}
	}

	public void GetBaseRenderers(Transform trs = null)
	{
		Transform transform;
		if (trs == null)
		{
			transform = ((base.transform.gameObject.layer == FxLayer) ? base.transform.parent : base.transform);
		}
		else
		{
			transform = trs;
		}
		if (!(transform != null))
		{
			return;
		}
		CollectBaseRenderer(transform);
		if (baseSkinMeshRenderer == null)
		{
			if (transform.parent != null)
			{
				transform = transform.parent;
			}
			if (transform != null)
			{
				CollectBaseRenderer(transform);
			}
		}
	}

	public void CollectRenderer(Transform characterRoot)
	{
		List<SkinnedMeshRenderer> list = CollectionPool<List<SkinnedMeshRenderer>, SkinnedMeshRenderer>.Get();
		characterRoot.GetComponentsInChildren(includeInactive: false, list);
		foreach (SkinnedMeshRenderer item in list)
		{
			if (item.name.MEquals("mesh_body"))
			{
				selfSkinMeshRenderer = item;
				curHeight = selfSkinMeshRenderer.bounds.size.y;
				break;
			}
		}
		CollectionPool<List<SkinnedMeshRenderer>, SkinnedMeshRenderer>.Release(list);
	}

	public void CollectBaseRenderer(Transform characterRoot)
	{
		List<SkinnedMeshRenderer> list = CollectionPool<List<SkinnedMeshRenderer>, SkinnedMeshRenderer>.Get();
		characterRoot.GetComponentsInChildren(includeInactive: false, list);
		foreach (SkinnedMeshRenderer item in list)
		{
			if (item.name.MEquals("mesh_body"))
			{
				baseSkinMeshRenderer = item;
				baseHeight = baseSkinMeshRenderer.bounds.size.y;
				break;
			}
		}
		CollectionPool<List<SkinnedMeshRenderer>, SkinnedMeshRenderer>.Release(list);
	}

	public void SetBaseSkinMeshRenderer()
	{
		if (baseSkinMeshRenderer == null)
		{
			Debug.LogWarning("如果没有Base SkinMeshRenderer，则不更新标准高度");
		}
		else
		{
			baseHeight = baseSkinMeshRenderer.bounds.size.y;
		}
	}

	private IEnumerator SetParticleShapeWithDelay()
	{
		yield return null;
		SetSkinMeshRenderer();
	}

	public void SetSkinMeshRenderer()
	{
		if (selfSkinMeshRenderer == null)
		{
			return;
		}
		if (selfSkinMeshRenderer.sharedMesh == null)
		{
			needUpdateForSetShape = true;
			hasSetSkinMeshRenderer = false;
			return;
		}
		for (int i = 0; i < particles.Count; i++)
		{
			if (!(particles.get_Item(i) == null))
			{
				ParticleSystem.ShapeModule shape = particles.get_Item(i).shape;
				if (shape.shapeType == ParticleSystemShapeType.SkinnedMeshRenderer)
				{
					shape.skinnedMeshRenderer = selfSkinMeshRenderer;
				}
			}
		}
	}

	private void SetParticleShapeSkinMeshRenderer()
	{
		for (int i = 0; i < particles.Count; i++)
		{
			if (!(particles.get_Item(i) == null))
			{
				ParticleSystem.ShapeModule shape = particles.get_Item(i).shape;
				if (shape.shapeType == ParticleSystemShapeType.SkinnedMeshRenderer)
				{
					shape.skinnedMeshRenderer = selfSkinMeshRenderer;
				}
			}
		}
		hasSetSkinMeshRenderer = true;
		needUpdateForSetShape = false;
	}

	private void OnAudioFilterRead(float[] data, int channels)
	{
		throw new NotImplementedException();
	}

	public void Free()
	{
		forceRatio = true;
		for (int i = 0; i < particles.Count; i++)
		{
			if (!(particles.get_Item(i) == null))
			{
				SetScalePerParticle(particles.get_Item(i), i, 1f);
				SetSpeedEmissionPerParticle(particles.get_Item(i), i, 1f);
			}
		}
		forceRatio = false;
	}

	public void FreeBurstsOnly()
	{
		forceRatio = true;
		for (int i = 0; i < particles.Count; i++)
		{
			if (!(particles.get_Item(i) == null))
			{
				SetEmissionPerParticle(particles.get_Item(i), i, 1f);
			}
		}
		forceRatio = false;
	}

	public void SetAdaption(SkinnedMeshRenderer selfSkinMeshRenderer)
	{
		if (selfSkinMeshRenderer == null || particleParams.Count == 0)
		{
			return;
		}
		curHeight = selfSkinMeshRenderer.bounds.size.y;
		float num = Mathf.Abs(selfSkinMeshRenderer.transform.lossyScale.y);
		if (num < 0.0001f)
		{
			num = 1f;
		}
		float ratio = curHeight / num / baseHeight;
		for (int i = 0; i < particles.Count; i++)
		{
			if (!(particles.get_Item(i) == null))
			{
				SetScalePerParticle(particles.get_Item(i), i, ratio);
				SetSpeedEmissionPerParticle(particles.get_Item(i), i, ratio);
			}
		}
	}

	private void SetScalePerParticle(ParticleSystem p, int index, float ratio)
	{
		if (p == null || index < 0 || index >= particleParams.Count || particleParams.get_Item(index) == null)
		{
			return;
		}
		ParticleParam particleParam = particleParams.get_Item(index);
		float num = ParamRemap(ratio, sizeRate, sizeRateMin, sizeRateMax);
		ParticleSystem.MainModule main = p.main;
		ParticleSystem.MinMaxCurve startSize = main.startSize;
		if (main.startSize3D)
		{
			if (startSize.mode == ParticleSystemCurveMode.Constant)
			{
				main.startSizeXMultiplier = AdaptParticleSize(particleParam.oriStartSizeXMultiplier, num);
				main.startSizeYMultiplier = AdaptParticleSize(particleParam.oriStartSizeYMultiplier, num);
				main.startSizeZMultiplier = AdaptParticleSize(particleParam.oriStartSizeZMultiplier, num);
			}
			if (startSize.mode == ParticleSystemCurveMode.TwoConstants)
			{
				main.startSizeXMultiplier = AdaptParticleSize(particleParam.oriStartSizeXMultiplier, num);
				float min = AdaptParticleSize(particleParam.oriStartSizeX.constantMin, num);
				main.startSizeX = new ParticleSystem.MinMaxCurve(min, main.startSizeXMultiplier);
				main.startSizeYMultiplier = AdaptParticleSize(particleParam.oriStartSizeYMultiplier, num);
				float min2 = AdaptParticleSize(particleParam.oriStartSizeY.constantMin, num);
				main.startSizeY = new ParticleSystem.MinMaxCurve(min2, main.startSizeYMultiplier);
				main.startSizeZMultiplier = AdaptParticleSize(particleParam.oriStartSizeZMultiplier, num);
				float min3 = AdaptParticleSize(particleParam.oriStartSizeZ.constantMin, num);
				main.startSizeZ = new ParticleSystem.MinMaxCurve(min3, main.startSizeZMultiplier);
			}
		}
		else
		{
			if (startSize.mode == ParticleSystemCurveMode.Constant)
			{
				main.startSizeMultiplier = AdaptParticleSize(particleParam.oriStartSizeMultiplier, num);
			}
			if (startSize.mode == ParticleSystemCurveMode.TwoConstants)
			{
				main.startSizeMultiplier = AdaptParticleSize(particleParam.oriStartSizeMultiplier, num);
				float min4 = AdaptParticleSize(particleParam.oriStartSize.constantMin, num);
				main.startSize = new ParticleSystem.MinMaxCurve(min4, main.startSizeMultiplier);
			}
		}
		ParticleSystemRenderer component = p.GetComponent<ParticleSystemRenderer>();
		if ((bool)component && component.enabled && (bool)component.sharedMaterial && component.sharedMaterial.HasProperty("_OffsetTransformScale"))
		{
			component.sharedMaterial.SetVector("_OffsetTransformScale", Vector4.one * num);
		}
	}

	private void SetSpeedEmissionPerParticle(ParticleSystem p, int index, float ratio)
	{
		if (!(p == null) && index >= 0 && index < particleParams.Count && particleParams.get_Item(index) != null)
		{
			ParticleParam particleParam = particleParams.get_Item(index);
			float num = ParamRemap(ratio, sizeRate, sizeRateMin, sizeRateMax);
			float num2 = ParamRemap(ratio, speedRate, speedRateMin, speedRateMax);
			float num3 = ParamRemap(ratio, emissionRate, emissionRateMin, emissionRateMax);
			ParticleSystem.MainModule main = p.main;
			ParticleSystem.MinMaxCurve startSpeed = main.startSpeed;
			if (startSpeed.mode == ParticleSystemCurveMode.Constant)
			{
				main.startSpeedMultiplier = particleParam.oriStartSpeedMultiplier * num2;
			}
			if (startSpeed.mode == ParticleSystemCurveMode.TwoConstants)
			{
				main.startSpeedMultiplier = particleParam.oriStartSpeedMultiplier * num2;
				float min = particleParam.oriStartSpeed.constantMin * num;
				main.startSpeed = new ParticleSystem.MinMaxCurve(min, main.startSpeedMultiplier);
			}
			ParticleSystem.EmissionModule emission = p.emission;
			ParticleSystem.MinMaxCurve rateOverTime = emission.rateOverTime;
			if (rateOverTime.mode == ParticleSystemCurveMode.Constant)
			{
				emission.rateOverTimeMultiplier = particleParam.oriEmissionRateMultiplier * num3;
			}
			if (rateOverTime.mode == ParticleSystemCurveMode.TwoConstants)
			{
				emission.rateOverTimeMultiplier = particleParam.oriEmissionRateMultiplier * num3;
				float min2 = particleParam.oriEmissionRate.constantMin * num;
				emission.rateOverTime = new ParticleSystem.MinMaxCurve(min2, emission.rateOverTimeMultiplier);
			}
		}
	}

	public void SetBurstsAdaption(SkinnedMeshRenderer selfSkinMeshRenderer)
	{
		if (selfSkinMeshRenderer == null || particleParams02.Count == 0)
		{
			return;
		}
		curHeight = selfSkinMeshRenderer.bounds.size.y;
		float ratio = curHeight / baseHeight;
		Debug.Log("ratio: " + ratio);
		for (int i = 0; i < particles.Count; i++)
		{
			if (!(particles.get_Item(i) == null))
			{
				SetEmissionPerParticle(particles.get_Item(i), i, ratio);
			}
		}
	}

	private void SetEmissionPerParticle(ParticleSystem p, int index, float ratio)
	{
		if (p == null || index < 0 || index >= particleParams02.Count || particleParams02.get_Item(index) == null)
		{
			return;
		}
		ParticleParam02 particleParam = particleParams02.get_Item(index);
		ParticleSystem.EmissionModule emission = p.emission;
		if (emission.burstCount != 0)
		{
			particleParam.oriEmissionBurstsListCount = emission.burstCount;
			if (burstBuffer.Length < particleParam.oriEmissionBurstsListCount)
			{
				Array.Resize(ref burstBuffer, particleParam.oriEmissionBurstsListCount);
			}
			emission.GetBursts(burstBuffer);
			for (int i = 0; i < particleParam.oriEmissionBurstsListCount; i++)
			{
				float constantMax = burstBuffer[i].count.constantMax;
				float num = ParamRemap(ratio, burstCount, burstCountMin, burstCountMax);
				burstBuffer[i] = new ParticleSystem.Burst(burstBuffer[i].time, constantMax * num);
			}
			emission.SetBursts(burstBuffer, particleParam.oriEmissionBurstsListCount);
		}
	}

	private float ParamRemap(float ori, AnimationCurve curve, float min, float max)
	{
		if (forceRatio)
		{
			return 1f;
		}
		return Mathf.Clamp(curve.Evaluate(ori), min, max);
	}

	private float AdaptParticleSize(float originalSize, float sizeScale)
	{
		float num = originalSize * sizeScale;
		if (forceRatio || !clampFinalParticleSize)
		{
			return num;
		}
		return Mathf.Clamp(num, finalParticleSizeMin, finalParticleSizeMax);
	}
}
