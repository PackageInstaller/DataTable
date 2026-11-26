using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.Montage;

[Serializable]
[MontageBindClipType(typeof(MontageAnimatorClip))]
public class MontageAnimatorClipData : MontageClipData
{
	[SerializeField]
	public string animStateName;

	[SerializeField]
	public int animStateHash;
}
