using System;
using System.Collections.Generic;
using UnityEngine;

public class PIICAFJMLCM
{
	private float GCOBKENDGMK;

	private DateTime FAAMNAKFCFJ;

	private DateTime FHHJFPLECNB = DateTime.MinValue;

	private readonly string KOOAJELJJPP;

	private Queue<HGDDIHFEKOF> BFINCMPPLAM = new Queue<HGDDIHFEKOF>();

	public void BHHDOODINMK(HGDDIHFEKOF PHDIHHPENJP)
	{
		BFINCMPPLAM.Enqueue(PHDIHHPENJP);
	}

	private void MANOEAPCCOK(int BJJFOLNLHEK = 0)
	{
		if (BFINCMPPLAM.Count == 0)
		{
			return;
		}
		HGDDIHFEKOF hGDDIHFEKOF = BFINCMPPLAM.Peek();
		if (hGDDIHFEKOF.CBCIOCMLBDP == BJJFOLNLHEK)
		{
			NKPCJIMOOLG.GNFCOGGNDKE($"[{KOOAJELJJPP}] 到达step ：{hGDDIHFEKOF.CBCIOCMLBDP} {((!string.IsNullOrEmpty(hGDDIHFEKOF.GNFCOGGNDKE)) ? hGDDIHFEKOF.GNFCOGGNDKE : string.Empty)} 距离上次记录间隔时间（s）: {(DateTime.Now - FAAMNAKFCFJ).TotalSeconds}");
			hGDDIHFEKOF.GPBBNEBMDPF?.Invoke();
			BFINCMPPLAM.Dequeue();
			KBHCBAHHAOO();
			if (BFINCMPPLAM.Count > 0)
			{
				hGDDIHFEKOF = BFINCMPPLAM.Peek();
				NKPCJIMOOLG.GNFCOGGNDKE($"[{KOOAJELJJPP}] 下一个step ：{hGDDIHFEKOF.CBCIOCMLBDP} {((!string.IsNullOrEmpty(hGDDIHFEKOF.GNFCOGGNDKE)) ? hGDDIHFEKOF.GNFCOGGNDKE : string.Empty)}");
			}
		}
	}

	private void KBHCBAHHAOO()
	{
		FAAMNAKFCFJ = DateTime.Now;
	}

	public void MEDGOLCAFDA()
	{
		if (FHHJFPLECNB == DateTime.MinValue)
		{
			FHHJFPLECNB = DateTime.Now;
			FAAMNAKFCFJ = FHHJFPLECNB;
		}
	}

	public PIICAFJMLCM(string LEPCOFHGCIJ)
	{
		KOOAJELJJPP = "[UTILSTIMER] " + LEPCOFHGCIJ;
	}

	public void BHHDOODINMK(params HGDDIHFEKOF[] PHDIHHPENJP)
	{
		foreach (HGDDIHFEKOF pHDIHHPENJP in PHDIHHPENJP)
		{
			BHHDOODINMK(pHDIHHPENJP);
		}
	}

	public void GGMBBFPLMHH()
	{
		GCOBKENDGMK = 0f;
		FAAMNAKFCFJ = DateTime.Now;
		FHHJFPLECNB = DateTime.MinValue;
	}

	public void OKLKJLAPMGP(int BJJFOLNLHEK = 0)
	{
		GCOBKENDGMK += Time.deltaTime;
		MANOEAPCCOK(BJJFOLNLHEK);
	}
}
