using System;
using System.Collections.Generic;
using UnityEngine;

namespace RampCreator;

[Serializable]
public class CustomGradient : ScriptableObject
{
	public enum FPALDJMHOHJ
	{
		Linear,
		Discrete
	}

	[Serializable]
	public struct ColourKey(Color HMPKGECGBGP, float LMPKNNDBFFF)
	{
		public Color Colour = HMPKGECGBGP;

		public float Time = LMPKNNDBFFF;
	}

	public FPALDJMHOHJ blendMode;

	public bool randomizeColour;

	[SerializeField]
	private List<ColourKey> keys = new List<ColourKey>();

	public int NumKeys => keys.Count;

	public int EOIMFLCGLFB(int JFDBEBMJNEE, float LMPKNNDBFFF)
	{
		LMPKNNDBFFF = Mathf.Clamp01(LMPKNNDBFFF);
		Color colour = keys.get_Item(JFDBEBMJNEE).Colour;
		KHDNOAGFLFD(JFDBEBMJNEE);
		return EHNDIAMKHAI(colour, LMPKNNDBFFF);
	}

	public void GMNOFAJHLEO(ref Color[] FCCBAOGFLFI)
	{
		int num = FCCBAOGFLFI.Length;
		for (int i = 0; i < num; i++)
		{
			FCCBAOGFLFI[i] = NNANHFAGKBI((float)i / (float)(num - 1));
		}
	}

	public void LPGHBBNLIFA()
	{
		EHNDIAMKHAI(Color.white, 1f);
		EHNDIAMKHAI(Color.black, 0f);
	}

	public void ENDCICPECMN(int JFDBEBMJNEE, Color IJJOKMHFOKD)
	{
		keys.set_Item(JFDBEBMJNEE, new ColourKey(IJJOKMHFOKD, keys.get_Item(JFDBEBMJNEE).Time));
	}

	public int EHNDIAMKHAI(Color HMPKGECGBGP, float LMPKNNDBFFF)
	{
		ColourKey item = new ColourKey(HMPKGECGBGP, LMPKNNDBFFF);
		for (int i = 0; i < keys.Count; i++)
		{
			if (item.Time < keys.get_Item(i).Time)
			{
				keys.Insert(i, item);
				return i;
			}
		}
		keys.Add(item);
		return keys.Count - 1;
	}

	public void KHDNOAGFLFD(int JFDBEBMJNEE)
	{
		if (keys.Count >= 2)
		{
			keys.RemoveAt(JFDBEBMJNEE);
		}
	}

	public Color NNANHFAGKBI(float LMPKNNDBFFF)
	{
		ColourKey colourKey = keys.get_Item(0);
		ColourKey colourKey2 = keys.get_Item(keys.Count - 1);
		for (int i = 0; i < keys.Count; i++)
		{
			if (keys.get_Item(i).Time < LMPKNNDBFFF)
			{
				colourKey = keys.get_Item(i);
			}
			if (keys.get_Item(i).Time > LMPKNNDBFFF)
			{
				colourKey2 = keys.get_Item(i);
				break;
			}
		}
		if (blendMode == FPALDJMHOHJ.Linear)
		{
			float t = Mathf.InverseLerp(colourKey.Time, colourKey2.Time, LMPKNNDBFFF);
			return Color.Lerp(colourKey.Colour, colourKey2.Colour, t);
		}
		return colourKey2.Colour;
	}

	public Texture2D PMCMEMPGGBF(Texture2D AOADCNPBNJH)
	{
		int width = AOADCNPBNJH.width;
		Color[] array = new Color[width];
		for (int i = 0; i < width; i++)
		{
			array[i] = NNANHFAGKBI((float)i / (float)(width - 1));
		}
		AOADCNPBNJH.SetPixels(array);
		AOADCNPBNJH.Apply();
		return AOADCNPBNJH;
	}

	public ColourKey AGNLCPMJJAG(int LMOJOLOLOCJ)
	{
		return keys.get_Item(LMOJOLOLOCJ);
	}
}
