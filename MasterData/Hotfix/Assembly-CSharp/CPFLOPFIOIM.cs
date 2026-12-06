using System.Collections.Generic;
using UnityEngine;

internal static class CPFLOPFIOIM
{
	private static Dictionary<Font, Material> OKBMEOJIINM = new Dictionary<Font, Material>();

	public static Material GMBACJEEACH(Font PPOHPBNCOJC)
	{
		Material value = null;
		if (OKBMEOJIINM.TryGetValue(PPOHPBNCOJC, out value))
		{
			if (!(value == null))
			{
				return value;
			}
			OKBMEOJIINM.Remove(PPOHPBNCOJC);
		}
		value = new Material(Shader.Find("UI/Unlit/Text Detail"));
		value.mainTexture = PPOHPBNCOJC.material.mainTexture;
		OKBMEOJIINM.Add(PPOHPBNCOJC, value);
		return value;
	}
}
