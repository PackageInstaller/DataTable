using System;

namespace CSnap.Client;

[Serializable]
public enum ELayerType : byte
{
	Base,
	LowFullBodyMontage_01,
	LowFullBodyMontage_02,
	LowFullBodyMontage_03,
	UpperBody,
	UpperBodyAdditive_01,
	UpperBodyAdditive_02,
	UpperBodyAdditive_03,
	UpperBodyMontage_01,
	UpperBodyMontage_02,
	UpperBodyMontage_03,
	HighFullBodyMontage_01,
	HighFullBodyMontage_02,
	HighFullBodyMontage_03,
	Max
}
