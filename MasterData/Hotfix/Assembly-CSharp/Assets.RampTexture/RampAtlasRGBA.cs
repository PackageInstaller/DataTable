using System.Collections.Generic;
using UnityEngine;

namespace Assets.RampTexture;

public class RampAtlasRGBA : ScriptableObject
{
	public bool overrideRamps;

	[SerializeField]
	public List<Gradient> ramps = new List<Gradient>();

	[SerializeField]
	public List<string> names = new List<string>();
}
