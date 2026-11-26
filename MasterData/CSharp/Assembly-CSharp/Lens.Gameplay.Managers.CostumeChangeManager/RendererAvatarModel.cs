using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class RendererAvatarModel : AvatarModelBase
{
	public const int INTERVAL_LOD = 7;

	public override string modelName => "RendererAvatarModel";

	public override EBiologyOrder order => EBiologyOrder.Base;

	public RendererSerializeData rendererData => sData.renderer;

	public override void OnInitialize()
	{
		if (!Application.isPlaying)
		{
			UpdateLayerIndex();
		}
	}

	private void UpdateLayerIndex()
	{
		int layerIndex = sData.layerIndex;
		avatar.modelControl.renderBev.ApplyLayerIndex(layerIndex, ERenderLayer.BiologyAvatar);
	}
}
