using System;

namespace CSnap.Client;

[Serializable]
public enum EHumanoidFullBodyMontageLayerState
{
	None,
	Vault,
	FullBodyMontage,
	UpperBodyAdditiveMontage,
	UpperBodyMontage,
	ResurrectOthers,
	Resurrected,
	Montage,
	Death,
	Casual,
	Stun,
	Repel
}
