using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DarkSpace;
using UnityEngine;

public class GPIKGFFKJMB
{
	private readonly List<JIIDFEPFEID> DDIEJAJHMPA = new List<JIIDFEPFEID>();

	private readonly List<JIIDFEPFEID> MAHCIIDIGAB = new List<JIIDFEPFEID>();

	private BDKLKCMACPC BCEIDFDFECC;

	private bool ILKBJOILFNA;

	private bool FEKGKFDGHOF;

	private bool JCKJBFDIBPI;

	private int BAOOJKGCIPO;

	private float DAJCDMAMFBD;

	private int OBMCIMMGMJO;

	private Action<BDKLKCMACPC> NGGIGNINOKP;

	[CompilerGenerated]
	private readonly uint PNPDJPFILGN__BackingField;

	[CompilerGenerated]
	private float AFLKGPCMMBH__BackingField;

	private const float HKPCNPHFCAB = 15f;

	public uint BOEJKPDMCBH
	{
		[CompilerGenerated]
		get
		{
			return PNPDJPFILGN__BackingField;
		}
	}

	public float FHGFCABIMMN
	{
		[CompilerGenerated]
		get
		{
			return AFLKGPCMMBH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AFLKGPCMMBH__BackingField = value;
		}
	}

	private void IBNGOMEDHEE()
	{
		JCKJBFDIBPI = true;
		foreach (JIIDFEPFEID item in MAHCIIDIGAB)
		{
			item.IBNGOMEDHEE();
		}
		BCEIDFDFECC = BDKLKCMACPC.Complete;
		NGGIGNINOKP?.Invoke(BCEIDFDFECC);
	}

	public void EKELMLFAEFL()
	{
		if (!ILKBJOILFNA || JCKJBFDIBPI)
		{
			return;
		}
		FEKGKFDGHOF = false;
		foreach (JIIDFEPFEID item in MAHCIIDIGAB)
		{
			item.EKELMLFAEFL();
		}
	}

	public void GCOIBHGFMOC()
	{
		if (!ILKBJOILFNA)
		{
			return;
		}
		foreach (JIIDFEPFEID item in DDIEJAJHMPA)
		{
			item.GCOIBHGFMOC();
		}
		DDIEJAJHMPA.Clear();
		MAHCIIDIGAB.Clear();
	}

	public void Update(float PHLIBECGKMO)
	{
		if (ILKBJOILFNA && !JCKJBFDIBPI && !FEKGKFDGHOF)
		{
			DAJCDMAMFBD += PHLIBECGKMO;
			HLHJAGDJIBA();
			JODBHGDFDHP(PHLIBECGKMO);
		}
	}

	public void FANBMNGPLKC()
	{
		if (!ILKBJOILFNA || JCKJBFDIBPI)
		{
			return;
		}
		FEKGKFDGHOF = true;
		foreach (JIIDFEPFEID item in MAHCIIDIGAB)
		{
			item.FANBMNGPLKC();
		}
	}

	public void PADJHECFOCO(Action<BDKLKCMACPC> LBMGENDDBAI)
	{
		if (ILKBJOILFNA || !DMAIBPDOCDD.BNNAOFANOEO.CEHFLNFNONE.BDFOCHGIHLA.AFFJPPPMDLD())
		{
			LBMGENDDBAI(BDKLKCMACPC.PlayFailed);
			return;
		}
		ILKBJOILFNA = true;
		NGGIGNINOKP = LBMGENDDBAI;
		DAJCDMAMFBD = 0f;
		Update(0f);
	}

	private void JODBHGDFDHP(float PHLIBECGKMO)
	{
		foreach (JIIDFEPFEID item in MAHCIIDIGAB)
		{
			item.Update(PHLIBECGKMO);
		}
	}

	public GPIKGFFKJMB(NIBLELJNBMD APPPNBFMJHG, Queue<OKFDNLAHEJO> MFHPDOLGMOB)
	{
		uint num = APPPNBFMJHG.BOEJKPDMCBH;
		OHKHEOEJDIA oHKHEOEJDIA = DMAIBPDOCDD.DABDNJPPGPF.NEKFILCEPKI(num);
		PNPDJPFILGN__BackingField = num;
		BAOOJKGCIPO = 0;
		DAJCDMAMFBD = 0f;
		FEKGKFDGHOF = false;
		JCKJBFDIBPI = false;
		ILKBJOILFNA = false;
		FHGFCABIMMN = 0f;
		foreach (DzPlayableAssetBase item in oHKHEOEJDIA.EDFCOHOJPJN)
		{
			JIIDFEPFEID jIIDFEPFEID = item.LNBCJHKBOEF();
			DDIEJAJHMPA.Add(jIIDFEPFEID);
			jIIDFEPFEID.LPGHBBNLIFA(this, APPPNBFMJHG, MFHPDOLGMOB);
			FHGFCABIMMN = Mathf.Max(FHGFCABIMMN, jIIDFEPFEID.BNLGLMGGLOG);
		}
	}

	private void JPPEDODFBPI(JIIDFEPFEID CALAGKJPPDG)
	{
		try
		{
			BAOOJKGCIPO++;
			CALAGKJPPDG.Start();
		}
		catch (Exception aJHOHMNKFJH)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DzSkill]开始执行task 报错{0}", aJHOHMNKFJH);
		}
		if (CALAGKJPPDG.IOGKIIDMBLJ)
		{
			MAHCIIDIGAB.Add(CALAGKJPPDG);
		}
		if (CALAGKJPPDG.ILHJJCKDBCP == BFBFFFEOIMP.Moment)
		{
			CALAGKJPPDG.IBNGOMEDHEE();
		}
		if (CALAGKJPPDG.OKKMDFJDHMB)
		{
			OBMCIMMGMJO++;
		}
	}

	public void DEOLKPJOOIJ()
	{
		if (!ILKBJOILFNA || JCKJBFDIBPI)
		{
			return;
		}
		JCKJBFDIBPI = true;
		foreach (JIIDFEPFEID item in MAHCIIDIGAB)
		{
			item.DEOLKPJOOIJ();
		}
		BCEIDFDFECC = BDKLKCMACPC.Interrupt;
		NGGIGNINOKP?.Invoke(BCEIDFDFECC);
	}

	private void HLHJAGDJIBA()
	{
		if (!ILKBJOILFNA || JCKJBFDIBPI)
		{
			return;
		}
		if (DAJCDMAMFBD > 15f && OBMCIMMGMJO <= 0)
		{
			DEOLKPJOOIJ();
			return;
		}
		if (BAOOJKGCIPO >= DDIEJAJHMPA.Count)
		{
			if (OBMCIMMGMJO <= 0)
			{
				IBNGOMEDHEE();
			}
			return;
		}
		for (int i = 0; i < DDIEJAJHMPA.Count; i++)
		{
			JIIDFEPFEID jIIDFEPFEID = DDIEJAJHMPA.get_Item(i);
			if (jIIDFEPFEID == null)
			{
				ICGIBJMKKJL.HCACLDKOOCC("[DzSkill]Get null task from existing behavior timeline");
			}
			else if (!(DAJCDMAMFBD < jIIDFEPFEID.JNFCCBKEFEE) && !jIIDFEPFEID.GCKEKIHDCJN)
			{
				JPPEDODFBPI(jIIDFEPFEID);
			}
		}
	}
}
