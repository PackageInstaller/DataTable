using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class DHEFHKPGBGF
{
	private List<Vector3> BAAKMGEFIOO;

	private List<float> GAFGAMKHCJJ;

	[CompilerGenerated]
	private float GILPOKGAFFL__BackingField;

	public float LBGOKKFGPLM
	{
		[CompilerGenerated]
		get
		{
			return GILPOKGAFFL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GILPOKGAFFL__BackingField = value;
		}
	}

	public DHEFHKPGBGF(IList<Vector3> PLBJLNMMDCI)
	{
		BAAKMGEFIOO = new List<Vector3>(PLBJLNMMDCI);
		Update();
	}

	public void NGLMGGFMBEL()
	{
		for (int i = 1; i < BAAKMGEFIOO.Count; i++)
		{
			Debug.DrawLine(BAAKMGEFIOO.get_Item(i - 1), BAAKMGEFIOO.get_Item(i), Color.red, 10f);
		}
	}

	private void Update()
	{
		GAFGAMKHCJJ = new List<float>(BAAKMGEFIOO.Count);
		LBGOKKFGPLM = 0f;
		GAFGAMKHCJJ.Clear();
		GAFGAMKHCJJ.Add(0f);
		for (int i = 1; i < BAAKMGEFIOO.Count; i++)
		{
			float num = Vector3.Distance(BAAKMGEFIOO.get_Item(i), BAAKMGEFIOO.get_Item(i - 1));
			LBGOKKFGPLM += num;
			GAFGAMKHCJJ.Add(LBGOKKFGPLM);
		}
	}

	public Vector3 KLKBPNJFKOC(float DJJDPCHMMOL)
	{
		if (BAAKMGEFIOO.Count == 0)
		{
			return Vector3.zero;
		}
		if (BAAKMGEFIOO.Count == 1)
		{
			return BAAKMGEFIOO.get_Item(0);
		}
		if (BAAKMGEFIOO.Count == 2)
		{
			if (LBGOKKFGPLM <= Mathf.Epsilon)
			{
				return BAAKMGEFIOO.get_Item(1);
			}
			float t = Mathf.Clamp01(DJJDPCHMMOL / LBGOKKFGPLM);
			return Vector3.Lerp(BAAKMGEFIOO.get_Item(0), BAAKMGEFIOO.get_Item(1), t);
		}
		for (int i = 1; i < GAFGAMKHCJJ.Count; i++)
		{
			if (GAFGAMKHCJJ.get_Item(i) >= DJJDPCHMMOL)
			{
				float t2 = (DJJDPCHMMOL - GAFGAMKHCJJ.get_Item(i - 1)) / (GAFGAMKHCJJ.get_Item(i) - GAFGAMKHCJJ.get_Item(i - 1));
				return Vector3.Lerp(BAAKMGEFIOO.get_Item(i - 1), BAAKMGEFIOO.get_Item(i), t2);
			}
		}
		return BAAKMGEFIOO.get_Item(BAAKMGEFIOO.Count - 1);
	}

	public Vector3 NNANHFAGKBI(float GIANBBJADPH)
	{
		if (BAAKMGEFIOO.Count == 0)
		{
			return Vector3.zero;
		}
		if (BAAKMGEFIOO.Count == 1)
		{
			return BAAKMGEFIOO.get_Item(0);
		}
		float num = Mathf.Clamp01(GIANBBJADPH);
		if (BAAKMGEFIOO.Count == 2)
		{
			return Vector3.Lerp(BAAKMGEFIOO.get_Item(0), BAAKMGEFIOO.get_Item(1), num);
		}
		float num2 = LBGOKKFGPLM * num;
		for (int i = 1; i < GAFGAMKHCJJ.Count; i++)
		{
			if (GAFGAMKHCJJ.get_Item(i) >= num2)
			{
				float t = (num2 - GAFGAMKHCJJ.get_Item(i - 1)) / (GAFGAMKHCJJ.get_Item(i) - GAFGAMKHCJJ.get_Item(i - 1));
				return Vector3.Lerp(BAAKMGEFIOO.get_Item(i - 1), BAAKMGEFIOO.get_Item(i), t);
			}
		}
		return BAAKMGEFIOO.get_Item(BAAKMGEFIOO.Count - 1);
	}
}
