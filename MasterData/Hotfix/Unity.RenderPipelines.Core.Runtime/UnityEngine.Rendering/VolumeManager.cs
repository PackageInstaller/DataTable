using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace UnityEngine.Rendering;

public sealed class VolumeManager
{
	internal static bool needIsolationFilteredByRenderer = false;

	private static Type[] s_BaseComponentTypes = Array.Empty<Type>();

	private static bool s_BaseComponentTypesConfigured;

	private static readonly object s_BaseComponentTypesLock = new object();

	private static readonly Lazy<VolumeManager> s_Instance = new Lazy<VolumeManager>(() => new VolumeManager());

	private const int k_MaxLayerCount = 32;

	private readonly Dictionary<int, List<Volume>> m_SortedVolumes;

	private readonly List<Volume> m_Volumes;

	private readonly Dictionary<int, bool> m_SortNeeded;

	private readonly List<VolumeComponent> m_ComponentsDefaultState;

	private readonly List<Collider> m_TempColliders;

	public int UpdateInterval = 1;

	public static VolumeManager instance => s_Instance.Value;

	public VolumeStack stack { get; private set; }

	public IEnumerable<Type> baseComponentTypes { get; private set; }

	public void AddBaseComponentTypes(IEnumerable<Type> componentTypes)
	{
		if (componentTypes == null)
		{
			throw new ArgumentNullException("componentTypes");
		}
		lock (s_BaseComponentTypesLock)
		{
			HashSet<Type> hashSet = new HashSet<Type>(s_BaseComponentTypes);
			foreach (Type componentType in componentTypes)
			{
				if (!(componentType == null) && !componentType.IsAbstract && typeof(VolumeComponent).IsAssignableFrom(componentType))
				{
					hashSet.Add(componentType);
				}
			}
			s_BaseComponentTypes = hashSet.ToArray();
			s_BaseComponentTypesConfigured = true;
		}
		RefreshBaseTypesFromConfiguredList();
	}

	private VolumeManager()
	{
		m_SortedVolumes = new Dictionary<int, List<Volume>>();
		m_Volumes = new List<Volume>();
		m_SortNeeded = new Dictionary<int, bool>();
		m_TempColliders = new List<Collider>(8);
		m_ComponentsDefaultState = new List<VolumeComponent>();
		ReloadBaseTypes();
		stack = CreateStack();
	}

	public VolumeStack CreateStack()
	{
		VolumeStack volumeStack = new VolumeStack();
		volumeStack.Reload(baseComponentTypes);
		return volumeStack;
	}

	public void DestroyStack(VolumeStack stack)
	{
		stack.Dispose();
	}

	private void ReloadBaseTypes()
	{
		RefreshBaseTypesFromConfiguredList();
	}

	private void RefreshBaseTypesFromConfiguredList()
	{
		m_ComponentsDefaultState.Clear();
		baseComponentTypes = (s_BaseComponentTypesConfigured ? s_BaseComponentTypes : Array.Empty<Type>());
		foreach (Type baseComponentType in baseComponentTypes)
		{
			VolumeComponent item = (VolumeComponent)ScriptableObject.CreateInstance(baseComponentType);
			m_ComponentsDefaultState.Add(item);
		}
		if (stack != null)
		{
			stack.Reload(baseComponentTypes);
		}
	}

	public void Register(Volume volume, int layer)
	{
		m_Volumes.Add(volume);
		foreach (KeyValuePair<int, List<Volume>> sortedVolume in m_SortedVolumes)
		{
			if ((sortedVolume.Key & (1 << layer)) != 0)
			{
				sortedVolume.Value.Add(volume);
			}
		}
		SetLayerDirty(layer);
	}

	public void Unregister(Volume volume, int layer)
	{
		m_Volumes.Remove(volume);
		foreach (KeyValuePair<int, List<Volume>> sortedVolume in m_SortedVolumes)
		{
			if ((sortedVolume.Key & (1 << layer)) != 0)
			{
				sortedVolume.Value.Remove(volume);
			}
		}
	}

	public bool IsComponentActiveInMask<T>(LayerMask layerMask) where T : VolumeComponent
	{
		int value = layerMask.value;
		foreach (KeyValuePair<int, List<Volume>> sortedVolume in m_SortedVolumes)
		{
			if (sortedVolume.Key != value)
			{
				continue;
			}
			foreach (Volume item in sortedVolume.Value)
			{
				if (item.enabled && !(item.profileRef == null) && item.profileRef.TryGet<T>(out var component) && component.active)
				{
					return true;
				}
			}
		}
		return false;
	}

	internal void SetLayerDirty(int layer)
	{
		foreach (KeyValuePair<int, List<Volume>> sortedVolume in m_SortedVolumes)
		{
			int key = sortedVolume.Key;
			if ((key & (1 << layer)) != 0)
			{
				m_SortNeeded.set_Item(key, true);
			}
		}
	}

	internal void UpdateVolumeLayer(Volume volume, int prevLayer, int newLayer)
	{
		Unregister(volume, prevLayer);
		Register(volume, newLayer);
	}

	private void OverrideData(VolumeStack stack, List<VolumeComponent> components, float interpFactor)
	{
		foreach (VolumeComponent component2 in components)
		{
			VolumeComponent component = stack.GetComponent(component2.GetType());
			component.active = component2.active;
			if (component.active)
			{
				component2.Override(component, interpFactor);
			}
		}
	}

	private void ReplaceData(VolumeStack stack, List<VolumeComponent> components)
	{
		foreach (VolumeComponent component2 in components)
		{
			VolumeComponent component = stack.GetComponent(component2.GetType());
			int count = component2.parameters.Count;
			for (int i = 0; i < count; i++)
			{
				component.parameters.get_Item(i).SetValue(component2.parameters.get_Item(i));
			}
		}
	}

	[Conditional("UNITY_EDITOR")]
	public void CheckBaseTypes()
	{
		if (m_ComponentsDefaultState == null || (m_ComponentsDefaultState.Count > 0 && m_ComponentsDefaultState.get_Item(0) == null))
		{
			ReloadBaseTypes();
		}
	}

	[Conditional("UNITY_EDITOR")]
	public void CheckStack(VolumeStack stack)
	{
		Dictionary<Type, VolumeComponent> components = stack.components;
		if (components == null)
		{
			stack.Reload(baseComponentTypes);
			return;
		}
		foreach (KeyValuePair<Type, VolumeComponent> item in components)
		{
			if (item.Key == null || item.Value == null)
			{
				stack.Reload(baseComponentTypes);
				break;
			}
		}
	}

	public void Update(Transform trigger, LayerMask layerMask)
	{
		Update(stack, trigger, layerMask);
	}

	public void Update(VolumeStack stack, Transform trigger, LayerMask layerMask)
	{
		ReplaceData(stack, m_ComponentsDefaultState);
		bool flag = trigger == null;
		Vector3 vector = (flag ? Vector3.zero : trigger.position);
		List<Volume> list = GrabVolumes(layerMask);
		Camera component = null;
		if (!flag)
		{
			trigger.TryGetComponent<Camera>(out component);
		}
		foreach (Volume item in list)
		{
			if (item == null || !item.enabled || item.profileRef == null || item.weight <= 0f)
			{
				continue;
			}
			if (item.isGlobal)
			{
				OverrideData(stack, item.profileRef.components, Mathf.Clamp01(item.weight));
			}
			else
			{
				if (flag)
				{
					continue;
				}
				List<Collider> tempColliders = m_TempColliders;
				item.GetComponents(tempColliders);
				if (tempColliders.Count == 0)
				{
					continue;
				}
				float num = float.PositiveInfinity;
				foreach (Collider item2 in tempColliders)
				{
					if (item2.enabled)
					{
						float sqrMagnitude = (item2.ClosestPoint(vector) - vector).sqrMagnitude;
						if (sqrMagnitude < num)
						{
							num = sqrMagnitude;
						}
					}
				}
				tempColliders.Clear();
				float num2 = item.blendDistance * item.blendDistance;
				if (!(num > num2))
				{
					float num3 = 1f;
					if (num2 > 0f)
					{
						num3 = 1f - num / num2;
					}
					OverrideData(stack, item.profileRef.components, num3 * Mathf.Clamp01(item.weight));
				}
			}
		}
	}

	private List<Volume> GrabVolumes(LayerMask mask)
	{
		if (!m_SortedVolumes.TryGetValue(mask, out var value))
		{
			value = new List<Volume>();
			foreach (Volume volume in m_Volumes)
			{
				if (((int)mask & (1 << volume.gameObject.layer)) != 0)
				{
					value.Add(volume);
					m_SortNeeded.set_Item((int)mask, true);
				}
			}
			m_SortedVolumes.Add(mask, value);
		}
		if (m_SortNeeded.TryGetValue(mask, out var value2) & value2)
		{
			m_SortNeeded.set_Item((int)mask, false);
			SortByPriority(value);
		}
		return value;
	}

	private static void SortByPriority(List<Volume> volumes)
	{
		for (int i = 1; i < volumes.Count; i++)
		{
			Volume volume = volumes.get_Item(i);
			int num = i - 1;
			while (num >= 0 && volumes.get_Item(num).priority > volume.priority)
			{
				volumes.set_Item(num + 1, volumes.get_Item(num));
				num--;
			}
			volumes.set_Item(num + 1, volume);
		}
	}

	private static bool IsVolumeRenderedByCamera(Volume volume, Camera camera)
	{
		/*Error: Unknown opcode: 0x24*/;
	}
}
