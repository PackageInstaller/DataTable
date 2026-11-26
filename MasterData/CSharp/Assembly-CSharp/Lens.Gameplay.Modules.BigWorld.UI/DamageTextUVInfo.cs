using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

[Serializable]
public class DamageTextUVInfo : ScriptableObject
{
	public UVInfo[] rampUVs;

	public List<DamageTextUV> damageTextUvs;

	[SerializeField]
	public Texture2D rampTexture;
}
