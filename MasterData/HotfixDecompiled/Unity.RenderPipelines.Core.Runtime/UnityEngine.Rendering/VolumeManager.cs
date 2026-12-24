namespace UnityEngine.Rendering
{
	public sealed class VolumeManager
	{
		private static readonly Lazy<VolumeManager> s_Instance = new Lazy<VolumeManager>(() => new VolumeManager());

		private static readonly Dictionary<Type, List<(string, Type)>> s_SupportedVolumeComponentsForRenderPipeline = new Dictionary<Type, List<(string, Type)>>();

		private const int k_MaxLayerCount = 32;

		private readonly Dictionary<int, List<Volume>> m_SortedVolumes;

		private readonly List<Volume> m_Volumes;

		private readonly Dictionary<int, bool> m_SortNeeded;

		private readonly List<VolumeComponent> m_ComponentsDefaultState;

		private readonly List<Collider> m_TempColliders;

		private VolumeStack m_DefaultStack;

		private readonly HashSet<VolumeStack> m_Stacks = new HashSet<VolumeStack>();

		public static VolumeManager instance
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(624))
				{
					return WrappersManagerImpl.GetPatch(624).__Gen_Wrap_246();
				}
				return s_Instance.Value;
			}
		}

		public VolumeStack stack { get; set; }

		[Obsolete("Please use baseComponentTypeArray instead.")]
		public IEnumerable<Type> baseComponentTypes
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1730))
				{
					return WrappersManagerImpl.GetPatch(1730).__Gen_Wrap_669(this);
				}
				return baseComponentTypeArray;
			}
			private set
			{
				if (WrappersManagerImpl.IsPatched(1732))
				{
					WrappersManagerImpl.GetPatch(1732).__Gen_Wrap_7(this, value);
				}
				else
				{
					baseComponentTypeArray = value.ToArray();
				}
			}
		}

		public Type[] baseComponentTypeArray { get; private set; }

		internal static List<(string, Type)> GetSupportedVolumeComponents(Type currentPipelineType)
		{
			if (WrappersManagerImpl.IsPatched(1734))
			{
				return WrappersManagerImpl.GetPatch(1734).__Gen_Wrap_672(currentPipelineType);
			}
			if (s_SupportedVolumeComponentsForRenderPipeline.TryGetValue(currentPipelineType, out var value))
			{
				return value;
			}
			value = FilterVolumeComponentTypes(instance.baseComponentTypeArray, currentPipelineType);
			s_SupportedVolumeComponentsForRenderPipeline[currentPipelineType] = value;
			return value;
		}

		private static List<(string, Type)> FilterVolumeComponentTypes(Type[] types, Type currentPipelineType)
		{
			if (WrappersManagerImpl.IsPatched(1735))
			{
				return WrappersManagerImpl.GetPatch(1735).__Gen_Wrap_671(types, currentPipelineType);
			}
			List<(string, Type)> list = new List<(string, Type)>();
			foreach (Type type in types)
			{
				string text = string.Empty;
				object[] customAttributes = type.GetCustomAttributes(inherit: false);
				bool flag = false;
				object[] array = customAttributes;
				foreach (object obj in array)
				{
					if (!(obj is VolumeComponentMenu volumeComponentMenu))
					{
						if (obj is HideInInspector || obj is ObsoleteAttribute)
						{
							flag = true;
						}
						continue;
					}
					text = volumeComponentMenu.menu;
					if (volumeComponentMenu is VolumeComponentMenuForRenderPipeline volumeComponentMenuForRenderPipeline)
					{
						flag |= !volumeComponentMenuForRenderPipeline.pipelineTypes.Contains(currentPipelineType);
					}
				}
				if (!flag)
				{
					if (string.IsNullOrEmpty(text))
					{
						text = type.Name;
					}
					list.Add((text, type));
				}
			}
			return list.OrderBy(((string, Type) tuple) => tuple.Item1).ToList();
		}

		internal VolumeComponent GetDefaultVolumeComponent(Type volumeComponentType)
		{
			if (WrappersManagerImpl.IsPatched(1743))
			{
				return WrappersManagerImpl.GetPatch(1743).__Gen_Wrap_247(this, volumeComponentType);
			}
			foreach (VolumeComponent item in m_ComponentsDefaultState)
			{
				if (item.GetType() == volumeComponentType)
				{
					return item;
				}
			}
			return null;
		}

		public static void RefreshComponentTypes()
		{
			if (WrappersManagerImpl.IsPatched(1744))
			{
				WrappersManagerImpl.GetPatch(1744).__Gen_Wrap_36();
				return;
			}
			CoreUtils.InvalidateAssemblyTypeCache();
			s_SupportedVolumeComponentsForRenderPipeline.Clear();
			if (!s_Instance.IsValueCreated)
			{
				return;
			}
			VolumeManager value = s_Instance.Value;
			value.ReloadBaseTypes();
			foreach (VolumeStack stack in value.m_Stacks)
			{
				stack.Reload(value.m_ComponentsDefaultState);
			}
		}

		internal void UnregisterStack(VolumeStack volumeStack)
		{
			if (WrappersManagerImpl.IsPatched(1748))
			{
				WrappersManagerImpl.GetPatch(1748).__Gen_Wrap_7(this, volumeStack);
			}
			else
			{
				m_Stacks.Remove(volumeStack);
			}
		}

		private VolumeManager()
		{
			m_SortedVolumes = new Dictionary<int, List<Volume>>();
			m_Volumes = new List<Volume>();
			m_SortNeeded = new Dictionary<int, bool>();
			m_TempColliders = new List<Collider>(8);
			m_ComponentsDefaultState = new List<VolumeComponent>();
			ReloadBaseTypes();
			m_DefaultStack = CreateStack();
			stack = m_DefaultStack;
		}

		public VolumeStack CreateStack()
		{
			if (WrappersManagerImpl.IsPatched(1749))
			{
				return WrappersManagerImpl.GetPatch(1749).__Gen_Wrap_674(this);
			}
			VolumeStack volumeStack = new VolumeStack(this);
			volumeStack.Reload(m_ComponentsDefaultState);
			m_Stacks.Add(volumeStack);
			return volumeStack;
		}

		public void ResetMainStack()
		{
			if (WrappersManagerImpl.IsPatched(1750))
			{
				WrappersManagerImpl.GetPatch(1750).__Gen_Wrap_12(this);
			}
			else
			{
				stack = m_DefaultStack;
			}
		}

		public void DestroyStack(VolumeStack stack)
		{
			if (WrappersManagerImpl.IsPatched(1752))
			{
				WrappersManagerImpl.GetPatch(1752).__Gen_Wrap_7(this, stack);
			}
			else
			{
				stack.Dispose();
			}
		}

		private void ReloadBaseTypes()
		{
			if (WrappersManagerImpl.IsPatched(1745))
			{
				WrappersManagerImpl.GetPatch(1745).__Gen_Wrap_12(this);
				return;
			}
			foreach (VolumeComponent item2 in m_ComponentsDefaultState)
			{
				CoreUtils.Destroy(item2);
			}
			m_ComponentsDefaultState.Clear();
			baseComponentTypeArray = (from t in CoreUtils.GetAllTypesDerivedFrom<VolumeComponent>()
				where !t.IsAbstract
				select t).ToArray();
			BindingFlags bindingAttr = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
			Type[] array = baseComponentTypeArray;
			foreach (Type obj in array)
			{
				obj.GetMethod("Init", bindingAttr)?.Invoke(null, null);
				VolumeComponent item = (VolumeComponent)ScriptableObject.CreateInstance(obj);
				m_ComponentsDefaultState.Add(item);
			}
		}

		public void Register(Volume volume, int layer)
		{
			if (WrappersManagerImpl.IsPatched(1704))
			{
				WrappersManagerImpl.GetPatch(1704).__Gen_Wrap_45(this, volume, layer);
				return;
			}
			m_Volumes.Add(volume);
			foreach (KeyValuePair<int, List<Volume>> sortedVolume in m_SortedVolumes)
			{
				if ((sortedVolume.Key & (1 << layer)) != 0 && !sortedVolume.Value.Contains(volume))
				{
					sortedVolume.Value.Add(volume);
				}
			}
			SetLayerDirty(layer);
		}

		public void Unregister(Volume volume, int layer)
		{
			if (WrappersManagerImpl.IsPatched(1707))
			{
				WrappersManagerImpl.GetPatch(1707).__Gen_Wrap_45(this, volume, layer);
				return;
			}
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
			if (WrappersManagerImpl.IsPatched(1705))
			{
				WrappersManagerImpl.GetPatch(1705).__Gen_Wrap_53(this, layer);
				return;
			}
			foreach (KeyValuePair<int, List<Volume>> sortedVolume in m_SortedVolumes)
			{
				int key = sortedVolume.Key;
				if ((key & (1 << layer)) != 0)
				{
					m_SortNeeded[key] = true;
				}
			}
		}

		internal void UpdateVolumeLayer(Volume volume, int prevLayer, int newLayer)
		{
			if (WrappersManagerImpl.IsPatched(1710))
			{
				WrappersManagerImpl.GetPatch(1710).__Gen_Wrap_79(this, volume, prevLayer, newLayer);
				return;
			}
			Unregister(volume, prevLayer);
			Register(volume, newLayer);
		}

		private void OverrideData(VolumeStack stack, List<VolumeComponent> components, float interpFactor)
		{
			if (WrappersManagerImpl.IsPatched(1754))
			{
				WrappersManagerImpl.GetPatch(1754).__Gen_Wrap_675(this, stack, components, interpFactor);
				return;
			}
			int count = components.Count;
			for (int i = 0; i < count; i++)
			{
				VolumeComponent volumeComponent = components[i];
				if (volumeComponent.active)
				{
					VolumeComponent component = stack.GetComponent(volumeComponent.GetType());
					volumeComponent.Override(component, interpFactor);
				}
			}
		}

		internal void ReplaceData(VolumeStack stack)
		{
			if (WrappersManagerImpl.IsPatched(1755))
			{
				WrappersManagerImpl.GetPatch(1755).__Gen_Wrap_7(this, stack);
				return;
			}
			(VolumeParameter, VolumeParameter)[] defaultParameters = stack.defaultParameters;
			int num = defaultParameters.Length;
			for (int i = 0; i < num; i++)
			{
				(VolumeParameter, VolumeParameter) tuple = defaultParameters[i];
				VolumeParameter item = tuple.Item1;
				item.overrideState = false;
				item.SetValue(tuple.Item2);
			}
		}

		[Conditional("UNITY_EDITOR")]
		public void CheckBaseTypes()
		{
			if (WrappersManagerImpl.IsPatched(1756))
			{
				WrappersManagerImpl.GetPatch(1756).__Gen_Wrap_12(this);
			}
			else if (m_ComponentsDefaultState == null || (m_ComponentsDefaultState.Count > 0 && m_ComponentsDefaultState[0] == null))
			{
				ReloadBaseTypes();
			}
		}

		[Conditional("UNITY_EDITOR")]
		public void CheckStack(VolumeStack stack)
		{
			if (WrappersManagerImpl.IsPatched(1757))
			{
				WrappersManagerImpl.GetPatch(1757).__Gen_Wrap_7(this, stack);
				return;
			}
			Dictionary<Type, VolumeComponent> components = stack.components;
			if (components == null)
			{
				stack.Reload(m_ComponentsDefaultState);
				return;
			}
			foreach (KeyValuePair<Type, VolumeComponent> item in components)
			{
				if (item.Key == null || item.Value == null)
				{
					stack.Reload(m_ComponentsDefaultState);
					break;
				}
			}
		}

		private bool CheckUpdateRequired(VolumeStack stack)
		{
			if (WrappersManagerImpl.IsPatched(1758))
			{
				return WrappersManagerImpl.GetPatch(1758).__Gen_Wrap_60(this, stack);
			}
			if (m_Volumes.Count == 0)
			{
				if (stack.requiresReset)
				{
					stack.requiresReset = false;
					return true;
				}
				return false;
			}
			stack.requiresReset = true;
			return true;
		}

		[IDTag(1)]
		public void Update(Transform trigger, LayerMask layerMask)
		{
			if (WrappersManagerImpl.IsPatched(1759))
			{
				WrappersManagerImpl.GetPatch(1759).__Gen_Wrap_678(this, trigger, layerMask);
			}
			else
			{
				Update(stack, trigger, layerMask);
			}
		}

		[IDTag(0)]
		public void Update(VolumeStack stack, Transform trigger, LayerMask layerMask)
		{
			if (WrappersManagerImpl.IsPatched(1760))
			{
				WrappersManagerImpl.GetPatch(1760).__Gen_Wrap_677(this, stack, trigger, layerMask);
			}
			else
			{
				if (!CheckUpdateRequired(stack))
				{
					return;
				}
				ReplaceData(stack);
				bool flag = trigger == null;
				Vector3 vector = (flag ? Vector3.zero : trigger.position);
				List<Volume> list = GrabVolumes(layerMask);
				Camera component = null;
				if (!flag)
				{
					trigger.TryGetComponent<Camera>(out component);
				}
				int count = list.Count;
				for (int i = 0; i < count; i++)
				{
					Volume volume = list[i];
					if (volume == null || !volume.enabled || volume.profileRef == null || volume.weight <= 0f)
					{
						continue;
					}
					if (volume.isGlobal)
					{
						OverrideData(stack, volume.profileRef.components, Mathf.Clamp01(volume.weight));
					}
					else
					{
						if (flag)
						{
							continue;
						}
						List<Collider> tempColliders = m_TempColliders;
						volume.GetComponents(tempColliders);
						if (tempColliders.Count == 0)
						{
							continue;
						}
						float num = float.PositiveInfinity;
						int count2 = tempColliders.Count;
						for (int j = 0; j < count2; j++)
						{
							Collider collider = tempColliders[j];
							if (collider.enabled)
							{
								float sqrMagnitude = (collider.ClosestPoint(vector) - vector).sqrMagnitude;
								if (sqrMagnitude < num)
								{
									num = sqrMagnitude;
								}
							}
						}
						tempColliders.Clear();
						float num2 = volume.blendDistance * volume.blendDistance;
						if (!(num > num2))
						{
							float num3 = 1f;
							if (num2 > 0f)
							{
								num3 = 1f - num / num2;
							}
							OverrideData(stack, volume.profileRef.components, num3 * Mathf.Clamp01(volume.weight));
						}
					}
				}
			}
		}

		public Volume[] GetVolumes(LayerMask layerMask)
		{
			if (WrappersManagerImpl.IsPatched(1763))
			{
				return WrappersManagerImpl.GetPatch(1763).__Gen_Wrap_680(this, layerMask);
			}
			List<Volume> list = GrabVolumes(layerMask);
			list.RemoveAll((Volume v) => v == null);
			return list.ToArray();
		}

		private List<Volume> GrabVolumes(LayerMask mask)
		{
			if (WrappersManagerImpl.IsPatched(1761))
			{
				return WrappersManagerImpl.GetPatch(1761).__Gen_Wrap_676(this, mask);
			}
			if (!m_SortedVolumes.TryGetValue(mask, out var value))
			{
				value = new List<Volume>();
				int count = m_Volumes.Count;
				for (int i = 0; i < count; i++)
				{
					Volume volume = m_Volumes[i];
					if (!(volume == null) && ((int)mask & (1 << volume.gameObject.layer)) != 0)
					{
						value.Add(volume);
						m_SortNeeded[mask] = true;
					}
				}
				m_SortedVolumes.Add(mask, value);
			}
			if (m_SortNeeded.TryGetValue(mask, out var value2) & value2)
			{
				m_SortNeeded[mask] = false;
				SortByPriority(value);
			}
			return value;
		}

		private static void SortByPriority(List<Volume> volumes)
		{
			if (WrappersManagerImpl.IsPatched(1762))
			{
				WrappersManagerImpl.GetPatch(1762).__Gen_Wrap_12(volumes);
				return;
			}
			for (int i = 1; i < volumes.Count; i++)
			{
				Volume volume = volumes[i];
				int num = i - 1;
				while (num >= 0 && volumes[num].priority > volume.priority)
				{
					volumes[num + 1] = volumes[num];
					num--;
				}
				volumes[num + 1] = volume;
			}
		}

		private static bool IsVolumeRenderedByCamera(Volume volume, Camera camera)
		{
			if (WrappersManagerImpl.IsPatched(1764))
			{
				return WrappersManagerImpl.GetPatch(1764).__Gen_Wrap_60(volume, camera);
			}
			return true;
		}
	}
}
