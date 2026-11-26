using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.UI;
using Azur.Perf;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Framework.UI;

public class LDynamicChild : MonoBehaviour
{
	public enum LodType
	{
		None,
		PcHigh,
		PcMedium,
		PcLow,
		MobileHigh,
		MobileMedium,
		MobileLow
	}

	[Serializable]
	public class PrefabEntry
	{
		[SerializeField]
		[HideInInspector]
		public LodType lodType;

		[SerializeField]
		[HideInInspector]
		public string prefab;
	}

	[SerializeField]
	[HideInInspector]
	private bool m_IsAsync;

	[SerializeField]
	[HideInInspector]
	private bool m_IsAlways;

	[SerializeField]
	[HideInInspector]
	private float m_Lifetime;

	[SerializeField]
	[HideInInspector]
	private string m_Prefab;

	[SerializeField]
	[HideInInspector]
	public string m_AnimOut;

	[SerializeField]
	[HideInInspector]
	public string m_ChildName;

	[SerializeField]
	[HideInInspector]
	private List<PrefabEntry> m_PrefabEntries = new List<PrefabEntry>();

	private uint m_LoadingInstanceID;

	private GameObject m_CurrentPrefab;

	private UnityAction onClickDel;

	private UnityAction onDisableDel;

	private UnityAction onLoadCompleteDel;

	private string title;

	private string icon;

	private Color? spriteColor;

	private string animOut;

	private float endTime;

	private Dictionary<string, GameObject> childListCache;

	private bool _bUpdate;

	public Animation childAnim
	{
		get
		{
			if (!(m_CurrentPrefab != null))
			{
				return null;
			}
			return m_CurrentPrefab.GetComponent<Animation>();
		}
	}

	public bool bUpdate
	{
		set
		{
			if (_bUpdate != value)
			{
				if (_bUpdate)
				{
					UpdateSource.AddUpdateEventHandler(LUpdate, "LDynamicChild.LUpdate");
				}
				else
				{
					UpdateSource.RemoveUpdateEventHandler(LUpdate);
				}
			}
		}
	}

	private void Awake()
	{
		if (!m_IsAlways && !MemoryCachePolicy.autoUnloadDynamic)
		{
			m_IsAlways = true;
		}
		if (m_IsAlways)
		{
			LoadPrefab(GetCurrentLodType());
		}
	}

	private void OnEnable()
	{
		animOut = m_AnimOut;
		if (!m_IsAlways)
		{
			endTime = Time.time + m_Lifetime;
			bUpdate = true;
			LoadPrefab(GetCurrentLodType());
		}
	}

	private void OnDisable()
	{
		onDisableDel?.Invoke();
		bUpdate = false;
		if (!m_IsAlways)
		{
			UnLoadPrefab();
		}
	}

	private void OnDestroy()
	{
		UnLoadPrefab();
		if (childListCache == null)
		{
			return;
		}
		foreach (KeyValuePair<string, GameObject> item in childListCache)
		{
			if (item.Value != null)
			{
				PrefabManager.Instance.RecycleByLoader(item.Value);
			}
		}
		childListCache.Clear();
	}

	private void LUpdate()
	{
		if (endTime > 0f && Time.time > endTime)
		{
			ReleaseChild();
		}
	}

	private LodType GetCurrentLodType()
	{
		MemoryLevel memoryLevel = RuntimePerf.memoryLevel;
		_ = RuntimePerf.platform;
		LodType result = LodType.None;
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			if (memoryLevel <= MemoryLevel.Low)
			{
				result = LodType.MobileLow;
			}
			else
			{
				switch (memoryLevel)
				{
				case MemoryLevel.Medium:
					result = LodType.MobileMedium;
					break;
				case MemoryLevel.High:
				case MemoryLevel.ExtremelyHigh:
					result = LodType.MobileHigh;
					break;
				}
			}
		}
		else if (memoryLevel <= MemoryLevel.Low)
		{
			result = LodType.PcLow;
		}
		else
		{
			switch (memoryLevel)
			{
			case MemoryLevel.Medium:
				result = LodType.PcMedium;
				break;
			case MemoryLevel.High:
			case MemoryLevel.ExtremelyHigh:
				result = LodType.PcHigh;
				break;
			}
		}
		return result;
	}

	private void LoadAssetComplete(uint _, GameObject go)
	{
		if (!(go != null))
		{
			return;
		}
		m_LoadingInstanceID = 0u;
		m_CurrentPrefab = go;
		if ((bool)m_CurrentPrefab)
		{
			m_CurrentPrefab.transform.localPosition = Vector3.zero;
			if (m_CurrentPrefab.TryGetComponent<LButton>(out var component))
			{
				component.onClick.AddListener(onClickDel);
			}
			if (!string.IsNullOrEmpty(m_ChildName))
			{
				m_CurrentPrefab.name = m_ChildName;
			}
			onLoadCompleteDel?.Invoke();
			if (!string.IsNullOrEmpty(title))
			{
				SetTitle(title);
			}
			if (!string.IsNullOrEmpty(icon))
			{
				SetIcon(icon);
			}
			if (spriteColor.HasValue)
			{
				SetSpriteColor(spriteColor.Value);
			}
			if (!m_IsAlways && m_Lifetime == 0f && m_CurrentPrefab.TryGetComponent<LDynamicItem>(out var component2) && component2.TryGetComponent<Animation>(out var component3) && component3.clip != null)
			{
				m_Lifetime = component3.clip.length;
				endTime = Time.time + m_Lifetime;
			}
		}
	}

	public void LoadPrefab(LodType lodType)
	{
		UnLoadPrefab();
		string prefab = m_Prefab;
		if (lodType != LodType.None)
		{
			foreach (PrefabEntry prefabEntry in m_PrefabEntries)
			{
				if (prefabEntry.lodType == lodType)
				{
					prefab = prefabEntry.prefab;
					break;
				}
			}
		}
		if (string.IsNullOrEmpty(prefab))
		{
			return;
		}
		if (m_LoadingInstanceID != 0)
		{
			PrefabManager.Instance.RecycleByLoader(m_LoadingInstanceID);
		}
		if (m_IsAsync)
		{
			m_LoadingInstanceID = UIManager.uiLoader.SpawnAsync(prefab, LoadAssetComplete, transform, defaultActive: true, EAssetOperationModule.UI, AssetLoadPriority.GetPriority("UI_Page_NonConfig"));
			return;
		}
		GameObject gameObject = UIManager.uiLoader.Spawn(prefab, transform, defaultActive: true, EAssetOperationModule.UI);
		if (gameObject != null)
		{
			m_LoadingInstanceID = gameObject.GetComponent<PrefabInstance>().instanceId;
		}
		LoadAssetComplete(m_LoadingInstanceID, gameObject);
	}

	public void UnLoadPrefab()
	{
		if (m_CurrentPrefab != null)
		{
			if (m_CurrentPrefab.TryGetComponent<LButton>(out var component))
			{
				component.onClick.RemoveAllListeners();
			}
			PrefabManager.Instance?.RecycleByLoader(m_CurrentPrefab);
			PrefabManager.Instance?.RecycleByLoader(m_CurrentPrefab);
			m_CurrentPrefab = null;
		}
	}

	public void SetPrefab(string path)
	{
		if (string.IsNullOrEmpty(path) || path.Equals(m_Prefab))
		{
			return;
		}
		if (childListCache == null)
		{
			childListCache = new Dictionary<string, GameObject>();
		}
		if (m_CurrentPrefab != null)
		{
			childListCache.set_Item(m_Prefab, m_CurrentPrefab);
			m_CurrentPrefab.SetActive(value: false);
			m_CurrentPrefab = null;
		}
		m_Prefab = path;
		title = null;
		icon = null;
		spriteColor = null;
		if (gameObject.activeSelf)
		{
			if (childListCache.TryGetValue(path, out var value))
			{
				value.SetActive(value: true);
				m_CurrentPrefab = value;
			}
			else
			{
				LoadPrefab(GetCurrentLodType());
			}
		}
	}

	public void SetTitle(string txt)
	{
		if (m_CurrentPrefab == null)
		{
			title = txt;
			return;
		}
		title = txt;
		LDynamicItem component = m_CurrentPrefab.GetComponent<LDynamicItem>();
		if (!(component == null))
		{
			component.tittle.SetText(txt);
		}
	}

	public void SetIcon(string path)
	{
		if (m_CurrentPrefab == null)
		{
			icon = path;
			return;
		}
		icon = null;
		LDynamicItem component = m_CurrentPrefab.GetComponent<LDynamicItem>();
		if (!(component == null))
		{
			component.icon.LoadSprite(path);
		}
	}

	public void SetSpriteColor(Color color)
	{
		if (m_CurrentPrefab == null)
		{
			spriteColor = color;
			return;
		}
		spriteColor = null;
		LDynamicItem component = m_CurrentPrefab.GetComponent<LDynamicItem>();
		if (!(component == null))
		{
			component.icon.color = color;
		}
	}

	public void AddClickListener(UnityAction onClick)
	{
		onClickDel = (UnityAction)Delegate.Remove(onClickDel, onClick);
		onClickDel = (UnityAction)Delegate.Combine(onClickDel, onClick);
	}

	public void AddDisableListener(UnityAction onDisable)
	{
		onDisableDel = (UnityAction)Delegate.Remove(onDisableDel, onDisable);
		onDisableDel = (UnityAction)Delegate.Combine(onDisableDel, onDisable);
	}

	public void AddLoadCompleteListener(UnityAction onComplete)
	{
		onLoadCompleteDel = (UnityAction)Delegate.Remove(onLoadCompleteDel, onComplete);
		onLoadCompleteDel = (UnityAction)Delegate.Combine(onLoadCompleteDel, onComplete);
	}

	public void ClearListener()
	{
		onClickDel = null;
		onDisableDel = null;
	}

	public void ReleaseChild(string anim_out = null, float extraFoldoutTime = 0f)
	{
		string text = anim_out ?? animOut;
		animOut = null;
		if (!string.IsNullOrEmpty(text))
		{
			if (m_CurrentPrefab != null && m_CurrentPrefab.TryGetComponent<LDynamicItem>(out var component) && component.TryGetComponent<Animation>(out var component2))
			{
				AnimationClip clip = component2.GetClip(text);
				if (clip != null)
				{
					endTime = Time.time + clip.length + extraFoldoutTime;
					component2.Play(text);
					bUpdate = true;
				}
			}
		}
		else
		{
			gameObject.SetActive(value: false);
		}
	}
}
