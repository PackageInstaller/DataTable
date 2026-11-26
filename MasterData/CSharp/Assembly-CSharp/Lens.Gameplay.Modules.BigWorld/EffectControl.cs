using System;
using System.Collections;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using GPUSkinInstancing;
using Gameplay.Modules.BigWorld.Core.Effect;
using Lens.Framework;
using Lens.Framework.Avatar;
using Lens.Framework.Core;
using Lens.Framework.Extension;
using Lens.Gameplay.Managers;
using Lens.RenderPipeline;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Rendering;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld;

[ExecuteAlways]
[ControlExecuteInEditor]
public class EffectControl : MonoBehaviour, IEffect, IPoolObject, IEffectAgentDriver
{
	public enum FitCollisionMode
	{
		None,
		Start,
		Update
	}

	[Flags]
	public enum EEndMode
	{
		AutoFade = 2,
		Animation = 4,
		EndDissolve = 8,
		AnimState = 0x10
	}

	private struct BaseCounts
	{
		public int animator;

		public int gpuSkin;

		public int particle;

		public int particleSpeed;

		public int mesh;

		public int subEffect;

		public int postProcess;

		public int light;

		public int bullet;

		public int trail;

		public int hidden;
	}

	public bool autoSimulate;

	public bool simulataWithChildren;

	public bool playOnAwake;

	[Header("Fit Collision")]
	public List<GameObject> fitColGameObjects = new List<GameObject>();

	public FitCollisionMode fitCollisionMode;

	public LayerMask fitColLayerMask = 4113;

	public float fitColDisUp = 1f;

	public float fitColDisDown = 500f;

	[Space(5f)]
	public bool fitColMoveRot = true;

	public float fitColAngleLimit = 60f;

	public bool fitColMovePos;

	public float fitColMovePosHeight = 0.1f;

	public bool fitColHeightDynamic;

	[Space(20f)]
	public List<Animator> animator;

	public List<GPUSkinInstancingPreview> gpuSkinPreviews = new List<GPUSkinInstancingPreview>();

	public EEffectDirection direction;

	public EEndMode endFreeMode = EEndMode.AutoFade;

	public string startTriggerName = "idle";

	public string endTriggerName = "end";

	public List<ParticleSystem> particleSystemArr;

	public List<float> particleSystemSimulationSpeeds = new List<float>();

	public List<MeshRenderer> meshRendererArr;

	public List<MonoBehaviour> subEffectsMono = new List<MonoBehaviour>();

	public List<EffectFXPostProcessManagerPs> effectFXPostProcessManagerPs = new List<EffectFXPostProcessManagerPs>();

	public List<Light> lights;

	public List<GameObject> bulletHeadNodes = new List<GameObject>();

	public int endingTime;

	[Header("KiboBattle Hiden Fx")]
	public List<GameObject> hidenFx = new List<GameObject>();

	[Header("Adaptive DepthOffset")]
	public bool useAdaptiveDepthOffset;

	public Vector4 adaptiveOffsetParam = new Vector4(1f, 2f, -0.5f, -1.5f);

	private Dictionary<IEffectFadeChannel, float> m_fadeChannels = new Dictionary<IEffectFadeChannel, float>();

	public float channelCommon = 1f;

	public float channelAnim = 1f;

	public float channelFree = 1f;

	private float fadeControl = 1f;

	private bool fadeValDirty;

	private float m_lastApplyFadeDebugLogTime;

	[Header("摧毁前渐隐时间(秒)")]
	public float fadeDuration = 0.5f;

	[Header("透明度(K动画专用参数)")]
	[Range(0f, 1f)]
	public float animFadeControl = 1f;

	private float animFadeRealVal;

	[Header("Dissolve Control")]
	public bool useDissolveControl;

	[Range(0f, 1f)]
	public float dissolveControl = 1f;

	public float dissolveDuration = 0.5f;

	[SerializeField]
	private List<ParticleSystemRenderer> endDissolveSystemRenderers;

	private bool fitColMovePosHeightSet;

	private MaterialPropertyBlock m_props;

	public Action<EffectControl> onDestroyCb;

	private HashSet<EffectHideReason> m_HideReasons = new HashSet<EffectHideReason>();

	private float logicDeltaTime;

	private int m_playFrame = -1;

	private bool m_requiresPooledParticleStartup;

	private List<ParticleSystem> m_pooledParticleStartupSystems;

	private float m_pooledParticleStartupRemainingTime;

	private List<ParticleSystem> m_visibleParticleStartupSystems;

	private bool m_agentDriverBound;

	private string m_EffectName = string.Empty;

	private GameObject m_gameObject;

	private Transform m_transform;

	private EffectOwnerType m_EffectOwnerType;

	private bool m_isSkillSourceEffect;

	private bool m_freezeRotX;

	private bool m_freezeRotY;

	private bool m_freezeRotZ;

	private Vector3 m_freezeLocalOffset;

	private Quaternion m_freezeLocalRotation = Quaternion.identity;

	private Vector3 m_freezeInitialEuler;

	private const int INVALID_LAYER = -999;

	private int m_layer = -999;

	[NonSerialized]
	private List<Renderer> m_renders = new List<Renderer>();

	private bool m_rendererCacheValid;

	private Quaternion m_finalRot = Quaternion.identity;

	[NonSerialized]
	public ECampType campType;

	[NonSerialized]
	public EEntityType entityType;

	private int m_ownerEntityId;

	private bool m_pause;

	private bool m_ignorePause;

	private bool m_manualUpdate;

	internal bool m_sceneFxBatchSleeping;

	private Mesh _defaultMesh;

	private bool _trailMaterialHasInstantiate;

	private List<Material> _ownedTrailMats;

	private bool _materialHasInstantiate;

	private int _fitCollisionMode;

	private Coroutine m_fadeCoroutine;

	private AssetHandle handler;

	private Transform parent;

	private EffectLODTool _effectLODTool;

	private BaseCounts m_baseCounts;

	private bool m_isInitialized;

	private List<EffectCollector> m_activeCollectors;

	private float m_pauseShaderTime;

	private float m_accumulatedTimeOffset;

	private MaterialPropertyBlock props => m_props ?? (m_props = new MaterialPropertyBlock());

	public EffectAgent Agent { get; } = new EffectAgent();

	int IEffect.freeTime => endingTime;

	public float destroyTime { get; set; }

	float IEffect.playSpeed { get; set; } = 1f;

	long IEffect.index { get; set; }

	bool IEffect.isIgnorPriorityRef { get; set; }

	bool IEffect.isHitEffect { get; set; }

	public bool isFollowModelLayer { get; set; }

	public EffectHideFadeType hideFadeType { get; set; }

	bool IEffect.isBind { get; set; }

	string IEffect.EffectName => m_EffectName;

	GameObject IEffect.gameObject => m_gameObject;

	Transform IEffect.transform => m_transform;

	AudioSourceWrap IEffect.atomSourceWrap { get; set; }

	EffectOwnerType IEffect.EffectOwnerType
	{
		get
		{
			return m_EffectOwnerType;
		}
		set
		{
			m_EffectOwnerType = value;
			ApplyFadeVal();
		}
	}

	bool IEffect.isSkillSourceEffect
	{
		get
		{
			return m_isSkillSourceEffect;
		}
		set
		{
			m_isSkillSourceEffect = value;
		}
	}

	public float timeScale
	{
		get
		{
			if (m_ownerEntityId == 0 || !TimeScaleManager.IsEntityIgnoreGlobalTimeScale(m_ownerEntityId))
			{
				return TimeScaleManager.GetTimeScale(campType, entityType);
			}
			return TimeScaleManager.DefaultScale;
		}
	}

	public float deltaTime
	{
		get
		{
			if (m_ignorePause)
			{
				return Time.unscaledDeltaTime;
			}
			return TimeManager.globalDeltaTime * timeScale;
		}
	}

	public event Action<EffectControl> onRenderersChanged;

	public void SetOwnerEntityId(int entityId)
	{
		m_ownerEntityId = entityId;
	}

	internal void SetSceneFxBatchSleeping(bool sleeping)
	{
		m_sceneFxBatchSleeping = sleeping;
	}

	private void Awake()
	{
		((IEffect)this).playSpeed = 1f;
		CacheLayer();
		m_EffectName = gameObject.name;
		_fitCollisionMode = (int)fitCollisionMode;
		EnsureAgentDriverBound();
		UpdateGPUSkin();
		if (Application.isPlaying)
		{
			if (!_trailMaterialHasInstantiate)
			{
				TryAddTrailMaterial(endDissolveSystemRenderers);
			}
			_trailMaterialHasInstantiate = true;
		}
	}

	private void CacheLayer()
	{
		if (m_layer == -999)
		{
			m_layer = gameObject.layer;
		}
	}

	private void TryAddTrailMaterial(List<ParticleSystemRenderer> endDissolveSystemRenderersList)
	{
		if (endDissolveSystemRenderersList == null)
		{
			return;
		}
		foreach (ParticleSystemRenderer endDissolveSystemRenderers in endDissolveSystemRenderersList)
		{
			if (endDissolveSystemRenderers.IsNull())
			{
				continue;
			}
			Material trailMaterial = endDissolveSystemRenderers.trailMaterial;
			if (!trailMaterial.IsNull() && trailMaterial.HasProperty(MaterialPropId.DissolveRange))
			{
				Material item = (endDissolveSystemRenderers.trailMaterial = AssetManager.Instance.Instantiate("EffectControl", trailMaterial));
				if (_ownedTrailMats == null)
				{
					_ownedTrailMats = new List<Material>();
				}
				_ownedTrailMats.Add(item);
			}
		}
	}

	public void Initialize()
	{
		string location = "Assets/ResourcesAssets/Effect/Mesh/PlaneMeshRender.mesh";
		if (Define.projectType == EProjectType.Bundle)
		{
			handler = AzurAssets.LoadAssetSync<Mesh>(location);
			if (handler != null && handler.Status == EOperationStatus.Succeed && handler.Status == EOperationStatus.Succeed)
			{
				_defaultMesh = handler.GetAssetObject<Mesh>();
			}
		}
		TrySetDefaultMesh(particleSystemArr);
	}

	private void TrySetDefaultMesh(List<ParticleSystem> particleSystemList)
	{
		if (_defaultMesh == null || particleSystemList == null)
		{
			return;
		}
		foreach (ParticleSystem particleSystem in particleSystemList)
		{
			if (particleSystem != null)
			{
				ParticleSystemRenderer component = particleSystem.GetComponent<ParticleSystemRenderer>();
				if (component != null && component.renderMode == ParticleSystemRenderMode.Mesh && component.mesh == null)
				{
					component.mesh = _defaultMesh;
					component.lightProbeUsage = LightProbeUsage.Off;
				}
			}
		}
	}

	public void SetMaterialBlock(MaterialPropertyBlock _propertyBlock)
	{
		List<Renderer> list = CollectionPool<List<Renderer>, Renderer>.Get();
		gameObject.GetComponentsInChildren(includeInactive: false, list);
		for (int i = 0; i < list.Count; i++)
		{
			list.get_Item(i).AZSetPropertyBlock("EffectControl", _propertyBlock);
		}
		CollectionPool<List<Renderer>, Renderer>.Release(list);
	}

	public void SetEffectFxVisible(bool isVisible, bool ignoreTimeline = false)
	{
		if (this.effectFXPostProcessManagerPs == null)
		{
			return;
		}
		for (int i = 0; i < this.effectFXPostProcessManagerPs.Count; i++)
		{
			EffectFXPostProcessManagerPs effectFXPostProcessManagerPs = this.effectFXPostProcessManagerPs.get_Item(i);
			if (!effectFXPostProcessManagerPs.IsNull() && (!ignoreTimeline || !effectFXPostProcessManagerPs.isTimelineAlwaysOpening))
			{
				effectFXPostProcessManagerPs.enabled = isVisible;
			}
		}
	}

	protected void OnEnable()
	{
		EnsureAgentDriverBound();
	}

	protected void OnDisable()
	{
	}

	private static void SafeDestroyMat(Material m)
	{
		UnityEngine.Object.Destroy(m);
	}

	private static bool IsRuntimeInstance(Material m)
	{
		if ((bool)m)
		{
			return m.name.EndsWith(" (Instance)", StringComparison.Ordinal);
		}
		return false;
	}

	private void OnDestroy()
	{
		if (_ownedTrailMats != null)
		{
			for (int i = 0; i < _ownedTrailMats.Count; i++)
			{
				AssetManager.Instance.DestroyNewAsset(_ownedTrailMats.get_Item(i));
			}
			_ownedTrailMats.Clear();
		}
		if (_materialHasInstantiate)
		{
			if (!m_rendererCacheValid && m_renders.Count == 0)
			{
				gameObject.GetComponentsInChildren(includeInactive: false, m_renders);
			}
			for (int j = 0; j < m_renders.Count; j++)
			{
				Renderer renderer = m_renders.get_Item(j);
				if ((bool)renderer)
				{
					renderer.MaterialsDestroy();
				}
			}
		}
		if (Application.isPlaying && _defaultMesh != null)
		{
			_defaultMesh = null;
			if (particleSystemArr != null)
			{
				foreach (ParticleSystem item in particleSystemArr)
				{
					if (item != null)
					{
						ParticleSystemRenderer component = item.GetComponent<ParticleSystemRenderer>();
						if (component != null && component.renderMode == ParticleSystemRenderMode.Mesh && component.mesh != null)
						{
							component.mesh = null;
						}
					}
				}
			}
		}
		Agent.ReleaseAllProperties();
		handler?.Release();
		onDestroyCb?.Invoke(this);
		onDestroyCb = null;
	}

	private void Start()
	{
		if (Application.isPlaying && _defaultMesh == null)
		{
			Initialize();
		}
	}

	private void DoFitCollision()
	{
		Vector3 position = transform.position;
		if (!Physics.Raycast(new Ray(position + Vector3.up * fitColDisUp, Vector3.down), out var hitInfo, fitColDisUp, fitColLayerMask))
		{
			Physics.Raycast(new Ray(position, Vector3.down), out hitInfo, fitColDisDown, fitColLayerMask);
		}
		if (!(hitInfo.collider != null))
		{
			return;
		}
		List<GameObject> list = fitColGameObjects;
		if (list != null && list.Count > 0)
		{
			foreach (GameObject fitColGameObject in fitColGameObjects)
			{
				if (!fitColGameObject.IsNull())
				{
					DoFitCollisionMove(fitColGameObject, hitInfo);
				}
			}
			return;
		}
		DoFitCollisionMove(gameObject, hitInfo);
	}

	private void DoFitCollisionMove(GameObject go, RaycastHit hit)
	{
		if (fitColHeightDynamic && !fitColMovePosHeightSet && fitCollisionMode == FitCollisionMode.Update)
		{
			fitColMovePosHeight = Vector3.Distance(go.transform.position, hit.point);
			fitColMovePosHeightSet = true;
		}
		EffectFitUtility.DoFitCollisionMove(go, hit, fitColMoveRot, fitColAngleLimit, fitColMovePos, fitColMovePosHeight);
	}

	private void DoAdaptiveDepthOffset(GameObject go)
	{
		if (!go)
		{
			return;
		}
		SkinnedMeshRenderer[] componentsInChildren = go.GetComponentsInChildren<SkinnedMeshRenderer>();
		Bounds bounds = default;
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (i == 0)
			{
				bounds = componentsInChildren[i].bounds;
			}
			else
			{
				bounds.Encapsulate(componentsInChildren[i].bounds);
			}
		}
		float x = bounds.size.magnitude * 0.5f;
		x = remap(x, adaptiveOffsetParam.x, adaptiveOffsetParam.y, adaptiveOffsetParam.z, adaptiveOffsetParam.w);
		foreach (ParticleSystem item in particleSystemArr)
		{
			if (item.IsNull())
			{
				continue;
			}
			ParticleSystemRenderer component = item.GetComponent<ParticleSystemRenderer>();
			Material[] array;
			if (Application.isPlaying)
			{
				array = (AssetManager.Instance.GetRendererGetMaterialCaches().ContainsKey(component) ? component.materials : component.MaterialsGet("AdaptiveDepthOffset"));
				_materialHasInstantiate = true;
			}
			else
			{
				array = component.sharedMaterials;
			}
			Material[] array2 = array;
			foreach (Material material in array2)
			{
				if (material.HasProperty(MaterialPropId.DepthOffset) && material.GetFloat(MaterialPropId.DepthOffset) != 0f)
				{
					material.SetFloat(MaterialPropId.DepthOffset, x);
				}
			}
		}
	}

	private float remap(float x, float t1, float t2, float s1, float s2)
	{
		return (x - t1) / (t2 - t1) * (s2 - s1) + s1;
	}

	void IEffect.Create()
	{
		autoSimulate = false;
		m_freezeRotX = false;
		m_freezeRotY = false;
		m_freezeRotZ = false;
		m_freezeLocalOffset = Vector3.zero;
		m_freezeLocalRotation = Quaternion.identity;
		m_freezeInitialEuler = Vector3.zero;
		CacheEffectRefs();
		TriggerCreate();
		EnsureAgentDriverBound();
		UpdateGPUSkin();
	}

	public void EnsureAgentDriverBound()
	{
		if (!m_agentDriverBound)
		{
			CacheEffectRefs();
			Agent.BindDriver(this);
			m_agentDriverBound = true;
		}
	}

	public void ReleaseAgentDriver()
	{
		Agent.OnEffectReset();
		m_agentDriverBound = false;
	}

	private void CacheEffectRefs()
	{
		m_transform = transform;
		m_gameObject = gameObject;
		m_EffectName = gameObject.name;
		CacheLayer();
	}

	private static bool IsValidSimulateTime(float t)
	{
		if (!float.IsNaN(t) && !float.IsInfinity(t))
		{
			return t >= 0f;
		}
		return false;
	}

	private void TryAddPooledParticleStartupEvaluation(ParticleSystem particle)
	{
		if (particle.IsNull())
		{
			return;
		}
		ParticleSystem.MainModule main = particle.main;
		if ((main.cullingMode == ParticleSystemCullingMode.Pause || main.cullingMode == ParticleSystemCullingMode.PauseAndCatchup) && !(main.simulationSpeed <= 0f) && !(particle.time > 0f) && particle.particleCount <= 0 && particle.IsAlive(withChildren: true))
		{
			particle.Pause(withChildren: false);
			if (m_pooledParticleStartupSystems == null)
			{
				m_pooledParticleStartupSystems = new List<ParticleSystem>(2);
			}
			m_pooledParticleStartupSystems.Add(particle);
		}
	}

	private void StartPooledParticleStartupEvaluation()
	{
		if (m_pooledParticleStartupSystems == null || m_pooledParticleStartupSystems.Count == 0)
		{
			return;
		}
		m_pooledParticleStartupRemainingTime = TimeManager.fixedDeltaTime * 2f;
		for (int i = 0; i < m_pooledParticleStartupSystems.Count; i++)
		{
			ParticleSystem particleSystem = m_pooledParticleStartupSystems.get_Item(i);
			if (!particleSystem.IsNull())
			{
				ParticleSystem.MainModule main = particleSystem.main;
				float simulationSpeed = main.simulationSpeed;
				m_pooledParticleStartupRemainingTime = Mathf.Max(m_pooledParticleStartupRemainingTime, main.startDelay.constantMax / simulationSpeed + TimeManager.fixedDeltaTime * 2f);
			}
		}
	}

	private void EvaluatePooledParticleStartup(float dt)
	{
		if (m_pooledParticleStartupSystems == null || m_pooledParticleStartupSystems.Count == 0 || !IsValidSimulateTime(dt) || dt <= 0f)
		{
			return;
		}
		for (int num = m_pooledParticleStartupSystems.Count - 1; num >= 0; num--)
		{
			ParticleSystem particleSystem = m_pooledParticleStartupSystems.get_Item(num);
			if (particleSystem.IsNull() || particleSystem.isStopped || !particleSystem.IsAlive(withChildren: true))
			{
				m_pooledParticleStartupSystems.RemoveAt(num);
			}
			else
			{
				particleSystem.Simulate(dt, withChildren: false, restart: false);
				if (particleSystem.particleCount > 0)
				{
					particleSystem.Play(withChildren: false);
					m_pooledParticleStartupSystems.RemoveAt(num);
				}
			}
		}
		m_pooledParticleStartupRemainingTime -= dt;
		if (m_pooledParticleStartupSystems.Count == 0 || m_pooledParticleStartupRemainingTime <= 0f)
		{
			ClearPooledParticleStartupEvaluation();
		}
	}

	private void ClearPooledParticleStartupEvaluation(bool resumePlayback = true)
	{
		if (m_pooledParticleStartupSystems != null)
		{
			for (int i = 0; i < m_pooledParticleStartupSystems.Count; i++)
			{
				ParticleSystem particleSystem = m_pooledParticleStartupSystems.get_Item(i);
				if (resumePlayback && !particleSystem.IsNull() && particleSystem.isPaused)
				{
					particleSystem.Play(withChildren: false);
				}
			}
		}
		m_pooledParticleStartupSystems?.Clear();
		m_pooledParticleStartupRemainingTime = 0f;
	}

	void IEffect.RefreshParticlePlaybackSpeed()
	{
		if (particleSystemArr == null)
		{
			return;
		}
		float playSpeed = ((IEffect)this).playSpeed;
		for (int i = 0; i < particleSystemArr.Count; i++)
		{
			if (!particleSystemArr.get_Item(i).IsNull() && particleSystemSimulationSpeeds.Count > i)
			{
				ParticleSystem.MainModule main = particleSystemArr.get_Item(i).main;
				main.simulationSpeed = particleSystemSimulationSpeeds.get_Item(i) * playSpeed;
			}
		}
	}

	void IEffect.SetManualUpdate(bool manualUpdate)
	{
		m_manualUpdate = manualUpdate;
		if (m_manualUpdate)
		{
			m_visibleParticleStartupSystems?.Clear();
			FreezeManualUpdatePlayback();
		}
		UpdateGPUSkin();
	}

	private void FreezeManualUpdatePlayback()
	{
		if (particleSystemArr != null)
		{
			for (int i = 0; i < particleSystemArr.Count; i++)
			{
				ParticleSystem particleSystem = particleSystemArr.get_Item(i);
				if (!particleSystem.IsNull() && particleSystem.isPlaying)
				{
					particleSystem.Pause(withChildren: true);
				}
			}
		}
		if (animator == null)
		{
			return;
		}
		for (int j = 0; j < animator.Count; j++)
		{
			if (!animator.get_Item(j).IsNull())
			{
				animator.get_Item(j).speed = 0f;
			}
		}
	}

	void IEffect.ResumeManualPlayback()
	{
		if (m_pause)
		{
			return;
		}
		bool manualUpdate = m_manualUpdate;
		m_manualUpdate = false;
		UpdateGPUSkin();
		if (animator != null)
		{
			float playSpeed = ((IEffect)this).playSpeed;
			for (int i = 0; i < animator.Count; i++)
			{
				if (!animator.get_Item(i).IsNull())
				{
					animator.get_Item(i).speed = playSpeed;
				}
			}
		}
		if (particleSystemArr == null)
		{
			return;
		}
		for (int j = 0; j < particleSystemArr.Count; j++)
		{
			ParticleSystem particleSystem = particleSystemArr.get_Item(j);
			if (!particleSystem.IsNull() && !particleSystem.isPlaying && particleSystem.isPaused)
			{
				particleSystem.Play(manualUpdate);
			}
		}
	}

	void IEffect.ResumeCulledStartupPlayback()
	{
		ResumeCulledStartupPlayback(onlyVisible: false);
	}

	internal void BeginCulledParticleStartupRecovery()
	{
		m_visibleParticleStartupSystems?.Clear();
		if (m_manualUpdate || particleSystemArr == null)
		{
			return;
		}
		for (int i = 0; i < particleSystemArr.Count; i++)
		{
			ParticleSystem particleSystem = particleSystemArr.get_Item(i);
			if (particleSystem.IsNull() || (!particleSystem.isPlaying && !particleSystem.isPaused) || particleSystem.time != 0f || particleSystem.particleCount > 0 || !particleSystem.IsAlive(withChildren: true))
			{
				continue;
			}
			ParticleSystem.MainModule main = particleSystem.main;
			if (main.cullingMode == ParticleSystemCullingMode.Pause || main.cullingMode == ParticleSystemCullingMode.PauseAndCatchup)
			{
				if (m_visibleParticleStartupSystems == null)
				{
					m_visibleParticleStartupSystems = new List<ParticleSystem>(2);
				}
				m_visibleParticleStartupSystems.Add(particleSystem);
			}
		}
	}

	internal void ResumeCulledStartupPlayback(bool onlyVisible)
	{
		if (m_pause || (onlyVisible && (!isActiveAndEnabled || m_manualUpdate || m_sceneFxBatchSleeping)))
		{
			return;
		}
		List<ParticleSystem> list = (onlyVisible ? m_visibleParticleStartupSystems : particleSystemArr);
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			ParticleSystem particleSystem = list.get_Item(i);
			if (particleSystem.IsNull())
			{
				if (onlyVisible)
				{
					list.RemoveAt(i--);
				}
			}
			else if (onlyVisible && (particleSystem.time != 0f || particleSystem.particleCount > 0))
			{
				list.RemoveAt(i--);
			}
			else
			{
				if (particleSystem.isPlaying || particleSystem.isPaused || particleSystem.time > 0.02f || particleSystem.IsAlive(withChildren: true))
				{
					continue;
				}
				if (onlyVisible)
				{
					ParticleSystem.MainModule main = particleSystem.main;
					if (!particleSystem.isStopped || particleSystem.time != 0f || !particleSystem.gameObject.activeInHierarchy || particleSystem.gameObject.layer == Macro.hiddenLayer || (main.cullingMode != ParticleSystemCullingMode.Pause && main.cullingMode != ParticleSystemCullingMode.PauseAndCatchup) || main.simulationSpeed <= 0f)
					{
						continue;
					}
					ParticleSystemRenderer component = particleSystem.GetComponent<ParticleSystemRenderer>();
					if (component.IsNull() || !component.enabled || component.forceRenderingOff || !component.isVisible)
					{
						continue;
					}
				}
				particleSystem.Play(!onlyVisible);
			}
		}
	}

	void IEffect.Evaluate(float dt, bool restart = false, bool restartAnim = false, bool isSimulate = true)
	{
		if (isSimulate && enabled && particleSystemArr != null)
		{
			for (int i = 0; i < particleSystemArr.Count; i++)
			{
				if (!particleSystemArr.get_Item(i).IsNull() && IsValidSimulateTime(dt))
				{
					particleSystemArr.get_Item(i).Simulate(dt, simulataWithChildren, restart);
				}
			}
		}
		if (enabled && animator != null)
		{
			for (int j = 0; j < animator.Count; j++)
			{
				if (animator.get_Item(j).IsNull() || !animator.get_Item(j).isActiveAndEnabled)
				{
					continue;
				}
				animator.get_Item(j).speed = ((IEffect)this).playSpeed;
				if (restartAnim)
				{
					if (animator.get_Item(j).runtimeAnimatorController != null)
					{
						AnimationClip[] animationClips = animator.get_Item(j).runtimeAnimatorController.animationClips;
						if (animationClips != null && animationClips.Length != 0 && animationClips[0] != null)
						{
							animator.get_Item(j).Play(0, -1, dt / animationClips[0].length);
						}
					}
				}
				else if (animator.get_Item(j).gameObject.activeSelf && animator.get_Item(j).isActiveAndEnabled)
				{
					animator.get_Item(j).Update(dt);
				}
				animator.get_Item(j).speed = 0f;
			}
		}
		TriggerEvaluate(dt, restart, restartAnim, isSimulate);
		if (m_manualUpdate)
		{
			FreezeManualUpdatePlayback();
		}
		if (gpuSkinPreviews == null || gpuSkinPreviews.Count == 0)
		{
			return;
		}
		if (restart)
		{
			SeekGpuSkinToTime(dt);
		}
		else
		{
			if (m_pause)
			{
				return;
			}
			float playSpeed = ((IEffect)this).playSpeed;
			for (int k = 0; k < gpuSkinPreviews.Count; k++)
			{
				GPUSkinInstancingPreview gPUSkinInstancingPreview = gpuSkinPreviews.get_Item(k);
				if (!gPUSkinInstancingPreview.IsNull())
				{
					gPUSkinInstancingPreview.ManualUpdate(dt * playSpeed);
				}
			}
		}
	}

	void IEffect.Play()
	{
		m_playFrame = Time.frameCount;
		m_visibleParticleStartupSystems?.Clear();
		bool flag = Macro.EFFECT_SIMULATE_OPTIMIZATION && m_requiresPooledParticleStartup && (!Macro.EFFECT_AUTO_PLAY_OPTIMIZATION || !m_manualUpdate);
		ClearPooledParticleStartupEvaluation();
		autoSimulate = false;
		if (enabled && particleSystemArr != null)
		{
			for (int i = 0; i < particleSystemArr.Count; i++)
			{
				if (particleSystemArr.get_Item(i).IsNull())
				{
					continue;
				}
				ParticleSystem.MainModule main = particleSystemArr.get_Item(i).main;
				if (particleSystemSimulationSpeeds.Count > i)
				{
					main.simulationSpeed = particleSystemSimulationSpeeds.get_Item(i);
				}
				try
				{
					if (!Macro.EFFECT_SIMULATE_OPTIMIZATION)
					{
						particleSystemArr.get_Item(i).Simulate(0f, withChildren: true, restart: true);
					}
					particleSystemArr.get_Item(i).Play();
					if (flag)
					{
						TryAddPooledParticleStartupEvaluation(particleSystemArr.get_Item(i));
					}
				}
				catch (Exception ex)
				{
					MJLog.LogError(ex.Message);
				}
			}
		}
		StartPooledParticleStartupEvaluation();
		m_requiresPooledParticleStartup = false;
		if (animator != null)
		{
			int hashCode = startTriggerName.GetHashCode();
			for (int j = 0; j < animator.Count; j++)
			{
				if (!animator.get_Item(j).IsNull() && !(animator.get_Item(j).runtimeAnimatorController == null) && animator.get_Item(j).isActiveAndEnabled && animator.get_Item(j).HasState(0, hashCode))
				{
					animator.get_Item(j).Play(startTriggerName, 0);
				}
			}
		}
		SeekGpuSkinToTime(0f);
		TriggerPlay();
		if (m_manualUpdate)
		{
			FreezeManualUpdatePlayback();
		}
	}

	void IEffect.Play(int frame)
	{
		m_playFrame = Time.frameCount;
		m_visibleParticleStartupSystems?.Clear();
		bool flag = Macro.EFFECT_SIMULATE_OPTIMIZATION && m_requiresPooledParticleStartup && (!Macro.EFFECT_AUTO_PLAY_OPTIMIZATION || !m_manualUpdate);
		ClearPooledParticleStartupEvaluation();
		autoSimulate = false;
		if (enabled && particleSystemArr != null)
		{
			for (int i = 0; i < particleSystemArr.Count; i++)
			{
				if (!particleSystemArr.get_Item(i).IsNull())
				{
					ParticleSystem.MainModule main = particleSystemArr.get_Item(i).main;
					if (particleSystemSimulationSpeeds.Count > i)
					{
						main.simulationSpeed = particleSystemSimulationSpeeds.get_Item(i);
					}
					if (!Macro.EFFECT_SIMULATE_OPTIMIZATION || (frame > 0 && Macro.EFFECT_FORCE_SIMULATE_SKIP_FRAMES))
					{
						particleSystemArr.get_Item(i).Simulate((float)frame * TimeManager.fixedDeltaTime, simulataWithChildren, restart: true);
					}
					particleSystemArr.get_Item(i).Play();
					if (flag)
					{
						TryAddPooledParticleStartupEvaluation(particleSystemArr.get_Item(i));
					}
				}
			}
		}
		StartPooledParticleStartupEvaluation();
		m_requiresPooledParticleStartup = false;
		if (animator != null)
		{
			for (int j = 0; j < animator.Count; j++)
			{
				if (!animator.get_Item(j).IsNull() && !(animator.get_Item(j).runtimeAnimatorController == null) && animator.get_Item(j).isActiveAndEnabled)
				{
					if (animator.get_Item(j).HasState(0, startTriggerName.GetHashCode()))
					{
						animator.get_Item(j).Play(startTriggerName);
					}
					if (animator.get_Item(j).gameObject.activeSelf && animator.get_Item(j).isActiveAndEnabled)
					{
						animator.get_Item(j).Update((float)frame * TimeManager.fixedDeltaTime);
					}
				}
			}
		}
		SeekGpuSkinToTime((float)frame * TimeManager.fixedDeltaTime);
		TriggerPlay(frame);
		if (m_manualUpdate)
		{
			FreezeManualUpdatePlayback();
		}
	}

	internal void SeekGpuSkinToTime(float timeOffset)
	{
		if (timeOffset < 0f || gpuSkinPreviews == null)
		{
			return;
		}
		for (int i = 0; i < gpuSkinPreviews.Count; i++)
		{
			if (!gpuSkinPreviews.get_Item(i).IsNull())
			{
				gpuSkinPreviews.get_Item(i).Play(timeOffset);
			}
		}
		UpdateGPUSkin();
	}

	internal void UpdateGPUSkin()
	{
		if (gpuSkinPreviews == null)
		{
			return;
		}
		bool isPause = m_playFrame < 0 || m_pause || m_manualUpdate;
		float playSpeed = ((IEffect)this).playSpeed;
		for (int i = 0; i < gpuSkinPreviews.Count; i++)
		{
			GPUSkinInstancingPreview gPUSkinInstancingPreview = gpuSkinPreviews.get_Item(i);
			if (!gPUSkinInstancingPreview.IsNull())
			{
				gPUSkinInstancingPreview.PlayOnStart = false;
				gPUSkinInstancingPreview.Pause(isPause);
				gPUSkinInstancingPreview.SetPlaySpeed(playSpeed);
			}
		}
	}

	void IEffect.Simulate(float dt)
	{
		if (particleSystemArr != null)
		{
			foreach (ParticleSystem item in particleSystemArr)
			{
				if (!item.IsNull())
				{
					item.Simulate(dt, withChildren: true, restart: false);
				}
			}
		}
		if (animator != null)
		{
			foreach (Animator item2 in animator)
			{
				item2.Update(dt);
			}
		}
		TriggerSimulate(dt);
	}

	void IEffect.SetTarget(Transform target)
	{
		TriggerSetTarget(target);
	}

	public void SetLogicDeltaTime(float deltaTime)
	{
		if (logicDeltaTime > 0f && !Macro.EFFECT_SIMULATE_OPTIMIZATION)
		{
			((IEffect)this).Evaluate(logicDeltaTime, false, false, true);
		}
		logicDeltaTime = deltaTime;
	}

	private void UpdateFunction(float dt)
	{
		ExecuteUpdateFunction(dt);
	}

	private void ExecuteUpdateFunction(float dt)
	{
		if (gameObject.activeSelf)
		{
			if (_fitCollisionMode == 2 && enabled)
			{
				DoFitCollision();
			}
			if (!Application.isPlaying || math.abs(animFadeControl - animFadeRealVal) > 0.001f)
			{
				animFadeRealVal = animFadeControl;
				Agent.SetAlpha(animFadeRealVal, EffectConst.Sign.Animation);
			}
			if (!Application.isPlaying || m_gameObject == null)
			{
				ApplyFadeVal();
			}
			if (useDissolveControl)
			{
				dissolveControl = Mathf.Clamp01(dissolveControl - dt / Mathf.Max(1f / 60f, dissolveDuration));
				SetDissolve(dissolveControl);
			}
			else if (!Mathf.Approximately(dissolveControl, 1f))
			{
				SetDissolve(1f);
				dissolveControl = 1f;
			}
		}
	}

	private float GetFinalFadeValue()
	{
		float num = 1f;
		foreach (float value in m_fadeChannels.Values)
		{
			num *= Mathf.Clamp01(value);
		}
		return num;
	}

	private void CalculateGlobalConfigAlpha()
	{
		float effectProperty = Agent.GetEffectProperty<float>(EffectConst.EffectProperty.Alpha, EffectConst.Sign.GlobalEffectConfig);
		float num = effectProperty;
		if (m_isSkillSourceEffect)
		{
			switch (m_EffectOwnerType)
			{
			case EffectOwnerType.SelfHero:
				num = EffectGlobalConfigData.HeroEffectOpacity;
				break;
			case EffectOwnerType.SelfPet:
				num = EffectGlobalConfigData.PetEffectOpacity;
				break;
			case EffectOwnerType.TeamMate:
				num = EffectGlobalConfigData.AllyEffectOpacity;
				break;
			case EffectOwnerType.Enemy:
				num = EffectGlobalConfigData.EnemyEffectOpacity;
				break;
			}
		}
		if (!Mathf.Approximately(effectProperty, num))
		{
			Agent.SetAlpha(num, EffectConst.Sign.GlobalEffectConfig);
			fadeValDirty = true;
		}
	}

	private void ApplyFadeVal()
	{
		CalculateGlobalConfigAlpha();
		if (!fadeValDirty)
		{
			return;
		}
		fadeValDirty = false;
		float finalFadeValue = GetFinalFadeValue();
		finalFadeValue = Mathf.Clamp01(finalFadeValue);
		EnsureRendererCache();
		if (finalFadeValue < 0.999f && Time.unscaledTime - m_lastApplyFadeDebugLogTime > 1f)
		{
			m_lastApplyFadeDebugLogTime = Time.unscaledTime;
		}
		for (int i = 0; i < m_renders.Count; i++)
		{
			Renderer renderer = m_renders.get_Item(i);
			if ((bool)renderer)
			{
				SetFade(renderer, finalFadeValue);
			}
		}
		for (int j = 0; j < subEffectsMono.Count; j++)
		{
			if (subEffectsMono.get_Item(j) == null)
			{
				continue;
			}
			if (subEffectsMono.get_Item(j) is EffectMaterialHelper)
			{
				EffectMaterialHelper effectMaterialHelper = subEffectsMono.get_Item(j) as EffectMaterialHelper;
				if (effectMaterialHelper == null || effectMaterialHelper.renderers == null)
				{
					continue;
				}
				effectMaterialHelper.SetFade(finalFadeValue);
			}
			if (subEffectsMono.get_Item(j) is ImmuneBuffHelper)
			{
				ImmuneBuffHelper immuneBuffHelper = subEffectsMono.get_Item(j) as ImmuneBuffHelper;
				if (!(immuneBuffHelper == null) && immuneBuffHelper.renderers != null)
				{
					immuneBuffHelper.alpha = finalFadeValue;
				}
			}
		}
		if (lights == null)
		{
			return;
		}
		for (int k = 0; k < lights.Count; k++)
		{
			if (!(lights.get_Item(k) == null))
			{
				lights.get_Item(k).intensity = lights.get_Item(k).transform.localScale.z * finalFadeValue;
			}
		}
	}

	private void SetFade(Renderer r, float final)
	{
		if (Mathf.Approximately(final, 1f))
		{
			r.AZCancelFade(ERenderLayer.EffectControl);
			r.AZCancelFadeControl(ERenderLayer.EffectControl);
		}
		else
		{
			r.AZSetFade(final, ERenderLayer.EffectControl);
			r.AZSetFadeControl(final, ERenderLayer.EffectControl);
		}
	}

	public void CollectRenderers(List<Renderer> renderers)
	{
		if (renderers != null)
		{
			EnsureRendererCache();
			renderers.AddRange(m_renders);
		}
	}

	private void EnsureRendererCache()
	{
		if (!m_rendererCacheValid)
		{
			m_renders.Clear();
			gameObject.GetComponentsInChildren(includeInactive: true, m_renders);
			m_rendererCacheValid = true;
		}
	}

	private void NotifyRenderersChanged()
	{
		m_renders.Clear();
		m_rendererCacheValid = false;
		onRenderersChanged?.Invoke(this);
	}

	public void NotifyRendererSetChanged()
	{
		RefreshCollectorAgentState(applyFadeNow: true);
	}

	private IEnumerator StartFade(bool hide = false)
	{
		return StartFade(fadeDuration, hide);
	}

	private IEnumerator StartFade(float duration, bool hide = false)
	{
		while (fadeControl > 0f)
		{
			float num = (m_ignorePause ? Time.unscaledDeltaTime : Time.deltaTime);
			fadeControl = Mathf.Clamp01(fadeControl - num / Mathf.Max(1f / 60f, duration));
			Agent.SetAlpha(fadeControl, EffectConst.Sign.FreeLerp);
			if (endDissolveSystemRenderers != null && endDissolveSystemRenderers.Count > 0)
			{
				SetDissolve(fadeControl);
			}
			yield return null;
		}
		m_fadeCoroutine = null;
		if (hide)
		{
			((IEffect)this).SetLayer(Macro.hiddenLayer);
		}
	}

	private void SetDissolve(float dissolveValue)
	{
		if (endDissolveSystemRenderers == null)
		{
			return;
		}
		foreach (ParticleSystemRenderer endDissolveSystemRenderer in endDissolveSystemRenderers)
		{
			EffectUtility.SetTrailDissolveRange(endDissolveSystemRenderer, dissolveValue);
		}
	}

	void IEffect.OnUpdate()
	{
		if (m_sceneFxBatchSleeping || m_pause)
		{
			return;
		}
		if (autoSimulate || logicDeltaTime > 0f || m_pooledParticleStartupRemainingTime > 0f)
		{
			float playSpeed = ((IEffect)this).playSpeed;
			if (m_pooledParticleStartupRemainingTime > 0f)
			{
				if (Macro.EFFECT_SIMULATE_OPTIMIZATION)
				{
					EvaluatePooledParticleStartup(deltaTime);
				}
				else
				{
					ClearPooledParticleStartupEvaluation();
				}
			}
			if ((!((IEffect)this).isHitEffect || m_playFrame != Time.frameCount) && !m_manualUpdate && !Macro.EFFECT_SIMULATE_OPTIMIZATION && enabled && particleSystemArr != null)
			{
				float t = deltaTime;
				for (int i = 0; i < particleSystemArr.Count; i++)
				{
					if (!particleSystemArr.get_Item(i).IsNull())
					{
						particleSystemArr.get_Item(i).Simulate(t, simulataWithChildren, restart: false);
					}
				}
			}
			if (!m_manualUpdate && animator != null)
			{
				float num = TimeScaleManager.GetTimeScale(campType, entityType) * playSpeed;
				for (int j = 0; j < animator.Count; j++)
				{
					if (!animator.get_Item(j).IsNull() && !animator.get_Item(j).speed.Equals(num))
					{
						animator.get_Item(j).speed = num;
					}
				}
			}
			if (logicDeltaTime > 0f)
			{
				logicDeltaTime -= deltaTime;
			}
		}
		TriggerOnUpdate();
	}

	void IEffect.SetTime(float timeVal)
	{
		TriggerSetTime(timeVal);
	}

	void IEffect.OnLateUpdate()
	{
		if (m_sceneFxBatchSleeping)
		{
			return;
		}
		if (transform != null && (m_freezeRotX || m_freezeRotY || m_freezeRotZ))
		{
			if (parent == null && (bool)transform.parent)
			{
				parent = transform.parent;
				m_freezeLocalOffset = transform.localPosition;
				m_freezeLocalRotation = transform.localRotation;
				m_freezeInitialEuler = transform.eulerAngles;
				transform.SetParent(null);
			}
			if (parent != null)
			{
				transform.position = parent.TransformPoint(m_freezeLocalOffset);
				Vector3 eulerAngles = (parent.rotation * m_freezeLocalRotation).eulerAngles;
				Vector3 euler = new Vector3
				{
					x = (m_freezeRotX ? m_finalRot.eulerAngles.x : eulerAngles.x),
					y = (m_freezeRotY ? m_finalRot.eulerAngles.y : eulerAngles.y),
					z = (m_freezeRotZ ? m_finalRot.eulerAngles.z : eulerAngles.z)
				};
				transform.rotation = Quaternion.Euler(euler);
			}
		}
		TriggerOnLateUpdate();
		if (!Application.isPlaying || math.abs(animFadeControl - animFadeRealVal) > 0.001f)
		{
			animFadeRealVal = animFadeControl;
			Agent.SetAlpha(animFadeRealVal, EffectConst.Sign.Animation);
		}
		ApplyFadeVal();
	}

	void IEffect.FreezeRotation(bool x, bool y, bool z)
	{
		m_freezeRotX = x;
		m_freezeRotY = y;
		m_freezeRotZ = z;
		TriggerFreezeRotation(x, y, z);
	}

	void IEffect.ReBindParent(Transform parent)
	{
		if (transform != null)
		{
			transform.SetParent(parent);
		}
		else
		{
			((IEffect)this).isBind = false;
		}
		TriggerReBindParent(parent);
	}

	void IEffect.Bind(IModel model, Transform trans, Vector3 offset, EEffectBindType bindType, EEffectScaleType bindScaleType, int time, Quaternion rot, Vector3 scale, ECampType campType, EEntityType entityType, EffectPool.EffectHandleRef effectHandleRef, EffectType type = EffectType.Normal, EEffectRotateType rotateType = EEffectRotateType.None)
	{
		autoSimulate = false;
		transform.SetParent(null);
		transform.localScale = scale;
		this.campType = campType;
		this.entityType = entityType;
		if (type == EffectType.LineRender)
		{
			LineRenderer componentInChildren = transform.GetComponentInChildren<LineRenderer>();
			componentInChildren.positionCount = 2;
			componentInChildren.SetPosition(0, offset);
			componentInChildren.SetPosition(1, rot * Vector3.forward);
		}
		for (int i = 0; i < subEffectsMono.Count; i++)
		{
			(subEffectsMono.get_Item(i) as ISubEffect)?.SetModel(model);
		}
		((IEffect)this).isBind = false;
		switch (bindType)
		{
		case EEffectBindType.Local:
			if (trans != null)
			{
				Vector3 vector = (((IEffect)this).isHitEffect ? offset : (trans.rotation * offset));
				transform.position = trans.position + vector;
				transform.SetParent(trans);
				if (bindScaleType == EEffectScaleType.Local)
				{
					transform.localScale = trans.localScale.x / trans.lossyScale.x * scale;
				}
			}
			else
			{
				transform.SetParent(trans);
				transform.localPosition = offset;
			}
			((IEffect)this).isBind = true;
			break;
		case EEffectBindType.Surround:
			transform.SetParent(null);
			break;
		default:
			if (trans != null)
			{
				transform.SetParent(null);
				transform.position = trans.position + offset;
			}
			break;
		}
		if (direction == EEffectDirection.forward)
		{
			transform.rotation = Quaternion.LookRotation(rot * Vector3.forward, trans.up);
		}
		else if (direction == EEffectDirection.backward)
		{
			transform.rotation = Quaternion.LookRotation(rot * Vector3.forward * -1f, trans.up);
		}
		else
		{
			transform.rotation = rot;
		}
		if (fitCollisionMode != FitCollisionMode.None)
		{
			DoFitCollision();
		}
		if (useAdaptiveDepthOffset)
		{
			DoAdaptiveDepthOffset(model?.gameObject);
		}
		RefreshLineRender();
		if (bindType == EEffectBindType.Local && model != null && rotateType != EEffectRotateType.Self)
		{
			m_finalRot = model.transform.rotation * transform.localRotation;
		}
		else
		{
			m_finalRot = transform.rotation;
		}
		if (time >= 0)
		{
			EffectManager.FreeEffectHandleRef(effectHandleRef, time);
		}
		TriggerBind(model, trans, offset, bindType, bindScaleType, time, rot, scale, campType, entityType, effectHandleRef);
	}

	private void RefreshLineRender()
	{
		List<LineRendererHelper> list = CollectionPool<List<LineRendererHelper>, LineRendererHelper>.Get();
		transform.GetComponentsInChildren(includeInactive: false, list);
		for (int i = 0; i < list.Count; i++)
		{
			list.get_Item(i).UpdateLogic();
		}
		list.Clear();
		CollectionPool<List<LineRendererHelper>, LineRendererHelper>.Release(list);
	}

	void IEffect.ResetLayer()
	{
		if (m_fadeCoroutine != null)
		{
			StopCoroutine(m_fadeCoroutine);
			m_fadeCoroutine = null;
		}
		if (hideFadeType != EffectHideFadeType.None)
		{
			fadeControl = 1f;
			Agent.ResetEffectProperty<float>(EffectConst.EffectProperty.Alpha, EffectConst.Sign.FreeLerp);
		}
		if (m_layer != -999)
		{
			gameObject.SetLayerRecursive(m_layer);
		}
		TriggerResetLayer();
	}

	void IEffect.SetLayer(int layer)
	{
		CacheLayer();
		gameObject.SetLayerRecursive(layer);
		TriggerSetLayer(layer);
	}

	public void ResetEffectFxPostManagerPs()
	{
		if (this.effectFXPostProcessManagerPs == null)
		{
			return;
		}
		for (int i = 0; i < this.effectFXPostProcessManagerPs.Count; i++)
		{
			EffectFXPostProcessManagerPs effectFXPostProcessManagerPs = this.effectFXPostProcessManagerPs.get_Item(i);
			if (!effectFXPostProcessManagerPs.IsNull())
			{
				effectFXPostProcessManagerPs.enabled = true;
			}
		}
	}

	void IEffect.StarLinkFxShow()
	{
	}

	void IEffect.StarLinkFxHidden()
	{
	}

	void IEffect.ToFree()
	{
		if ((endFreeMode & EEndMode.Animation) == EEndMode.Animation && animator != null)
		{
			for (int i = 0; i < animator.Count; i++)
			{
				if (!animator.get_Item(i).IsNull())
				{
					animator.get_Item(i).SetTrigger(endTriggerName);
				}
			}
		}
		if ((endFreeMode & EEndMode.AnimState) == EEndMode.AnimState && animator != null)
		{
			for (int j = 0; j < animator.Count; j++)
			{
				if (!animator.get_Item(j).IsNull())
				{
					animator.get_Item(j).Play(endTriggerName, 0);
				}
			}
		}
		if ((endFreeMode & EEndMode.AutoFade) == EEndMode.AutoFade && gameObject.activeInHierarchy)
		{
			if (m_fadeCoroutine != null)
			{
				StopCoroutine(m_fadeCoroutine);
			}
			m_fadeCoroutine = StartCoroutine(StartFade());
		}
		TriggerToFree();
	}

	void IEffect.OnFree()
	{
		m_sceneFxBatchSleeping = false;
		ClearPooledParticleStartupEvaluation(resumePlayback: false);
		m_ownerEntityId = 0;
		ReleaseAgentDriver();
		((IEffect)this).ResetLayer();
		ResetEffectFxPostManagerPs();
		m_HideReasons.Clear();
		autoSimulate = false;
		m_playFrame = -1;
		m_visibleParticleStartupSystems?.Clear();
		m_freezeRotX = false;
		m_freezeRotY = false;
		m_freezeRotZ = false;
		m_freezeLocalOffset = Vector3.zero;
		m_freezeLocalRotation = Quaternion.identity;
		m_freezeInitialEuler = Vector3.zero;
		m_pause = false;
		m_ignorePause = false;
		m_manualUpdate = false;
		m_pauseShaderTime = 0f;
		m_accumulatedTimeOffset = 0f;
		ResetParticleShaderTimeState(0f);
		fitColMovePosHeightSet = false;
		((IEffect)this).isIgnorPriorityRef = false;
		((IEffect)this).isHitEffect = false;
		m_finalRot = Quaternion.identity;
		m_EffectOwnerType = EffectOwnerType.None;
		m_isSkillSourceEffect = false;
		m_requiresPooledParticleStartup = false;
		if (particleSystemArr != null)
		{
			bool requiresPooledParticleStartup = false;
			for (int i = 0; i < particleSystemArr.Count; i++)
			{
				if (!particleSystemArr.get_Item(i).IsNull())
				{
					particleSystemArr.get_Item(i).Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
					particleSystemArr.get_Item(i).Clear(withChildren: true);
					requiresPooledParticleStartup = true;
				}
			}
			m_requiresPooledParticleStartup = requiresPooledParticleStartup;
		}
		m_fadeChannels.Clear();
		fadeControl = 1f;
		animFadeControl = 1f;
		animFadeRealVal = 1f;
		logicDeltaTime = 0f;
		fadeValDirty = true;
		ApplyFadeVal();
		SetDissolve(1f);
		AudioSourceWrap atomSourceWrap = ((IEffect)this).atomSourceWrap;
		if (atomSourceWrap.IsValid() && !atomSourceWrap.IsAutoRelease)
		{
			AudioManager.FreeSource(atomSourceWrap);
		}
		TriggerOnFree();
		parent = null;
	}

	void IEffect.PlayAnimToName(string name)
	{
		if (animator == null || animator.Count == 0)
		{
			return;
		}
		for (int i = 0; i < animator.Count; i++)
		{
			if (!animator.get_Item(i).IsNull())
			{
				animator.get_Item(i).Play(name);
			}
		}
	}

	private void TriggerPlay()
	{
		for (int i = 0; i < subEffectsMono.Count; i++)
		{
			(subEffectsMono.get_Item(i) as ISubEffect)?.Play();
		}
	}

	private void TriggerPlay(int frame)
	{
		for (int i = 0; i < subEffectsMono.Count; i++)
		{
			(subEffectsMono.get_Item(i) as ISubEffect)?.Play();
		}
	}

	private void TriggerSimulate(float dt)
	{
	}

	private void TriggerCreate()
	{
		for (int i = 0; i < subEffectsMono.Count; i++)
		{
			(subEffectsMono.get_Item(i) as ISubEffect)?.OnCreate();
		}
	}

	private void TriggerToFree()
	{
	}

	private void TriggerOnFree()
	{
		for (int i = 0; i < subEffectsMono.Count; i++)
		{
			(subEffectsMono.get_Item(i) as ISubEffect)?.OnFree();
		}
	}

	private void TriggerOnUpdate()
	{
		for (int i = 0; i < subEffectsMono.Count; i++)
		{
			(subEffectsMono.get_Item(i) as ISubEffect)?.OnUpdate(deltaTime);
		}
	}

	private void TriggerOnLateUpdate()
	{
		for (int i = 0; i < subEffectsMono.Count; i++)
		{
			(subEffectsMono.get_Item(i) as ISubEffect)?.OnLateUpdate();
		}
	}

	private void TriggerEvaluate(float dt, bool restart = false, bool restartAnim = false, bool isSimulate = true)
	{
	}

	private void EvaluateParticlesWithAnimator(float dt)
	{
		float playSpeed = ((IEffect)this).playSpeed;
		for (int i = 0; i < animator.Count; i++)
		{
			if (animator.get_Item(i).IsNull() || !animator.get_Item(i).isActiveAndEnabled)
			{
				continue;
			}
			animator.get_Item(i).speed = playSpeed;
			if (!(animator.get_Item(i).runtimeAnimatorController == null))
			{
				AnimationClip[] animationClips = animator.get_Item(i).runtimeAnimatorController.animationClips;
				if (animationClips != null && animationClips.Length != 0 && animationClips[0] != null)
				{
					animator.get_Item(i).Play(0, -1, 0f);
					animator.get_Item(i).Update(0f);
				}
			}
		}
		for (int j = 0; j < particleSystemArr.Count; j++)
		{
			if (!particleSystemArr.get_Item(j).IsNull())
			{
				particleSystemArr.get_Item(j).Simulate(0f, simulataWithChildren, restart: true, fixedTimeStep: false);
			}
		}
		float num2;
		for (float num = 0f; num < dt; num += num2)
		{
			num2 = Mathf.Min(TimeManager.fixedDeltaTime, dt - num);
			for (int k = 0; k < animator.Count; k++)
			{
				if (!animator.get_Item(k).IsNull() && animator.get_Item(k).isActiveAndEnabled)
				{
					animator.get_Item(k).Update(num2);
				}
			}
			for (int l = 0; l < particleSystemArr.Count; l++)
			{
				if (!particleSystemArr.get_Item(l).IsNull())
				{
					particleSystemArr.get_Item(l).Simulate(num2, simulataWithChildren, restart: false, fixedTimeStep: false);
				}
			}
		}
		for (int m = 0; m < animator.Count; m++)
		{
			if (!animator.get_Item(m).IsNull() && animator.get_Item(m).isActiveAndEnabled)
			{
				animator.get_Item(m).speed = 0f;
			}
		}
	}

	internal void EvaluateAnimatorTimeline(float dt, bool isSimulate)
	{
		if (isSimulate && enabled && IsValidSimulateTime(dt))
		{
			List<ParticleSystem> list = particleSystemArr;
			if (list != null && list.Count > 0)
			{
				List<Animator> list2 = animator;
				if (list2 != null && list2.Count > 0)
				{
					EvaluateParticlesWithAnimator(dt);
					TriggerEvaluate(dt, restart: true, restartAnim: true, isSimulate);
					if (m_manualUpdate)
					{
						FreezeManualUpdatePlayback();
					}
					SeekGpuSkinToTime(dt);
					return;
				}
			}
		}
		((IEffect)this).Evaluate(dt, true, true, isSimulate);
	}

	private void TriggerOnPause()
	{
		for (int i = 0; i < subEffectsMono.Count; i++)
		{
			(subEffectsMono.get_Item(i) as ISubEffect)?.Pause();
		}
	}

	private void TriggerOnResume()
	{
		for (int i = 0; i < subEffectsMono.Count; i++)
		{
			(subEffectsMono.get_Item(i) as ISubEffect)?.Resume();
		}
	}

	private void TriggerFreezeRotation(bool x, bool y, bool z)
	{
	}

	private void TriggerReBindParent(Transform parent)
	{
	}

	private void TriggerBind(IModel model, Transform trans, Vector3 offset, EEffectBindType bindType, EEffectScaleType bindScaleType, int time, Quaternion rot, Vector3 scale, ECampType campType, EEntityType entityType, EffectPool.EffectHandleRef effectHandleRef, EffectType type = EffectType.Normal)
	{
	}

	private void TriggerSetTime(float time)
	{
		for (int i = 0; i < subEffectsMono.Count; i++)
		{
			(subEffectsMono.get_Item(i) as ISubEffect)?.SetTime(time);
		}
	}

	private void TriggerSetTarget(Transform target)
	{
		for (int i = 0; i < subEffectsMono.Count; i++)
		{
			(subEffectsMono.get_Item(i) as ISubEffect)?.SetTarget(target);
		}
	}

	private void TriggerResetLayer()
	{
	}

	private void TriggerSetLayer(int layer)
	{
	}

	private void TriggerStarLinkFxShow()
	{
		for (int i = 0; i < subEffectsMono.Count; i++)
		{
			(subEffectsMono.get_Item(i) as ISubEffect)?.StarLinkFxShow();
		}
	}

	private void TriggerStarLinkFxHidden()
	{
		for (int i = 0; i < subEffectsMono.Count; i++)
		{
			(subEffectsMono.get_Item(i) as ISubEffect)?.StarLinkFxHidden();
		}
	}

	private void TriggerSetEffectFxVisible(bool isVisible)
	{
	}

	private void TriggerSetShow(bool show, EffectHideReason reason)
	{
	}

	private void TriggerChangePlaySpeed(float speed)
	{
		foreach (MonoBehaviour item in subEffectsMono)
		{
			if (item is ISubEffect subEffect)
			{
				subEffect.ChangePlaySpeed(speed);
			}
		}
	}

	private void TriggerUpdateFade(float fade = 1f, IEffectFadeChannel channel = IEffectFadeChannel.Common)
	{
	}

	private void TriggerSetMaterialBlock(MaterialPropertyBlock propertyBlock)
	{
	}

	public void PlayFadeOut(float fadeSeconds, bool hide = false)
	{
		if (gameObject.activeInHierarchy)
		{
			if (m_fadeCoroutine != null)
			{
				StopCoroutine(m_fadeCoroutine);
			}
			m_fadeCoroutine = StartCoroutine(StartFade(fadeSeconds, hide));
		}
		TriggerToFree();
	}

	public void PlayFadeOut(float fadeSeconds, float fadeElapsedSeconds, bool hide = false)
	{
		if (m_fadeCoroutine != null)
		{
			StopCoroutine(m_fadeCoroutine);
			m_fadeCoroutine = null;
		}
		ApplyFadeOutValue(fadeSeconds, fadeElapsedSeconds, hide);
		GetComponent<EffectLODTool>()?.ForwardFadeOut(fadeSeconds, fadeElapsedSeconds, hide);
	}

	public void ResetFadeState()
	{
		if (m_fadeCoroutine != null)
		{
			StopCoroutine(m_fadeCoroutine);
			m_fadeCoroutine = null;
		}
		Agent.ResetEffectProperty<float>(EffectConst.EffectProperty.Alpha, EffectConst.Sign.FreeLerp);
		fadeControl = 1f;
		fadeValDirty = true;
		ApplyFadeVal();
		SetDissolve(1f);
	}

	private void ApplyFadeOutValue(float fadeSeconds, float fadeElapsedSeconds, bool hide = false)
	{
		float num = Mathf.Max(1f / 60f, fadeSeconds);
		float num2 = Mathf.Clamp01(1f - Mathf.Clamp01(fadeElapsedSeconds / num));
		fadeControl = num2;
		Agent.SetAlpha(fadeControl, EffectConst.Sign.FreeLerp);
		fadeValDirty = true;
		ApplyFadeVal();
		if (endDissolveSystemRenderers != null && endDissolveSystemRenderers.Count > 0)
		{
			SetDissolve(fadeControl);
		}
		if (hide && fadeControl <= 0f)
		{
			((IEffect)this).SetLayer(Macro.hiddenLayer);
		}
	}

	public void TryAddLodPrefab()
	{
		if (_effectLODTool == null)
		{
			_effectLODTool = gameObject.GetComponent<EffectLODTool>();
		}
		_effectLODTool?.TryAddLodPrefab();
	}

	private void EnsureInitialized()
	{
		if (!m_isInitialized)
		{
			m_isInitialized = true;
			m_baseCounts = new BaseCounts
			{
				animator = (animator?.Count ?? 0),
				gpuSkin = (gpuSkinPreviews?.Count ?? 0),
				particle = (particleSystemArr?.Count ?? 0),
				particleSpeed = (particleSystemSimulationSpeeds?.Count ?? 0),
				mesh = (meshRendererArr?.Count ?? 0),
				subEffect = (subEffectsMono?.Count ?? 0),
				postProcess = (effectFXPostProcessManagerPs?.Count ?? 0),
				light = (lights?.Count ?? 0),
				bullet = (bulletHeadNodes?.Count ?? 0),
				trail = (endDissolveSystemRenderers?.Count ?? 0),
				hidden = (hidenFx?.Count ?? 0)
			};
		}
	}

	public void AttachCollector(EffectCollector collector)
	{
		if (!(collector == null) && collector.collectData != null)
		{
			EnsureInitialized();
			if (m_activeCollectors == null)
			{
				m_activeCollectors = new List<EffectCollector>();
			}
			if (!m_activeCollectors.Contains(collector))
			{
				m_activeCollectors.Add(collector);
				EnsureCapacityFor(collector.collectData);
				AppendData(collector.collectData, isInit: true);
				RefreshCollectorAgentState(applyFadeNow: true);
			}
		}
	}

	public void DetachCollector(EffectCollector collector)
	{
		if (!(collector == null) && m_isInitialized && m_activeCollectors != null && m_activeCollectors.Remove(collector))
		{
			RebuildCollectors();
			RefreshCollectorAgentState(applyFadeNow: false);
		}
	}

	private void EnsureCapacityFor(EffectCollectData data)
	{
		CheckCapacity(ref animator, data.animator);
		CheckCapacity(ref gpuSkinPreviews, data.gpuSkinPreviews);
		CheckCapacity(ref particleSystemArr, data.particleSystemArr);
		CheckCapacity(ref particleSystemSimulationSpeeds, data.particleSystemSimulationSpeeds);
		CheckCapacity(ref meshRendererArr, data.meshRendererArr);
		CheckCapacity(ref subEffectsMono, data.subEffectsMono);
		CheckCapacity(ref effectFXPostProcessManagerPs, data.effectFXPostProcessManagerPs);
		CheckCapacity(ref lights, data.lights);
		CheckCapacity(ref bulletHeadNodes, data.bulletHeadNodes);
		CheckCapacity(ref endDissolveSystemRenderers, data.endDissolveSystemRenderers);
		CheckCapacity(ref hidenFx, data.hidenFx);
	}

	private void CheckCapacity<T>(ref List<T> target, List<T> source)
	{
		if (source == null || source.Count == 0)
		{
			return;
		}
		if (target == null)
		{
			target = new List<T>(source.Count);
			return;
		}
		int num = target.Count + source.Count;
		if (target.Capacity < num)
		{
			target.Capacity = num;
		}
	}

	private void RebuildCollectors()
	{
		TrimList(animator, m_baseCounts.animator);
		TrimList(gpuSkinPreviews, m_baseCounts.gpuSkin);
		TrimList(particleSystemArr, m_baseCounts.particle);
		TrimList(particleSystemSimulationSpeeds, m_baseCounts.particleSpeed);
		TrimList(meshRendererArr, m_baseCounts.mesh);
		TrimList(subEffectsMono, m_baseCounts.subEffect);
		TrimList(effectFXPostProcessManagerPs, m_baseCounts.postProcess);
		TrimList(lights, m_baseCounts.light);
		TrimList(bulletHeadNodes, m_baseCounts.bullet);
		TrimList(endDissolveSystemRenderers, m_baseCounts.trail);
		TrimList(hidenFx, m_baseCounts.hidden);
	}

	private void AppendData(EffectCollectData data, bool isInit)
	{
		if (data == null)
		{
			return;
		}
		List<Animator> list = data.animator;
		if (list != null && list.Count > 0)
		{
			animator.AddRange(data.animator);
		}
		List<GPUSkinInstancingPreview> list2 = data.gpuSkinPreviews;
		if (list2 != null && list2.Count > 0)
		{
			gpuSkinPreviews.AddRange(data.gpuSkinPreviews);
		}
		List<ParticleSystem> list3 = data.particleSystemArr;
		if (list3 != null && list3.Count > 0)
		{
			particleSystemArr.AddRange(data.particleSystemArr);
			if (isInit)
			{
				TrySetDefaultMesh(data.particleSystemArr);
			}
		}
		List<float> list4 = data.particleSystemSimulationSpeeds;
		if (list4 != null && list4.Count > 0)
		{
			particleSystemSimulationSpeeds.AddRange(data.particleSystemSimulationSpeeds);
		}
		List<MeshRenderer> list5 = data.meshRendererArr;
		if (list5 != null && list5.Count > 0)
		{
			meshRendererArr.AddRange(data.meshRendererArr);
		}
		List<MonoBehaviour> list6 = data.subEffectsMono;
		if (list6 != null && list6.Count > 0)
		{
			subEffectsMono.AddRange(data.subEffectsMono);
			if (isInit)
			{
				foreach (MonoBehaviour item in data.subEffectsMono)
				{
					(item as ISubEffect)?.OnCreate();
				}
			}
		}
		List<EffectFXPostProcessManagerPs> list7 = data.effectFXPostProcessManagerPs;
		if (list7 != null && list7.Count > 0)
		{
			effectFXPostProcessManagerPs.AddRange(data.effectFXPostProcessManagerPs);
		}
		List<Light> list8 = data.lights;
		if (list8 != null && list8.Count > 0)
		{
			lights.AddRange(data.lights);
		}
		List<GameObject> list9 = data.bulletHeadNodes;
		if (list9 != null && list9.Count > 0)
		{
			bulletHeadNodes.AddRange(data.bulletHeadNodes);
		}
		List<ParticleSystemRenderer> list10 = data.endDissolveSystemRenderers;
		if (list10 != null && list10.Count > 0)
		{
			endDissolveSystemRenderers.AddRange(data.endDissolveSystemRenderers);
			if (isInit)
			{
				TryAddTrailMaterial(data.endDissolveSystemRenderers);
			}
		}
		list9 = data.hidenFx;
		if (list9 != null && list9.Count > 0)
		{
			hidenFx.AddRange(data.hidenFx);
		}
	}

	private void TrimList<T>(List<T> list, int targetCount)
	{
		if (list != null && list.Count > targetCount)
		{
			list.RemoveRange(targetCount, list.Count - targetCount);
		}
	}

	private void RefreshCollectorAgentState(bool applyFadeNow)
	{
		NotifyRenderersChanged();
		Agent.ReplayProperties();
		fadeValDirty = true;
		if (applyFadeNow)
		{
			ApplyFadeVal();
		}
	}

	private void ResetParticleShaderTimeState(float timeOffset)
	{
		if (particleSystemArr == null)
		{
			return;
		}
		for (int i = 0; i < particleSystemArr.Count; i++)
		{
			ParticleSystem particleSystem = particleSystemArr.get_Item(i);
			if (!particleSystem.IsNull())
			{
				ParticleSystemRenderer component = particleSystem.GetComponent<ParticleSystemRenderer>();
				if ((bool)component)
				{
					EffectUtility.SetScale(component, useScale: false, 1f);
					EffectUtility.SetTimeOffset(component, timeOffset);
				}
			}
		}
	}

	public void SetEffectShow(bool show)
	{
		if (show)
		{
			if (m_layer != -999)
			{
				gameObject.SetLayerRecursive(m_layer);
			}
		}
		else
		{
			gameObject.SetLayerRecursive(Macro.hiddenLayer);
		}
	}

	public void SetFade(float fade)
	{
		if (!Mathf.Approximately(m_fadeChannels.GetValueOrDefault(IEffectFadeChannel.Common, 1f), fade))
		{
			m_fadeChannels.set_Item(IEffectFadeChannel.Common, fade);
			fadeValDirty = true;
		}
	}

	public void SetPause(bool pause)
	{
		m_pause = pause;
		if (pause)
		{
			OnPause();
		}
		else
		{
			OnResume();
		}
	}

	public void SetIgnorePause(bool ignore)
	{
		m_ignorePause = ignore;
	}

	public void SetSpeed(float speed)
	{
		if (((IEffect)this).playSpeed.Equals(speed))
		{
			return;
		}
		if (particleSystemArr != null)
		{
			for (int i = 0; i < particleSystemArr.Count; i++)
			{
				if (!particleSystemArr.get_Item(i).IsNull())
				{
					ParticleSystem.MainModule main = particleSystemArr.get_Item(i).main;
					if (particleSystemSimulationSpeeds.Count > i)
					{
						main.simulationSpeed = particleSystemSimulationSpeeds.get_Item(i) * speed;
					}
				}
			}
		}
		if (animator != null)
		{
			for (int j = 0; j < animator.Count; j++)
			{
				if (!animator.get_Item(j).IsNull() && !(speed < 0f))
				{
					animator.get_Item(j).speed = (m_manualUpdate ? 0f : speed);
				}
			}
		}
		((IEffect)this).playSpeed = speed;
		UpdateGPUSkin();
		TriggerChangePlaySpeed(speed);
	}

	private void OnPause()
	{
		if (enabled && particleSystemArr != null)
		{
			m_pauseShaderTime = Time.time;
			float scaleValue = Time.time + m_accumulatedTimeOffset;
			for (int i = 0; i < particleSystemArr.Count; i++)
			{
				if (!particleSystemArr.get_Item(i).IsNull() && particleSystemArr.get_Item(i).IsAlive())
				{
					particleSystemArr.get_Item(i).Pause();
					ParticleSystemRenderer component = particleSystemArr.get_Item(i).GetComponent<ParticleSystemRenderer>();
					if ((bool)component)
					{
						EffectUtility.SetScale(component, useScale: true, scaleValue);
						EffectUtility.SetTimeOffset(component, 0f);
					}
				}
			}
		}
		if (animator != null)
		{
			for (int j = 0; j < animator.Count; j++)
			{
				if (!animator.get_Item(j).IsNull())
				{
					animator.get_Item(j).speed = 0f;
				}
			}
		}
		UpdateGPUSkin();
		TriggerOnPause();
	}

	private void OnResume()
	{
		if (enabled && particleSystemArr != null)
		{
			float num = Time.time - m_pauseShaderTime;
			m_accumulatedTimeOffset -= num;
			for (int i = 0; i < particleSystemArr.Count; i++)
			{
				if (particleSystemArr.get_Item(i).IsNull())
				{
					continue;
				}
				if (particleSystemArr.get_Item(i).IsAlive() && !m_manualUpdate)
				{
					particleSystemArr.get_Item(i).Play();
				}
				ParticleSystem.SubEmittersModule subEmitters = particleSystemArr.get_Item(i).subEmitters;
				if (!subEmitters.enabled)
				{
					continue;
				}
				for (int j = 0; j < subEmitters.subEmittersCount; j++)
				{
					ParticleSystem subEmitterSystem = subEmitters.GetSubEmitterSystem(j);
					if (!(subEmitterSystem == null) && subEmitterSystem.isPaused && !m_manualUpdate && subEmitterSystem.IsAlive())
					{
						subEmitterSystem.Play(withChildren: false);
					}
				}
			}
			ResetParticleShaderTimeState(m_accumulatedTimeOffset);
		}
		if (animator != null)
		{
			for (int k = 0; k < animator.Count; k++)
			{
				if (!animator.get_Item(k).IsNull())
				{
					animator.get_Item(k).speed = (m_manualUpdate ? 0f : ((IEffect)this).playSpeed);
				}
			}
		}
		UpdateGPUSkin();
		TriggerOnResume();
	}
}
