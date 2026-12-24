namespace UnityEngine.Rendering
{
	[Serializable]
	public class VolumeComponent : ScriptableObject
	{
		public sealed class Indent : PropertyAttribute
		{
			public readonly int relativeAmount;

			public Indent(int relativeAmount = 1)
			{
				this.relativeAmount = relativeAmount;
			}
		}

		public bool active = true;

		internal readonly List<VolumeParameter> parameterList = new List<VolumeParameter>();

		private ReadOnlyCollection<VolumeParameter> m_ParameterReadOnlyCollection;

		public string displayName { get; protected set; } = "";

		public ReadOnlyCollection<VolumeParameter> parameters
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1711))
				{
					return WrappersManagerImpl.GetPatch(1711).__Gen_Wrap_668(this);
				}
				if (m_ParameterReadOnlyCollection == null)
				{
					m_ParameterReadOnlyCollection = parameterList.AsReadOnly();
				}
				return m_ParameterReadOnlyCollection;
			}
		}

		internal static void FindParameters(object o, List<VolumeParameter> parameters, Func<FieldInfo, bool> filter = null)
		{
			if (WrappersManagerImpl.IsPatched(1712))
			{
				WrappersManagerImpl.GetPatch(1712).__Gen_Wrap_21(o, parameters, filter);
			}
			else
			{
				if (o == null)
				{
					return;
				}
				foreach (FieldInfo item2 in from t in o.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
					orderby t.MetadataToken
					select t)
				{
					if (item2.FieldType.IsSubclassOf(typeof(VolumeParameter)))
					{
						if (filter == null || filter(item2))
						{
							VolumeParameter item = (VolumeParameter)item2.GetValue(o);
							parameters.Add(item);
						}
					}
					else if (!item2.FieldType.IsArray && item2.FieldType.IsClass)
					{
						FindParameters(item2.GetValue(o), parameters, filter);
					}
				}
			}
		}

		protected virtual void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(1716))
			{
				WrappersManagerImpl.GetPatch(1716).__Gen_Wrap_12(this);
				return;
			}
			parameterList.Clear();
			FindParameters(this, parameterList);
			foreach (VolumeParameter parameter in parameterList)
			{
				if (parameter != null)
				{
					parameter.OnEnable();
				}
				else
				{
					Debug.LogWarning("Volume Component " + GetType().Name + " contains a null parameter; please make sure all parameters are initialized to a default value. Until this is fixed the null parameters will not be considered by the system.");
				}
			}
		}

		protected virtual void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(1718))
			{
				WrappersManagerImpl.GetPatch(1718).__Gen_Wrap_12(this);
				return;
			}
			foreach (VolumeParameter parameter in parameterList)
			{
				parameter?.OnDisable();
			}
		}

		public virtual void Override(VolumeComponent state, float interpFactor)
		{
			if (WrappersManagerImpl.IsPatched(1720))
			{
				WrappersManagerImpl.GetPatch(1720).__Gen_Wrap_254(this, state, interpFactor);
				return;
			}
			int count = parameterList.Count;
			for (int i = 0; i < count; i++)
			{
				VolumeParameter volumeParameter = state.parameterList[i];
				VolumeParameter volumeParameter2 = parameterList[i];
				if (volumeParameter2.overrideState)
				{
					volumeParameter.overrideState = volumeParameter2.overrideState;
					volumeParameter.Interp(volumeParameter, volumeParameter2, interpFactor);
				}
			}
		}

		public void SetAllOverridesTo(bool state)
		{
			if (WrappersManagerImpl.IsPatched(1722))
			{
				WrappersManagerImpl.GetPatch(1722).__Gen_Wrap_101(this, state);
			}
			else
			{
				SetOverridesTo(parameterList, state);
			}
		}

		internal void SetOverridesTo(IEnumerable<VolumeParameter> enumerable, bool state)
		{
			if (WrappersManagerImpl.IsPatched(1723))
			{
				WrappersManagerImpl.GetPatch(1723).__Gen_Wrap_14(this, enumerable, state);
				return;
			}
			foreach (VolumeParameter item in enumerable)
			{
				item.overrideState = state;
				Type type = item.GetType();
				if (VolumeParameter.IsObjectParameter(type))
				{
					ReadOnlyCollection<VolumeParameter> readOnlyCollection = (ReadOnlyCollection<VolumeParameter>)type.GetProperty("parameters", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(item, null);
					if (readOnlyCollection != null)
					{
						SetOverridesTo(readOnlyCollection, state);
					}
				}
			}
		}

		public override int GetHashCode()
		{
			if (WrappersManagerImpl.IsPatched(1725))
			{
				return WrappersManagerImpl.GetPatch(1725).__Gen_Wrap_18(this);
			}
			int num = 17;
			for (int i = 0; i < parameterList.Count; i++)
			{
				num = num * 23 + parameterList[i].GetHashCode();
			}
			return num;
		}

		public bool AnyPropertiesIsOverridden()
		{
			if (WrappersManagerImpl.IsPatched(1726))
			{
				return WrappersManagerImpl.GetPatch(1726).__Gen_Wrap_17(this);
			}
			for (int i = 0; i < parameterList.Count; i++)
			{
				if (parameterList[i].overrideState)
				{
					return true;
				}
			}
			return false;
		}

		protected virtual void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(1727))
			{
				WrappersManagerImpl.GetPatch(1727).__Gen_Wrap_12(this);
			}
			else
			{
				Release();
			}
		}

		public void Release()
		{
			if (WrappersManagerImpl.IsPatched(1728))
			{
				WrappersManagerImpl.GetPatch(1728).__Gen_Wrap_12(this);
			}
			else
			{
				if (parameterList == null)
				{
					return;
				}
				for (int i = 0; i < parameterList.Count; i++)
				{
					if (parameterList[i] != null)
					{
						parameterList[i].Release();
					}
				}
			}
		}

		public int <>iFixBaseProxy_GetHashCode()
		{
			return base.GetHashCode();
		}
	}
}
