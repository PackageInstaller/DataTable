namespace UnityEngine.Rendering
{
	[AddComponentMenu("Miscellaneous/Volume")]
	[ExecuteAlways]
	public class Volume : MonoBehaviour, IVolume
	{
		[FormerlySerializedAs("isGlobal")]
		[SerializeField]
		private bool m_IsGlobal = true;

		[Delayed]
		[Tooltip("A value which determines which Volume is being used when Volumes have an equal amount of influence on the Scene. Volumes with a higher priority will override lower ones.")]
		public float priority;

		[Tooltip("Sets the outer distance to start blending from. A value of 0 means no blending and Unity applies the Volume overrides immediately upon entry.")]
		public float blendDistance;

		[Range(0f, 1f)]
		[Tooltip("Sets the total weight of this Volume in the Scene. 0 means no effect and 1 means full effect.")]
		public float weight = 1f;

		public VolumeProfile sharedProfile;

		internal List<Collider> m_Colliders = new List<Collider>();

		private int m_PreviousLayer;

		private float m_PreviousPriority;

		private VolumeProfile m_InternalProfile;

		[Tooltip("When enabled, the Volume is applied to the entire Scene.")]
		public bool isGlobal
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(629))
				{
					return WrappersManagerImpl.GetPatch(629).__Gen_Wrap_17(this);
				}
				return m_IsGlobal;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1699))
				{
					WrappersManagerImpl.GetPatch(1699).__Gen_Wrap_101(this, value);
				}
				else
				{
					m_IsGlobal = value;
				}
			}
		}

		public VolumeProfile profile
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(618))
				{
					return WrappersManagerImpl.GetPatch(618).__Gen_Wrap_243(this);
				}
				if (m_InternalProfile == null)
				{
					m_InternalProfile = ScriptableObject.CreateInstance<VolumeProfile>();
					if (sharedProfile != null)
					{
						m_InternalProfile.name = sharedProfile.name;
						foreach (VolumeComponent component in sharedProfile.components)
						{
							if (!(component == null))
							{
								VolumeComponent item = Object.Instantiate(component);
								m_InternalProfile.components.Add(item);
							}
						}
					}
				}
				return m_InternalProfile;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1700))
				{
					WrappersManagerImpl.GetPatch(1700).__Gen_Wrap_7(this, value);
				}
				else
				{
					m_InternalProfile = value;
				}
			}
		}

		public List<Collider> colliders
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1701))
				{
					return WrappersManagerImpl.GetPatch(1701).__Gen_Wrap_667(this);
				}
				return m_Colliders;
			}
		}

		internal VolumeProfile profileRef
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1702))
				{
					return WrappersManagerImpl.GetPatch(1702).__Gen_Wrap_243(this);
				}
				if (!(m_InternalProfile == null))
				{
					return m_InternalProfile;
				}
				return sharedProfile;
			}
		}

		public bool HasInstantiatedProfile()
		{
			if (WrappersManagerImpl.IsPatched(617))
			{
				return WrappersManagerImpl.GetPatch(617).__Gen_Wrap_17(this);
			}
			return m_InternalProfile != null;
		}

		private void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(1703))
			{
				WrappersManagerImpl.GetPatch(1703).__Gen_Wrap_12(this);
				return;
			}
			m_PreviousLayer = gameObject.layer;
			VolumeManager.instance.Register(this, m_PreviousLayer);
			GetComponents(m_Colliders);
		}

		private void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(1706))
			{
				WrappersManagerImpl.GetPatch(1706).__Gen_Wrap_12(this);
			}
			else
			{
				VolumeManager.instance.Unregister(this, gameObject.layer);
			}
		}

		private void Update()
		{
			if (WrappersManagerImpl.IsPatched(1708))
			{
				WrappersManagerImpl.GetPatch(1708).__Gen_Wrap_12(this);
				return;
			}
			UpdateLayer();
			if (priority != m_PreviousPriority)
			{
				VolumeManager.instance.SetLayerDirty(gameObject.layer);
				m_PreviousPriority = priority;
			}
		}

		internal void UpdateLayer()
		{
			if (WrappersManagerImpl.IsPatched(1709))
			{
				WrappersManagerImpl.GetPatch(1709).__Gen_Wrap_12(this);
				return;
			}
			int layer = gameObject.layer;
			if (layer != m_PreviousLayer)
			{
				VolumeManager.instance.UpdateVolumeLayer(this, m_PreviousLayer, layer);
				m_PreviousLayer = layer;
			}
		}
	}
}
