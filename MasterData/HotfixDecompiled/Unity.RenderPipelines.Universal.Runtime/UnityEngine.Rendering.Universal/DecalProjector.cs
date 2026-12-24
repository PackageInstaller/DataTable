namespace UnityEngine.Rendering.Universal
{
	[ExecuteAlways]
	[AddComponentMenu("Rendering/URP Decal Projector")]
	public class DecalProjector : MonoBehaviour
	{
		internal delegate void DecalProjectorAction(DecalProjector decalProjector);

		[SerializeField]
		private Material m_Material;

		[SerializeField]
		private float m_DrawDistance = 1000f;

		[SerializeField]
		[Range(0f, 1f)]
		private float m_FadeScale = 0.9f;

		[SerializeField]
		[Range(0f, 180f)]
		private float m_StartAngleFade = 180f;

		[Range(0f, 180f)]
		[SerializeField]
		private float m_EndAngleFade = 180f;

		[SerializeField]
		private Vector2 m_UVScale = new Vector2(1f, 1f);

		[SerializeField]
		private Vector2 m_UVBias = new Vector2(0f, 0f);

		[SerializeField]
		private uint m_DecalLayerMask = 1u;

		[SerializeField]
		private DecalScaleMode m_ScaleMode;

		[SerializeField]
		internal Vector3 m_Offset = new Vector3(0f, 0f, 0.5f);

		[SerializeField]
		internal Vector3 m_Size = new Vector3(1f, 1f, 1f);

		[SerializeField]
		[Range(0f, 1f)]
		private float m_FadeFactor = 1f;

		private Material m_OldMaterial;

		internal static Material defaultMaterial { get; set; }

		internal static bool isSupported
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1463))
				{
					return WrappersManagerImpl.GetPatch(1463).__Gen_Wrap_40();
				}
				return onDecalAdd != null;
			}
		}

		internal DecalEntity decalEntity { get; set; }

		public Material material
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1464))
				{
					return WrappersManagerImpl.GetPatch(1464).__Gen_Wrap_82(this);
				}
				return m_Material;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1465))
				{
					WrappersManagerImpl.GetPatch(1465).__Gen_Wrap_38(this, value);
					return;
				}
				m_Material = value;
				OnValidate();
			}
		}

		public float drawDistance
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1467))
				{
					return WrappersManagerImpl.GetPatch(1467).__Gen_Wrap_7(this);
				}
				return m_DrawDistance;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1468))
				{
					WrappersManagerImpl.GetPatch(1468).__Gen_Wrap_13(this, value);
					return;
				}
				m_DrawDistance = Mathf.Max(0f, value);
				OnValidate();
			}
		}

		public float fadeScale
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1469))
				{
					return WrappersManagerImpl.GetPatch(1469).__Gen_Wrap_7(this);
				}
				return m_FadeScale;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1470))
				{
					WrappersManagerImpl.GetPatch(1470).__Gen_Wrap_13(this, value);
					return;
				}
				m_FadeScale = Mathf.Clamp01(value);
				OnValidate();
			}
		}

		public float startAngleFade
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1471))
				{
					return WrappersManagerImpl.GetPatch(1471).__Gen_Wrap_7(this);
				}
				return m_StartAngleFade;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1472))
				{
					WrappersManagerImpl.GetPatch(1472).__Gen_Wrap_13(this, value);
					return;
				}
				m_StartAngleFade = Mathf.Clamp(value, 0f, 180f);
				OnValidate();
			}
		}

		public float endAngleFade
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1473))
				{
					return WrappersManagerImpl.GetPatch(1473).__Gen_Wrap_7(this);
				}
				return m_EndAngleFade;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1474))
				{
					WrappersManagerImpl.GetPatch(1474).__Gen_Wrap_13(this, value);
					return;
				}
				m_EndAngleFade = Mathf.Clamp(value, m_StartAngleFade, 180f);
				OnValidate();
			}
		}

		public Vector2 uvScale
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1475))
				{
					return WrappersManagerImpl.GetPatch(1475).__Gen_Wrap_26(this);
				}
				return m_UVScale;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1476))
				{
					WrappersManagerImpl.GetPatch(1476).__Gen_Wrap_27(this, value);
					return;
				}
				m_UVScale = value;
				OnValidate();
			}
		}

		public Vector2 uvBias
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1477))
				{
					return WrappersManagerImpl.GetPatch(1477).__Gen_Wrap_26(this);
				}
				return m_UVBias;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1478))
				{
					WrappersManagerImpl.GetPatch(1478).__Gen_Wrap_27(this, value);
					return;
				}
				m_UVBias = value;
				OnValidate();
			}
		}

		public uint renderingLayerMask
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1479))
				{
					return WrappersManagerImpl.GetPatch(1479).__Gen_Wrap_289(this);
				}
				return m_DecalLayerMask;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1480))
				{
					WrappersManagerImpl.GetPatch(1480).__Gen_Wrap_449(this, value);
				}
				else
				{
					m_DecalLayerMask = value;
				}
			}
		}

		public DecalScaleMode scaleMode
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1481))
				{
					return WrappersManagerImpl.GetPatch(1481).__Gen_Wrap_450(this);
				}
				return m_ScaleMode;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1482))
				{
					WrappersManagerImpl.GetPatch(1482).__Gen_Wrap_451(this, value);
					return;
				}
				m_ScaleMode = value;
				OnValidate();
			}
		}

		public Vector3 pivot
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1483))
				{
					return WrappersManagerImpl.GetPatch(1483).__Gen_Wrap_251(this);
				}
				return m_Offset;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1484))
				{
					WrappersManagerImpl.GetPatch(1484).__Gen_Wrap_400(this, value);
					return;
				}
				m_Offset = value;
				OnValidate();
			}
		}

		public Vector3 size
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1485))
				{
					return WrappersManagerImpl.GetPatch(1485).__Gen_Wrap_251(this);
				}
				return m_Size;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1486))
				{
					WrappersManagerImpl.GetPatch(1486).__Gen_Wrap_400(this, value);
					return;
				}
				m_Size = value;
				OnValidate();
			}
		}

		public float fadeFactor
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1487))
				{
					return WrappersManagerImpl.GetPatch(1487).__Gen_Wrap_7(this);
				}
				return m_FadeFactor;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1488))
				{
					WrappersManagerImpl.GetPatch(1488).__Gen_Wrap_13(this, value);
					return;
				}
				m_FadeFactor = Mathf.Clamp01(value);
				OnValidate();
			}
		}

		internal Vector3 effectiveScale
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1489))
				{
					return WrappersManagerImpl.GetPatch(1489).__Gen_Wrap_251(this);
				}
				if (m_ScaleMode != DecalScaleMode.InheritFromHierarchy)
				{
					return Vector3.one;
				}
				return transform.lossyScale;
			}
		}

		internal Vector3 decalSize
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1490))
				{
					return WrappersManagerImpl.GetPatch(1490).__Gen_Wrap_251(this);
				}
				return new Vector3(m_Size.x, m_Size.z, m_Size.y);
			}
		}

		internal Vector3 decalOffset
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1491))
				{
					return WrappersManagerImpl.GetPatch(1491).__Gen_Wrap_251(this);
				}
				return new Vector3(m_Offset.x, 0f - m_Offset.z, m_Offset.y);
			}
		}

		internal Vector4 uvScaleBias
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1492))
				{
					return WrappersManagerImpl.GetPatch(1492).__Gen_Wrap_452(this);
				}
				return new Vector4(m_UVScale.x, m_UVScale.y, m_UVBias.x, m_UVBias.y);
			}
		}

		internal static event DecalProjectorAction onDecalAdd;

		internal static event DecalProjectorAction onDecalRemove;

		internal static event DecalProjectorAction onDecalPropertyChange;

		internal static event Action onAllDecalPropertyChange;

		internal static event DecalProjectorAction onDecalMaterialChange;

		private void InitMaterial()
		{
			if (WrappersManagerImpl.IsPatched(1493))
			{
				WrappersManagerImpl.GetPatch(1493).__Gen_Wrap_1(this);
			}
			else
			{
				_ = m_Material == null;
			}
		}

		private void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(1494))
			{
				WrappersManagerImpl.GetPatch(1494).__Gen_Wrap_1(this);
				return;
			}
			InitMaterial();
			m_OldMaterial = m_Material;
			onDecalAdd?.Invoke(this);
		}

		private void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(1495))
			{
				WrappersManagerImpl.GetPatch(1495).__Gen_Wrap_1(this);
			}
			else
			{
				onDecalRemove?.Invoke(this);
			}
		}

		internal void OnValidate()
		{
			if (WrappersManagerImpl.IsPatched(1466))
			{
				WrappersManagerImpl.GetPatch(1466).__Gen_Wrap_1(this);
			}
			else if (isActiveAndEnabled)
			{
				if (m_Material != m_OldMaterial)
				{
					onDecalMaterialChange?.Invoke(this);
					m_OldMaterial = m_Material;
				}
				else
				{
					onDecalPropertyChange?.Invoke(this);
				}
			}
		}

		public bool IsValid()
		{
			if (WrappersManagerImpl.IsPatched(1496))
			{
				return WrappersManagerImpl.GetPatch(1496).__Gen_Wrap_0(this);
			}
			if (material == null)
			{
				return false;
			}
			if (material.FindPass("DBufferProjector") != -1)
			{
				return true;
			}
			if (material.FindPass("DecalProjectorForwardEmissive") != -1)
			{
				return true;
			}
			if (material.FindPass("DecalScreenSpaceProjector") != -1)
			{
				return true;
			}
			if (material.FindPass("DecalGBufferProjector") != -1)
			{
				return true;
			}
			return false;
		}

		internal static void UpdateAllDecalProperties()
		{
			if (WrappersManagerImpl.IsPatched(1122))
			{
				WrappersManagerImpl.GetPatch(1122).__Gen_Wrap_262();
			}
			else
			{
				onAllDecalPropertyChange?.Invoke();
			}
		}
	}
}
