namespace Spine.Unity
{
	[Serializable]
	public class BlendModeMaterials
	{
		[Serializable]
		public class ReplacementMaterial
		{
			public string pageName;

			public Material material;
		}

		[Serializable]
		public class TemplateMaterials
		{
			public Material additiveTemplate;

			public Material multiplyTemplate;

			public Material screenTemplate;
		}

		public delegate bool CreateForRegionDelegate(ref List<ReplacementMaterial> replacementMaterials, ref bool anyReplacementMaterialsChanged, AtlasRegion originalRegion, Material materialTemplate, string materialSuffix, SkeletonDataAsset skeletonDataAsset);

		public const string MATERIAL_SUFFIX_MULTIPLY = "-Multiply";

		public const string MATERIAL_SUFFIX_SCREEN = "-Screen";

		public const string MATERIAL_SUFFIX_ADDITIVE = "-Additive";

		[SerializeField]
		[HideInInspector]
		protected bool requiresBlendModeMaterials;

		public bool applyAdditiveMaterial;

		public List<ReplacementMaterial> additiveMaterials = new List<ReplacementMaterial>();

		public List<ReplacementMaterial> multiplyMaterials = new List<ReplacementMaterial>();

		public List<ReplacementMaterial> screenMaterials = new List<ReplacementMaterial>();

		public bool RequiresBlendModeMaterials
		{
			get
			{
				return requiresBlendModeMaterials;
			}
			set
			{
				requiresBlendModeMaterials = value;
			}
		}

		public BlendMode BlendModeForMaterial(Material material)
		{
			foreach (ReplacementMaterial multiplyMaterial in multiplyMaterials)
			{
				if (multiplyMaterial.material == material || (multiplyMaterial.material != null && multiplyMaterial.material.shader == material.shader))
				{
					return BlendMode.Multiply;
				}
			}
			foreach (ReplacementMaterial additiveMaterial in additiveMaterials)
			{
				if (additiveMaterial.material == material || (additiveMaterial.material != null && additiveMaterial.material.shader == material.shader))
				{
					return BlendMode.Additive;
				}
			}
			foreach (ReplacementMaterial screenMaterial in screenMaterials)
			{
				if (screenMaterial.material == material || (screenMaterial.material != null && screenMaterial.material.shader == material.shader))
				{
					return BlendMode.Screen;
				}
			}
			return BlendMode.Normal;
		}

		public bool UpdateBlendmodeMaterialsRequiredState(SkeletonData skeletonData)
		{
			requiresBlendModeMaterials = false;
			if (skeletonData == null)
			{
				return false;
			}
			List<Skin.SkinEntry> list = new List<Skin.SkinEntry>();
			SlotData[] items = skeletonData.Slots.Items;
			int i = 0;
			for (int count = skeletonData.Slots.Count; i < count; i++)
			{
				SlotData slotData = items[i];
				if (slotData.BlendMode == BlendMode.Normal || (!applyAdditiveMaterial && slotData.BlendMode == BlendMode.Additive))
				{
					continue;
				}
				list.Clear();
				foreach (Skin skin in skeletonData.Skins)
				{
					skin.GetAttachments(i, list);
				}
				foreach (Skin.SkinEntry item in list)
				{
					if (item.Attachment is IHasSequence)
					{
						requiresBlendModeMaterials = true;
						return true;
					}
				}
			}
			return false;
		}

		public static bool CreateAndAssignMaterials(SkeletonDataAsset skeletonDataAsset, TemplateMaterials templateMaterials, ref bool anyReplacementMaterialsChanged)
		{
			return CreateAndAssignMaterials(skeletonDataAsset, templateMaterials, ref anyReplacementMaterialsChanged, (SkeletonDataAsset asset) =>
			{
				asset.Clear();
			}, null, CreateForRegion);
		}

		public static bool CreateAndAssignMaterials(SkeletonDataAsset skeletonDataAsset, TemplateMaterials templateMaterials, ref bool anyReplacementMaterialsChanged, Action<SkeletonDataAsset> clearSkeletonDataAssetFunc, Action<SkeletonDataAsset> afterAssetModifiedFunc, CreateForRegionDelegate createForRegionFunc)
		{
			bool flag = false;
			BlendModeMaterials blendModeMaterials = skeletonDataAsset.blendModeMaterials;
			bool flag2 = blendModeMaterials.applyAdditiveMaterial;
			List<Skin.SkinEntry> list = new List<Skin.SkinEntry>();
			clearSkeletonDataAssetFunc(skeletonDataAsset);
			skeletonDataAsset.isUpgradingBlendModeMaterials = true;
			SkeletonData skeletonData = skeletonDataAsset.GetSkeletonData(quiet: true);
			SlotData[] items = skeletonData.Slots.Items;
			int i = 0;
			for (int count = skeletonData.Slots.Count; i < count; i++)
			{
				SlotData slotData = items[i];
				if (slotData.BlendMode == BlendMode.Normal || (!flag2 && slotData.BlendMode == BlendMode.Additive))
				{
					continue;
				}
				List<ReplacementMaterial> replacementMaterials = null;
				Material materialTemplate = null;
				string materialSuffix = null;
				switch (slotData.BlendMode)
				{
				case BlendMode.Multiply:
					replacementMaterials = blendModeMaterials.multiplyMaterials;
					materialTemplate = templateMaterials.multiplyTemplate;
					materialSuffix = "-Multiply";
					break;
				case BlendMode.Screen:
					replacementMaterials = blendModeMaterials.screenMaterials;
					materialTemplate = templateMaterials.screenTemplate;
					materialSuffix = "-Screen";
					break;
				case BlendMode.Additive:
					replacementMaterials = blendModeMaterials.additiveMaterials;
					materialTemplate = templateMaterials.additiveTemplate;
					materialSuffix = "-Additive";
					break;
				}
				list.Clear();
				foreach (Skin skin in skeletonData.Skins)
				{
					skin.GetAttachments(i, list);
				}
				foreach (Skin.SkinEntry item in list)
				{
					if (item.Attachment is IHasSequence { Sequence: { Regions: not null } sequence })
					{
						int j = 0;
						for (int num = sequence.Regions.Length; j < num; j++)
						{
							AtlasRegion originalRegion = (AtlasRegion)sequence.Regions[j];
							flag |= createForRegionFunc(ref replacementMaterials, ref anyReplacementMaterialsChanged, originalRegion, materialTemplate, materialSuffix, skeletonDataAsset);
						}
					}
				}
			}
			skeletonDataAsset.isUpgradingBlendModeMaterials = false;
			afterAssetModifiedFunc?.Invoke(skeletonDataAsset);
			return !flag;
		}

		protected static bool CreateForRegion(ref List<ReplacementMaterial> replacementMaterials, ref bool anyReplacementMaterialsChanged, AtlasRegion originalRegion, Material materialTemplate, string materialSuffix, SkeletonDataAsset skeletonDataAsset)
		{
			bool result = false;
			if (!replacementMaterials.Exists((ReplacementMaterial replacement) => replacement.pageName == originalRegion.page.name))
			{
				ReplacementMaterial replacementMaterial = CreateReplacementMaterial(originalRegion, materialTemplate, materialSuffix);
				if (replacementMaterial != null)
				{
					replacementMaterials.Add(replacementMaterial);
					anyReplacementMaterialsChanged = true;
				}
				else
				{
					UnityEngine.Debug.LogError($"Failed creating blend mode Material for SkeletonData asset '{skeletonDataAsset.name}', atlas page '{originalRegion.page.name}', template '{materialTemplate.name}'.", skeletonDataAsset);
					result = true;
				}
			}
			return result;
		}

		protected static ReplacementMaterial CreateReplacementMaterial(AtlasRegion originalRegion, Material materialTemplate, string materialSuffix)
		{
			ReplacementMaterial replacementMaterial = new ReplacementMaterial();
			AtlasPage page = originalRegion.page;
			Material material = page.rendererObject as Material;
			replacementMaterial.pageName = page.name;
			Material material2 = new Material(materialTemplate)
			{
				name = material.name + " " + materialTemplate.name,
				mainTexture = material.mainTexture
			};
			replacementMaterial.material = material2;
			if ((bool)replacementMaterial.material)
			{
				return replacementMaterial;
			}
			return null;
		}

		public void ApplyMaterials(SkeletonData skeletonData)
		{
			if (skeletonData == null)
			{
				throw new ArgumentNullException("skeletonData");
			}
			if (!requiresBlendModeMaterials)
			{
				return;
			}
			List<Skin.SkinEntry> list = new List<Skin.SkinEntry>();
			SlotData[] items = skeletonData.Slots.Items;
			int i = 0;
			for (int count = skeletonData.Slots.Count; i < count; i++)
			{
				SlotData slotData = items[i];
				if (slotData.BlendMode == BlendMode.Normal || (!applyAdditiveMaterial && slotData.BlendMode == BlendMode.Additive))
				{
					continue;
				}
				List<ReplacementMaterial> list2 = null;
				switch (slotData.BlendMode)
				{
				case BlendMode.Multiply:
					list2 = multiplyMaterials;
					break;
				case BlendMode.Screen:
					list2 = screenMaterials;
					break;
				case BlendMode.Additive:
					list2 = additiveMaterials;
					break;
				}
				if (list2 == null)
				{
					continue;
				}
				list.Clear();
				foreach (Skin skin in skeletonData.Skins)
				{
					skin.GetAttachments(i, list);
				}
				foreach (Skin.SkinEntry item in list)
				{
					if (item.Attachment is IHasSequence hasSequence)
					{
						TextureRegion[] regions = hasSequence.Sequence.Regions;
						for (int j = 0; j < regions.Length; j++)
						{
							regions[j] = CloneAtlasRegionWithMaterial((AtlasRegion)regions[j], list2);
						}
					}
				}
			}
		}

		protected AtlasRegion CloneAtlasRegionWithMaterial(AtlasRegion originalRegion, List<ReplacementMaterial> replacementMaterials)
		{
			AtlasRegion atlasRegion = originalRegion.Clone();
			Material rendererObject = null;
			foreach (ReplacementMaterial replacementMaterial in replacementMaterials)
			{
				if (replacementMaterial.pageName == originalRegion.page.name)
				{
					rendererObject = replacementMaterial.material;
					break;
				}
			}
			AtlasPage atlasPage = originalRegion.page.Clone();
			atlasPage.rendererObject = rendererObject;
			atlasRegion.page = atlasPage;
			return atlasRegion;
		}
	}
}
