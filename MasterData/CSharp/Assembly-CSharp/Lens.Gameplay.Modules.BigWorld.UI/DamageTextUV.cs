using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

[Serializable]
public class DamageTextUV
{
	public EDamageTextLanguage damageTextLanguage;

	public UVInfo[] mainTextUVs;

	[SerializeField]
	public Texture2D mainTexture;

	[SerializeField]
	public Texture2D smallTexture;

	public UVInfo[] smallTextUVs;
}
