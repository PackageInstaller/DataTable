using System.Collections.Generic;
using IQIGame.Rendering;
using UnityEngine;
using UnityEngine.Timeline;

namespace IQIGame.Extension.Transfer;

[TrackColor(0.6f, 0.2f, 0.8f)]
[TrackClipType(typeof(MaterialTransferClip))]
public class MaterialTransferTrack : DataTransferTrackBase
{
	public Material material;

	public List<MaterialProps> unifiedProperties;

	public override GameRender.PropertyType ValueType => GameRender.PropertyType.SingleMaterial;

	public override TransferMixKey GetMixerKey()
	{
		return new TransferMixKey
		{
			propertyKey = PropertyKey,
			transferType = transferType,
			valueType = ValueType,
			volumeType = volumeType,
			volumeLink = GameRenderPostProcess.LinkVolumeDefine(volumeType),
			usingMaterial = material,
			materialProperties = unifiedProperties
		};
	}
}
