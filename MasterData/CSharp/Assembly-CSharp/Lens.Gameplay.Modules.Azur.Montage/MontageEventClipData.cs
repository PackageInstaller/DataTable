using System;
using Lens.Gameplay.Tools;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.Montage;

[Serializable]
[MontageBindClipType(typeof(MontageEventClip))]
public class MontageEventClipData : MontageClipData
{
	[SerializeField]
	public EventClip.EEventType eventType;

	[SerializeField]
	public string emojiName;

	[SerializeField]
	public string eventName;
}
