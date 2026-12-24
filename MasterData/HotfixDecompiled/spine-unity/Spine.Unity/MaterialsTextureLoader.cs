namespace Spine.Unity
{
	public class MaterialsTextureLoader : TextureLoader
	{
		private SpineAtlasAsset atlasAsset;

		public MaterialsTextureLoader(SpineAtlasAsset atlasAsset)
		{
			this.atlasAsset = atlasAsset;
		}

		public void Load(AtlasPage page, string path)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
			Material material = null;
			Material[] materials = atlasAsset.materials;
			foreach (Material material2 in materials)
			{
				if (material2.mainTexture == null)
				{
					UnityEngine.Debug.LogError("Material is missing texture: " + material2.name, material2);
					return;
				}
				string name = material2.mainTexture.name;
				if (name == fileNameWithoutExtension || (atlasAsset.OnDemandTextureLoader != null && name == atlasAsset.OnDemandTextureLoader.GetPlaceholderTextureName(fileNameWithoutExtension)))
				{
					material = material2;
					break;
				}
			}
			if (material == null)
			{
				UnityEngine.Debug.LogError("Material with texture name \"" + fileNameWithoutExtension + "\" not found for atlas asset: " + atlasAsset.name, atlasAsset);
				return;
			}
			page.rendererObject = material;
			if (page.width == 0 || page.height == 0)
			{
				page.width = material.mainTexture.width;
				page.height = material.mainTexture.height;
			}
		}

		public void Unload(object texture)
		{
		}
	}
}
