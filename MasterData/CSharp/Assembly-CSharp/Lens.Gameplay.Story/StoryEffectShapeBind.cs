using System;
using System.Collections.Generic;
using Lens.Gameplay.Story.ResStream;
using UnityEngine;

namespace Lens.Gameplay.Story;

[ExecuteAlways]
public class StoryEffectShapeBind : MonoBehaviour, IStreamRefHolder
{
	public enum FilterMode
	{
		None,
		Whitelist,
		Blacklist
	}

	public ParticleSystem shapeParticle;

	public CharacterActor characterActor;

	[Header("过滤模式")]
	public FilterMode filterMode;

	[Header("名称列表(模糊匹配)")]
	public List<string> filterNames = new List<string>();

	[Header("粒子发射概率(0~1)")]
	[Range(0f, 1f)]
	public float emissionProbability = 1f;

	private readonly List<SkinnedMeshRenderer> m_TargetRenderers = new List<SkinnedMeshRenderer>();

	private readonly List<ParticleSystem> m_ParticleSystems = new List<ParticleSystem>();

	private readonly List<float> m_RendererWeights = new List<float>();

	private readonly List<int> m_MaxParticleAllocations = new List<int>();

	private bool m_Initialized;

	private bool m_WaitingForCharacterLoad;

	private bool m_TemplateWasActive;

	private bool m_HasTemplateActiveState;

	private int m_BoundEntityInstanceId;

	public int TargetRendererCount => m_TargetRenderers.Count;

	public int GeneratedParticleSystemCount => m_ParticleSystems.Count;

	public int GeneratedMaxParticles
	{
		get
		{
			int num = 0;
			for (int i = 0; i < m_ParticleSystems.Count; i++)
			{
				ParticleSystem particleSystem = m_ParticleSystems.get_Item(i);
				if (particleSystem != null)
				{
					num += particleSystem.main.maxParticles;
				}
			}
			return num;
		}
	}

	public int GeneratedParticleCount
	{
		get
		{
			int num = 0;
			for (int i = 0; i < m_ParticleSystems.Count; i++)
			{
				ParticleSystem particleSystem = m_ParticleSystems.get_Item(i);
				if (particleSystem != null)
				{
					num += particleSystem.particleCount;
				}
			}
			return num;
		}
	}

	public EStreamRefHolder HolderKind => EStreamRefHolder.StoryEffectShapeBind;

	private void OnEnable()
	{
		SubscribeCharacterLoad();
		TryInitialize();
	}

	private void OnDisable()
	{
		UnsubscribeCharacterLoad();
		CleanupGeneratedParticles();
	}

	private void Update()
	{
		if (m_Initialized)
		{
			GameObject gameObject = ((characterActor != null) ? characterActor.GetEntityGo : null);
			int num = ((gameObject != null) ? gameObject.GetInstanceID() : 0);
			if (!characterActor || !characterActor.IsLoadCompleted || num != m_BoundEntityInstanceId)
			{
				CleanupGeneratedParticles();
				SubscribeCharacterLoad();
			}
		}
		else
		{
			SubscribeCharacterLoad();
			TryInitialize();
		}
	}

	private void OnDestroy()
	{
		UnsubscribeCharacterLoad();
		CleanupGeneratedParticles();
	}

	private void SubscribeCharacterLoad()
	{
		if (!m_WaitingForCharacterLoad && !(characterActor == null) && !characterActor.IsLoadCompleted)
		{
			characterActor.AddLoadCompleteAction(OnCharacterLoaded);
			m_WaitingForCharacterLoad = true;
		}
	}

	private void UnsubscribeCharacterLoad()
	{
		if (m_WaitingForCharacterLoad)
		{
			if (characterActor != null)
			{
				characterActor.RemoveLoadCompleteAction(OnCharacterLoaded);
			}
			m_WaitingForCharacterLoad = false;
		}
	}

	private void OnCharacterLoaded()
	{
		m_WaitingForCharacterLoad = false;
		TryInitialize();
	}

	private void TryInitialize()
	{
		if (m_Initialized || characterActor == null || !characterActor.IsLoadCompleted || shapeParticle == null || !shapeParticle.shape.enabled)
		{
			return;
		}
		GameObject getEntityGo = characterActor.GetEntityGo;
		if (!(getEntityGo == null))
		{
			UnsubscribeCharacterLoad();
			CollectRenderers(getEntityGo);
			if (m_TargetRenderers.Count != 0)
			{
				m_BoundEntityInstanceId = getEntityGo.GetInstanceID();
				m_Initialized = true;
				InitParticles();
				BindShape();
			}
		}
	}

	private void CollectRenderers(GameObject entity)
	{
		m_TargetRenderers.Clear();
		m_RendererWeights.Clear();
		SkinnedMeshRenderer[] componentsInChildren = entity.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
		float num = 0f;
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
		{
			if (!(skinnedMeshRenderer == null) && !(skinnedMeshRenderer.sharedMesh == null) && PassesFilter(skinnedMeshRenderer.gameObject.name))
			{
				float num2 = CalculateBoundsWeight(skinnedMeshRenderer);
				m_TargetRenderers.Add(skinnedMeshRenderer);
				m_RendererWeights.Add(num2);
				num += num2;
			}
		}
		if (m_TargetRenderers.Count == 0)
		{
			return;
		}
		if (num <= Mathf.Epsilon || float.IsNaN(num) || float.IsInfinity(num))
		{
			float value = 1f / (float)m_TargetRenderers.Count;
			for (int j = 0; j < m_RendererWeights.Count; j++)
			{
				m_RendererWeights.set_Item(j, value);
			}
		}
		else
		{
			float num3 = 1f / num;
			for (int k = 0; k < m_RendererWeights.Count; k++)
			{
				m_RendererWeights.get_Item(k) *= num3;
			}
		}
	}

	private static float CalculateBoundsWeight(SkinnedMeshRenderer renderer)
	{
		Vector3 size = renderer.localBounds.size;
		Vector3 lossyScale = renderer.transform.lossyScale;
		size.x *= Mathf.Abs(lossyScale.x);
		size.y *= Mathf.Abs(lossyScale.y);
		size.z *= Mathf.Abs(lossyScale.z);
		float num = 2f * (size.x * size.y + size.x * size.z + size.y * size.z);
		if (!(num > Mathf.Epsilon) || float.IsNaN(num) || float.IsInfinity(num))
		{
			return 0f;
		}
		return num;
	}

	private bool PassesFilter(string rendererName)
	{
		if (filterMode == FilterMode.None || filterNames == null || filterNames.Count == 0)
		{
			return true;
		}
		bool flag = false;
		for (int i = 0; i < filterNames.Count; i++)
		{
			string value = filterNames.get_Item(i);
			if (!string.IsNullOrEmpty(value) && rendererName.IndexOf(value, StringComparison.Ordinal) >= 0)
			{
				flag = true;
				break;
			}
		}
		if (filterMode != FilterMode.Whitelist)
		{
			return !flag;
		}
		return flag;
	}

	private void InitParticles()
	{
		if (shapeParticle == null)
		{
			return;
		}
		int count = m_TargetRenderers.Count;
		if (count == 0)
		{
			return;
		}
		BuildIntegerAllocations(Mathf.Max(shapeParticle.main.maxParticles, count), m_RendererWeights, m_MaxParticleAllocations, 1);
		float num = Mathf.Clamp01(emissionProbability);
		float num2 = 0f;
		m_TemplateWasActive = shapeParticle.gameObject.activeSelf;
		m_HasTemplateActiveState = true;
		for (int i = 0; i < count; i++)
		{
			float num3 = m_RendererWeights.get_Item(i);
			GameObject gameObject = UnityEngine.Object.Instantiate(shapeParticle.gameObject, shapeParticle.transform.parent);
			gameObject.SetActive(value: false);
			gameObject.name = shapeParticle.gameObject.name + "_" + m_TargetRenderers.get_Item(i).gameObject.name;
			gameObject.hideFlags |= HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild;
			ParticleSystem component = gameObject.GetComponent<ParticleSystem>();
			if (component == null)
			{
				DestroyObject(gameObject);
				continue;
			}
			ParticleSystem.MainModule main = component.main;
			main.maxParticles = m_MaxParticleAllocations.get_Item(i);
			component.randomSeed = (uint)((m_TargetRenderers.get_Item(i).GetInstanceID() * 397) ^ (i + 1));
			component.useAutoRandomSeed = false;
			ParticleSystem.EmissionModule emission = component.emission;
			if (emission.enabled)
			{
				float num4 = ((i == count - 1) ? Mathf.Max(0f, num - num2) : (num3 * num));
				num2 += num4;
				emission.rateOverTime = ScaleMinMaxCurve(emission.rateOverTime, num4);
				emission.rateOverDistance = ScaleMinMaxCurve(emission.rateOverDistance, num4);
				int burstCount = emission.burstCount;
				for (int j = 0; j < burstCount; j++)
				{
					ParticleSystem.Burst burst = emission.GetBurst(j);
					burst.count = AllocateBurstCount(burst.count, num, i);
					emission.SetBurst(j, burst);
				}
			}
			m_ParticleSystems.Add(component);
			gameObject.SetActive(value: true);
		}
		shapeParticle.gameObject.SetActive(value: false);
	}

	private static void BuildIntegerAllocations(int total, List<float> normalizedWeights, List<int> allocations, int minimumPerRenderer)
	{
		allocations.Clear();
		int count = normalizedWeights.Count;
		if (count != 0)
		{
			minimumPerRenderer = Mathf.Max(0, minimumPerRenderer);
			total = Mathf.Max(total, minimumPerRenderer * count);
			int num = total - minimumPerRenderer * count;
			int num2 = 0;
			float num3 = 0f;
			for (int i = 0; i < count; i++)
			{
				num3 += normalizedWeights.get_Item(i);
				int num4 = ((i == count - 1) ? num : Mathf.Clamp(Mathf.RoundToInt((float)num * num3), num2, num));
				allocations.Add(minimumPerRenderer + num4 - num2);
				num2 = num4;
			}
		}
	}

	private ParticleSystem.MinMaxCurve AllocateBurstCount(ParticleSystem.MinMaxCurve curve, float probability, int rendererIndex)
	{
		switch (curve.mode)
		{
		case ParticleSystemCurveMode.Constant:
		{
			int total2 = Mathf.Max(0, Mathf.RoundToInt(curve.constant * probability));
			return new ParticleSystem.MinMaxCurve(GetIntegerAllocation(total2, rendererIndex));
		}
		case ParticleSystemCurveMode.TwoConstants:
		{
			int num = Mathf.Max(0, Mathf.RoundToInt(curve.constantMin * probability));
			int total = Mathf.Max(num, Mathf.RoundToInt(curve.constantMax * probability));
			int integerAllocation = GetIntegerAllocation(num, rendererIndex);
			int num2 = Mathf.Max(integerAllocation, GetIntegerAllocation(total, rendererIndex));
			return new ParticleSystem.MinMaxCurve(integerAllocation, num2);
		}
		default:
			return ScaleMinMaxCurve(curve, m_RendererWeights.get_Item(rendererIndex) * probability);
		}
	}

	private int GetIntegerAllocation(int total, int rendererIndex)
	{
		if (total <= 0 || rendererIndex < 0 || rendererIndex >= m_RendererWeights.Count)
		{
			return 0;
		}
		float num = 0f;
		for (int i = 0; i < rendererIndex; i++)
		{
			num += m_RendererWeights.get_Item(i);
		}
		float num2 = num + m_RendererWeights.get_Item(rendererIndex);
		int num3 = Mathf.Clamp(Mathf.RoundToInt((float)total * num), 0, total);
		return ((rendererIndex == m_RendererWeights.Count - 1) ? total : Mathf.Clamp(Mathf.RoundToInt((float)total * num2), num3, total)) - num3;
	}

	private static ParticleSystem.MinMaxCurve ScaleMinMaxCurve(ParticleSystem.MinMaxCurve curve, float scale)
	{
		switch (curve.mode)
		{
		case ParticleSystemCurveMode.Constant:
			return new ParticleSystem.MinMaxCurve(curve.constant * scale);
		case ParticleSystemCurveMode.TwoConstants:
			return new ParticleSystem.MinMaxCurve(curve.constantMin * scale, curve.constantMax * scale);
		case ParticleSystemCurveMode.Curve:
		case ParticleSystemCurveMode.TwoCurves:
			curve.curveMultiplier *= scale;
			return curve;
		default:
			return curve;
		}
	}

	private void BindShape()
	{
		int num = Mathf.Min(m_ParticleSystems.Count, m_TargetRenderers.Count);
		for (int i = 0; i < num; i++)
		{
			ParticleSystem particleSystem = m_ParticleSystems.get_Item(i);
			SkinnedMeshRenderer skinnedMeshRenderer = m_TargetRenderers.get_Item(i);
			if (!(particleSystem == null) && !(skinnedMeshRenderer == null))
			{
				ParticleSystem.ShapeModule shape = particleSystem.shape;
				shape.shapeType = ParticleSystemShapeType.SkinnedMeshRenderer;
				shape.skinnedMeshRenderer = skinnedMeshRenderer;
				shape.position = Vector3.zero;
				shape.rotation = Vector3.zero;
				shape.scale = Vector3.one;
			}
		}
	}

	public void CleanupGeneratedParticles()
	{
		for (int i = 0; i < m_ParticleSystems.Count; i++)
		{
			if (m_ParticleSystems.get_Item(i) != null)
			{
				DestroyObject(m_ParticleSystems.get_Item(i).gameObject);
			}
		}
		m_ParticleSystems.Clear();
		if (shapeParticle != null && m_HasTemplateActiveState)
		{
			shapeParticle.gameObject.SetActive(m_TemplateWasActive);
		}
		m_HasTemplateActiveState = false;
		m_TargetRenderers.Clear();
		m_RendererWeights.Clear();
		m_MaxParticleAllocations.Clear();
		m_BoundEntityInstanceId = 0;
		m_Initialized = false;
	}

	private static void DestroyObject(GameObject go)
	{
		if (!(go == null))
		{
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(go);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(go);
			}
		}
	}

	public void Rebind()
	{
		CleanupGeneratedParticles();
		SubscribeCharacterLoad();
		TryInitialize();
	}

	public void CaptureStreamRefs(List<StreamRefSlot> outSlots)
	{
		if (!(characterActor == null) && !(characterActor.GetEntityGo == null))
		{
			outSlots.Add(new StreamRefSlot
			{
				slot = 0,
				target = characterActor.GetEntityGo.transform
			});
		}
	}

	public void RestoreStreamRef(int slot, Transform target)
	{
		if (slot == 0 && !(target == null))
		{
			CharacterActor componentInParent = target.GetComponentInParent<CharacterActor>();
			if (!(componentInParent == null))
			{
				UnsubscribeCharacterLoad();
				characterActor = componentInParent;
				Rebind();
			}
		}
	}
}
