using System;
using System.Collections.Generic;
using UnityEngine;

public class PKKCAFOCAAL<TView, TData>
{
	private Transform MMMHHOCOLKF;

	private Action<TView, TData> IPOIKLILGOF;

	private Action<TView> JCPFMICNBOD;

	private Action<TView> JGGNFNPOIKH;

	public Func<Transform, TView> EDDNGIODHJM;

	private List<TView> OANCNIOHMIA = new List<TView>();

	private void CMCPAKIELNC(int CLAJAFLEIKJ)
	{
		while (0 <= --CLAJAFLEIKJ)
		{
			TView val = EDDNGIODHJM(MMMHHOCOLKF);
			if (val != null)
			{
				OANCNIOHMIA.Add(val);
				continue;
			}
			break;
		}
	}

	public void OBONONEGGED(Action<TView, TData> IPOIKLILGOF)
	{
		this.IPOIKLILGOF = IPOIKLILGOF;
	}

	public PKKCAFOCAAL(Transform MMMHHOCOLKF)
	{
		this.MMMHHOCOLKF = MMMHHOCOLKF;
	}

	public void NBOIKMMBPBA(Func<Transform, TView> NJNNEHDPCGC)
	{
		EDDNGIODHJM = NJNNEHDPCGC;
	}

	public void DCBINPMIJKJ(Action<TView> IPOIKLILGOF)
	{
		JCPFMICNBOD = IPOIKLILGOF;
	}

	public void NEBGFILMOBN(List<TData> IJJBLEEDEHA)
	{
		int count = OANCNIOHMIA.Count;
		int count2 = IJJBLEEDEHA.Count;
		if (count2 > count)
		{
			CMCPAKIELNC(count2 - count);
		}
		int count3 = OANCNIOHMIA.Count;
		for (int i = 0; i < count3; i++)
		{
			try
			{
				TView val = OANCNIOHMIA.get_Item(i);
				if (val != null)
				{
					if (i < count2)
					{
						IPOIKLILGOF?.Invoke(val, IJJBLEEDEHA.get_Item(i));
					}
					else
					{
						JCPFMICNBOD?.Invoke(val);
					}
				}
			}
			catch (Exception ex)
			{
				ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
			}
		}
	}

	public void FOOCFPKFGFJ(Action<TView> JGGNFNPOIKH)
	{
		this.JGGNFNPOIKH = JGGNFNPOIKH;
	}

	public void MHEEICBDOEE()
	{
		foreach (TView oANCNIOHMIum in OANCNIOHMIA)
		{
			try
			{
				JGGNFNPOIKH?.Invoke(oANCNIOHMIum);
			}
			catch (Exception ex)
			{
				ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
			}
		}
		OANCNIOHMIA.Clear();
	}
}
