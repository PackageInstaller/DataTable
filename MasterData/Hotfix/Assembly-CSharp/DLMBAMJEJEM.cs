using System.Collections.Generic;
using UnityEngine;

public class DLMBAMJEJEM
{
	private List<ComputeBuffer> BIDAOKJLHHC;

	private List<ComputeBuffer> AKDCFBMBLHI;

	private int NKECONKLHPB;

	private int EFKIBNNFDDC;

	private ComputeBufferType DPHKIJKNJMH;

	public void GCOIBHGFMOC()
	{
		foreach (ComputeBuffer item in BIDAOKJLHHC)
		{
			item.Release();
		}
		foreach (ComputeBuffer item2 in AKDCFBMBLHI)
		{
			item2.Release();
		}
	}

	public DLMBAMJEJEM(int CCFNJIAIHMB, int KHKDIAMAGGA, ComputeBufferType PAPJDGEPNMB, int HGBFLAPDKOG)
	{
		NKECONKLHPB = CCFNJIAIHMB;
		EFKIBNNFDDC = KHKDIAMAGGA;
		DPHKIJKNJMH = PAPJDGEPNMB;
		BIDAOKJLHHC = new List<ComputeBuffer>(HGBFLAPDKOG);
		AKDCFBMBLHI = new List<ComputeBuffer>();
	}

	public void NALMLFBHNBK()
	{
		BIDAOKJLHHC.AddRange(AKDCFBMBLHI);
		AKDCFBMBLHI.Clear();
	}

	public ComputeBuffer GMBACJEEACH()
	{
		ComputeBuffer computeBuffer;
		if (BIDAOKJLHHC.Count > 0)
		{
			int index = BIDAOKJLHHC.Count - 1;
			computeBuffer = BIDAOKJLHHC.get_Item(index);
			BIDAOKJLHHC.RemoveAt(index);
		}
		else
		{
			computeBuffer = new ComputeBuffer(NKECONKLHPB, EFKIBNNFDDC, DPHKIJKNJMH);
		}
		AKDCFBMBLHI.Add(computeBuffer);
		return computeBuffer;
	}
}
