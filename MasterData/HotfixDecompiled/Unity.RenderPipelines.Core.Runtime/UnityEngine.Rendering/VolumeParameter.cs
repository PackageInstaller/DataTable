namespace UnityEngine.Rendering
{
	public abstract class VolumeParameter : ICloneable
	{
		public const string k_DebuggerDisplay = "{m_Value} ({m_OverrideState})";

		[SerializeField]
		[HideInInspector]
		protected bool m_OverrideState;

		public virtual bool overrideState
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(616))
				{
					return WrappersManagerImpl.GetPatch(616).__Gen_Wrap_17(this);
				}
				return m_OverrideState;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1721))
				{
					WrappersManagerImpl.GetPatch(1721).__Gen_Wrap_101(this, value);
				}
				else
				{
					m_OverrideState = value;
				}
			}
		}

		internal abstract void Interp(VolumeParameter from, VolumeParameter to, float t);

		public T GetValue<T>()
		{
			return ((VolumeParameter<T>)this).value;
		}

		public abstract void SetValue(VolumeParameter parameter);

		protected internal virtual void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(1717))
			{
				WrappersManagerImpl.GetPatch(1717).__Gen_Wrap_12(this);
			}
		}

		protected internal virtual void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(1719))
			{
				WrappersManagerImpl.GetPatch(1719).__Gen_Wrap_12(this);
			}
		}

		public static bool IsObjectParameter(Type type)
		{
			if (WrappersManagerImpl.IsPatched(1724))
			{
				return WrappersManagerImpl.GetPatch(1724).__Gen_Wrap_17(type);
			}
			if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(ObjectParameter<>))
			{
				return true;
			}
			if (type.BaseType != null)
			{
				return IsObjectParameter(type.BaseType);
			}
			return false;
		}

		public virtual void Release()
		{
			if (WrappersManagerImpl.IsPatched(1729))
			{
				WrappersManagerImpl.GetPatch(1729).__Gen_Wrap_12(this);
			}
		}

		public abstract object Clone();
	}
}
