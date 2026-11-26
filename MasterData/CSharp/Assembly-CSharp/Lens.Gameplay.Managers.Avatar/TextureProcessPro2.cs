using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public class TextureProcessPro2
{
	public void ProcessTexture(AvatarData avatarData, GeneratorBase generator)
	{
		for (int num = avatarData.generatedMaterials.materials.Count - 1; num >= 0; num--)
		{
			AvatarData.GeneratedMaterial generatedMaterial = avatarData.generatedMaterials.materials.get_Item(num);
			generatedMaterial.resultingAtlasList = new Texture[generatedMaterial.materialFragments.get_Item(0).baseOverlay.textureList.Length];
			AvatarData.MaterialFragment materialFragment = generatedMaterial.materialFragments.get_Item(0);
			for (int i = 0; i < materialFragment.baseOverlay.textureList.Length; i++)
			{
				generatedMaterial.resultingAtlasList[i] = materialFragment.baseOverlay.textureList[i];
				generatedMaterial.material.SetTexture(materialFragment.avatarMaterial.channels[i].materialPropertyName, generatedMaterial.resultingAtlasList[i]);
			}
		}
	}
}
