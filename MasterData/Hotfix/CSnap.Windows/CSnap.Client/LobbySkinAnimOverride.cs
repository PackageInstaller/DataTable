using System.Collections.Generic;
using UnityEngine;

namespace CSnap.Client;

public class LobbySkinAnimOverride : ScriptableObject
{
	[SerializeField]
	public List<AnimationClip> listSorceAnimClip = new List<AnimationClip>();

	[SerializeField]
	public List<AnimationClip> listOverrideAnimClip = new List<AnimationClip>();
}
