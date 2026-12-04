using UnityEngine;

namespace CSnap.Client;

public class LobbyScenePrefabComponent_Lottery : LobbyScenePrefabComponent
{
	[SerializeField]
	private Renderer lotteryMainRender;

	private static readonly int BaseMap = Shader.PropertyToID("_BaseMap");

	public void ChangeBg(Texture tex)
	{
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		lotteryMainRender.GetPropertyBlock(materialPropertyBlock, 0);
		materialPropertyBlock.SetTexture(BaseMap, tex);
		lotteryMainRender.SetPropertyBlock(materialPropertyBlock);
	}
}
