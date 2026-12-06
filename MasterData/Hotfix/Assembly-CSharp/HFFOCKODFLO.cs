using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public sealed class HFFOCKODFLO
{
	private struct NONLHCBHFMJ
	{
		public MDCBNMIPCGE BGLHCGFGFEN;

		public TaskCompletionSource<KGPAILJOAEP> AGFMDODHFLC;

		public int HGHBNPOAOEP;
	}

	public const float IDKPHOAKDIC = 20f;

	private const double ILLJJFLMCIL = 1.0;

	private const double LKBDHOPCKPN = 0.2;

	private readonly List<NONLHCBHFMJ> OFFCDLMGKEL = new List<NONLHCBHFMJ>();

	private int PLEENMMMFPI = -1;

	private double BHJIGDMJNKF;

	private double HCFPHOPEKKM = 1.0;

	private int NJGHKFICDFN;

	public int FCPKHNNCJHH => OFFCDLMGKEL.Count;

	public Task<KGPAILJOAEP> KGCAKNEOCGF(MDCBNMIPCGE NDADPNBIFNF)
	{
		TaskCompletionSource<KGPAILJOAEP> taskCompletionSource = new TaskCompletionSource<KGPAILJOAEP>();
		OFFCDLMGKEL.Add(new NONLHCBHFMJ
		{
			BGLHCGFGFEN = NDADPNBIFNF,
			AGFMDODHFLC = taskCompletionSource,
			HGHBNPOAOEP = NJGHKFICDFN++
		});
		return taskCompletionSource.Task;
	}

	private int EMNAJPCCIOD()
	{
		int num = 0;
		float num2 = OFFCDLMGKEL.get_Item(0).BGLHCGFGFEN.KFFJPGBCAGE;
		for (int i = 1; i < OFFCDLMGKEL.Count; i++)
		{
			float num3 = OFFCDLMGKEL.get_Item(i).BGLHCGFGFEN.KFFJPGBCAGE;
			if (num3 < num2 || (num3 == num2 && OFFCDLMGKEL.get_Item(i).HGHBNPOAOEP < OFFCDLMGKEL.get_Item(num).HGHBNPOAOEP))
			{
				num = i;
				num2 = num3;
			}
		}
		return num;
	}

	public void PCKJLAEIIED()
	{
		if (OFFCDLMGKEL.Count != 0)
		{
			NONLHCBHFMJ[] array = OFFCDLMGKEL.ToArray();
			OFFCDLMGKEL.Clear();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].AGFMDODHFLC.TrySetResult(default);
			}
		}
	}

	public void GHBMOGLGNPK(double LIFNBJPLCHJ, KGPAILJOAEP IDBPBGDCJBC)
	{
		AFKLNPDJFFN();
		if (IDBPBGDCJBC.FININNHNFAE && IDBPBGDCJBC.JBKOCGAADFA == PLEENMMMFPI)
		{
			BHJIGDMJNKF += LIFNBJPLCHJ - IDBPBGDCJBC.DAAAKGBOOMB;
		}
		else
		{
			BHJIGDMJNKF += LIFNBJPLCHJ;
		}
		HCFPHOPEKKM += (LIFNBJPLCHJ - HCFPHOPEKKM) * 0.2;
	}

	public void BJHOHJIMLGM()
	{
		AFKLNPDJFFN();
		while (OFFCDLMGKEL.Count > 0 && BHJIGDMJNKF < 20.0)
		{
			int index = EMNAJPCCIOD();
			NONLHCBHFMJ nONLHCBHFMJ = OFFCDLMGKEL.get_Item(index);
			OFFCDLMGKEL.RemoveAt(index);
			if (nONLHCBHFMJ.BGLHCGFGFEN.HCGADDJLGDG)
			{
				nONLHCBHFMJ.AGFMDODHFLC.TrySetResult(default);
				continue;
			}
			double hCFPHOPEKKM = HCFPHOPEKKM;
			BHJIGDMJNKF += hCFPHOPEKKM;
			nONLHCBHFMJ.AGFMDODHFLC.TrySetResult(new KGPAILJOAEP
			{
				FININNHNFAE = true,
				JBKOCGAADFA = PLEENMMMFPI,
				DAAAKGBOOMB = hCFPHOPEKKM
			});
		}
	}

	private void AFKLNPDJFFN()
	{
		int frameCount = Time.frameCount;
		if (frameCount != PLEENMMMFPI)
		{
			PLEENMMMFPI = frameCount;
			BHJIGDMJNKF = 0.0;
		}
	}

	public void KNGGCNGJEIK(KGPAILJOAEP IDBPBGDCJBC)
	{
		AFKLNPDJFFN();
		if (IDBPBGDCJBC.FININNHNFAE && IDBPBGDCJBC.JBKOCGAADFA == PLEENMMMFPI)
		{
			BHJIGDMJNKF -= IDBPBGDCJBC.DAAAKGBOOMB;
		}
	}

	public bool GDKBMGLFBFH()
	{
		AFKLNPDJFFN();
		if (OFFCDLMGKEL.Count == 0)
		{
			return BHJIGDMJNKF < 20.0;
		}
		return false;
	}
}
