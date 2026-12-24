namespace UnityEngine.Rendering
{
	public sealed class VolumeStack : IDisposable
	{
		internal readonly Dictionary<Type, VolumeComponent> components = new Dictionary<Type, VolumeComponent>();

		internal (VolumeParameter parameter, VolumeParameter defaultValue)[] defaultParameters;

		internal bool requiresReset = true;

		private readonly VolumeManager m_Owner;

		internal VolumeStack(VolumeManager owner = null)
		{
			m_Owner = owner;
		}

		internal void Clear()
		{
			if (WrappersManagerImpl.IsPatched(1747))
			{
				WrappersManagerImpl.GetPatch(1747).__Gen_Wrap_12(this);
				return;
			}
			foreach (KeyValuePair<Type, VolumeComponent> component in components)
			{
				CoreUtils.Destroy(component.Value);
			}
			components.Clear();
			if (defaultParameters != null)
			{
				(VolumeParameter, VolumeParameter)[] array = defaultParameters;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Item2?.Release();
				}
				defaultParameters = null;
			}
		}

		internal void Reload(List<VolumeComponent> componentDefaultStates)
		{
			if (WrappersManagerImpl.IsPatched(1746))
			{
				WrappersManagerImpl.GetPatch(1746).__Gen_Wrap_7(this, componentDefaultStates);
				return;
			}
			Clear();
			requiresReset = true;
			List<(VolumeParameter, VolumeParameter)> list = new List<(VolumeParameter, VolumeParameter)>();
			foreach (VolumeComponent componentDefaultState in componentDefaultStates)
			{
				Type type = componentDefaultState.GetType();
				VolumeComponent volumeComponent = (VolumeComponent)ScriptableObject.CreateInstance(type);
				components.Add(type, volumeComponent);
				for (int i = 0; i < volumeComponent.parameterList.Count; i++)
				{
					list.Add(new (VolumeParameter, VolumeParameter)
					{
						Item1 = volumeComponent.parameters[i],
						Item2 = (componentDefaultState.parameterList[i].Clone() as VolumeParameter)
					});
				}
			}
			defaultParameters = list.ToArray();
		}

		public T GetComponent<T>() where T : VolumeComponent
		{
			return (T)GetComponent(typeof(T));
		}

		public VolumeComponent GetComponent(Type type)
		{
			if (WrappersManagerImpl.IsPatched(626))
			{
				return WrappersManagerImpl.GetPatch(626).__Gen_Wrap_247(this, type);
			}
			components.TryGetValue(type, out var value);
			return value;
		}

		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(1753))
			{
				WrappersManagerImpl.GetPatch(1753).__Gen_Wrap_12(this);
				return;
			}
			Clear();
			m_Owner?.UnregisterStack(this);
		}
	}
}
