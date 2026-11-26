using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public class WardrobeClipData : ScriptableObject
{
	public List<AnimationData> list = new List<AnimationData>();

	public List<ClipData> clips = new List<ClipData>();

	public float length;

	[NonSerialized]
	public float time;
}
