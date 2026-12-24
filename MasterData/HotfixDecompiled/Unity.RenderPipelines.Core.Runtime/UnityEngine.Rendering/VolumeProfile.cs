namespace UnityEngine.Rendering
{
	public sealed class VolumeProfile : ScriptableObject
	{
		public List<VolumeComponent> components = new List<VolumeComponent>();

		[NonSerialized]
		public bool isDirty = true;

		private void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(1813))
			{
				WrappersManagerImpl.GetPatch(1813).__Gen_Wrap_12(this);
				return;
			}
			components.RemoveAll((VolumeComponent x) => x == null);
		}

		internal void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(1817))
			{
				WrappersManagerImpl.GetPatch(1817).__Gen_Wrap_12(this);
			}
			else
			{
				if (components == null)
				{
					return;
				}
				for (int i = 0; i < components.Count; i++)
				{
					if (components[i] != null)
					{
						components[i].Release();
					}
				}
			}
		}

		public void Reset()
		{
			if (WrappersManagerImpl.IsPatched(1818))
			{
				WrappersManagerImpl.GetPatch(1818).__Gen_Wrap_12(this);
			}
			else
			{
				isDirty = true;
			}
		}

		public T Add<T>(bool overrides = false) where T : VolumeComponent
		{
			return (T)Add(typeof(T), overrides);
		}

		public VolumeComponent Add(Type type, bool overrides = false)
		{
			if (WrappersManagerImpl.IsPatched(1819))
			{
				return WrappersManagerImpl.GetPatch(1819).__Gen_Wrap_690(this, type, overrides);
			}
			if (Has(type))
			{
				throw new InvalidOperationException("Component already exists in the volume");
			}
			VolumeComponent volumeComponent = (VolumeComponent)ScriptableObject.CreateInstance(type);
			volumeComponent.SetAllOverridesTo(overrides);
			components.Add(volumeComponent);
			isDirty = true;
			return volumeComponent;
		}

		public void Remove<T>() where T : VolumeComponent
		{
			Remove(typeof(T));
		}

		public void Remove(Type type)
		{
			if (WrappersManagerImpl.IsPatched(1821))
			{
				WrappersManagerImpl.GetPatch(1821).__Gen_Wrap_7(this, type);
				return;
			}
			int num = -1;
			for (int i = 0; i < components.Count; i++)
			{
				if (components[i].GetType() == type)
				{
					num = i;
					break;
				}
			}
			if (num >= 0)
			{
				components.RemoveAt(num);
				isDirty = true;
			}
		}

		public bool Has<T>() where T : VolumeComponent
		{
			return Has(typeof(T));
		}

		public bool Has(Type type)
		{
			if (WrappersManagerImpl.IsPatched(1820))
			{
				return WrappersManagerImpl.GetPatch(1820).__Gen_Wrap_60(this, type);
			}
			foreach (VolumeComponent component in components)
			{
				if (component.GetType() == type)
				{
					return true;
				}
			}
			return false;
		}

		public bool HasSubclassOf(Type type)
		{
			if (WrappersManagerImpl.IsPatched(1822))
			{
				return WrappersManagerImpl.GetPatch(1822).__Gen_Wrap_60(this, type);
			}
			foreach (VolumeComponent component in components)
			{
				if (component.GetType().IsSubclassOf(type))
				{
					return true;
				}
			}
			return false;
		}

		public bool TryGet<T>(out T component) where T : VolumeComponent
		{
			return TryGet<T>(typeof(T), out component);
		}

		public bool TryGet<T>(Type type, out T component) where T : VolumeComponent
		{
			component = null;
			foreach (VolumeComponent component2 in components)
			{
				if (component2.GetType() == type)
				{
					component = (T)component2;
					return true;
				}
			}
			return false;
		}

		public bool TryAddOrGet<T>(Type type, out T component) where T : VolumeComponent
		{
			component = null;
			foreach (VolumeComponent component2 in components)
			{
				if (component2.GetType() == type)
				{
					component = (T)component2;
					return true;
				}
			}
			component = Add<T>();
			return false;
		}

		public bool TryGetSubclassOf<T>(Type type, out T component) where T : VolumeComponent
		{
			component = null;
			foreach (VolumeComponent component2 in components)
			{
				if (component2.GetType().IsSubclassOf(type))
				{
					component = (T)component2;
					return true;
				}
			}
			return false;
		}

		public bool TryGetAllSubclassOf<T>(Type type, List<T> result) where T : VolumeComponent
		{
			int count = result.Count;
			foreach (VolumeComponent component in components)
			{
				if (component.GetType().IsSubclassOf(type))
				{
					result.Add((T)component);
				}
			}
			return count != result.Count;
		}

		public override int GetHashCode()
		{
			if (WrappersManagerImpl.IsPatched(1823))
			{
				return WrappersManagerImpl.GetPatch(1823).__Gen_Wrap_18(this);
			}
			int num = 17;
			for (int i = 0; i < components.Count; i++)
			{
				num = num * 23 + components[i].GetHashCode();
			}
			return num;
		}

		internal int GetComponentListHashCode()
		{
			if (WrappersManagerImpl.IsPatched(1824))
			{
				return WrappersManagerImpl.GetPatch(1824).__Gen_Wrap_18(this);
			}
			int num = 17;
			for (int i = 0; i < components.Count; i++)
			{
				num = num * 23 + components[i].GetType().GetHashCode();
			}
			return num;
		}

		internal void Sanitize()
		{
			if (WrappersManagerImpl.IsPatched(1825))
			{
				WrappersManagerImpl.GetPatch(1825).__Gen_Wrap_12(this);
				return;
			}
			for (int num = components.Count - 1; num >= 0; num--)
			{
				if (components[num] == null)
				{
					components.RemoveAt(num);
				}
			}
		}

		public int <>iFixBaseProxy_GetHashCode()
		{
			return base.GetHashCode();
		}
	}
}
