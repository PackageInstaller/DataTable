using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Manager;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public sealed class StackLitePrototype : MonoBehaviour
{
	private sealed class Entry
	{
		public int mode;

		public int platform;

		public StackEffectTextComponent.StackEffect config;

		public Material material;

		public AssetOperation? asset;

		public GameObject template;

		public StackLiteInstance templateInfo;

		public readonly Queue<StackEffectTextComponent.StackEffectInstantiateObj> pool = new Queue<StackEffectTextComponent.StackEffectInstantiateObj>();

		public int targetCount;

		public bool ready;

		public string failure;

		public double prepareMs;
	}

	private static StackLitePrototype s_current;

	private readonly List<Entry> m_entries = new List<Entry>();

	private Transform m_storage;

	private Coroutine m_preparation;

	private bool m_preparing;

	private long m_hits;

	private long m_misses;

	private long m_fallbacks;

	private long m_requests;

	private long m_created;

	private long m_renderFallbacks;

	private double m_prepareMs;

	private double m_maxItemMs;

	private string m_failure;

	private int m_requestedMode;

	private int m_requestedPlatform;

	private Material m_requestedMaterial;

	private readonly List<TextureHandleWrapper> m_spriteHandles = new List<TextureHandleWrapper>();

	private Sprite[] m_numbers;

	private Sprite[] m_outlines;

	public static StackLitePrototype Current => s_current;

	public bool IsPreparing => m_preparing;

	public static StackLitePrototype GetOrCreate()
	{
		if (s_current != null)
		{
			return s_current;
		}
		GameObject gameObject = new GameObject("StackLitePrototype");
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
		s_current = gameObject.AddComponent<StackLitePrototype>();
		GameObject gameObject2 = new GameObject("StackLiteStorage", typeof(RectTransform));
		gameObject2.transform.SetParent(gameObject.transform, worldPositionStays: false);
		CanvasGroup canvasGroup = gameObject2.AddComponent<CanvasGroup>();
		canvasGroup.alpha = 0f;
		canvasGroup.interactable = false;
		canvasGroup.blocksRaycasts = false;
		s_current.m_storage = gameObject2.transform;
		return s_current;
	}

	public string Prepare(StackEffectTextComponent.StackEffect[] configs, Material sharedMaterial, int mode, int platform, int count)
	{
		if (!Application.isPlaying)
		{
			return "仅在Play内准备运行时模板。";
		}
		if (mode != 2)
		{
			return "只接受2合并绘制；Mode3已隔离。";
		}
		if (sharedMaterial == null)
		{
			return "大跳字共享材质尚未就绪。";
		}
		if (configs == null || configs.Length == 0)
		{
			return "大跳字配置尚未就绪。";
		}
		if (m_preparing)
		{
			return "准备正在进行，请查询stats等待prepared=true。";
		}
		if (count < 1 || count > 16)
		{
			return "每元素空闲实例数为1~16。";
		}
		if (!PrepareSprites(out var failure))
		{
			return failure;
		}
		HashSet<int> hashSet = new HashSet<int>();
		List<Entry> list = new List<Entry>();
		for (int i = 0; i < configs.Length; i++)
		{
			StackEffectTextComponent.StackEffect config = configs[i];
			int type = (int)config.type;
			if (type >= 1 && type <= 9)
			{
				if (!hashSet.Add(type))
				{
					return "配置包含重复元素，未开始准备。";
				}
				string text = ((platform == 2) ? config.mobileGoPath : config.goPath);
				if (string.IsNullOrEmpty(text))
				{
					return "元素" + type + "缺少当前平台资源路径。";
				}
				Entry entry = Find(config.type, mode, platform, sharedMaterial);
				if (entry != null && (Path(entry) != text || entry.config.startAnimation != config.startAnimation || entry.config.duration != config.duration))
				{
					return "配置已变化，请显式destroy旧模板后再准备。";
				}
				if (entry == null)
				{
					entry = new Entry
					{
						mode = mode,
						platform = platform,
						config = config,
						material = sharedMaterial
					};
					m_entries.Add(entry);
				}
				entry.targetCount = Math.Max(entry.targetCount, count);
				list.Add(entry);
			}
		}
		if (hashSet.Count != 9)
		{
			return "配置未覆盖完整九元素，未开始准备。";
		}
		m_requestedMode = mode;
		m_requestedPlatform = platform;
		m_requestedMaterial = sharedMaterial;
		m_failure = null;
		m_preparing = true;
		m_preparation = StartCoroutine(PrepareEntries(list));
		return GetStats(mode, platform, sharedMaterial);
	}

	private bool PrepareSprites(out string failure)
	{
		failure = null;
		if (m_numbers != null && m_outlines != null)
		{
			return true;
		}
		List<TextureHandleWrapper> list = new List<TextureHandleWrapper>();
		try
		{
			Sprite[] array = new Sprite[10];
			Sprite[] array2 = new Sprite[10];
			for (int i = 0; i < 10; i++)
			{
				TextureHandleWrapper textureHandleWrapper = Lens.Framework.Manager.TextureManager.Load("UI/page/BattleOverdrive/tex_word_skillsbattlel_" + (15 + i));
				TextureHandleWrapper textureHandleWrapper2 = Lens.Framework.Manager.TextureManager.Load("UI/page/BattleOverdrive/tex_word_skillsbattlel_" + (215 + i));
				list.Add(textureHandleWrapper);
				list.Add(textureHandleWrapper2);
				array[i] = textureHandleWrapper.sprite;
				array2[i] = textureHandleWrapper2.sprite;
				if (array[i] == null || array2[i] == null)
				{
					throw new InvalidOperationException("数字/描边资源未ready：" + i);
				}
			}
			m_spriteHandles.AddRange(list);
			m_numbers = array;
			m_outlines = array2;
			return true;
		}
		catch (Exception ex)
		{
			foreach (TextureHandleWrapper item in list)
			{
				Lens.Framework.Manager.TextureManager.Release(item);
			}
			failure = ex.Message;
			return false;
		}
	}

	private static string Path(Entry entry)
	{
		if (entry.platform != 2)
		{
			return entry.config.goPath;
		}
		return entry.config.mobileGoPath;
	}

	private Entry Find(EDamageElementalType type, int mode, int platform, Material sharedMaterial)
	{
		for (int i = 0; i < m_entries.Count; i++)
		{
			Entry entry = m_entries.get_Item(i);
			if (entry.config.type == type && entry.mode == mode && entry.platform == platform && entry.material == sharedMaterial)
			{
				return entry;
			}
		}
		return null;
	}

	private IEnumerator PrepareEntries(List<Entry> entries)
	{
		long allBegin = Stopwatch.GetTimestamp();
		foreach (Entry entry in entries)
		{
			if (StackEffectTextComponent.LiteMode == 0)
			{
				m_failure = "总开关或lite档位关闭，准备已取消；已发布模板保留。";
				break;
			}
			entry.failure = null;
			long begin = Stopwatch.GetTimestamp();
			if (entry.template == null)
			{
				if (!BuildTemplate(entry))
				{
					RecordFailure(entry);
					yield return null;
					continue;
				}
				if (entry.template == null || !entry.templateInfo.Validate(out entry.failure))
				{
					DiscardUnpublished(entry);
					RecordFailure(entry);
					continue;
				}
			}
			while (entry.pool.Count < entry.targetCount && StackEffectTextComponent.LiteMode != 0)
			{
				long timestamp = Stopwatch.GetTimestamp();
				if (!CreateClone(entry, out var instance))
				{
					RecordFailure(entry);
					break;
				}
				try
				{
					instance.trans.gameObject.SetActive(value: true);
					instance.liteInstance.PrimeBranches();
					instance.trans.gameObject.SetActive(value: false);
				}
				catch (Exception ex)
				{
					UnityEngine.Object.Destroy(instance.trans.gameObject);
					entry.failure = ex.Message;
					RecordFailure(entry);
					break;
				}
				entry.pool.Enqueue(instance);
				entry.ready = true;
				m_created++;
				m_maxItemMs = Math.Max(m_maxItemMs, Elapsed(timestamp));
				yield return null;
			}
			entry.ready = entry.template != null && entry.failure == null && entry.pool.Count >= entry.targetCount;
			entry.prepareMs += Elapsed(begin);
		}
		m_prepareMs += Elapsed(allBegin);
		m_preparing = false;
		m_preparation = null;
	}

	private bool BuildTemplate(Entry entry)
	{
		try
		{
			entry.asset = AssetManager.Instance.LoadAssetSync<GameObject>(Path(entry), EAssetOperationModule.Battle);
			GameObject asset = entry.asset.Value.GetAsset<GameObject>();
			if (asset == null)
			{
				throw new InvalidOperationException("资源加载失败：" + Path(entry));
			}
			entry.template = UnityEngine.Object.Instantiate(asset, m_storage, worldPositionStays: false);
			entry.templateInfo = entry.template.GetComponent<StackLiteInstance>();
			if (entry.templateInfo == null || !entry.templateInfo.ValidateDefinition(out entry.failure))
			{
				throw new InvalidOperationException(entry.failure ?? "资源未烘焙静态合并绘制组件。");
			}
			entry.template.SetActive(value: true);
			entry.templateInfo.PrepareImages();
			entry.template.SetActive(value: false);
			GameObject template = entry.template;
			string[] array = new string[6]
			{
				"StackLiteTemplate_",
				entry.platform.ToString(),
				"_",
				entry.mode.ToString(),
				"_",
				null
			};
			int type = (int)entry.config.type;
			array[5] = type.ToString();
			template.name = string.Concat(array);
			SingleEffectInfoComponent info = entry.templateInfo.Info;
			info.numberList.gameObject.SetActive(value: true);
			info.criticalNumberList.gameObject.SetActive(value: false);
			if (!entry.templateInfo.InitializeRuntime(m_numbers, m_outlines, entry.material, out entry.failure))
			{
				DiscardUnpublished(entry);
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			entry.failure = ex.Message;
			DiscardUnpublished(entry);
			return false;
		}
	}

	private void DiscardUnpublished(Entry entry)
	{
		entry.ready = false;
		if (entry.template != null)
		{
			UnityEngine.Object.Destroy(entry.template);
		}
		entry.template = null;
		entry.templateInfo = null;
		entry.asset?.Dispose();
		entry.asset = null;
	}

	private bool CreateClone(Entry entry, out StackEffectTextComponent.StackEffectInstantiateObj instance)
	{
		instance = default;
		GameObject gameObject = null;
		try
		{
			gameObject = UnityEngine.Object.Instantiate(entry.template, m_storage, worldPositionStays: false);
			gameObject.SetActive(value: false);
			StackLiteInstance component = gameObject.GetComponent<StackLiteInstance>();
			string failure = "静态实例组件或引用缺失。";
			if (component == null)
			{
				throw new InvalidOperationException(failure);
			}
			if (!component.SyncImagesFrom(entry.templateInfo, out failure) || !component.Validate(out failure))
			{
				throw new InvalidOperationException(failure);
			}
			component.owner = this;
			instance = new StackEffectTextComponent.StackEffectInstantiateObj
			{
				trans = (gameObject.transform as RectTransform),
				type = entry.config.type,
				startAnimation = entry.config.startAnimation,
				duration = entry.config.duration,
				material = entry.material,
				numberInfo = component.Info.numberList,
				criticalNumberInfo = component.Info.criticalNumberList,
				liteInstance = component,
				liteOwner = this,
				liteMode = entry.mode,
				litePlatform = entry.platform
			};
			if (instance.trans == null)
			{
				throw new InvalidOperationException("大跳字根不是RectTransform。");
			}
			return true;
		}
		catch (Exception ex)
		{
			if (gameObject != null)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
			entry.failure = ex.Message;
			return false;
		}
	}

	public bool TryTake(EDamageElementalType type, int mode, int platform, Material sharedMaterial, out StackEffectTextComponent.StackEffectInstantiateObj instance)
	{
		m_requests++;
		instance = default;
		Entry entry = Find(type, mode, platform, sharedMaterial);
		if (entry == null)
		{
			m_fallbacks++;
			return false;
		}
		if (entry.template == null && !BuildTemplate(entry))
		{
			m_fallbacks++;
			RecordFailure(entry);
			return false;
		}
		entry.ready = entry.template != null && entry.failure == null;
		if (!entry.ready)
		{
			m_fallbacks++;
			return false;
		}
		while (entry.pool.Count > 0)
		{
			instance = entry.pool.Dequeue();
			if (!(instance.trans == null))
			{
				m_hits++;
				return true;
			}
		}
		m_misses++;
		if (CreateClone(entry, out instance))
		{
			m_created++;
			return true;
		}
		m_fallbacks++;
		return false;
	}

	public void Recycle(StackEffectTextComponent.StackEffectInstantiateObj instance)
	{
		if (!(instance.trans == null))
		{
			instance.trans.gameObject.SetActive(value: false);
			instance.trans.SetParent(m_storage, worldPositionStays: false);
			instance.freeTime = Time.time;
			Entry entry = Find(instance.type, instance.liteMode, instance.litePlatform, instance.material);
			if (entry != null)
			{
				entry.pool.Enqueue(instance);
			}
			else
			{
				UnityEngine.Object.Destroy(instance.trans.gameObject);
			}
		}
	}

	public void ResetStats()
	{
		m_hits = (m_misses = (m_fallbacks = (m_requests = (m_renderFallbacks = 0L))));
	}

	public void RecordRenderFallback()
	{
		m_renderFallbacks++;
	}

	private void RecordFailure(Entry entry)
	{
		m_failure = Path(entry) + ": " + entry.failure;
	}

	private static double Elapsed(long begin)
	{
		return (double)(Stopwatch.GetTimestamp() - begin) * 1000.0 / (double)Stopwatch.Frequency;
	}

	public string GetStats(int mode, int platform, Material sharedMaterial)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		for (int i = 0; i < m_entries.Count; i++)
		{
			Entry entry = m_entries.get_Item(i);
			if (entry.template != null)
			{
				num++;
			}
			if (entry.mode == mode && entry.platform == platform && !(entry.material != sharedMaterial))
			{
				if (entry.ready)
				{
					num2++;
				}
				num3 += entry.pool.Count;
			}
		}
		bool value = !m_preparing && mode > 0 && num2 == 9 && m_requestedMode == mode && m_requestedPlatform == platform && m_requestedMaterial == sharedMaterial;
		stringBuilder.Append("mode=").Append(mode).Append(" platform=")
			.Append((platform == 2) ? "mobile" : "pc")
			.Append(" preparing=")
			.Append(m_preparing)
			.Append(" prepared=")
			.Append(value)
			.Append(" templates=")
			.Append(num)
			.Append(" applied=")
			.Append(num2)
			.Append(" coverage=")
			.Append(num2)
			.Append("/9")
			.Append(" free=")
			.Append(num3)
			.Append(" poolHits=")
			.Append(m_hits)
			.Append(" poolMisses=")
			.Append(m_misses)
			.Append(" fallback=")
			.Append(m_fallbacks)
			.Append(" renderFallback=")
			.Append(m_renderFallbacks)
			.Append(" requests=")
			.Append(m_requests)
			.Append(" createdLifetime=")
			.Append(m_created)
			.Append(" prepareMs=")
			.Append(m_prepareMs.ToString("F3"))
			.Append(" maxItemMs=")
			.Append(m_maxItemMs.ToString("F3"))
			.Append(" failure=")
			.Append(m_failure ?? "none");
		foreach (Entry entry2 in m_entries)
		{
			if (entry2.mode == mode && entry2.platform == platform && !(entry2.material != sharedMaterial))
			{
				stringBuilder.Append(" | element=").Append((int)entry2.config.type).Append(" path=")
					.Append(Path(entry2))
					.Append(" ready=")
					.Append(entry2.ready)
					.Append(" free=")
					.Append(entry2.pool.Count)
					.Append(" groups=")
					.Append((entry2.templateInfo != null) ? entry2.templateInfo.GraphicCount : 0)
					.Append(" proxies=")
					.Append((entry2.templateInfo != null) ? entry2.templateInfo.ProxyCount : 0)
					.Append(" prepareMs=")
					.Append(entry2.prepareMs.ToString("F3"))
					.Append(" reason=")
					.Append(entry2.failure ?? "none");
			}
		}
		return stringBuilder.ToString();
	}

	public string DestroyTemplates()
	{
		if (m_preparation != null)
		{
			StopCoroutine(m_preparation);
		}
		m_preparation = null;
		m_preparing = false;
		foreach (Entry entry in m_entries)
		{
			while (entry.pool.Count > 0)
			{
				StackEffectTextComponent.StackEffectInstantiateObj stackEffectInstantiateObj = entry.pool.Dequeue();
				if (stackEffectInstantiateObj.trans != null)
				{
					UnityEngine.Object.Destroy(stackEffectInstantiateObj.trans.gameObject);
				}
			}
			if (entry.template != null)
			{
				UnityEngine.Object.Destroy(entry.template);
			}
			entry.asset?.Dispose();
		}
		m_entries.Clear();
		foreach (TextureHandleWrapper spriteHandle in m_spriteHandles)
		{
			Lens.Framework.Manager.TextureManager.Release(spriteHandle);
		}
		m_spriteHandles.Clear();
		m_numbers = null;
		m_outlines = null;
		m_requestedMode = 0;
		m_failure = null;
		return "已显式释放运行时模板和空闲实例。";
	}

	private void OnDestroy()
	{
		if (m_entries.Count > 0 || m_spriteHandles.Count > 0)
		{
			DestroyTemplates();
		}
		if (s_current == this)
		{
			s_current = null;
		}
	}
}
