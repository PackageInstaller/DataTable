namespace RadiantGI.Universal
{
	[ExecuteInEditMode]
	public class RadiantVirtualEmitter : MonoBehaviour
	{
		[Header("GI Color")]
		[ColorUsage(false, true)]
		public Color color = new Color(1f, 1f, 1f);

		[Tooltip("Enable this option to add the emission color of the material used by this object to the global illumination.")]
		public bool addMaterialEmission;

		[Tooltip("The renderer from which synchronize the emission color")]
		public Renderer targetRenderer;

		[Tooltip("Optionally specify the material for the emission color")]
		public Material material;

		public string emissionPropertyName = "_EmissionColor";

		[Tooltip("Useful in case the gameobject uses more than one material")]
		public int materialIndex;

		public float intensity = 1f;

		public float range = 10f;

		[Header("Area Of Influence")]
		public Vector3 boxCenter;

		public Vector3 boxSize = new Vector3(25f, 25f, 25f);

		public bool boundsInLocalSpace = true;

		public float fadeDistance;

		private int emissionNameId;

		private Renderer thisRenderer;

		private static List<Material> sharedMaterials = new List<Material>();

		private void OnValidate()
		{
			if (WrappersManagerImpl.IsPatched(3072))
			{
				WrappersManagerImpl.GetPatch(3072).__Gen_Wrap_1(this);
				return;
			}
			intensity = Mathf.Max(0f, intensity);
			range = Mathf.Max(0f, range);
			fadeDistance = Mathf.Max(0f, fadeDistance);
		}

		private void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(3073))
			{
				WrappersManagerImpl.GetPatch(3073).__Gen_Wrap_1(this);
				return;
			}
			emissionNameId = Shader.PropertyToID(emissionPropertyName);
			thisRenderer = GetComponentInChildren<Renderer>();
			RadiantRenderFeature.RegisterVirtualEmitter(this);
		}

		private void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(3074))
			{
				WrappersManagerImpl.GetPatch(3074).__Gen_Wrap_1(this);
			}
			else
			{
				RadiantRenderFeature.UnregisterVirtualEmitter(this);
			}
		}

		public Color GetGIColor()
		{
			if (WrappersManagerImpl.IsPatched(3048))
			{
				return WrappersManagerImpl.GetPatch(3048).__Gen_Wrap_9(this);
			}
			Color color = this.color;
			if (addMaterialEmission)
			{
				Material material = this.material;
				if (material == null)
				{
					Renderer renderer = ((targetRenderer != null) ? targetRenderer : thisRenderer);
					if (renderer != null)
					{
						if (materialIndex == 0)
						{
							material = renderer.sharedMaterial;
						}
						else
						{
							renderer.GetSharedMaterials(sharedMaterials);
							if (materialIndex < sharedMaterials.Count)
							{
								material = sharedMaterials[materialIndex];
							}
						}
					}
				}
				if (material != null && material.HasProperty(emissionNameId))
				{
					color += material.GetColor(emissionNameId);
				}
			}
			return color * intensity;
		}

		public Vector4 GetGIColorAndRange()
		{
			if (WrappersManagerImpl.IsPatched(3047))
			{
				return WrappersManagerImpl.GetPatch(3047).__Gen_Wrap_452(this);
			}
			Color gIColor = GetGIColor();
			return new Vector4(gIColor.r, gIColor.g, gIColor.b, range);
		}

		public Bounds GetBounds()
		{
			if (WrappersManagerImpl.IsPatched(3046))
			{
				return WrappersManagerImpl.GetPatch(3046).__Gen_Wrap_228(this);
			}
			Bounds result = new Bounds(boxCenter, boxSize);
			if (boundsInLocalSpace)
			{
				result.center += transform.position;
			}
			return result;
		}

		public void SetBounds(Bounds bounds)
		{
			if (WrappersManagerImpl.IsPatched(3075))
			{
				WrappersManagerImpl.GetPatch(3075).__Gen_Wrap_977(this, bounds);
				return;
			}
			if (boundsInLocalSpace)
			{
				bounds.center -= transform.position;
			}
			boxCenter = bounds.center;
			boxSize = bounds.size;
		}
	}
}
