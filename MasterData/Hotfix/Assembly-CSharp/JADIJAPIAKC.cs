using System.Collections.Generic;
using DynamicWorld;
using UnityEngine;

public class JADIJAPIAKC
{
	public List<string> ELCAAHLFOIA = new List<string>();

	public List<string> DKIGPOGNBIG = new List<string>();

	public LightmapsMode DIMIACPONEP;

	public void KEBEGKMBCCP(DynamicWorldLightingData AFBEECJIJGJ)
	{
		for (int i = 0; i < AFBEECJIJGJ.lightmapsPath.Length; i++)
		{
			string item = AFBEECJIJGJ.lightmapsPath[i];
			string item2 = AFBEECJIJGJ.shadowmaskPath[i];
			if (!ELCAAHLFOIA.Contains(item))
			{
				ELCAAHLFOIA.Add(item);
				DKIGPOGNBIG.Add(item2);
			}
		}
	}

	public void NIJCKENBIHJ()
	{
		ELCAAHLFOIA.Clear();
		DKIGPOGNBIG.Clear();
	}

	public int OHOHFNFHNGP(string GHDLJILDMIB)
	{
		for (int i = 0; i < ELCAAHLFOIA.Count; i++)
		{
			string text = ELCAAHLFOIA.get_Item(i);
			if (GHDLJILDMIB == text)
			{
				return i;
			}
		}
		return -1;
	}
}
