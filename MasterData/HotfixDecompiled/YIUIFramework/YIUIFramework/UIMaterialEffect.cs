namespace YIUIFramework
{
	[DisallowMultipleComponent]
	[RequireComponent(typeof(Graphic))]
	[ExecuteInEditMode]
	public sealed class UIMaterialEffect : MonoBehaviour, IMaterialModifier
	{
		private Graphic graphic;

		private UIEffectMaterialKey materialKey;

		private Material material;

		internal UIEffectMaterialKey MaterialKey
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1210))
				{
					return WrappersManagerImpl.GetPatch(1210).__Gen_Wrap_270(this);
				}
				return materialKey;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1211))
				{
					WrappersManagerImpl.GetPatch(1211).__Gen_Wrap_272(this, value);
				}
				else if (!materialKey.Equals(value))
				{
					materialKey = value;
					if (material != null)
					{
						UIEffectMaterials.Free(material);
						material = null;
					}
				}
			}
		}

		public Material GetModifiedMaterial(Material baseMaterial)
		{
			if (WrappersManagerImpl.IsPatched(2667))
			{
				return WrappersManagerImpl.GetPatch(2667).__Gen_Wrap_540(this, baseMaterial);
			}
			Material material = baseMaterial;
			if (enabled)
			{
				if (this.material == null)
				{
					this.material = UIEffectMaterials.Get(materialKey);
				}
				if ((bool)this.material)
				{
					material = this.material;
				}
			}
			MaskableGraphic maskableGraphic = graphic as MaskableGraphic;
			if (maskableGraphic != null)
			{
				return maskableGraphic.GetModifiedMaterial(material);
			}
			return material;
		}

		internal void MarkDirty()
		{
			if (WrappersManagerImpl.IsPatched(1218))
			{
				WrappersManagerImpl.GetPatch(1218).__Gen_Wrap_11(this);
			}
			else if (graphic != null)
			{
				graphic.SetMaterialDirty();
			}
		}

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(2668))
			{
				WrappersManagerImpl.GetPatch(2668).__Gen_Wrap_11(this);
			}
			else
			{
				graphic = GetComponent<Graphic>();
			}
		}

		private void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(2669))
			{
				WrappersManagerImpl.GetPatch(2669).__Gen_Wrap_11(this);
			}
			else if (graphic != null)
			{
				graphic.SetMaterialDirty();
			}
		}

		private void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(2670))
			{
				WrappersManagerImpl.GetPatch(2670).__Gen_Wrap_11(this);
			}
			else if (graphic != null)
			{
				graphic.SetMaterialDirty();
			}
		}
	}
}
