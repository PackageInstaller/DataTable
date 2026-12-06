using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

[ExecuteAlways]
[DisallowMultipleComponent]
[AddComponentMenu("Rendering/Screen Space Outline")]
public sealed class ScreenSpaceOutline : MonoBehaviour
{
	public enum Effect
	{
		Outline,
		Glow
	}

	public enum InnerRenderingMode
	{
		Overlay,
		ReplaceShader
	}

	public enum MaterialTrackType
	{
		Float,
		Color,
		Vector,
		TextureTransform
	}

	public enum AnimationTrackTarget
	{
		InnerMaterial,
		Outline
	}

	[Serializable]
	public sealed class KeywordSetting
	{
		public string keyword = "";

		public bool enabled;

		[HideInInspector]
		public Shader shader;
	}

	[Serializable]
	public sealed class KeywordKey
	{
		[Range(0f, 1f)]
		public float time;

		public bool enabled;

		public KeywordKey()
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0005: Stack underflow*/ < 7)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[Serializable]
	public sealed class KeywordTrack
	{
		public string keyword = "";

		[HideInInspector]
		public Shader shader;

		public List<KeywordKey> keys = new List<KeywordKey>();

		internal bool Evaluate(float time, bool fallback)
		{
			float num = float.NegativeInfinity;
			bool result = fallback;
			if (keys == null)
			{
				return result;
			}
			for (int i = 0; i < keys.Count; i++)
			{
				KeywordKey keywordKey = keys.get_Item(i);
				if (keywordKey != null)
				{
					float num2 = Mathf.Clamp01(keywordKey.time);
					if (num2 <= time && num2 >= num)
					{
						num = num2;
						result = keywordKey.enabled;
					}
				}
			}
			return result;
		}
	}

	[Serializable]
	public sealed class MaterialTrack
	{
		public AnimationTrackTarget target;

		[Tooltip("Shader 属性名。Inspector 会从 Inner Material 的 Shader 读取可用属性。")]
		public string propertyName = "";

		[Tooltip("Color 属性的渐变。")]
		public Gradient colorGradient = new Gradient();

		[HideInInspector]
		public bool useColorGradient;

		public MaterialTrackType type;

		public AnimationCurve curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

		public AnimationCurve r = AnimationCurve.Constant(0f, 1f, 1f);

		public AnimationCurve g = AnimationCurve.Constant(0f, 1f, 1f);

		public AnimationCurve b = AnimationCurve.Constant(0f, 1f, 1f);

		public AnimationCurve a = AnimationCurve.Constant(0f, 1f, 1f);

		public AnimationCurve x = AnimationCurve.Constant(0f, 1f, 0f);

		public AnimationCurve y = AnimationCurve.Constant(0f, 1f, 0f);

		public AnimationCurve z = AnimationCurve.Constant(0f, 1f, 0f);

		public AnimationCurve w = AnimationCurve.Constant(0f, 1f, 0f);
	}

	[Serializable]
	public sealed class MaterialAnimation
	{
		public string animName = "NewAnimation";

		[Min(0.01f)]
		public float duration = 1f;

		public bool loop;

		[Min(0f)]
		[Tooltip("循环开启时的总播放次数；0 表示无限循环。")]
		public int loopCount;

		[Tooltip("组件启用时自动播放此动画。多个动画同时勾选时使用列表中第一个。")]
		public bool playOnEnable;

		public List<MaterialTrack> tracks = new List<MaterialTrack>();

		public List<KeywordTrack> keywordTracks = new List<KeywordTrack>();

		public float GetNormalizedTime(float time, bool looping, out bool completed)
		{
			float num = Mathf.Max(0.01f, duration);
			float num2 = Mathf.Max(0f, time) / num;
			int num3 = ((!looping) ? 1 : Mathf.Max(0, loopCount));
			completed = num3 > 0 && num2 >= (float)num3;
			if (!completed)
			{
				return Mathf.Repeat(num2, 1f);
			}
			return 1f;
		}
	}

	private sealed class RootRendererCache
	{
		public Renderer[] direct;

		public Renderer[] recursive;

		public long lastUsed;

		public RootRendererCache()
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0005: Stack underflow*/ < 7)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private struct TemplateProperty
	{
		internal int id;

		internal ShaderPropertyType type;
	}

	private static class ReplacementMaterials
	{
		private sealed class State
		{
			internal Material[] originals;

			internal Material[] instances;

			internal Material[] baseline;

			internal readonly List<ScreenSpaceOutline> owners = new List<ScreenSpaceOutline>();

			internal ScreenSpaceOutline winner;

			internal Shader shader;

			internal Material source;
		}

		private static readonly Dictionary<Renderer, State> states = new Dictionary<Renderer, State>();

		private static readonly List<Material> slots = new List<Material>();

		private static readonly List<Renderer> dead = new List<Renderer>();

		internal static void Acquire(Renderer target, ScreenSpaceOutline owner)
		{
			if ((bool)target)
			{
				if (!states.TryGetValue(target, out var value))
				{
					value = new State
					{
						originals = target.sharedMaterials
					};
					states.Add(target, value);
				}
				if (!value.owners.Contains(owner))
				{
					value.owners.Add(owner);
				}
				Update(target, value);
			}
		}

		internal static void Release(Renderer target, ScreenSpaceOutline owner)
		{
			if (states.TryGetValue(target, out var value))
			{
				value.owners.Remove(owner);
				if (value.owners.Count > 0)
				{
					Update(target, value);
					return;
				}
				Restore(target, value);
				states.Remove(target);
			}
		}

		internal static void UpdateOwner(ScreenSpaceOutline owner)
		{
			foreach (Renderer replacementTarget in owner.replacementTargets)
			{
				if (states.TryGetValue(replacementTarget, out var value))
				{
					Update(replacementTarget, value);
				}
			}
		}

		internal static void UpdateAll(Camera camera = null)
		{
			dead.Clear();
			foreach (KeyValuePair<Renderer, State> state in states)
			{
				if (!state.Key)
				{
					DestroyCopies(state.Value);
					dead.Add(state.Key);
				}
				else
				{
					Update(state.Key, state.Value, camera);
				}
			}
			foreach (Renderer item in dead)
			{
				states.Remove(item);
			}
			dead.Clear();
		}

		private static bool ReadExternalChanges(Renderer target, State state)
		{
			if (state.instances == null)
			{
				return false;
			}
			slots.Clear();
			target.GetSharedMaterials(slots);
			bool flag = slots.Count != state.instances.Length;
			int num = 0;
			while (!flag && num < slots.Count)
			{
				flag = slots.get_Item(num) != state.instances[num];
				num++;
			}
			if (!flag)
			{
				return false;
			}
			for (int i = 0; i < slots.Count; i++)
			{
				for (int j = 0; j < state.instances.Length; j++)
				{
					if ((bool)state.instances[j] && slots.get_Item(i) == state.instances[j])
					{
						slots.set_Item(i, state.originals[j]);
						break;
					}
				}
			}
			state.originals = slots.ToArray();
			return true;
		}

		private static void Update(Renderer target, State state, Camera camera = null)
		{
			if (!target)
			{
				return;
			}
			ScreenSpaceOutline screenSpaceOutline = null;
			foreach (ScreenSpaceOutline owner in state.owners)
			{
				if ((bool)owner && owner.WantsReplacement && (!screenSpaceOutline || owner.replacementOrder > screenSpaceOutline.replacementOrder))
				{
					screenSpaceOutline = owner;
				}
			}
			if (!screenSpaceOutline)
			{
				Restore(target, state);
				return;
			}
			bool flag = ReadExternalChanges(target, state);
			Material innerMaterial = screenSpaceOutline.innerMaterial;
			if (flag || state.winner != screenSpaceOutline || state.source != innerMaterial || state.shader != innerMaterial.shader || state.instances == null)
			{
				target.sharedMaterials = state.originals;
				DestroyCopies(state);
				state.winner = screenSpaceOutline;
				state.source = innerMaterial;
				state.shader = innerMaterial.shader;
				state.instances = new Material[state.originals.Length];
				state.baseline = new Material[state.originals.Length];
				for (int i = 0; i < state.originals.Length; i++)
				{
					if ((bool)state.originals[i])
					{
						Material material = new Material(state.originals[i])
						{
							hideFlags = HideFlags.HideAndDontSave
						};
						material.shader = innerMaterial.shader;
						material.renderQueue = state.originals[i].renderQueue;
						state.baseline[i] = material;
						state.instances[i] = new Material(material)
						{
							hideFlags = HideFlags.HideAndDontSave
						};
					}
				}
				Apply(state, camera);
				target.sharedMaterials = state.instances;
			}
			else
			{
				Apply(state, camera);
			}
		}

		private static void Apply(State state, Camera camera)
		{
			string[] shaderKeywords = state.source.shaderKeywords;
			for (int i = 0; i < state.instances.Length; i++)
			{
				Material material = state.instances[i];
				if ((bool)material)
				{
					material.CopyPropertiesFromMaterial(state.baseline[i]);
					material.renderQueue = (state.winner.overrideRenderQueue ? state.source.renderQueue : state.baseline[i].renderQueue);
					material.shaderKeywords = shaderKeywords;
					ApplyAdditionalProperties(material, state.source, state.originals[i]);
					state.winner.ApplyInnerMaterialProperties(material, camera);
				}
			}
		}

		private static void Restore(Renderer target, State state)
		{
			if ((bool)target && state.instances != null)
			{
				ReadExternalChanges(target, state);
				target.sharedMaterials = state.originals;
			}
			DestroyCopies(state);
			state.winner = null;
			state.source = null;
			state.shader = null;
		}

		private static void DestroyCopies(State state)
		{
			if (state.instances != null)
			{
				Material[] instances = state.instances;
				for (int i = 0; i < instances.Length; i++)
				{
					CoreUtils.Destroy(instances[i]);
				}
			}
			if (state.baseline != null)
			{
				Material[] instances = state.baseline;
				for (int i = 0; i < instances.Length; i++)
				{
					CoreUtils.Destroy(instances[i]);
				}
			}
			state.instances = (state.baseline = null);
		}
	}

	public Effect effect;

	[ColorUsage(true, true)]
	public Color outlineColor = Color.white;

	[Tooltip("以 1920 宽为基准的像素宽度，其它分辨率等比缩放；小数宽度通过双线性采样形成部分覆盖率。")]
	[Range(0f, 64f)]
	public float outlineWidth = 3f;

	[Tooltip("数值越大越晚合成；各组件独立分配 Mask。")]
	public int priority;

	[Tooltip("描边目标根节点列表；为空时不绘制。每个根节点按 includeChildren 收集 Renderer。")]
	[SerializeField]
	private Transform[] targetRoots = new Transform[0];

	public bool includeChildren = true;

	[Tooltip("可选 Mask 材质，使用 ScreenSpaceOutlineMask Pass（找不到时使用 Pass 0）。留空时优先使用源材质同名 Pass，否则使用系统实体 Mask。")]
	public Material maskMaterial;

	[Tooltip("Overlay 使用此材质叠加绘制；Replace Shader 在原材质副本上更换 Shader，新增属性取效果材质配置，再应用动画。")]
	public Material innerMaterial;

	[SerializeField]
	private List<KeywordSetting> keywordOverrides = new List<KeywordSetting>();

	[Tooltip("Overlay 额外绘制。Replace Shader 接管正常渲染；停止或播放完成恢复原材质，再次 Play 重新接管。")]
	public InnerRenderingMode innerRenderingMode;

	[Tooltip("默认保留每个原材质的队列；开启后使用效果材质的队列。")]
	public bool overrideRenderQueue;

	[Tooltip("动画是否使用 unscaled time。")]
	public bool useUnscaledTime;

	[Tooltip("动画每帧最多推进的秒数；0 不限制，用于避免资源加载或 Shader 编译长帧跳过表现。")]
	[Min(0f)]
	public float maxAnimationDeltaTime;

	public List<MaterialAnimation> animations = new List<MaterialAnimation>();

	[Tooltip("扩散半径，单位为屏幕像素。固定金字塔层数不变，半径只改变参与的空间范围。")]
	[Range(0f, 1024f)]
	public float glowRadius = 32f;

	[Tooltip("最终 HDR 发光倍率。只控制亮度，不改变扩散范围。")]
	[Min(0f)]
	public float glowIntensity = 1f;

	public bool breathing;

	[Tooltip("每秒呼吸循环次数（Hz）；0 保持最大亮度。")]
	[Min(0f)]
	public float breathingFrequency = 1f;

	[Range(0f, 1f)]
	public float breathingMin;

	public CompareFunction stencilCompare = CompareFunction.Equal;

	[Range(0f, 255f)]
	public int stencilRef;

	[Range(0f, 255f)]
	public int stencilReadMask = 255;

	[Tooltip("允许写入的 Stencil bit；0 为只读。配合 Replace/Zero/Increment 等操作使用。")]
	[Range(0f, 255f)]
	public int stencilWriteMask;

	public StencilOp stencilPass;

	public StencilOp stencilFail;

	[Tooltip("深度测试失败时的操作。内置 Outline/Glow 使用 ZTest Always，因此通常不会触发。")]
	public StencilOp stencilZFail;

	[Tooltip("全屏合成材质，可提供 ScreenSpaceOutlineComposite Pass。接口见 ScreenSpaceOutlineSampling.hlsl。")]
	public Material compositeMaterial;

	public bool showInSceneView = true;

	internal static readonly HashSet<ScreenSpaceOutline> Active;

	private Renderer[] cachedRenderers;

	private Renderer[] rendererCacheStorage;

	private readonly List<Renderer> rendererBuffer = new List<Renderer>();

	private readonly List<Renderer> rendererCollectBuffer = new List<Renderer>();

	private readonly HashSet<Renderer> rendererSet = new HashSet<Renderer>();

	private readonly HashSet<Renderer> addedRenderers = new HashSet<Renderer>();

	private readonly HashSet<Renderer> excludedRenderers = new HashSet<Renderer>();

	private Transform[] observedTargetRoots;

	private bool observedIncludeChildren;

	private int observedRendererPoolVersion = -1;

	private static int targetsVersion;

	private const int RendererPoolCapacity = 64;

	private static readonly Dictionary<Transform, RootRendererCache> RendererPool;

	private static int rendererPoolVersion;

	private static long rendererPoolUse;

	private static readonly List<Transform> invalidRoots;

	private MaterialAnimation currentAnimation;

	private float currentAnimationTime;

	private int animationStartFrame = -1;

	private bool animationPlaying;

	private bool animationFinishedSent;

	private bool currentLoop;

	private float? animatedOutlineIntensity;

	private Color? animatedOutlineColor;

	private float? animatedOutlineWidth;

	private float? animatedGlowIntensity;

	private float? animatedGlowRadius;

	private bool boundsDirty = true;

	private int boundsFrame = -1;

	private Bounds effectLocalBounds;

	private Bounds effectWorldBounds;

	private Matrix4x4 effectWorldToLocal;

	private static readonly int EffectBoundsSpaceId;

	private static readonly int EffectBoundsSizeId;

	private static readonly int EffectScreenBoundsId;

	private static readonly int EffectWorldToBoundsId;

	private readonly HashSet<Renderer> replacementTargets = new HashSet<Renderer>();

	private readonly HashSet<Renderer> nextReplacementTargets = new HashSet<Renderer>();

	private Material observedInnerMaterial;

	private InnerRenderingMode observedInnerMode;

	private int observedTargetsVersion = -1;

	private bool replacementStopped;

	private bool observedReplacementActive;

	private long replacementOrder;

	private static long nextReplacementOrder;

	private static readonly Dictionary<Shader, TemplateProperty[]> TemplateProperties;

	internal float RenderedOutlineIntensity => animatedOutlineIntensity ?? 1f;

	internal Color RenderedOutlineColor => animatedOutlineColor ?? outlineColor;

	internal float RenderedOutlineWidth => animatedOutlineWidth ?? outlineWidth;

	internal float RenderedGlowIntensity => animatedGlowIntensity ?? glowIntensity;

	internal float RenderedGlowRadius => animatedGlowRadius ?? glowRadius;

	internal bool RenderedBreathing
	{
		get
		{
			if (breathing)
			{
				return !animatedOutlineIntensity.HasValue;
			}
			return false;
		}
	}

	internal bool HasOverlayMaterial
	{
		get
		{
			if ((bool)innerMaterial)
			{
				return innerRenderingMode == InnerRenderingMode.Overlay;
			}
			return false;
		}
	}

	private bool WantsReplacement
	{
		get
		{
			if (isActiveAndEnabled && (bool)innerMaterial && (bool)innerMaterial.shader && innerRenderingMode == InnerRenderingMode.ReplaceShader && !replacementStopped)
			{
				if (!Application.isPlaying)
				{
					return currentAnimation != null;
				}
				return true;
			}
			return false;
		}
	}

	internal bool HasAnimationSample
	{
		get
		{
			if (currentAnimation == null && !animatedOutlineIntensity.HasValue && !animatedOutlineColor.HasValue && !animatedOutlineWidth.HasValue && !animatedGlowIntensity.HasValue)
			{
				return animatedGlowRadius.HasValue;
			}
			return true;
		}
	}

	internal static event Action<ScreenSpaceOutline> Removed;

	public event Action<string> OnAnimationFinished;

	static ScreenSpaceOutline()
	{
		Active = new HashSet<ScreenSpaceOutline>();
		RendererPool = new Dictionary<Transform, RootRendererCache>();
		invalidRoots = new List<Transform>();
		EffectBoundsSpaceId = Shader.PropertyToID("_EffectBoundsSpace");
		EffectBoundsSizeId = Shader.PropertyToID("_EffectBoundsSize");
		EffectScreenBoundsId = Shader.PropertyToID("_EffectScreenBounds");
		EffectWorldToBoundsId = Shader.PropertyToID("_EffectWorldToBounds");
		TemplateProperties = new Dictionary<Shader, TemplateProperty[]>();
		SceneManager.sceneUnloaded += (Scene _) =>
		{
			InvalidateRendererPool();
		};
	}

	private static void InvalidateRendererPool()
	{
		RendererPool.Clear();
		rendererPoolVersion++;
		targetsVersion++;
	}

	private void OnEnable()
	{
		ValidateEffect();
		Active.Add(this);
		replacementStopped = false;
		replacementOrder = ++nextReplacementOrder;
		ValidateTargetSettings();
		targetsVersion++;
		PrepareMaterialRendering();
		boundsDirty = true;
		if (!Application.isPlaying || animations == null)
		{
			return;
		}
		for (int i = 0; i < animations.Count; i++)
		{
			if (animations.get_Item(i) != null && animations.get_Item(i).playOnEnable)
			{
				Play(animations.get_Item(i).animName);
				break;
			}
		}
	}

	private void OnDisable()
	{
		Stop();
		Active.Remove(this);
		ReleaseReplacementRendering();
		targetsVersion++;
		PrepareMaterialRendering();
		ScreenSpaceOutlinePass.ReleaseIfIdle();
	}

	private void OnDestroy()
	{
		Active.Remove(this);
		ReleaseReplacementRendering();
		Removed?.Invoke(this);
		ScreenSpaceOutlinePass.ReleaseIfIdle();
	}

	private void Update()
	{
		boundsDirty = true;
		if (animationPlaying && currentAnimation != null && Time.frameCount != animationStartFrame)
		{
			float num = (useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime);
			if (maxAnimationDeltaTime > 0f)
			{
				num = Mathf.Min(num, maxAnimationDeltaTime);
			}
			currentAnimationTime += num;
			float normalizedTime = currentAnimation.GetNormalizedTime(currentAnimationTime, currentLoop, out var completed);
			ApplyOutlineTracks(currentAnimation, normalizedTime);
			if (completed)
			{
				FinishAnimation();
			}
		}
	}

	private void LateUpdate()
	{
		UpdateReplacementRendering();
		ReplacementMaterials.UpdateOwner(this);
	}

	private void OnValidate()
	{
		ValidateEffect();
		outlineWidth = Mathf.Clamp(outlineWidth, 0f, 64f);
		glowRadius = Mathf.Clamp(glowRadius, 0f, 1024f);
		glowIntensity = Mathf.Max(0f, glowIntensity);
		breathingFrequency = Mathf.Max(0f, breathingFrequency);
		breathingMin = Mathf.Clamp01(breathingMin);
		if (animations != null)
		{
			for (int i = 0; i < animations.Count; i++)
			{
				if (animations.get_Item(i) != null)
				{
					animations.get_Item(i).loopCount = Mathf.Max(0, animations.get_Item(i).loopCount);
				}
			}
		}
		stencilRef = Mathf.Clamp(stencilRef, 0, 255);
		stencilReadMask = Mathf.Clamp(stencilReadMask, 0, 255);
		stencilWriteMask = Mathf.Clamp(stencilWriteMask, 0, 255);
		ValidateTargetSettings();
	}

	private void ValidateEffect()
	{
		if (effect != Effect.Outline && effect != Effect.Glow)
		{
			effect = Effect.Outline;
		}
	}

	private void OnTransformChildrenChanged()
	{
		boundsDirty = true;
		InvalidateRoot(transform);
	}

	private void OnTransformParentChanged()
	{
		boundsDirty = true;
		targetsVersion++;
	}

	private void Reset()
	{
		SetTargetRoot(transform);
	}

	private static void InvalidateRoot(Transform root)
	{
		if (!root)
		{
			return;
		}
		invalidRoots.Clear();
		foreach (KeyValuePair<Transform, RootRendererCache> item in RendererPool)
		{
			if (!item.Key || item.Key == root || item.Key.IsChildOf(root) || root.IsChildOf(item.Key))
			{
				invalidRoots.Add(item.Key);
			}
		}
		for (int i = 0; i < invalidRoots.Count; i++)
		{
			RendererPool.Remove(invalidRoots.get_Item(i));
		}
		invalidRoots.Clear();
		rendererPoolVersion++;
		targetsVersion++;
	}

	internal int RefreshRenderers()
	{
		if (targetRoots != null)
		{
			for (int i = 0; i < targetRoots.Length; i++)
			{
				InvalidateRoot(targetRoots[i]);
			}
		}
		return TargetsChanged();
	}

	private void RememberTargetSettings()
	{
		int num = ((targetRoots != null) ? targetRoots.Length : 0);
		if (observedTargetRoots == null || observedTargetRoots.Length != num)
		{
			observedTargetRoots = new Transform[num];
		}
		if (num > 0)
		{
			Array.Copy(targetRoots, observedTargetRoots, num);
		}
		observedIncludeChildren = includeChildren;
	}

	private void ValidateTargetSettings()
	{
		int num = ((targetRoots != null) ? targetRoots.Length : 0);
		bool flag = observedTargetRoots == null || observedTargetRoots.Length != num || observedIncludeChildren != includeChildren;
		int num2 = 0;
		while (!flag && num2 < num)
		{
			flag = observedTargetRoots[num2] != targetRoots[num2];
			num2++;
		}
		if (flag)
		{
			RememberTargetSettings();
			cachedRenderers = null;
			boundsDirty = true;
			targetsVersion++;
		}
	}

	private int TargetsChanged()
	{
		RememberTargetSettings();
		cachedRenderers = null;
		boundsDirty = true;
		targetsVersion++;
		PrepareMaterialRendering();
		return GetRenderers().Length;
	}

	public void SetInnerMaterial(Material material, InnerRenderingMode mode = InnerRenderingMode.Overlay)
	{
		innerMaterial = material;
		innerRenderingMode = mode;
		replacementStopped = false;
		replacementOrder = ++nextReplacementOrder;
		observedTargetsVersion = -1;
		PrepareMaterialRendering();
	}

	internal static void PrepareMaterialRendering(Camera camera = null)
	{
		foreach (ScreenSpaceOutline item in Active)
		{
			if ((bool)item)
			{
				item.UpdateReplacementRendering();
			}
		}
		ReplacementMaterials.UpdateAll(camera);
	}

	private void UpdateReplacementRendering()
	{
		bool wantsReplacement = WantsReplacement;
		int num;
		if (!(observedInnerMaterial != innerMaterial))
		{
			num = ((observedInnerMode != innerRenderingMode) ? 1 : 0);
			if (num == 0)
			{
				goto IL_0045;
			}
		}
		else
		{
			num = 1;
		}
		replacementOrder = ++nextReplacementOrder;
		goto IL_0045;
		IL_0045:
		if (num == 0 && observedReplacementActive == wantsReplacement && observedTargetsVersion == targetsVersion)
		{
			return;
		}
		observedInnerMaterial = innerMaterial;
		observedInnerMode = innerRenderingMode;
		observedReplacementActive = wantsReplacement;
		observedTargetsVersion = targetsVersion;
		nextReplacementTargets.Clear();
		if (wantsReplacement)
		{
			Renderer[] renderers = GetRenderers();
			foreach (Renderer renderer in renderers)
			{
				if ((bool)renderer && Owns(renderer))
				{
					nextReplacementTargets.Add(renderer);
				}
			}
		}
		foreach (Renderer replacementTarget in replacementTargets)
		{
			if (!nextReplacementTargets.Contains(replacementTarget))
			{
				ReplacementMaterials.Release(replacementTarget, this);
			}
		}
		foreach (Renderer nextReplacementTarget in nextReplacementTargets)
		{
			ReplacementMaterials.Acquire(nextReplacementTarget, this);
		}
		replacementTargets.Clear();
		replacementTargets.UnionWith(nextReplacementTargets);
	}

	private void ReleaseReplacementRendering()
	{
		foreach (Renderer replacementTarget in replacementTargets)
		{
			ReplacementMaterials.Release(replacementTarget, this);
		}
		replacementTargets.Clear();
		nextReplacementTargets.Clear();
		observedTargetsVersion = -1;
		observedReplacementActive = false;
	}

	public void SetTargetRoot(Transform root, bool updateChildren = false)
	{
		if (updateChildren)
		{
			InvalidateRoot(root);
		}
		bool num;
		if (!root)
		{
			if (targetRoots == null)
			{
				goto IL_004e;
			}
			num = targetRoots.Length == 0;
		}
		else
		{
			if (targetRoots == null || targetRoots.Length != 1)
			{
				goto IL_006c;
			}
			num = targetRoots[0] == root;
		}
		if (num)
		{
			goto IL_004e;
		}
		goto IL_006c;
		IL_004e:
		if (!updateChildren && addedRenderers.Count == 0 && excludedRenderers.Count == 0)
		{
			return;
		}
		goto IL_006c;
		IL_006c:
		addedRenderers.Clear();
		excludedRenderers.Clear();
		if ((bool)root && targetRoots != null && targetRoots.Length == 1)
		{
			targetRoots[0] = root;
		}
		else
		{
			targetRoots = ((!root) ? Array.Empty<Transform>() : new Transform[1] { root });
		}
		TargetsChanged();
	}

	public void Play(string animationName, bool? loopOverride = null)
	{
		MaterialAnimation materialAnimation = FindAnimation(animationName);
		if (materialAnimation == null)
		{
			Debug.LogWarning("[ScreenSpaceOutline] Animation '" + animationName + "' was not found on " + gameObject.name, this);
			return;
		}
		currentAnimation = materialAnimation;
		currentAnimationTime = 0f;
		animationStartFrame = Time.frameCount;
		animationFinishedSent = false;
		animationPlaying = true;
		currentLoop = (loopOverride.HasValue ? loopOverride.Value : materialAnimation.loop);
		ApplyOutlineTracks(materialAnimation, 0f);
		boundsDirty = true;
		replacementStopped = false;
		replacementOrder = ++nextReplacementOrder;
		observedTargetsVersion = -1;
		PrepareMaterialRendering();
	}

	public void Stop()
	{
		animationPlaying = false;
		currentAnimation = null;
		currentAnimationTime = 0f;
		animationFinishedSent = false;
		currentLoop = false;
		ResetOutlineAnimation();
		replacementStopped = true;
		ReleaseReplacementRendering();
	}

	public bool IsPlaying()
	{
		return animationPlaying;
	}

	internal void Sample(string animationName, float time)
	{
		MaterialAnimation materialAnimation = FindAnimation(animationName);
		if (materialAnimation != null)
		{
			if (currentAnimation == null)
			{
				replacementOrder = ++nextReplacementOrder;
				observedTargetsVersion = -1;
			}
			currentAnimation = materialAnimation;
			currentAnimationTime = Mathf.Max(0f, time);
			animationPlaying = false;
			currentLoop = materialAnimation.loop;
			ApplyOutlineTracks(materialAnimation, materialAnimation.GetNormalizedTime(currentAnimationTime, currentLoop, out var _));
			replacementStopped = false;
			UpdateReplacementRendering();
			ReplacementMaterials.UpdateOwner(this);
		}
	}

	private void FinishAnimation()
	{
		animationPlaying = false;
		if (!animationFinishedSent)
		{
			animationFinishedSent = true;
			string animName = currentAnimation.animName;
			FinishSample();
			OnAnimationFinished?.Invoke(animName);
		}
	}

	internal void FinishSample()
	{
		if (currentAnimation != null)
		{
			ApplyOutlineTracks(currentAnimation, 1f);
		}
		animationPlaying = false;
		currentAnimation = null;
		replacementStopped = true;
		ReleaseReplacementRendering();
	}

	private void ResetOutlineAnimation()
	{
		animatedOutlineIntensity = (animatedOutlineWidth = (animatedGlowIntensity = (animatedGlowRadius = null)));
		animatedOutlineColor = null;
	}

	private void ApplyOutlineTracks(MaterialAnimation animation, float time)
	{
		ResetOutlineAnimation();
		if (animation.tracks == null)
		{
			return;
		}
		foreach (MaterialTrack track in animation.tracks)
		{
			if (track != null && track.target == AnimationTrackTarget.Outline)
			{
				switch (track.propertyName)
				{
				case "outlineIntensity":
					animatedOutlineIntensity = Mathf.Clamp01(EvaluateCurve(track.curve, time, 1f));
					break;
				case "outlineColor":
					animatedOutlineColor = EvaluateColor(track, time);
					break;
				case "outlineWidth":
					animatedOutlineWidth = Mathf.Clamp(EvaluateCurve(track.curve, time, outlineWidth), 0f, 64f);
					break;
				case "glowIntensity":
					animatedGlowIntensity = Mathf.Max(0f, EvaluateCurve(track.curve, time, glowIntensity));
					break;
				case "glowRadius":
					animatedGlowRadius = Mathf.Clamp(EvaluateCurve(track.curve, time, glowRadius), 0f, 1024f);
					break;
				}
			}
		}
	}

	private MaterialAnimation FindAnimation(string animationName)
	{
		if (animations == null)
		{
			return null;
		}
		for (int i = 0; i < animations.Count; i++)
		{
			if (animations.get_Item(i) != null && animations.get_Item(i).animName == animationName)
			{
				return animations.get_Item(i);
			}
		}
		return null;
	}

	private void UpdateEffectBounds()
	{
		if (!boundsDirty && boundsFrame == Time.frameCount && Application.isPlaying && observedRendererPoolVersion == rendererPoolVersion)
		{
			return;
		}
		boundsDirty = false;
		boundsFrame = Time.frameCount;
		Transform transform = ((targetRoots != null && targetRoots.Length == 1 && (bool)targetRoots[0]) ? targetRoots[0] : base.transform);
		effectWorldToLocal = transform.worldToLocalMatrix;
		Renderer[] renderers = GetRenderers();
		bool flag = false;
		foreach (Renderer renderer in renderers)
		{
			if ((bool)renderer && renderer.enabled && renderer.gameObject.activeInHierarchy)
			{
				Bounds bounds = renderer.bounds;
				SkinnedMeshRenderer skinnedMeshRenderer = renderer as SkinnedMeshRenderer;
				MeshFilter meshFilter = ((renderer is MeshRenderer) ? renderer.GetComponent<MeshFilter>() : null);
				Bounds bounds2;
				if ((bool)skinnedMeshRenderer)
				{
					bounds2 = TransformBounds(effectWorldToLocal * renderer.localToWorldMatrix, skinnedMeshRenderer.localBounds);
				}
				else
				{
					bounds2 = ((!meshFilter || !meshFilter.sharedMesh) ? TransformBounds(effectWorldToLocal, bounds) : TransformBounds(effectWorldToLocal * renderer.localToWorldMatrix, meshFilter.sharedMesh.bounds));
				}
				if (!flag)
				{
					effectLocalBounds = bounds2;
					effectWorldBounds = bounds;
					flag = true;
				}
				else
				{
					effectLocalBounds.Encapsulate(bounds2);
					effectWorldBounds.Encapsulate(bounds);
				}
			}
		}
		if (!flag)
		{
			effectLocalBounds = new Bounds(Vector3.zero, Vector3.one);
			effectWorldBounds = TransformBounds(transform.localToWorldMatrix, effectLocalBounds);
		}
	}

	private static Bounds TransformBounds(Matrix4x4 matrix, Bounds bounds)
	{
		Vector3 extents = bounds.extents;
		Vector3 vector = matrix.MultiplyVector(new Vector3(extents.x, 0f, 0f));
		Vector3 vector2 = matrix.MultiplyVector(new Vector3(0f, extents.y, 0f));
		Vector3 vector3 = matrix.MultiplyVector(new Vector3(0f, 0f, extents.z));
		return new Bounds(size: new Vector3(Mathf.Abs(vector.x) + Mathf.Abs(vector2.x) + Mathf.Abs(vector3.x), Mathf.Abs(vector.y) + Mathf.Abs(vector2.y) + Mathf.Abs(vector3.y), Mathf.Abs(vector.z) + Mathf.Abs(vector2.z) + Mathf.Abs(vector3.z)) * 2f, center: matrix.MultiplyPoint3x4(bounds.center));
	}

	private static Vector3 SafeBoundsSize(Bounds bounds)
	{
		Vector3 size = bounds.size;
		return new Vector3(Mathf.Max(size.x, 1E-05f), Mathf.Max(size.y, 1E-05f), Mathf.Max(size.z, 1E-05f));
	}

	internal void ApplyInnerMaterialProperties(Material material, Camera camera = null)
	{
		if (!material)
		{
			return;
		}
		if (keywordOverrides != null)
		{
			for (int i = 0; i < keywordOverrides.Count; i++)
			{
				KeywordSetting keywordSetting = keywordOverrides.get_Item(i);
				if (keywordSetting != null && keywordSetting.shader == material.shader)
				{
					ApplyKeyword(material, keywordSetting.keyword, keywordSetting.enabled);
				}
			}
		}
		if (currentAnimation != null)
		{
			float normalizedTime = currentAnimation.GetNormalizedTime(currentAnimationTime, currentLoop, out var _);
			ApplyTracks(material, currentAnimation, normalizedTime);
			if (currentAnimation.keywordTracks != null)
			{
				for (int j = 0; j < currentAnimation.keywordTracks.Count; j++)
				{
					KeywordTrack keywordTrack = currentAnimation.keywordTracks.get_Item(j);
					if (keywordTrack != null && !(keywordTrack.shader != material.shader) && !string.IsNullOrEmpty(keywordTrack.keyword))
					{
						ApplyKeyword(material, keywordTrack.keyword, keywordTrack.Evaluate(normalizedTime, material.IsKeywordEnabled(keywordTrack.keyword)));
					}
				}
			}
		}
		if (material.HasProperty(EffectBoundsSpaceId) && material.GetFloat(EffectBoundsSpaceId) < 1.5f)
		{
			UpdateEffectBounds();
			bool flag = material.GetFloat(EffectBoundsSpaceId) > 0.5f;
			Bounds bounds = (flag ? effectWorldBounds : effectLocalBounds);
			Vector3 vector = SafeBoundsSize(bounds);
			Matrix4x4 matrix4x = Matrix4x4.Scale(new Vector3(1f / vector.x, 1f / vector.y, 1f / vector.z)) * Matrix4x4.Translate(-bounds.min);
			material.SetMatrix(EffectWorldToBoundsId, flag ? matrix4x : (matrix4x * effectWorldToLocal));
			if (material.HasProperty(EffectBoundsSizeId))
			{
				material.SetVector(EffectBoundsSizeId, vector);
			}
		}
		else if ((bool)camera && material.HasProperty(EffectScreenBoundsId))
		{
			UpdateEffectBounds();
			material.SetVector(EffectScreenBoundsId, GetScreenBounds(camera, effectWorldBounds));
		}
	}

	private static Vector4 GetScreenBounds(Camera camera, Bounds bounds)
	{
		Vector3 center = bounds.center;
		Vector3 extents = bounds.extents;
		float num = float.PositiveInfinity;
		float num2 = float.PositiveInfinity;
		float num3 = float.NegativeInfinity;
		float num4 = float.NegativeInfinity;
		for (int i = -1; i <= 1; i += 2)
		{
			for (int j = -1; j <= 1; j += 2)
			{
				for (int k = -1; k <= 1; k += 2)
				{
					Vector3 vector = camera.WorldToViewportPoint(center + Vector3.Scale(extents, new Vector3(i, j, k)));
					if (!(vector.z <= 0f) && !float.IsNaN(vector.x) && !float.IsNaN(vector.y) && !float.IsInfinity(vector.x) && !float.IsInfinity(vector.y))
					{
						num = Mathf.Min(num, vector.x);
						num2 = Mathf.Min(num2, vector.y);
						num3 = Mathf.Max(num3, vector.x);
						num4 = Mathf.Max(num4, vector.y);
					}
				}
			}
		}
		if (float.IsInfinity(num) || float.IsInfinity(num2) || num3 - num < 1E-05f || num4 - num2 < 1E-05f)
		{
			return new Vector4(0f, 0f, 1f, 1f);
		}
		return new Vector4(num, num2, num3, num4);
	}

	private static void ApplyKeyword(Material material, string keyword, bool enabled)
	{
		if (!string.IsNullOrEmpty(keyword) && material.IsKeywordEnabled(keyword) != enabled)
		{
			if (enabled)
			{
				material.EnableKeyword(keyword);
			}
			else
			{
				material.DisableKeyword(keyword);
			}
		}
	}

	internal static void ClearTemplatePropertyCache()
	{
		TemplateProperties.Clear();
	}

	private static void ApplyAdditionalProperties(Material material, Material source, Material original)
	{
		if (!TemplateProperties.TryGetValue(source.shader, out var value))
		{
			Shader shader = source.shader;
			value = new TemplateProperty[shader.GetPropertyCount()];
			for (int i = 0; i < value.Length; i++)
			{
				value[i] = new TemplateProperty
				{
					id = Shader.PropertyToID(shader.GetPropertyName(i)),
					type = shader.GetPropertyType(i)
				};
			}
			TemplateProperties.Add(shader, value);
		}
		TemplateProperty[] array = value;
		for (int j = 0; j < array.Length; j++)
		{
			TemplateProperty templateProperty = array[j];
			if (!original.HasProperty(templateProperty.id))
			{
				switch (templateProperty.type)
				{
				case ShaderPropertyType.Float:
				case ShaderPropertyType.Range:
					material.SetFloat(templateProperty.id, source.GetFloat(templateProperty.id));
					break;
				case ShaderPropertyType.Color:
					material.SetColor(templateProperty.id, source.GetColor(templateProperty.id));
					break;
				case ShaderPropertyType.Vector:
					material.SetVector(templateProperty.id, source.GetVector(templateProperty.id));
					break;
				case ShaderPropertyType.Texture:
					material.SetTexture(templateProperty.id, source.GetTexture(templateProperty.id));
					material.SetTextureScale(templateProperty.id, source.GetTextureScale(templateProperty.id));
					material.SetTextureOffset(templateProperty.id, source.GetTextureOffset(templateProperty.id));
					break;
				}
			}
		}
	}

	private void ApplyTracks(Material material, MaterialAnimation animation, float time)
	{
		if (animation.tracks == null)
		{
			return;
		}
		for (int i = 0; i < animation.tracks.Count; i++)
		{
			MaterialTrack materialTrack = animation.tracks.get_Item(i);
			if (materialTrack != null && materialTrack.target == AnimationTrackTarget.InnerMaterial && !string.IsNullOrEmpty(materialTrack.propertyName) && material.HasProperty(materialTrack.propertyName))
			{
				switch (materialTrack.type)
				{
				case MaterialTrackType.Float:
					material.SetFloat(materialTrack.propertyName, EvaluateCurve(materialTrack.curve, time, 0f));
					break;
				case MaterialTrackType.Color:
					material.SetColor(materialTrack.propertyName, EvaluateColor(materialTrack, time));
					break;
				case MaterialTrackType.Vector:
					material.SetVector(materialTrack.propertyName, new Vector4(EvaluateCurve(materialTrack.x, time, 0f), EvaluateCurve(materialTrack.y, time, 0f), EvaluateCurve(materialTrack.z, time, 0f), EvaluateCurve(materialTrack.w, time, 0f)));
					break;
				case MaterialTrackType.TextureTransform:
					material.SetTextureScale(materialTrack.propertyName, new Vector2(EvaluateCurve(materialTrack.x, time, 1f), EvaluateCurve(materialTrack.y, time, 1f)));
					material.SetTextureOffset(materialTrack.propertyName, new Vector2(EvaluateCurve(materialTrack.z, time, 0f), EvaluateCurve(materialTrack.w, time, 0f)));
					break;
				}
			}
		}
	}

	private static float EvaluateCurve(AnimationCurve curve, float time, float fallback)
	{
		return curve?.Evaluate(time) ?? fallback;
	}

	private static Color EvaluateColor(MaterialTrack track, float time)
	{
		if (track.useColorGradient && track.colorGradient != null && track.colorGradient.colorKeys != null && track.colorGradient.colorKeys.Length != 0)
		{
			return track.colorGradient.Evaluate(time);
		}
		return new Color(EvaluateCurve(track.r, time, 1f), EvaluateCurve(track.g, time, 1f), EvaluateCurve(track.b, time, 1f), EvaluateCurve(track.a, time, 1f));
	}

	public void SetTargetRoots(Transform[] roots, bool updateChildren = false)
	{
		bool flag = SameRoots(roots);
		if (flag && !updateChildren && addedRenderers.Count == 0 && excludedRenderers.Count == 0)
		{
			return;
		}
		if (updateChildren && roots != null)
		{
			for (int i = 0; i < roots.Length; i++)
			{
				InvalidateRoot(roots[i]);
			}
		}
		addedRenderers.Clear();
		excludedRenderers.Clear();
		if (!flag)
		{
			targetRoots = ((roots == null) ? Array.Empty<Transform>() : ((Transform[])roots.Clone()));
		}
		TargetsChanged();
	}

	private bool SameRoots(Transform[] roots)
	{
		int num = roots?.Length ?? 0;
		if (targetRoots == null || targetRoots.Length != num)
		{
			return false;
		}
		for (int i = 0; i < num; i++)
		{
			if (targetRoots[i] != roots[i])
			{
				return false;
			}
		}
		return true;
	}

	public bool AddTargetRoot(Transform root, bool updateChildren = false)
	{
		if (!root)
		{
			return false;
		}
		if (updateChildren)
		{
			InvalidateRoot(root);
		}
		Transform[] array = targetRoots ?? Array.Empty<Transform>();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == root)
			{
				if (updateChildren)
				{
					TargetsChanged();
				}
				return false;
			}
		}
		Transform[] array2 = new Transform[array.Length + 1];
		array.CopyTo(array2, 0);
		array2[array2.Length - 1] = root;
		targetRoots = array2;
		TargetsChanged();
		return true;
	}

	public bool RemoveTargetRoot(Transform root)
	{
		if ((object)root == null || targetRoots == null)
		{
			return false;
		}
		int num = Array.IndexOf(targetRoots, root);
		if (num < 0)
		{
			return false;
		}
		Transform[] destinationArray = new Transform[targetRoots.Length - 1];
		if (num > 0)
		{
			Array.Copy(targetRoots, 0, destinationArray, 0, num);
		}
		if (num + 1 < targetRoots.Length)
		{
			Array.Copy(targetRoots, num + 1, destinationArray, num, targetRoots.Length - num - 1);
		}
		targetRoots = destinationArray;
		TargetsChanged();
		return true;
	}

	public bool AddRenderer(Renderer target)
	{
		if (!IsSupportedRenderer(target))
		{
			return false;
		}
		if (ContainsRenderer(target))
		{
			return false;
		}
		if (excludedRenderers.Remove(target))
		{
			cachedRenderers = null;
			if (ContainsRenderer(target))
			{
				TargetsChanged();
				return true;
			}
		}
		addedRenderers.Add(target);
		TargetsChanged();
		return true;
	}

	public bool RemoveRenderer(Renderer target)
	{
		if ((object)target == null)
		{
			return false;
		}
		bool flag = (bool)target && ContainsRenderer(target);
		bool flag2 = addedRenderers.Remove(target);
		if ((bool)target & flag)
		{
			excludedRenderers.Add(target);
		}
		if (!flag && !flag2)
		{
			return false;
		}
		TargetsChanged();
		return true;
	}

	public void ClearTargets()
	{
		SetTargetRoots(null);
	}

	private Renderer[] BuildRendererCache()
	{
		rendererBuffer.Clear();
		rendererSet.Clear();
		int num = ((targetRoots != null) ? targetRoots.Length : 0);
		if (num == 1 && addedRenderers.Count == 0 && excludedRenderers.Count == 0)
		{
			cachedRenderers = GetRootRenderers(targetRoots[0]);
			for (int i = 0; i < cachedRenderers.Length; i++)
			{
				if ((bool)cachedRenderers[i])
				{
					rendererSet.Add(cachedRenderers[i]);
				}
			}
			observedRendererPoolVersion = rendererPoolVersion;
			return cachedRenderers;
		}
		for (int j = 0; j < num; j++)
		{
			CollectRenderers(targetRoots[j]);
		}
		foreach (Renderer addedRenderer in addedRenderers)
		{
			CollectRenderer(addedRenderer);
		}
		if (rendererCacheStorage == null || rendererCacheStorage.Length != rendererBuffer.Count)
		{
			rendererCacheStorage = new Renderer[rendererBuffer.Count];
		}
		rendererBuffer.CopyTo(rendererCacheStorage);
		cachedRenderers = rendererCacheStorage;
		observedRendererPoolVersion = rendererPoolVersion;
		return cachedRenderers;
	}

	private void CollectRenderers(Transform root)
	{
		Renderer[] rootRenderers = GetRootRenderers(root);
		for (int i = 0; i < rootRenderers.Length; i++)
		{
			CollectRenderer(rootRenderers[i]);
		}
	}

	private Renderer[] GetRootRenderers(Transform root)
	{
		if (!root)
		{
			return Array.Empty<Renderer>();
		}
		if (!RendererPool.TryGetValue(root, out var value))
		{
			if (RendererPool.Count >= 64)
			{
				Transform transform = null;
				long num = long.MaxValue;
				foreach (KeyValuePair<Transform, RootRendererCache> item in RendererPool)
				{
					if (!item.Key)
					{
						transform = item.Key;
						break;
					}
					if (item.Value.lastUsed < num)
					{
						transform = item.Key;
						num = item.Value.lastUsed;
					}
				}
				if ((object)transform != null)
				{
					RendererPool.Remove(transform);
				}
			}
			value = new RootRendererCache();
			RendererPool.Add(root, value);
		}
		value.lastUsed = ++rendererPoolUse;
		Renderer[] array = (includeChildren ? value.recursive : value.direct);
		if (array != null)
		{
			return array;
		}
		rendererCollectBuffer.Clear();
		if (includeChildren)
		{
			root.GetComponentsInChildren(includeInactive: true, rendererCollectBuffer);
		}
		else
		{
			root.GetComponents(rendererCollectBuffer);
		}
		for (int num2 = rendererCollectBuffer.Count - 1; num2 >= 0; num2--)
		{
			if (!(rendererCollectBuffer.get_Item(num2) is MeshRenderer) && !(rendererCollectBuffer.get_Item(num2) is SkinnedMeshRenderer) && !(rendererCollectBuffer.get_Item(num2) is ParticleSystemRenderer))
			{
				rendererCollectBuffer.RemoveAt(num2);
			}
		}
		array = rendererCollectBuffer.ToArray();
		if (includeChildren)
		{
			value.recursive = array;
		}
		else
		{
			value.direct = array;
		}
		return array;
	}

	private static bool IsSupportedRenderer(Renderer renderer)
	{
		if ((bool)renderer)
		{
			if (!(renderer is MeshRenderer) && !(renderer is SkinnedMeshRenderer))
			{
				return renderer is ParticleSystemRenderer;
			}
			return true;
		}
		return false;
	}

	private void CollectRenderer(Renderer renderer)
	{
		if (IsSupportedRenderer(renderer) && !excludedRenderers.Contains(renderer) && rendererSet.Add(renderer))
		{
			rendererBuffer.Add(renderer);
		}
	}

	internal Renderer[] GetRenderers()
	{
		if (cachedRenderers == null || observedRendererPoolVersion != rendererPoolVersion)
		{
			cachedRenderers = BuildRendererCache();
		}
		return cachedRenderers;
	}

	internal bool ContainsRenderer(Renderer target)
	{
		GetRenderers();
		if ((bool)target)
		{
			return rendererSet.Contains(target);
		}
		return false;
	}

	internal bool Owns(Renderer target)
	{
		ScreenSpaceOutline componentInParent = target.GetComponentInParent<ScreenSpaceOutline>();
		if ((bool)componentInParent && componentInParent.isActiveAndEnabled && !(componentInParent == this))
		{
			return !componentInParent.ContainsRenderer(target);
		}
		return true;
	}
}
