using System;
using UnityEngine;

[CreateAssetMenu(menuName = "VR/Decal Modifier Parameter")]
public class EffectDecalModifierParam : ScriptableObject
{
	[Serializable]
	public class PropAndCurve
	{
		public string name;

		public AnimationCurve curve;
	}

	public float time = 1f;

	public Gradient color;

	public bool linearColor;

	public PropAndCurve[] propCurves;
}
