using System;
using Lens.Framework.UI.Events;
using UnityEngine;
using YooAsset;

namespace Lens.Framework.UI;

[AddComponentMenu("LUI/LPrefabContainer", 10)]
public class LPrefabContainer : MonoBehaviour, IUnbindable
{
	[Serializable]
	public class LoadedEvent : UnityEvent2
	{
	}

	public Transform parent;

	public Vector3 offset;

	public Vector3 euler;

	public Vector3 scale = Vector3.one;

	public bool prefabActive = true;

	public bool isAsync;

	public string layer;

	public bool applyLayerToAllChildren;

	private string m_prefabName;

	private InstantiateHandle objHandle;

	[SerializeField]
	private LoadedEvent m_onLoaded = new LoadedEvent();

	public GameObject prefab { get; private set; }

	public LoadedEvent onLoaded
	{
		get
		{
			return m_onLoaded;
		}
		set
		{
			m_onLoaded = value;
		}
	}

	public string parentName
	{
		get
		{
			return parent.name;
		}
		set
		{
			Canvas componentInParent = GetComponentInParent<Canvas>();
			if (!componentInParent)
			{
				return;
			}
			Transform transform = componentInParent.transform.Find(value);
			if ((bool)transform)
			{
				parent = transform;
				if (prefab != null)
				{
					prefab.transform.SetParent(parent);
				}
			}
		}
	}

	public string prefabName
	{
		get
		{
			return m_prefabName;
		}
		set
		{
			if (m_prefabName == value)
			{
				UpdatePrefabTransform();
				return;
			}
			OnDestroyPrefab();
			objHandle?.Release();
			prefab = null;
			m_prefabName = value;
			if (!string.IsNullOrEmpty(value))
			{
				SetPrefab(value);
			}
		}
	}

	private void Awake()
	{
	}

	protected virtual void OnDestroy()
	{
		ClearBindings();
	}

	public void ClearBindings()
	{
		objHandle?.Release();
		prefab = null;
	}

	private void SetPrefab(string prefabPath, Action callback = null)
	{
		if (isAsync)
		{
			objHandle = AzurAssets.InstantiateAsync(prefabPath);
			objHandle.Completed += (InstantiateHandle objHandle1) =>
			{
				OnPrefabInstantiated(objHandle1);
			};
			if (callback != null)
			{
				objHandle.Completed += (InstantiateHandle _) =>
				{
					callback();
				};
			}
		}
		else
		{
			objHandle = AzurAssets.InstantiateSync(prefabPath);
			OnPrefabInstantiated(objHandle);
			callback?.Invoke();
		}
	}

	private void OnPrefabInstantiated(InstantiateHandle handle)
	{
		prefab = (handle.IsValid ? handle.Result : null);
		if (!(prefab == null))
		{
			prefab.transform.SetParent((parent != null) ? parent : transform);
			UpdatePrefabTransform();
			UpdatePrefabActive();
			if (!string.IsNullOrEmpty(layer))
			{
				ApplyLayer(prefab, LayerMask.NameToLayer(layer), applyLayerToAllChildren);
			}
			OnLoadedPrefab();
			m_onLoaded?.Invoke();
		}
	}

	public void UpdatePrefabActive()
	{
		if ((bool)prefab && prefab.activeSelf != prefabActive)
		{
			prefab.SetActive(prefabActive);
		}
	}

	public void UpdatePrefabTransform()
	{
		if ((bool)prefab)
		{
			prefab.transform.localPosition = offset;
			prefab.transform.localEulerAngles = euler;
			prefab.transform.localScale = scale;
		}
	}

	protected virtual void OnLoadedPrefab()
	{
	}

	protected virtual void OnDestroyPrefab()
	{
	}

	protected static void ApplyLayer(GameObject go, int layerInt, bool recursive)
	{
		if (!go)
		{
			return;
		}
		go.layer = layerInt;
		if (!recursive)
		{
			return;
		}
		foreach (Transform item in go.transform)
		{
			ApplyLayer(item.gameObject, layerInt, recursive: true);
		}
	}
}
