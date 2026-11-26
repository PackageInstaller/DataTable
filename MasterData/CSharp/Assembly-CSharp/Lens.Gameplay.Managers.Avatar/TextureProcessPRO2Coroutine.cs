using System;
using System.Collections;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class TextureProcessPRO2Coroutine : TextureProcessBaseCoroutine
{
	private AvatarData _avatarData;

	protected override void Start()
	{
	}

	protected override IEnumerator workerMethod()
	{
		for (int num = _avatarData.generatedMaterials.materials.Count - 1; num >= 0; num--)
		{
			AvatarData.GeneratedMaterial generatedMaterial = _avatarData.generatedMaterials.materials.get_Item(num);
			generatedMaterial.resultingAtlasList = new Texture[generatedMaterial.materialFragments.get_Item(0).baseOverlay.textureList.Length];
			AvatarData.MaterialFragment materialFragment = generatedMaterial.materialFragments.get_Item(0);
			for (int i = 0; i < materialFragment.baseOverlay.textureList.Length; i++)
			{
				generatedMaterial.resultingAtlasList[i] = materialFragment.baseOverlay.textureList[i];
				generatedMaterial.material.SetTexture(materialFragment.avatarMaterial.channels[i].materialPropertyName, generatedMaterial.resultingAtlasList[i]);
			}
		}
		yield return 0;
	}

	protected override void Stop()
	{
	}

	public override void Prepare(AvatarData avatarData, GeneratorBase generator)
	{
		_avatarData = avatarData;
	}
}
