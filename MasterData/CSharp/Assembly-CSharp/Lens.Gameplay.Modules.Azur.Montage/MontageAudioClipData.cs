using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.Montage;

[Serializable]
[MontageBindClipType(typeof(MontageAudioClip))]
public class MontageAudioClipData : MontageClipData
{
	[SerializeField]
	public AkTimelineEventData akTimelineEventData;
}
