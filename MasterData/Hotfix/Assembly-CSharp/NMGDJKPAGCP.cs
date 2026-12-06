using System.Collections.Generic;
using UnityEngine;

internal static class NMGDJKPAGCP
{
	private static Dictionary<Texture, Material> HGDHGDFMLOE = new Dictionary<Texture, Material>();

	public static Material GMBACJEEACH(Texture GIANBBJADPH)
	{
		Material value = null;
		if (HGDHGDFMLOE.TryGetValue(GIANBBJADPH, out value))
		{
			return value;
		}
		value = new Material(Canvas.GetDefaultCanvasMaterial());
		value.mainTexture = GIANBBJADPH;
		HGDHGDFMLOE.Add(GIANBBJADPH, value);
		return value;
	}
}
