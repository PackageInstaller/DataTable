namespace Spine.Unity
{
	public abstract class AtlasAssetBase : ScriptableObject
	{
		public enum LoadingMode
		{
			Normal,
			OnDemand
		}

		[SerializeField]
		protected List<MaterialOverrideSet> serializedMaterialOverrides = new List<MaterialOverrideSet>();

		protected List<MaterialOverrideSet> runtimeMaterialOverrides;

		[SerializeField]
		protected LoadingMode textureLoadingMode;

		[SerializeField]
		protected OnDemandTextureLoader onDemandTextureLoader;

		public abstract Material PrimaryMaterial { get; }

		public abstract IEnumerable<Material> Materials { get; }

		public abstract int MaterialCount { get; }

		public abstract bool IsLoaded { get; }

		public bool HasMaterialOverrideSets
		{
			get
			{
				if (serializedMaterialOverrides.Count <= 0)
				{
					if (runtimeMaterialOverrides != null)
					{
						return runtimeMaterialOverrides.Count > 0;
					}
					return false;
				}
				return true;
			}
		}

		public virtual LoadingMode TextureLoadingMode
		{
			get
			{
				return textureLoadingMode;
			}
			set
			{
				textureLoadingMode = value;
			}
		}

		public OnDemandTextureLoader OnDemandTextureLoader
		{
			get
			{
				return onDemandTextureLoader;
			}
			set
			{
				onDemandTextureLoader = value;
			}
		}

		public abstract void Clear();

		public abstract Atlas GetAtlas(bool onlyMetaData = false);

		protected void OnEnable()
		{
			runtimeMaterialOverrides = null;
			InitializeRuntimeOverrides();
		}

		public MaterialOverrideSet GetMaterialOverrideSet(string name)
		{
			InitializeRuntimeOverrides();
			return runtimeMaterialOverrides.Find((MaterialOverrideSet entry) => entry.name == name);
		}

		public MaterialOverrideSet AddMaterialOverrideSet(string name)
		{
			MaterialOverrideSet materialOverrideSet = new MaterialOverrideSet(name);
			InitializeRuntimeOverrides();
			runtimeMaterialOverrides.Add(materialOverrideSet);
			return materialOverrideSet;
		}

		protected void InitializeRuntimeOverrides()
		{
			if (runtimeMaterialOverrides != null)
			{
				return;
			}
			runtimeMaterialOverrides = new List<MaterialOverrideSet>(serializedMaterialOverrides.Count);
			foreach (MaterialOverrideSet serializedMaterialOverride in serializedMaterialOverrides)
			{
				runtimeMaterialOverrides.Add(new MaterialOverrideSet(serializedMaterialOverride));
			}
		}

		public virtual void BeginCustomTextureLoading()
		{
			if ((bool)onDemandTextureLoader)
			{
				onDemandTextureLoader.BeginCustomTextureLoading();
			}
		}

		public virtual void EndCustomTextureLoading()
		{
			if ((bool)onDemandTextureLoader)
			{
				onDemandTextureLoader.EndCustomTextureLoading();
			}
		}

		public virtual void RequireTexturesLoaded(Material material, ref Material overrideMaterial)
		{
			if ((bool)onDemandTextureLoader)
			{
				onDemandTextureLoader.RequestLoadMaterialTextures(material, ref overrideMaterial);
			}
		}

		public virtual void RequireTextureLoaded(Texture placeholderTexture, ref Texture replacementTexture, Action<Texture> onTextureLoaded)
		{
			if ((bool)onDemandTextureLoader)
			{
				onDemandTextureLoader.RequestLoadTexture(placeholderTexture, ref replacementTexture, onTextureLoaded);
			}
		}
	}
}
