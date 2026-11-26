using System;

namespace Lens.Gameplay.Managers;

[Flags]
public enum ERenderId
{
	Enable = 0,
	MaterialPropBlock = 1,
	SetFloat = 2,
	SetColor = MaterialPropBlock | SetFloat,
	SetVector = 4,
	SetInt = MaterialPropBlock | SetVector,
	SetTexture = SetFloat | SetVector,
	Keyword = SetColor | SetVector,
	KeywordMask = 8,
	DissolveConfig = MaterialPropBlock | KeywordMask,
	Dissolve = SetFloat | KeywordMask,
	Fade = SetColor | KeywordMask,
	FadeControl = SetVector | KeywordMask,
	IceConfig = SetInt | KeywordMask,
	IceOn = SetTexture | KeywordMask,
	IceFade = Keyword | KeywordMask,
	OutlineFadeOn = 0x10,
	OutlineFade = MaterialPropBlock | OutlineFadeOn,
	RimLightIntensity = SetFloat | OutlineFadeOn,
	LayerIndex = SetColor | OutlineFadeOn,
	LayerMask = SetVector | OutlineFadeOn,
	UpdateWhenOffscreen = SetInt | OutlineFadeOn
}
