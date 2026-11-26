using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Framework.Avatar;
using Lens.Framework.Extension;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld;
using Pathfinding;
using Runtime.Collision;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class ItemModelControl : AvatarBehaviour, IModel, IAvatar, IPoolObject, ICollider
{
	public List<Transform> transforms = new List<Transform>(0);

	public List<TriggerCallback> triggerCallbacks = new List<TriggerCallback>();

	public List<string> triggerNames = new List<string>();

	public List<WorldItemController> worldItemControllers = new List<WorldItemController>();

	public List<MeshRenderer> meshRenderers = new List<MeshRenderer>();

	public List<SkinnedMeshRenderer> skinnedMeshRenderers = new List<SkinnedMeshRenderer>();

	public List<ItemRenderControl> renderControls = new List<ItemRenderControl>();

	public List<BiologyAvatar> biologyAvatars = new List<BiologyAvatar>();

	public List<ItemEffectControl> itemEffectControls = new List<ItemEffectControl>();

	public List<EffectControl> effectControls = new List<EffectControl>();

	public List<NavmeshCut> navmeshCuts = new List<NavmeshCut>();

	[SerializeField]
	private List<Renderer> m_RenderersWithoutScanLight = new List<Renderer>();

	[SerializeField]
	private List<Renderer> m_RenderersNeedScanLight = new List<Renderer>();

	public List<Component> otherComponents = new List<Component>();

	public WorldItemDataAggregate worldItemDataAggregate;

	private List<Renderer> m_RenderersCache;

	private List<IEffect> m_IEffectCache;

	private Dictionary<Type, object> m_ComponentsShortcut = new Dictionary<Type, object>();

	private bool m_IsShortcutInited;

	private Action<EffectControl, bool> m_OnEffectLoadedOrUnloaded;

	private List<EffectControl> m_RunningEffects = new List<EffectControl>();

	[SerializeField]
	private List<Transform> m_ScreenVFXNodesFromStaticEffectControl = new List<Transform>();

	public int entityId { get; set; } = -1;

	public EEntityType entityType { get; set; }

	public float destroyTime { get; set; }

	public long index { get; set; }

	public bool useCustomRootMotion { get; set; }

	public bool NeedUpdate { get; set; }

	private void InitCompShortcut()
	{
		if (!m_IsShortcutInited)
		{
			FilterCertainAbnormalComps(meshRenderers);
			FilterCertainAbnormalComps(skinnedMeshRenderers);
			m_ComponentsShortcut.set_Item(typeof(WorldItemController), (object)worldItemControllers);
			m_ComponentsShortcut.set_Item(typeof(MeshRenderer), (object)meshRenderers);
			m_ComponentsShortcut.set_Item(typeof(SkinnedMeshRenderer), (object)skinnedMeshRenderers);
			m_ComponentsShortcut.set_Item(typeof(ItemRenderControl), (object)renderControls);
			m_ComponentsShortcut.set_Item(typeof(BiologyAvatar), (object)biologyAvatars);
			m_ComponentsShortcut.set_Item(typeof(ItemEffectControl), (object)itemEffectControls);
			m_ComponentsShortcut.set_Item(typeof(EffectControl), (object)effectControls);
			m_ComponentsShortcut.set_Item(typeof(NavmeshCut), (object)navmeshCuts);
			m_RenderersCache = new List<Renderer>(meshRenderers.Count + skinnedMeshRenderers.Count);
			m_RenderersCache.AddRange(meshRenderers);
			m_RenderersCache.AddRange(skinnedMeshRenderers);
			m_IEffectCache = new List<IEffect>(effectControls.Count);
			m_IEffectCache.AddRange(effectControls);
			m_ComponentsShortcut.set_Item(typeof(Renderer), (object)m_RenderersCache);
			m_ComponentsShortcut.set_Item(typeof(IEffect), (object)m_IEffectCache);
		}
	}

	public T Get<T>()
	{
		if (!m_IsShortcutInited)
		{
			InitCompShortcut();
		}
		if (!m_ComponentsShortcut.TryGetValue(typeof(T), out var value) || !(value is List<T> list))
		{
			return GetOthers<T>();
		}
		if (list.Count <= 0)
		{
			return default;
		}
		return list.get_Item(0);
	}

	T IModel.Get<T>(string name)
	{
		if (!m_IsShortcutInited)
		{
			InitCompShortcut();
		}
		if (!m_ComponentsShortcut.TryGetValue(typeof(T), out var value) || !(value is List<T> list))
		{
			return GetOthers<T>();
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (string.Equals((list.get_Item(i) as Component).name, name))
			{
				return list.get_Item(i);
			}
		}
		return default;
	}

	private T GetOthers<T>()
	{
		for (int i = 0; i < otherComponents.Count; i++)
		{
			Component component = otherComponents.get_Item(i);
			if (component is T)
			{
				return (T)(object)((component is T) ? component : null);
			}
		}
		return default;
	}

	public void Gets<T>(ref List<T> list)
	{
		list.Clear();
		if (!m_IsShortcutInited)
		{
			InitCompShortcut();
		}
		if (!m_ComponentsShortcut.TryGetValue(typeof(T), out var value) || !(value is List<T> list2))
		{
			GetsOthers(ref list);
			return;
		}
		for (int i = 0; i < list2.Count; i++)
		{
			if (list2.get_Item(i) != null)
			{
				list.Add(list2.get_Item(i));
			}
		}
	}

	private void GetsOthers<T>(ref List<T> list)
	{
		list.Clear();
		for (int i = 0; i < otherComponents.Count; i++)
		{
			if (otherComponents.get_Item(i) is T item)
			{
				list.Add(item);
			}
		}
	}

	public IReadOnlyList<Renderer> GetNormalRenderers()
	{
		return m_RenderersWithoutScanLight;
	}

	public void OnCreate()
	{
		InitCompShortcut();
		InitEffectRelated();
	}

	public void OnUpdate()
	{
	}

	public void OnFree()
	{
		DisposeItemRenderControls();
		ReleaseEffectRelated();
		FreeAllCollider();
	}

	public void OnUse()
	{
	}

	public Transform GetIkTargets(int index)
	{
		return null;
	}

	public Transform GetBindBone(string name)
	{
		return null;
	}

	public List<ModelControl.DefaultBoneData> GetDefaultTrans()
	{
		return null;
	}

	public bool GetCollisionSeparation()
	{
		return false;
	}

	public Transform Get(string nodeName)
	{
		for (int i = 0; i < transforms.Count; i++)
		{
			if ((bool)transforms.get_Item(i) && transforms.get_Item(i).name == nodeName)
			{
				return transforms.get_Item(i);
			}
		}
		if (string.IsNullOrEmpty(nodeName))
		{
			return transform;
		}
		return transform.Find(nodeName);
	}

	public Transform GetTransform(string nodeName, bool isDefault = true)
	{
		Transform transform = Get(nodeName);
		if ((bool)transform)
		{
			return transform;
		}
		return null;
	}

	public void SetLayer(int layer)
	{
		gameObject.SetLayerRecursive(layer);
	}

	public bool IsValid()
	{
		if (!transform)
		{
			return false;
		}
		return true;
	}

	public Transform GetTransformContainModifyPoint(string nodeName)
	{
		MJLog.LogError("ItemModelControl尚未实现ModifyBindPoint功能, 有Error说明用到了, 需要实现", ELogModule.WorldItem);
		return null;
	}

	public bool HasModifyPoint(string nodeName)
	{
		MJLog.LogError("ItemModelControl尚未实现ModifyBindPoint功能, 有Error说明用到了, 需要实现", ELogModule.WorldItem);
		return false;
	}

	public void ModifyBindPoint(ModifyBindBoneInfo modifyBindBoneInfo)
	{
		MJLog.LogError("ItemModelControl尚未实现ModifyBindPoint功能, 有Error说明用到了, 需要实现", ELogModule.WorldItem);
	}

	public void RemoveModifyBindPoint(int hashCode)
	{
		MJLog.LogError("ItemModelControl尚未实现ModifyBindPoint功能, 有Error说明用到了, 需要实现", ELogModule.WorldItem);
	}

	private void DisposeItemRenderControls()
	{
		for (int i = 0; i < renderControls.Count; i++)
		{
			ItemRenderControl itemRenderControl = renderControls.get_Item(i);
			if ((bool)itemRenderControl)
			{
				itemRenderControl.Dispose();
			}
		}
	}

	private void FilterCertainAbnormalComps<T>(List<T> list) where T : Component
	{
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (!list.get_Item(num))
			{
				list.RemoveAt(num);
			}
		}
		for (int num2 = list.Count - 1; num2 >= 0; num2--)
		{
			for (int num3 = num2 - 1; num3 >= 0; num3--)
			{
				if (list.get_Item(num2) == list.get_Item(num3))
				{
					list.RemoveAt(num2);
					break;
				}
			}
		}
	}

	private void InitEffectRelated()
	{
		m_OnEffectLoadedOrUnloaded = OnEffectLoadedOrUnloaded;
		for (int i = 0; i < itemEffectControls.Count; i++)
		{
			itemEffectControls.get_Item(i).InitCallback(m_OnEffectLoadedOrUnloaded);
		}
	}

	private void ReleaseEffectRelated()
	{
		m_OnEffectLoadedOrUnloaded = null;
		for (int i = 0; i < itemEffectControls.Count; i++)
		{
			itemEffectControls.get_Item(i).ReleaseEffectImmediately();
		}
	}

	private void OnEffectLoadedOrUnloaded(EffectControl effectControl, bool isAdd)
	{
		if (isAdd)
		{
			m_RunningEffects.Add(effectControl);
		}
		else
		{
			m_RunningEffects.Remove(effectControl);
		}
	}

	public T AddCollider<T>(string name, bool isTrigger) where T : Collider
	{
		int num = triggerNames.IndexOf(name);
		if (num >= 0)
		{
			TriggerCallback triggerCallback = triggerCallbacks.get_Item(num);
			if (triggerCallback.collider.GetType() != typeof(T))
			{
				ExternalManager.Destroy(triggerCallback.collider);
				triggerCallback.collider = triggerCallback.gameObject.AddComponent<T>();
				triggerCallback.collider.isTrigger = isTrigger;
			}
			return (T)triggerCallback.collider;
		}
		Transform transform = null;
		transform = ((!string.IsNullOrEmpty(name)) ? base.transform.Find(name) : base.transform);
		if (transform != null)
		{
			if (string.IsNullOrEmpty(name))
			{
				triggerNames.Add(null);
			}
			else
			{
				triggerNames.Add(transform.name);
			}
			TriggerCallback triggerCallback2 = transform.gameObject.GetComponent<TriggerCallback>();
			if (triggerCallback2 == null)
			{
				triggerCallback2 = transform.gameObject.AddComponent<TriggerCallback>();
				T val = transform.gameObject.GetComponent<T>();
				if (val == null)
				{
					Collider component = transform.gameObject.GetComponent<Collider>();
					if (component != null)
					{
						ExternalManager.Destroy(component);
					}
					val = transform.gameObject.AddComponent<T>();
					val.isTrigger = isTrigger;
				}
				triggerCallback2.collider = val;
			}
			triggerCallbacks.Add(triggerCallback2);
			return (T)triggerCallback2.collider;
		}
		MJLog.LogError("AddTrigger name is dont exist: {0}", name, ELogModule.WorldItem);
		return null;
	}

	public void RemoveCollider(string name)
	{
		int num = triggerNames.IndexOf(name);
		if (num >= 0)
		{
			ExternalManager.Destroy(triggerCallbacks.get_Item(num).collider);
			triggerNames.RemoveAt(num);
			triggerCallbacks.RemoveAt(num);
		}
	}

	public void ActiveCollider(string name, bool isActive)
	{
		int num = triggerNames.IndexOf(name);
		TriggerCallback triggerCallback = triggerCallbacks.get_Item(num);
		if (triggerCallback != null)
		{
			triggerCallback.enabled = isActive;
		}
	}

	public void ActiveAllCollider(bool isActive)
	{
		try
		{
			for (int i = 0; i < triggerCallbacks.Count; i++)
			{
				triggerCallbacks.get_Item(i).enabled = isActive;
				triggerCallbacks.get_Item(i).collider.enabled = isActive;
			}
		}
		catch (Exception)
		{
			MJLog.LogError("{0}物体的ModelControl 存在空的TriggerCallback", gameObject.name, ELogModule.WorldItem);
		}
	}

	private void FreeAllCollider()
	{
		try
		{
			for (int i = 0; i < triggerCallbacks.Count; i++)
			{
				triggerCallbacks.get_Item(i).OnFree();
			}
		}
		catch (Exception)
		{
			MJLog.LogError("{0}物体的ModelControl 存在空的TriggerCallback", gameObject.name, ELogModule.WorldItem);
		}
	}

	public Collider GetCollider(string name)
	{
		int num = triggerNames.IndexOf(name);
		if (num >= 0)
		{
			return triggerCallbacks.get_Item(num).collider;
		}
		if (name == null)
		{
			if (triggerCallbacks.Count > 0)
			{
				return triggerCallbacks.get_Item(0).collider;
			}
			return null;
		}
		return null;
	}

	private TriggerCallback GetTriggerCallback(string name)
	{
		int num = triggerNames.IndexOf(name);
		if (num >= 0)
		{
			return triggerCallbacks.get_Item(num);
		}
		if (name == null)
		{
			if (triggerCallbacks.Count > 0)
			{
				return triggerCallbacks.get_Item(0);
			}
			return null;
		}
		return null;
	}

	public Collider GetCollider(int colliderIndex)
	{
		if (triggerCallbacks.Count > colliderIndex)
		{
			return triggerCallbacks.get_Item(colliderIndex).collider;
		}
		return null;
	}

	public bool HasCollier()
	{
		foreach (TriggerCallback triggerCallback in triggerCallbacks)
		{
			if (!triggerCallback.collider.isTrigger)
			{
				return true;
			}
		}
		return false;
	}

	public void GetAllCollider(Action<Collider, int> callback)
	{
		for (int i = 0; i < triggerCallbacks.Count; i++)
		{
			if (triggerCallbacks.get_Item(i) == null)
			{
				MJLog.LogError("[{0}]物体的ModelControl 存在空的TriggerCallback", gameObject.name, ELogModule.WorldItem);
			}
			else if ((object)triggerCallbacks.get_Item(i).collider == null)
			{
				MJLog.LogError("Trigger Callback 存在空引用. GameObject: {0}", gameObject.name, ELogModule.WorldItem);
			}
			else
			{
				callback(triggerCallbacks.get_Item(i).collider, i);
			}
		}
	}

	public void GetAllCollider(Action<Collider> callback)
	{
		for (int i = 0; i < triggerCallbacks.Count; i++)
		{
			if (triggerCallbacks.get_Item(i) == null)
			{
				MJLog.LogError("[{0}]物体的ModelControl 存在空的TriggerCallback", gameObject.name, ELogModule.WorldItem);
			}
			else
			{
				callback(triggerCallbacks.get_Item(i).collider);
			}
		}
	}

	public void GetAllColliders(List<Collider> colliders)
	{
		for (int i = 0; i < triggerCallbacks.Count; i++)
		{
			if (triggerCallbacks.get_Item(i) == null)
			{
				MJLog.LogError("[{0}]物体的ModelControl 存在空的TriggerCallback", gameObject.name, ELogModule.WorldItem);
			}
			else
			{
				colliders?.Add(triggerCallbacks.get_Item(i).collider);
			}
		}
	}

	public void AddTriggerEnterHandler(string name, Action<Collider> callback)
	{
		TriggerCallback triggerCallback = GetTriggerCallback(name);
		if (triggerCallback != null)
		{
			triggerCallback.AddTriggerEnter(callback);
		}
	}

	public void RemoveTriggerEnterHandler(string name, Action<Collider> callback)
	{
		TriggerCallback triggerCallback = GetTriggerCallback(name);
		if (triggerCallback != null)
		{
			triggerCallback.RemoveTriggerEnter(callback);
		}
	}

	public void AddTriggerExitHandler(string name, Action<Collider> callback)
	{
		TriggerCallback triggerCallback = GetTriggerCallback(name);
		if (triggerCallback != null)
		{
			triggerCallback.AddTriggerExit(callback);
		}
	}

	public void RemoveTriggerExitHandler(string name, Action<Collider> callback)
	{
		TriggerCallback triggerCallback = GetTriggerCallback(name);
		if (triggerCallback != null)
		{
			triggerCallback.RemoveTriggerExit(callback);
		}
	}

	public void AddTriggerStayHandler(string name, Action<Collider> callback)
	{
		TriggerCallback triggerCallback = GetTriggerCallback(name);
		if (triggerCallback != null)
		{
			triggerCallback.AddTriggerStay(callback);
		}
	}

	public void RemoveTriggerStayHandler(string name, Action<Collider> callback)
	{
		TriggerCallback triggerCallback = GetTriggerCallback(name);
		if (triggerCallback != null)
		{
			triggerCallback.RemoveTriggerStay(callback);
		}
	}

	public void AddCollisionProbeEnterHandler(string name, bool isTrigger, ECollisionMask collisionMask, Action<ICollisionProbe> detectorCb)
	{
		TriggerCallback triggerCallback = GetTriggerCallback(name);
		if (triggerCallback != null)
		{
			triggerCallback.AddCollisionProbeEnter(collisionMask, isTrigger, detectorCb);
		}
	}

	public void RemoveCollisionProbeEnterHandler(string name, ECollisionMask collisionMask, Action<ICollisionProbe> probeCb)
	{
		TriggerCallback triggerCallback = GetTriggerCallback(name);
		if (triggerCallback != null)
		{
			triggerCallback.RemoveCollisionProbeEnter(collisionMask, probeCb);
		}
	}

	public void AddCollisionProbeExitHandler(string name, bool isTrigger, ECollisionMask collisionMask, Action<ICollisionProbe> probeCb)
	{
		TriggerCallback triggerCallback = GetTriggerCallback(name);
		if (triggerCallback != null)
		{
			triggerCallback.AddCollisionProbeExit(collisionMask, isTrigger, probeCb);
		}
	}

	public void RemoveCollisionProbeExitHandler(string name, ECollisionMask collisionMask, Action<ICollisionProbe> probeCb)
	{
		TriggerCallback triggerCallback = GetTriggerCallback(name);
		if (triggerCallback != null)
		{
			triggerCallback.RemoveCollisionProbeExit(collisionMask, probeCb);
		}
	}

	public void AddCollisionProbeStayHandler(string name, bool isTrigger, ECollisionMask collisionMask, Action<ICollisionProbe> probeCb)
	{
		TriggerCallback triggerCallback = GetTriggerCallback(name);
		if (triggerCallback != null)
		{
			triggerCallback.AddCollisionProbeStay(collisionMask, isTrigger, probeCb);
		}
	}

	public void RemoveCollisionProbeStayHandler(string name, ECollisionMask collisionMask, Action<ICollisionProbe> probeCb)
	{
		TriggerCallback triggerCallback = GetTriggerCallback(name);
		if (triggerCallback != null)
		{
			triggerCallback.RemoveCollisionProbeStay(collisionMask, probeCb);
		}
	}

	public Collider GetContainsPointCollider(Vector3 targetPos)
	{
		for (int i = 0; i < triggerCallbacks.Count; i++)
		{
			if (triggerCallbacks.get_Item(i) == null)
			{
				MJLog.LogError("[{0}]物体的ModelControl 存在空的TriggerCallback", gameObject.name, ELogModule.WorldItem);
				continue;
			}
			Collider collider = triggerCallbacks.get_Item(i).collider;
			if (collider != null && collider.bounds.Contains(targetPos))
			{
				return collider;
			}
		}
		return null;
	}

	public void EnableScreenVFX()
	{
		for (int i = 0; i < itemEffectControls.Count; i++)
		{
			itemEffectControls.get_Item(i).SetScreenVFXOn(isOn: true);
		}
		for (int j = 0; j < m_ScreenVFXNodesFromStaticEffectControl.Count; j++)
		{
			m_ScreenVFXNodesFromStaticEffectControl.get_Item(j).gameObject.SetActive(value: true);
		}
	}

	public void DisableScreenVFX()
	{
		for (int i = 0; i < itemEffectControls.Count; i++)
		{
			itemEffectControls.get_Item(i).SetScreenVFXOn(isOn: false);
		}
		for (int j = 0; j < m_ScreenVFXNodesFromStaticEffectControl.Count; j++)
		{
			m_ScreenVFXNodesFromStaticEffectControl.get_Item(j).gameObject.SetActive(value: false);
		}
	}

	public IReadOnlyList<Renderer> GetScanLightRenderers()
	{
		if (m_RenderersNeedScanLight != null && m_RenderersNeedScanLight.Count > 0)
		{
			return m_RenderersNeedScanLight;
		}
		return null;
	}
}
