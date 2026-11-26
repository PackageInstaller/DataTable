using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Gameplay.World.MonoUpdateHostManager;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class StackEffectTextComponent : MonoManualUpdate
{
	[Serializable]
	public struct StackEffect
	{
		public string goPath;

		public string mobileGoPath;

		public EDamageElementalType type;

		public string startAnimation;

		public float duration;
	}

	public struct StackEffectAsset
	{
		public UnityEngine.Object assetObj;

		public AssetOperation assetHandle;

		public EDamageElementalType type;

		public string startAnimation;

		public float duration;
	}

	public struct StackEffectInstantiateObj
	{
		public RectTransform trans;

		public EDamageElementalType type;

		public string startAnimation;

		public float duration;

		public Material material;

		public SingleEffectNumberInfoComponent numberInfo;

		public SingleEffectNumberInfoComponent criticalNumberInfo;

		public float freeTime;

		public StackLiteInstance liteInstance;

		public StackLitePrototype liteOwner;

		public int liteMode;

		public int litePlatform;
	}

	public class StackEffectObject : IClass
	{
		public struct StackEffectInfo
		{
			public EntityHandle aliveEntity;

			public EDamageElementalType damageElementalType;

			public Func<EDamageElementalType, StackEffectInstantiateObj> getEffect;

			public Action<EDamageElementalType, StackEffectInstantiateObj> recycleEffect;

			public RectTransform effectParent;

			public Vector2 offset;

			public int damage;

			public bool isCritical;

			public Vector3 fallbackPosition;
		}

		public StackEffectInfo stackEffectInfo;

		private StackEffectInstantiateObj m_effect;

		private const string s_stackt_text_point = "HitPoint";

		private Vector2 m_offset;

		private Vector3 m_bindPosition;

		private Vector3 m_hide_pos = new Vector3(10000f, 10000f, 0f);

		public uint objIndex { get; set; }

		public int version { get; set; }

		public float curDuration { get; private set; }

		public bool free => curDuration >= m_effect.duration;

		public void Play(StackEffectInfo info)
		{
			curDuration = 0f;
			stackEffectInfo = info;
			m_offset = info.offset;
			m_effect = stackEffectInfo.getEffect(info.damageElementalType);
			m_effect.trans.SetParent(info.effectParent);
			m_effect.trans.gameObject.SetActive(value: true);
			UpdateDamageText(info.damage, info.isCritical);
			m_effect.trans.GetComponent<Animation>().Play(m_effect.startAnimation);
			AliveEntity entity = info.aliveEntity.GetEntity<AliveEntity>();
			if (entity?.model != null)
			{
				Transform transform = entity.model.GetTransform("HitPoint");
				if (transform == null)
				{
					transform = info.aliveEntity.entity.transform.gameObject.transform;
				}
				m_bindPosition = transform.position;
			}
			else
			{
				m_bindPosition = info.fallbackPosition;
			}
			Update(0f);
		}

		private void UpdateDamageText(int damage, bool isCritical)
		{
			List<int> list = new List<int>();
			while (damage != 0)
			{
				list.Add(damage % 10);
				damage /= 10;
			}
			SingleEffectNumberInfoComponent singleEffectNumberInfoComponent = (isCritical ? m_effect.criticalNumberInfo : m_effect.numberInfo);
			m_effect.criticalNumberInfo.gameObject.SetActive(isCritical);
			m_effect.numberInfo.gameObject.SetActive(!isCritical);
			float num = 0f;
			for (int i = 0; i < 7; i++)
			{
				LImage lImage = singleEffectNumberInfoComponent.numberList[i];
				LImage lImage2 = singleEffectNumberInfoComponent.numberOutlineList[i];
				RectTransform rectTransform = singleEffectNumberInfoComponent.goList[i];
				if (i < list.Count)
				{
					rectTransform.gameObject.SetActive(value: true);
					lImage.LoadSprite(m_numberSprite.get_Item(list.get_Item(i)), isAtlas: true, ELImageLoadType.ForceSync);
					lImage.SetNativeSize();
					if (i >= 1)
					{
						num = GetWidth(list.get_Item(i) + 15, list.get_Item(i - 1) + 15);
					}
					rectTransform.sizeDelta = new Vector2(num + lImage.rectTransform.rect.width - 57f, rectTransform.sizeDelta.y);
					lImage2.LoadSprite(m_numberOutlineSprite.get_Item(list.get_Item(i)));
				}
				else
				{
					rectTransform.gameObject.SetActive(value: false);
				}
			}
		}

		private int GetWidth(int start, int end)
		{
			List<SpacingCompensation> spacingCompensations = DamageTextManager.spacingCompensations;
			for (int i = 0; i < spacingCompensations.Count; i++)
			{
				SpacingCompensation spacingCompensation = spacingCompensations.get_Item(i);
				if (spacingCompensation.startCharacterIndex == start && spacingCompensation.endCharacterIndex == end)
				{
					return spacingCompensation.uvWidth;
				}
			}
			return 0;
		}

		public void Update(float deltaTime)
		{
			Vector3 vector = CameraManager.mainCamera.WorldToViewportPoint(m_bindPosition);
			if (vector.x > 0f && vector.x < 1f && vector.y > 0f && vector.y < 1f && vector.z > 0f)
			{
				Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(CameraManager.mainCamera, m_bindPosition);
				if (RectTransformUtility.ScreenPointToLocalPointInRectangle(stackEffectInfo.effectParent, screenPoint, CameraManager.uiCamera, out var localPoint))
				{
					m_effect.trans.anchoredPosition = localPoint + m_offset;
				}
				else
				{
					m_effect.trans.anchoredPosition = m_hide_pos;
				}
			}
			else
			{
				m_effect.trans.anchoredPosition = m_hide_pos;
			}
			curDuration += deltaTime;
		}

		public void OnReset()
		{
			stackEffectInfo.recycleEffect?.Invoke(stackEffectInfo.damageElementalType, m_effect);
			stackEffectInfo.aliveEntity = null;
			stackEffectInfo.getEffect = null;
			stackEffectInfo.recycleEffect = null;
			stackEffectInfo.effectParent = null;
		}
	}

	public class StackOptimizedEffectObject : IClass
	{
		public struct StackEffectInfo
		{
			public EntityHandle aliveEntity;

			public EDamageElementalType damageElementalType;

			public Func<EDamageElementalType, StackEffectInstantiateObj> getEffect;

			public Action<EDamageElementalType, StackEffectInstantiateObj> recycleEffect;

			public RectTransform effectParent;

			public Vector2 offset;

			public int damage;

			public bool isCritical;

			public Vector3 fallbackPosition;
		}

		public StackEffectInfo stackEffectInfo;

		private StackEffectInstantiateObj m_effect;

		private const string s_stackt_text_point = "HitPoint";

		private Vector2 m_offset;

		private Vector3 m_bindPosition;

		private Vector3 m_hide_pos = new Vector3(10000f, 10000f, 0f);

		public uint objIndex { get; set; }

		public int version { get; set; }

		public float curDuration { get; private set; }

		public bool IsLite => m_effect.liteInstance != null;

		public bool IsMergedLite
		{
			get
			{
				if (m_effect.liteInstance != null)
				{
					return m_effect.liteInstance.UsesMergedGraphics;
				}
				return false;
			}
		}

		public bool free => curDuration >= m_effect.duration;

		public void Play(StackEffectInfo info)
		{
			curDuration = 0f;
			stackEffectInfo = info;
			m_offset = info.offset;
			m_effect = stackEffectInfo.getEffect(info.damageElementalType);
			m_effect.trans.SetParent(info.effectParent, m_effect.liteInstance == null);
			m_effect.liteInstance?.BeginPlayback();
			m_effect.trans.gameObject.SetActive(value: true);
			UpdateDamageText(info.damage, info.isCritical);
			m_effect.trans.GetComponent<Animation>().Play(m_effect.startAnimation);
			AliveEntity entity = info.aliveEntity.GetEntity<AliveEntity>();
			if (entity?.model != null)
			{
				Transform transform = entity.model.GetTransform("HitPoint");
				if (transform == null)
				{
					transform = info.aliveEntity.entity.transform.gameObject.transform;
				}
				m_bindPosition = transform.position;
			}
			else
			{
				m_bindPosition = info.fallbackPosition;
			}
			Update(0f);
		}

		private void UpdateDamageText(int damage, bool isCritical)
		{
			if (m_effect.liteInstance != null)
			{
				m_effect.liteInstance.UpdateDamage(damage, isCritical);
				return;
			}
			List<int> list = new List<int>();
			while (damage != 0)
			{
				list.Add(damage % 10);
				damage /= 10;
			}
			SingleEffectNumberInfoComponent singleEffectNumberInfoComponent = (isCritical ? m_effect.criticalNumberInfo : m_effect.numberInfo);
			m_effect.criticalNumberInfo.gameObject.SetActive(isCritical);
			m_effect.numberInfo.gameObject.SetActive(!isCritical);
			float num = 0f;
			for (int i = 0; i < 7; i++)
			{
				LImage lImage = singleEffectNumberInfoComponent.numberList[i];
				LImage lImage2 = singleEffectNumberInfoComponent.numberOutlineList[i];
				RectTransform rectTransform = singleEffectNumberInfoComponent.goList[i];
				if (i < list.Count)
				{
					rectTransform.gameObject.SetActive(value: true);
					lImage.LoadSprite(m_numberSprite.get_Item(list.get_Item(i)), isAtlas: true, ELImageLoadType.ForceSync);
					lImage.SetNativeSize();
					if (i >= 1)
					{
						num = GetWidth(list.get_Item(i) + 15, list.get_Item(i - 1) + 15);
					}
					rectTransform.sizeDelta = new Vector2(num + lImage.rectTransform.rect.width - 57f, rectTransform.sizeDelta.y);
					lImage2.LoadSprite(m_numberOutlineSprite.get_Item(list.get_Item(i)));
				}
				else
				{
					rectTransform.gameObject.SetActive(value: false);
				}
			}
			singleEffectNumberInfoComponent.ApplyBakedLayout();
		}

		private int GetWidth(int start, int end)
		{
			List<SpacingCompensation> spacingCompensations = DamageTextManager.spacingCompensations;
			for (int i = 0; i < spacingCompensations.Count; i++)
			{
				SpacingCompensation spacingCompensation = spacingCompensations.get_Item(i);
				if (spacingCompensation.startCharacterIndex == start && spacingCompensation.endCharacterIndex == end)
				{
					return spacingCompensation.uvWidth;
				}
			}
			return 0;
		}

		public void Update(float deltaTime)
		{
			Vector3 vector = CameraManager.mainCamera.WorldToViewportPoint(m_bindPosition);
			if (vector.x > 0f && vector.x < 1f && vector.y > 0f && vector.y < 1f && vector.z > 0f)
			{
				Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(CameraManager.mainCamera, m_bindPosition);
				if (RectTransformUtility.ScreenPointToLocalPointInRectangle(stackEffectInfo.effectParent, screenPoint, CameraManager.uiCamera, out var localPoint))
				{
					m_effect.trans.anchoredPosition = localPoint + m_offset;
				}
				else
				{
					m_effect.trans.anchoredPosition = m_hide_pos;
				}
			}
			else
			{
				m_effect.trans.anchoredPosition = m_hide_pos;
			}
			m_effect.liteInstance?.RefreshGraphics();
			curDuration += deltaTime;
		}

		public void OnReset()
		{
			stackEffectInfo.recycleEffect?.Invoke(stackEffectInfo.damageElementalType, m_effect);
			stackEffectInfo.aliveEntity = null;
			stackEffectInfo.getEffect = null;
			stackEffectInfo.recycleEffect = null;
			stackEffectInfo.effectParent = null;
		}
	}

	private static readonly int m_emissiveTex = Shader.PropertyToID("_EmissiveTex");

	private static readonly Dictionary<int, string> m_numberSprite = new Dictionary<int, string>
	{
		{ 0, "UI/page/BattleOverdrive/tex_word_skillsbattlel_15" },
		{ 1, "UI/page/BattleOverdrive/tex_word_skillsbattlel_16" },
		{ 2, "UI/page/BattleOverdrive/tex_word_skillsbattlel_17" },
		{ 3, "UI/page/BattleOverdrive/tex_word_skillsbattlel_18" },
		{ 4, "UI/page/BattleOverdrive/tex_word_skillsbattlel_19" },
		{ 5, "UI/page/BattleOverdrive/tex_word_skillsbattlel_20" },
		{ 6, "UI/page/BattleOverdrive/tex_word_skillsbattlel_21" },
		{ 7, "UI/page/BattleOverdrive/tex_word_skillsbattlel_22" },
		{ 8, "UI/page/BattleOverdrive/tex_word_skillsbattlel_23" },
		{ 9, "UI/page/BattleOverdrive/tex_word_skillsbattlel_24" }
	};

	private static readonly Dictionary<int, string> m_numberOutlineSprite = new Dictionary<int, string>
	{
		{ 0, "UI/page/BattleOverdrive/tex_word_skillsbattlel_215" },
		{ 1, "UI/page/BattleOverdrive/tex_word_skillsbattlel_216" },
		{ 2, "UI/page/BattleOverdrive/tex_word_skillsbattlel_217" },
		{ 3, "UI/page/BattleOverdrive/tex_word_skillsbattlel_218" },
		{ 4, "UI/page/BattleOverdrive/tex_word_skillsbattlel_219" },
		{ 5, "UI/page/BattleOverdrive/tex_word_skillsbattlel_220" },
		{ 6, "UI/page/BattleOverdrive/tex_word_skillsbattlel_221" },
		{ 7, "UI/page/BattleOverdrive/tex_word_skillsbattlel_222" },
		{ 8, "UI/page/BattleOverdrive/tex_word_skillsbattlel_223" },
		{ 9, "UI/page/BattleOverdrive/tex_word_skillsbattlel_224" }
	};

	public StackEffect[] stackEffects;

	public RectTransform root;

	public RectTransform poolRoot;

	private Dictionary<int, StackEffectAsset> m_effectAssets;

	private Dictionary<int, Queue<StackEffectInstantiateObj>> m_stackPool;

	private List<StackEffectObject> m_stackEffectPlaying;

	private Dictionary<int, float> m_aliveEntityTextCd;

	private float m_reverberationConsumeTextCd;

	public Material defaultMat;

	private readonly LiteTimer _manualUpdateTimer = new LiteTimer();

	private Dictionary<EntityHandle, int[]> m_stackElementDamageList;

	private Dictionary<EntityHandle, int> m_stackElementCriticalMask;

	private Dictionary<EntityHandle, Vector3> m_stackEntityPositionCache;

	public float m_time;

	private System.Random m_random;

	private DamageTextDistributionInfo m_distributionInfo;

	private int m_xIndex;

	private int m_yIndey;

	private int m_xDir = 1;

	private int m_yDir = 1;

	private int m_xIndexMax;

	private int m_yIndexMax;

	private Vector3 m_offset = Vector3.zero;

	private static readonly HashSet<StackEffectTextComponent> s_instances = new HashSet<StackEffectTextComponent>();

	private static int s_requestedPlatform;

	private int m_appliedLiteMode;

	private int m_appliedLitePlatform;

	private bool m_inFight;

	private StackLitePrototype m_litePrototype;

	private List<StackOptimizedEffectObject> m_optimizedPlaying;

	public override string ClassName => "StackEffectTextComponent";

	public override bool IsUpdateOnce => false;

	public override int UpdateInterval { get; set; } = 1;

	private bool UseOptimizedPath => m_appliedLiteMode == 2;

	public static bool OptimizationEnabled { get; private set; } = true;

	public static int RequestedLiteMode
	{
		get
		{
			if (!OptimizationEnabled)
			{
				return 0;
			}
			return 2;
		}
	}

	private static int RequestedPlatform
	{
		get
		{
			if (s_requestedPlatform != 0)
			{
				return s_requestedPlatform;
			}
			if (!AppConfigManager.IsMobilePlatform)
			{
				return 1;
			}
			return 2;
		}
	}

	public static int LiteMode => ActiveTarget()?.m_appliedLiteMode ?? RequestedLiteMode;

	public static int LitePlatform => ActiveTarget()?.m_appliedLitePlatform ?? RequestedPlatform;

	private bool HasOptimizedPlaying
	{
		get
		{
			if (m_optimizedPlaying != null)
			{
				return m_optimizedPlaying.Count > 0;
			}
			return false;
		}
	}

	protected override void OnEnable()
	{
		_manualUpdateTimer.OnReset();
		EnsureNativeFallbackDriver();
		base.OnEnable();
	}

	protected override void OnDisable()
	{
		base.OnDisable();
	}

	private void Awake()
	{
		m_effectAssets = new Dictionary<int, StackEffectAsset>();
		m_stackPool = new Dictionary<int, Queue<StackEffectInstantiateObj>>();
		m_stackEffectPlaying = new List<StackEffectObject>();
		m_aliveEntityTextCd = new Dictionary<int, float>();
		m_stackElementDamageList = new Dictionary<EntityHandle, int[]>();
		m_stackElementCriticalMask = new Dictionary<EntityHandle, int>();
		m_stackEntityPositionCache = new Dictionary<EntityHandle, Vector3>();
		m_reverberationConsumeTextCd = BattleConfigManager.Data.reverberationConsumeTextCd;
		m_random = new System.Random((int)Time.realtimeSinceStartup);
		m_distributionInfo = DamageTextManager.GetBakeConfig(61).damageTextDistributionInfo;
		m_xIndexMax = Mathf.Abs((int)(m_distributionInfo.widthRange / 2f / m_distributionInfo.offsetX));
		m_yIndexMax = Mathf.Abs((int)(m_distributionInfo.heightRange / 2f / m_distributionInfo.offsetY));
		InitializeOptimization();
		DamageTextManager.stackEventHandler?.Add(OnStackElement);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EPlayerFightStateChangeEvent, OnPlayerFightStateChange);
		new Vector2(0f, 0f);
		if (ResStrategyMgr.PreloadUI.IsPreloadStackEffect && !UseOptimizedPath)
		{
			for (int i = 1; i < 10; i++)
			{
				PreLoadEffect((EDamageElementalType)i, ResStrategyMgr.PreloadUI.StackEffectPreload);
			}
		}
	}

	private void EnsureNativeFallbackDriver()
	{
		ManualUpdateNativeFallbackDriver.EnsureDriver<StackEffectTextComponent, StackEffectTextComponentFallbackDriver>(this);
	}

	internal void MonoUpdate()
	{
		if (!Application.isPlaying || !Macro._OPEN_MANUALUPDATE)
		{
			ExecuteUpdateTick(Time.deltaTime);
		}
	}

	public override void ManualUpdate()
	{
		_manualUpdateTimer.Update(TimeManager.globalTimeAsDouble);
		ExecuteUpdateTick(_manualUpdateTimer.deltaTime);
	}

	private void ExecuteUpdateTick(float deltaTime)
	{
		if (UseOptimizedPath)
		{
			ExecuteOptimizedUpdateTick(deltaTime);
			return;
		}
		for (int num = m_stackEffectPlaying.Count - 1; num >= 0; num--)
		{
			StackEffectObject stackEffectObject = m_stackEffectPlaying.get_Item(num);
			if (stackEffectObject.free)
			{
				m_stackEffectPlaying.RemoveAt(num);
				ClassManager.Free(stackEffectObject);
			}
			else
			{
				stackEffectObject.Update(deltaTime);
			}
		}
		foreach (KeyValuePair<EntityHandle, int[]> stackElementDamage in m_stackElementDamageList)
		{
			EntityHandle key = stackElementDamage.Key;
			int[] value = stackElementDamage.Value;
			m_stackEntityPositionCache.TryGetValue(key, out var value2);
			m_stackElementCriticalMask.TryGetValue(key, out var value3);
			for (int i = 0; i < 9; i++)
			{
				if (value[i] > 0)
				{
					StackEffectObject.StackEffectInfo info = new StackEffectObject.StackEffectInfo
					{
						aliveEntity = key,
						damageElementalType = (EDamageElementalType)(i + 1),
						getEffect = OnGetEffect,
						recycleEffect = OnRecycleEffect,
						effectParent = root,
						offset = GetRootPosOffset(),
						damage = value[i],
						isCritical = ((value3 & (1 << i)) != 0),
						fallbackPosition = value2
					};
					StackEffectObject stackEffectObject2 = ClassManager.Get<StackEffectObject>();
					stackEffectObject2.Play(info);
					m_stackEffectPlaying.Add(stackEffectObject2);
				}
			}
		}
		foreach (Queue<StackEffectInstantiateObj> value4 in m_stackPool.Values)
		{
			while (value4.Count > ResStrategyMgr.PreloadUI.StackEffectPreload)
			{
				StackEffectInstantiateObj stackEffectInstantiateObj = value4.Peek();
				if (!(Time.time - stackEffectInstantiateObj.freeTime > (float)ResStrategyMgr.PreloadUI.DamageTextClearTime))
				{
					break;
				}
				value4.Dequeue();
				UnityEngine.Object.Destroy(stackEffectInstantiateObj.trans.gameObject);
			}
		}
		m_stackElementDamageList.Clear();
		m_stackElementCriticalMask.Clear();
		m_stackEntityPositionCache.Clear();
		ClearDirty();
	}

	private int GetPlayingCount(EDamageElementalType type)
	{
		int num = 0;
		for (int i = 0; i < m_stackEffectPlaying.Count; i++)
		{
			if (m_stackEffectPlaying.get_Item(i).stackEffectInfo.damageElementalType == type)
			{
				num++;
			}
		}
		return num;
	}

	private void OnStackElement(EntityHandle arg1, int elementId, int damage, bool isCritical)
	{
		if (elementId == 0 || !UIManager.s_damage_text_show || !DamageTextManager.enableDamageText || DamageTextManager.gmBlockDamageText)
		{
			return;
		}
		if (m_stackElementDamageList.TryGetValue(arg1, out var value))
		{
			value[elementId - 1] += damage;
		}
		else
		{
			int[] array = new int[9];
			array[elementId - 1] += damage;
			m_stackElementDamageList.Add(arg1, array);
		}
		if (isCritical)
		{
			if (m_stackElementCriticalMask.TryGetValue(arg1, out var value2))
			{
				m_stackElementCriticalMask.set_Item(arg1, value2 | (1 << elementId - 1));
			}
			else
			{
				m_stackElementCriticalMask.set_Item(arg1, 1 << elementId - 1);
			}
		}
		if (!m_stackEntityPositionCache.ContainsKey(arg1))
		{
			Transform transform = arg1.GetEntity<AliveEntity>()?.model?.GetTransform("HitPoint");
			if (transform == null && arg1.entity != null)
			{
				transform = arg1.entity.transform.gameObject.transform;
			}
			if (transform != null)
			{
				m_stackEntityPositionCache.set_Item(arg1, transform.position);
			}
		}
		MarkDirty();
	}

	private Vector3 GetRootPosOffset()
	{
		bool flag = Time.realtimeSinceStartup - m_time >= m_distributionInfo.revertTime;
		if (m_offset.Equals(Vector3.zero) | flag)
		{
			m_time = Time.realtimeSinceStartup;
			int num = m_random.Next(-(int)m_distributionInfo.widthRange / 2, (int)m_distributionInfo.widthRange / 2);
			int num2 = m_random.Next(-(int)m_distributionInfo.heightRange / 2, (int)m_distributionInfo.heightRange / 2);
			m_xIndex = (int)((float)num / m_distributionInfo.offsetX);
			m_yIndey = (int)((float)num2 / m_distributionInfo.offsetY);
			UpdateDir();
		}
		else
		{
			UpdateDir();
			m_xIndex += m_xDir;
			m_yIndey += m_yDir;
		}
		m_offset.x = m_distributionInfo.offsetX * (float)m_xIndex + m_distributionInfo.centerOffsetX;
		m_offset.y = m_distributionInfo.offsetY * (float)m_yIndey + m_distributionInfo.centerOffsetY;
		return m_offset;
	}

	private void UpdateDir()
	{
		if (m_xIndex >= 0 && m_xIndex + 1 > m_xIndexMax)
		{
			m_xIndex = -m_xIndexMax;
			m_xDir = 1;
		}
		if (m_xIndex < 0 && m_xIndex - 1 < -m_xIndexMax)
		{
			m_xIndex = m_xIndexMax;
			m_xDir = -1;
		}
		if (m_yIndey >= 0 && m_yIndey + 1 > m_yIndexMax)
		{
			m_yIndey = -m_yIndexMax;
			m_yDir = 1;
		}
		if (m_yIndey < 0 && m_yIndey - 1 < -m_yIndexMax)
		{
			m_yIndey = m_yIndexMax;
			m_yDir = -1;
		}
	}

	private StackEffect GetStackEffect(EDamageElementalType arg)
	{
		for (int i = 0; i < stackEffects.Length; i++)
		{
			if (stackEffects[i].type == arg)
			{
				return stackEffects[i];
			}
		}
		return default;
	}

	private string GetStackEffectPath(StackEffect assetConfig)
	{
		if (!AppConfigManager.IsMobilePlatform)
		{
			return assetConfig.goPath;
		}
		return assetConfig.mobileGoPath;
	}

	private StackEffectInstantiateObj OnGetEffect(EDamageElementalType arg)
	{
		StackEffectInstantiateObj result;
		if (m_stackPool.TryGetValue((int)arg, out var value))
		{
			result = ((value.Count > 0) ? value.Dequeue() : CreateEffect(arg));
		}
		else
		{
			result = CreateEffect(arg);
		}
		result.trans.localScale = new Vector3(DamageTextUtil.s_globalDamageTextScale * 0.4f, DamageTextUtil.s_globalDamageTextScale * 0.4f, 1f);
		return result;
	}

	private StackEffectInstantiateObj CreateEffect(EDamageElementalType arg)
	{
		if (m_effectAssets.TryGetValue((int)arg, out var value))
		{
			GameObject result = AzurAssets.Instantiate(value.assetObj, isAsync: false, root).Result;
			StackEffectInstantiateObj obj = new StackEffectInstantiateObj
			{
				trans = (result?.transform as RectTransform),
				type = value.type,
				startAnimation = value.startAnimation,
				duration = value.duration
			};
			InitDamageText(ref obj);
			return obj;
		}
		StackEffect stackEffect = GetStackEffect(arg);
		AssetOperation assetHandle = AssetManager.Instance.LoadAssetSync<GameObject>(GetStackEffectPath(stackEffect), EAssetOperationModule.Battle);
		value = new StackEffectAsset
		{
			assetObj = assetHandle.GetAsset<GameObject>(),
			assetHandle = assetHandle,
			type = stackEffect.type,
			startAnimation = stackEffect.startAnimation,
			duration = stackEffect.duration
		};
		m_effectAssets.Add((int)arg, value);
		GameObject result2 = AzurAssets.Instantiate(value.assetObj, isAsync: false, root).Result;
		StackEffectInstantiateObj obj2 = new StackEffectInstantiateObj
		{
			trans = (result2?.transform as RectTransform),
			type = value.type,
			startAnimation = value.startAnimation,
			duration = value.duration
		};
		InitDamageText(ref obj2);
		return obj2;
	}

	public void InitDamageText(ref StackEffectInstantiateObj obj)
	{
		if (!(obj.material != null))
		{
			obj.material = defaultMat;
			SingleEffectInfoComponent component = obj.trans.GetComponent<SingleEffectInfoComponent>();
			LImage[] textList = component.textList;
			for (int i = 0; i < textList.Length; i++)
			{
				textList[i].material = obj.material;
			}
			obj.numberInfo = component.numberList;
			for (int j = 0; j < obj.numberInfo.goList.Length; j++)
			{
				obj.numberInfo.goList[j].gameObject.SetActive(value: true);
				obj.numberInfo.numberList[j].material = obj.material;
				obj.numberInfo.numberOutlineList[j].material = obj.material;
			}
			obj.criticalNumberInfo = component.criticalNumberList;
			obj.criticalNumberInfo.gameObject.SetActive(value: false);
			for (int k = 0; k < obj.criticalNumberInfo.goList.Length; k++)
			{
				obj.criticalNumberInfo.goList[k].gameObject.SetActive(value: true);
			}
			for (int l = 0; l < obj.criticalNumberInfo.numberList.Length; l++)
			{
				obj.criticalNumberInfo.numberList[l].material = obj.material;
			}
			for (int m = 0; m < obj.criticalNumberInfo.numberOutlineList.Length; m++)
			{
				obj.criticalNumberInfo.numberOutlineList[m].material = obj.material;
			}
		}
	}

	public void PreLoadEffect(EDamageElementalType arg1, int arg2)
	{
		if (UseOptimizedPath)
		{
			StartOptimizedPreparation(Mathf.Clamp(arg2, 1, 16));
		}
		else if (arg1 != EDamageElementalType.None)
		{
			if (m_stackPool.TryGetValue((int)arg1, out var value))
			{
				arg2 -= value.Count;
			}
			for (int i = 0; i < arg2; i++)
			{
				StackEffectInstantiateObj arg3 = CreateEffect(arg1);
				arg3.trans.gameObject.SetActive(value: true);
				OnRecycleEffect(arg1, arg3);
			}
		}
	}

	private void OnRecycleEffect(EDamageElementalType arg1, StackEffectInstantiateObj arg2)
	{
		arg2.trans.gameObject.SetActive(value: false);
		arg2.trans.SetParent(poolRoot);
		if (m_stackPool.TryGetValue((int)arg1, out var value))
		{
			arg2.freeTime = Time.time;
			value.Enqueue(arg2);
		}
		else
		{
			Queue<StackEffectInstantiateObj> val = new Queue<StackEffectInstantiateObj>();
			val.Enqueue(arg2);
			m_stackPool.Add((int)arg1, val);
		}
	}

	public void OnExitBattle()
	{
		if (!ExitOptimizedBattle())
		{
			for (int num = m_stackEffectPlaying.Count - 1; num >= 0; num--)
			{
				StackEffectObject obj = m_stackEffectPlaying.get_Item(num);
				m_stackEffectPlaying.RemoveAt(num);
				ClassManager.Free(obj);
			}
			if (DeviceGradeHelper.IsLowMemoryDevice())
			{
				ClearPool();
			}
			MarkDirty();
		}
	}

	private void OnPlayerFightStateChange(EPlayerEvent id, VarList args = null)
	{
		EPlayerFightState ePlayerFightState = (EPlayerFightState)args.GetInt(0);
		ObserveOptimizationBattleState(ePlayerFightState);
		if (ePlayerFightState != EPlayerFightState.Fighting)
		{
			OnExitBattle();
		}
	}

	protected override bool CheckDirty()
	{
		if ((m_stackEffectPlaying == null || m_stackEffectPlaying.Count <= 0) && (m_stackElementDamageList == null || m_stackElementDamageList.Count <= 0))
		{
			return HasOptimizedPlaying;
		}
		return true;
	}

	private void OnDestroy()
	{
		ReleaseOptimization();
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EPlayerFightStateChangeEvent, OnPlayerFightStateChange);
		DamageTextManager.stackEventHandler?.Remove(OnStackElement);
		ClearPool();
		m_stackEffectPlaying = null;
		m_aliveEntityTextCd = null;
		m_stackPool = null;
		m_effectAssets = null;
		m_stackElementDamageList = null;
		m_stackElementCriticalMask = null;
		m_stackEntityPositionCache = null;
	}

	private void ClearPool()
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		if (m_stackEffectPlaying != null)
		{
			foreach (StackEffectObject item in m_stackEffectPlaying)
			{
				ClassManager.Free(item);
			}
			m_stackEffectPlaying.Clear();
		}
		if (m_aliveEntityTextCd != null)
		{
			m_aliveEntityTextCd.Clear();
		}
		if (m_stackEntityPositionCache != null)
		{
			m_stackEntityPositionCache.Clear();
		}
		if (m_stackElementCriticalMask != null)
		{
			m_stackElementCriticalMask.Clear();
		}
		if (m_stackPool != null)
		{
			foreach (KeyValuePair<int, Queue<StackEffectInstantiateObj>> item2 in m_stackPool)
			{
				Enumerator<StackEffectInstantiateObj> enumerator3 = item2.Value.GetEnumerator();
				try
				{
					while (enumerator3.MoveNext())
					{
						UnityEngine.Object.Destroy(enumerator3.Current.trans.gameObject);
					}
				}
				finally
				{
					((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
				}
			}
			m_stackPool.Clear();
		}
		if (m_effectAssets == null)
		{
			return;
		}
		foreach (KeyValuePair<int, StackEffectAsset> effectAsset in m_effectAssets)
		{
			effectAsset.Value.assetHandle.Dispose();
		}
		m_effectAssets.Clear();
	}

	private static StackEffectTextComponent ActiveTarget()
	{
		StackEffectTextComponent stackEffectTextComponent = null;
		foreach (StackEffectTextComponent s_instance in s_instances)
		{
			if (!(s_instance == null) && s_instance.isActiveAndEnabled)
			{
				if (stackEffectTextComponent != null)
				{
					return null;
				}
				stackEffectTextComponent = s_instance;
			}
		}
		return stackEffectTextComponent;
	}

	public static void SetLiteMode(int mode)
	{
		if (mode == 0 || mode == 2)
		{
			OptimizationEnabled = mode == 2;
		}
	}

	public static void SetOptimizationEnabled(bool value)
	{
		OptimizationEnabled = value;
	}

	public static void ResetOBPresentationTests()
	{
		SetLiteMode(0);
	}

	public static string SetLitePlatform(int platform)
	{
		return "平台覆盖仅支持Editor；Player沿用当前平台。";
	}

	private void InitializeOptimization()
	{
		s_instances.Add(this);
		m_appliedLitePlatform = RequestedPlatform;
		m_appliedLiteMode = RequestedLiteMode;
		if (UseOptimizedPath)
		{
			StartOptimizedPreparation(8);
		}
	}

	private void ObserveOptimizationBattleState(EPlayerFightState state)
	{
		if (state == EPlayerFightState.Fighting)
		{
			ApplyRequestedOptimization();
			if (UseOptimizedPath)
			{
				StartOptimizedPreparation(8);
			}
		}
		m_inFight = state == EPlayerFightState.Fighting;
	}

	private void ApplyRequestedOptimization()
	{
		int requestedLiteMode = RequestedLiteMode;
		int requestedPlatform = RequestedPlatform;
		if (requestedLiteMode != m_appliedLiteMode || requestedPlatform != m_appliedLitePlatform)
		{
			ClearOptimizedPlaying();
			ReleaseOriginalStorageForSwitch();
			StackLitePrototype.Current?.DestroyTemplates();
			m_litePrototype = null;
			m_optimizedPlaying = null;
			m_appliedLiteMode = requestedLiteMode;
			m_appliedLitePlatform = requestedPlatform;
			if (UseOptimizedPath)
			{
				StartOptimizedPreparation(8);
			}
		}
	}

	private void ReleaseOriginalStorageForSwitch()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		foreach (StackEffectObject item in m_stackEffectPlaying)
		{
			ClassManager.Free(item);
		}
		m_stackEffectPlaying.Clear();
		foreach (Queue<StackEffectInstantiateObj> value in m_stackPool.Values)
		{
			Enumerator<StackEffectInstantiateObj> enumerator3 = value.GetEnumerator();
			try
			{
				while (enumerator3.MoveNext())
				{
					StackEffectInstantiateObj current = enumerator3.Current;
					if (current.trans != null)
					{
						UnityEngine.Object.Destroy(current.trans.gameObject);
					}
				}
			}
			finally
			{
				((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
			}
		}
		m_stackPool.Clear();
		foreach (StackEffectAsset value2 in m_effectAssets.Values)
		{
			value2.assetHandle.Dispose();
		}
		m_effectAssets.Clear();
		m_aliveEntityTextCd.Clear();
	}

	public static StackEffect[] OptimizedConfigs(StackEffect[] original)
	{
		StackEffect[] array = new StackEffect[original.Length];
		for (int i = 0; i < original.Length; i++)
		{
			array[i] = original[i];
			array[i].goPath = OptimizedPath(original[i].goPath);
			array[i].mobileGoPath = OptimizedPath(original[i].mobileGoPath);
		}
		return array;
	}

	private static string OptimizedPath(string original)
	{
		if (string.IsNullOrEmpty(original) || !original.StartsWith("UI/UIEffect/BattleText/", StringComparison.Ordinal) || original.IndexOf('/', "UI/UIEffect/BattleText/".Length) >= 0)
		{
			throw new InvalidOperationException("未配置独立优化预制体路径：" + original);
		}
		return "UI/UIEffect/BattleText/Optimized/" + original.Substring("UI/UIEffect/BattleText/".Length);
	}

	private string StartOptimizedPreparation(int count)
	{
		if (m_optimizedPlaying == null)
		{
			m_optimizedPlaying = new List<StackOptimizedEffectObject>();
		}
		m_litePrototype = StackLitePrototype.GetOrCreate();
		return m_litePrototype.Prepare(OptimizedConfigs(stackEffects), defaultMat, 2, m_appliedLitePlatform, count);
	}

	public static string PrepareLiteTemplates(int count = 8)
	{
		if (count < 1 || count > 16)
		{
			return "请输入每元素空闲实例数1~16。";
		}
		StackEffectTextComponent stackEffectTextComponent = ActiveTarget();
		if (stackEffectTextComponent == null)
		{
			return "请只保留一个活跃战斗页大跳字组件。";
		}
		if (!stackEffectTextComponent.m_inFight && stackEffectTextComponent.m_stackEffectPlaying.Count == 0 && stackEffectTextComponent.m_stackElementDamageList.Count == 0 && !stackEffectTextComponent.HasOptimizedPlaying)
		{
			stackEffectTextComponent.ApplyRequestedOptimization();
		}
		if (!stackEffectTextComponent.UseOptimizedPath)
		{
			return "当前仍是原版；开启后重新进战，或战前点准备。";
		}
		if (stackEffectTextComponent.m_stackElementDamageList.Count != 0 || stackEffectTextComponent.HasOptimizedPlaying)
		{
			return "请在没有正在播放的跳字或待消费事件时准备。";
		}
		return stackEffectTextComponent.StartOptimizedPreparation(count);
	}

	private StackEffectInstantiateObj OnGetOptimizedEffect(EDamageElementalType type)
	{
		if (m_litePrototype != null && m_litePrototype.TryTake(type, 2, m_appliedLitePlatform, defaultMat, out var instance))
		{
			instance.trans.localScale = new Vector3(DamageTextUtil.s_globalDamageTextScale * 0.4f, DamageTextUtil.s_globalDamageTextScale * 0.4f, 1f);
			return instance;
		}
		return OnGetEffect(type);
	}

	private void OnRecycleOptimizedEffect(EDamageElementalType type, StackEffectInstantiateObj instance)
	{
		if (instance.liteOwner != null)
		{
			instance.liteOwner.Recycle(instance);
		}
		else
		{
			OnRecycleEffect(type, instance);
		}
	}

	private void ExecuteOptimizedUpdateTick(float deltaTime)
	{
		for (int num = m_optimizedPlaying.Count - 1; num >= 0; num--)
		{
			StackOptimizedEffectObject stackOptimizedEffectObject = m_optimizedPlaying.get_Item(num);
			if (stackOptimizedEffectObject.free)
			{
				m_optimizedPlaying.RemoveAt(num);
				ClassManager.Free(stackOptimizedEffectObject);
			}
			else
			{
				stackOptimizedEffectObject.Update(deltaTime);
			}
		}
		foreach (KeyValuePair<EntityHandle, int[]> stackElementDamage in m_stackElementDamageList)
		{
			m_stackEntityPositionCache.TryGetValue(stackElementDamage.Key, out var value);
			m_stackElementCriticalMask.TryGetValue(stackElementDamage.Key, out var value2);
			for (int i = 0; i < 9; i++)
			{
				if (stackElementDamage.Value[i] > 0)
				{
					StackOptimizedEffectObject stackOptimizedEffectObject2 = ClassManager.Get<StackOptimizedEffectObject>();
					stackOptimizedEffectObject2.Play(new StackOptimizedEffectObject.StackEffectInfo
					{
						aliveEntity = stackElementDamage.Key,
						damageElementalType = (EDamageElementalType)(i + 1),
						getEffect = OnGetOptimizedEffect,
						recycleEffect = OnRecycleOptimizedEffect,
						effectParent = root,
						offset = GetRootPosOffset(),
						damage = stackElementDamage.Value[i],
						isCritical = ((value2 & (1 << i)) != 0),
						fallbackPosition = value
					});
					m_optimizedPlaying.Add(stackOptimizedEffectObject2);
				}
			}
		}
		m_stackElementDamageList.Clear();
		m_stackElementCriticalMask.Clear();
		m_stackEntityPositionCache.Clear();
		ClearDirty();
	}

	private void ClearOptimizedPlaying()
	{
		if (m_optimizedPlaying == null)
		{
			return;
		}
		foreach (StackOptimizedEffectObject item in m_optimizedPlaying)
		{
			ClassManager.Free(item);
		}
		m_optimizedPlaying.Clear();
	}

	private bool ExitOptimizedBattle()
	{
		if (!UseOptimizedPath)
		{
			return false;
		}
		ClearOptimizedPlaying();
		if (DeviceGradeHelper.IsLowMemoryDevice())
		{
			m_litePrototype?.DestroyTemplates();
		}
		MarkDirty();
		return true;
	}

	private void ReleaseOptimization()
	{
		ClearOptimizedPlaying();
		s_instances.Remove(this);
		if (s_instances.Count == 0)
		{
			StackLitePrototype.Current?.DestroyTemplates();
		}
	}

	public static string ClearLitePresentationForTest()
	{
		foreach (StackEffectTextComponent s_instance in s_instances)
		{
			if (s_instance != null)
			{
				s_instance.ClearOptimizedPlaying();
			}
		}
		StackLitePrototype.Current?.ResetStats();
		return "已回收优化播放实例并重置计数；原版实例不受影响。";
	}

	public static string DestroyLiteTemplates()
	{
		ClearLitePresentationForTest();
		return StackLitePrototype.Current?.DestroyTemplates() ?? "尚无优化模板。";
	}

	public static string GetLiteStats()
	{
		StackEffectTextComponent stackEffectTextComponent = ActiveTarget();
		int valueOrDefault = (stackEffectTextComponent?.m_stackEffectPlaying?.Count).GetValueOrDefault();
		int valueOrDefault2 = (stackEffectTextComponent?.m_optimizedPlaying?.Count).GetValueOrDefault();
		int num = 0;
		if (stackEffectTextComponent?.m_optimizedPlaying != null)
		{
			foreach (StackOptimizedEffectObject item in stackEffectTextComponent.m_optimizedPlaying)
			{
				if (item.IsMergedLite)
				{
					num++;
				}
			}
		}
		string text = StackLitePrototype.Current?.GetStats(LiteMode, LitePlatform, stackEffectTextComponent?.defaultMat) ?? ("mode=" + LiteMode + " prepared=false templates=0 coverage=0/9");
		return "requested=" + RequestedLiteMode + " applied=" + LiteMode + " applyOnNextBattle=" + (RequestedLiteMode != LiteMode || RequestedPlatform != LitePlatform) + " activeBaseline=" + valueOrDefault + " activeLite=" + valueOrDefault2 + " activeMerged=" + num + " | " + text;
	}
}
