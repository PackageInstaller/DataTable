namespace Spine.Unity
{
	[CreateAssetMenu(fileName = "New SkeletonDataAsset", menuName = "Spine/SkeletonData Asset")]
	public class SkeletonDataAsset : ScriptableObject
	{
		public AtlasAssetBase[] atlasAssets = new AtlasAssetBase[0];

		public float scale = 0.01f;

		public TextAsset skeletonJSON;

		public bool isUpgradingBlendModeMaterials;

		public BlendModeMaterials blendModeMaterials = new BlendModeMaterials();

		[Tooltip("Use SkeletonDataModifierAssets to apply changes to the SkeletonData after being loaded, such as apply blend mode Materials to Attachments under slots with special blend modes.")]
		public List<SkeletonDataModifierAsset> skeletonDataModifiers = new List<SkeletonDataModifierAsset>();

		[SpineAnimation("", "", false, false, false)]
		public string[] fromAnimation = new string[0];

		[SpineAnimation("", "", false, false, false)]
		public string[] toAnimation = new string[0];

		public float[] duration = new float[0];

		public float defaultMix;

		public RuntimeAnimatorController controller;

		private SkeletonData skeletonData;

		private AnimationStateData stateData;

		public bool IsLoaded => skeletonData != null;

		private void Reset()
		{
			Clear();
		}

		public static SkeletonDataAsset CreateRuntimeInstance(TextAsset skeletonDataFile, AtlasAssetBase atlasAsset, bool initialize, float scale = 0.01f)
		{
			return CreateRuntimeInstance(skeletonDataFile, new AtlasAssetBase[1] { atlasAsset }, initialize, scale);
		}

		public static SkeletonDataAsset CreateRuntimeInstance(TextAsset skeletonDataFile, AtlasAssetBase[] atlasAssets, bool initialize, float scale = 0.01f)
		{
			SkeletonDataAsset skeletonDataAsset = ScriptableObject.CreateInstance<SkeletonDataAsset>();
			skeletonDataAsset.Clear();
			skeletonDataAsset.skeletonJSON = skeletonDataFile;
			skeletonDataAsset.atlasAssets = atlasAssets;
			skeletonDataAsset.scale = scale;
			if (initialize)
			{
				skeletonDataAsset.GetSkeletonData(quiet: true);
			}
			return skeletonDataAsset;
		}

		public void SetupRuntimeBlendModeMaterials(bool applyAdditiveMaterial, BlendModeMaterials.TemplateMaterials templateMaterials)
		{
			blendModeMaterials.applyAdditiveMaterial = applyAdditiveMaterial;
			blendModeMaterials.UpdateBlendmodeMaterialsRequiredState(GetSkeletonData(quiet: true));
			bool anyReplacementMaterialsChanged = false;
			BlendModeMaterials.CreateAndAssignMaterials(this, templateMaterials, ref anyReplacementMaterialsChanged);
			Clear();
			GetSkeletonData(quiet: true);
		}

		public void Clear()
		{
			skeletonData = null;
			stateData = null;
		}

		public AnimationStateData GetAnimationStateData()
		{
			if (stateData != null)
			{
				return stateData;
			}
			GetSkeletonData(quiet: false);
			return stateData;
		}

		public SkeletonData GetSkeletonData(bool quiet)
		{
			if (skeletonJSON == null)
			{
				if (!quiet)
				{
					UnityEngine.Debug.LogError("Skeleton JSON file not set for SkeletonData asset: " + name, this);
				}
				Clear();
				return null;
			}
			if (this.skeletonData != null)
			{
				return this.skeletonData;
			}
			Atlas[] atlasArray = GetAtlasArray();
			AttachmentLoader attachmentLoader2;
			if (atlasArray.Length != 0)
			{
				AttachmentLoader attachmentLoader = new AtlasAttachmentLoader(atlasArray);
				attachmentLoader2 = attachmentLoader;
			}
			else
			{
				AttachmentLoader attachmentLoader = new RegionlessAttachmentLoader();
				attachmentLoader2 = attachmentLoader;
			}
			AttachmentLoader attachmentLoader3 = attachmentLoader2;
			float num = scale;
			bool flag = skeletonJSON.name.ToLower().Contains(".skel");
			SkeletonData skeletonData = null;
			try
			{
				skeletonData = ((!flag) ? ReadSkeletonData(skeletonJSON.text, attachmentLoader3, num) : ReadSkeletonData(skeletonJSON.bytes, attachmentLoader3, num));
			}
			catch (Exception ex)
			{
				if (!quiet)
				{
					string text = (flag ? ".skel" : "JSON");
					string text2 = ((ex.InnerException != null) ? (ex.InnerException?.ToString() + "\n") : "");
					UnityEngine.Debug.LogError($"Error reading skeleton {text} file for SkeletonData asset: {name}\n{ex.Message}\n{text2}{ex.StackTrace}", skeletonJSON);
				}
			}
			if (skeletonData == null)
			{
				return null;
			}
			if (skeletonDataModifiers != null)
			{
				foreach (SkeletonDataModifierAsset skeletonDataModifier in skeletonDataModifiers)
				{
					if (skeletonDataModifier != null && (!isUpgradingBlendModeMaterials || !(skeletonDataModifier is BlendModeMaterialsAsset)))
					{
						skeletonDataModifier.Apply(skeletonData);
					}
				}
			}
			if (!isUpgradingBlendModeMaterials)
			{
				blendModeMaterials.ApplyMaterials(skeletonData);
			}
			InitializeWithData(skeletonData);
			return this.skeletonData;
		}

		internal void InitializeWithData(SkeletonData sd)
		{
			skeletonData = sd;
			stateData = new AnimationStateData(skeletonData);
			FillStateData();
		}

		public void FillStateData(bool quiet = false)
		{
			if (stateData == null)
			{
				return;
			}
			stateData.DefaultMix = defaultMix;
			int i = 0;
			for (int num = fromAnimation.Length; i < num; i++)
			{
				string text = fromAnimation[i];
				string text2 = toAnimation[i];
				if (text.Length != 0 && text2.Length != 0)
				{
					stateData.SetMix(text, text2, duration[i]);
				}
			}
		}

		internal Atlas[] GetAtlasArray()
		{
			List<Atlas> list = new List<Atlas>(atlasAssets.Length);
			for (int i = 0; i < atlasAssets.Length; i++)
			{
				AtlasAssetBase atlasAssetBase = atlasAssets[i];
				if (!(atlasAssetBase == null))
				{
					Atlas atlas = atlasAssetBase.GetAtlas();
					if (atlas != null)
					{
						list.Add(atlas);
					}
				}
			}
			return list.ToArray();
		}

		internal static SkeletonData ReadSkeletonData(byte[] bytes, AttachmentLoader attachmentLoader, float scale)
		{
			using MemoryStream file = new MemoryStream(bytes);
			return new SkeletonBinary(attachmentLoader)
			{
				Scale = scale
			}.ReadSkeletonData(file);
		}

		internal static SkeletonData ReadSkeletonData(Stream assetStream, AttachmentLoader attachmentLoader, float scale)
		{
			return new SkeletonBinary(attachmentLoader)
			{
				Scale = scale
			}.ReadSkeletonData(assetStream);
		}

		internal static SkeletonData ReadSkeletonData(string text, AttachmentLoader attachmentLoader, float scale)
		{
			StringReader reader = new StringReader(text);
			return new SkeletonJson(attachmentLoader)
			{
				Scale = scale
			}.ReadSkeletonData(reader);
		}
	}
}
