using System;

namespace Flux.Ability;

[Serializable]
public enum ERoleAnimLayerFlux : byte
{
	None,
	BaseLayer,
	OverridableFullBodyMontageLayer_01,
	OverridableFullBodyMontageLayer_02,
	OverridableFullBodyMontageLayer_03,
	BaseLayerAdditive,
	UpperBodyLayer,
	UpperBodyMontage_01,
	UpperBodyMontage_02,
	UpperBodyMontage_03,
	UpperBodyLayerAdditive_01,
	UpperBodyLayerAdditive_02,
	UpperBodyLayerAdditive_03,
	FullBodyMontageLayer_01,
	FullBodyMontageLayer_02,
	FullBodyMontageLayer_03,
	FullBodyMontageAdditiveLayer_01,
	FullBodyMontageAdditiveLayer_02,
	FullBodyMontageAdditiveLayer_03,
	CharacterSpecificMaskAdditiveLayer_01,
	MaxCount
}
