using System;
using UnityEngine;

namespace Live2D.Cubism.Framework.Json;

[Serializable]
public sealed class CubismExp3Json
{
	[Serializable]
	public struct SerializableExpressionParameter
	{
		[SerializeField]
		public string Id;

		[SerializeField]
		public float Value;

		[SerializeField]
		public string Blend;
	}

	[SerializeField]
	public string Type;

	[SerializeField]
	public float FadeInTime = 1f;

	[SerializeField]
	public float FadeOutTime = 1f;

	[SerializeField]
	public SerializableExpressionParameter[] Parameters;

	public static CubismExp3Json BCBIAEHOEBD(TextAsset MADNPBNJMCE)
	{
		if (!(MADNPBNJMCE == null))
		{
			return BCBIAEHOEBD(MADNPBNJMCE.text);
		}
		return null;
	}

	public static CubismExp3Json BCBIAEHOEBD(string DEGLGBMLCIP)
	{
		if (!string.IsNullOrEmpty(DEGLGBMLCIP))
		{
			return JsonUtility.FromJson<CubismExp3Json>(DEGLGBMLCIP);
		}
		return null;
	}
}
