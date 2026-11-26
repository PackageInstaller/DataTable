using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.Montage;

[Serializable]
[MontageBindClipType(typeof(MontageGPUSkinAnimClip))]
public class MontageGPUSkinAnimClipData : MontageClipData
{
	[SerializeField]
	public string animStateName;
}
