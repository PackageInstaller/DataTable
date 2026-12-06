using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class MGANEMELNOE : NPJHBDMNFLC
{
	public long NPALPNBOGKG;

	public AIFHJFOPFIN BAKKJGKEHDM;

	protected HCHCFPLAALL DLJOBIBOGIM;

	protected List<PMLJBCEJODO> OAHMNJCKLGB;

	protected List<uint> DKIJDBICABH = new List<uint>();

	protected List<uint> OOBJKCHGIGA = new List<uint>();

	public MGANEMELNOE(Camera NKAPEHMHMDB, HNOIJIAPLAD DMLAAAJAFLL, OEOEHHODOMN IAFDJEGAPCB, long PHOPOONHANL, List<PMLJBCEJODO> MJBCLIGOCKL, HCHCFPLAALL NAKLENJIEGC = HCHCFPLAALL.None)
		: base(NKAPEHMHMDB, DMLAAAJAFLL, IAFDJEGAPCB)
	{
		NPALPNBOGKG = PHOPOONHANL;
		DLJOBIBOGIM = NAKLENJIEGC;
		OAHMNJCKLGB = MJBCLIGOCKL;
		BAKKJGKEHDM = IAFDJEGAPCB.JOKJKBCBJAG("PvpStageParam") as AIFHJFOPFIN;
	}

	private void BGHIHAEBPNE(PHKICOOEBGF[] MJBCLIGOCKL)
	{
		if (OOBJKCHGIGA == null)
		{
			OOBJKCHGIGA = new List<uint>(MJBCLIGOCKL.Length);
		}
		OOBJKCHGIGA.Clear();
		foreach (PHKICOOEBGF pHKICOOEBGF in MJBCLIGOCKL)
		{
			if (pHKICOOEBGF.FJLPDJOIEAI == 0L && pHKICOOEBGF.IGCNNBMKLBP.FBHCKJCJMCL == FBHCKJCJMCL.None)
			{
				OOBJKCHGIGA.Add((uint)pHKICOOEBGF.KOPEKKOAHAD);
			}
		}
	}

	protected override void IHNICLNKPGL()
	{
		if (DLJOBIBOGIM == HCHCFPLAALL.Challenge)
		{
			Singleton<MFLIDGNAOFD>.Instance.DCECKIMKMHJ((int)PLIAKPIMEOB.IHCHOJFOAAJ, BAKKJGKEHDM);
		}
		else
		{
			Debug.LogError("PVP 战斗类型未知！");
		}
	}

	protected override void JMKPNDIKBPI()
	{
		BFNMHCFDELN = JNPLIJFMHMB.eEmbattle;
		KHGBPEGKANO.JPFANPLMPAI(PLIAKPIMEOB, GGOAFPJADHM, this, OAHMNJCKLGB, BAKKJGKEHDM);
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		DKIJDBICABH?.Clear();
		DKIJDBICABH = null;
		OOBJKCHGIGA?.Clear();
		OOBJKCHGIGA = null;
	}

	private bool CCDDAPJMMOL(PHKICOOEBGF[] MJBCLIGOCKL)
	{
		if (MJBCLIGOCKL.Length != OOBJKCHGIGA.Count)
		{
			return false;
		}
		foreach (PHKICOOEBGF pHKICOOEBGF in MJBCLIGOCKL)
		{
			bool flag = false;
			foreach (uint item in OOBJKCHGIGA)
			{
				if (pHKICOOEBGF.KOPEKKOAHAD == item)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	protected override void BPIGNNOPBEM()
	{
		base.BPIGNNOPBEM();
		Singleton<MessageSystemEx>.Instance.SendMessage(301065u, null, PLIAKPIMEOB.BJHIGAPDGBP);
	}

	public override void MFENAKJBOEH(List<uint> CKGCAOMHEGM, uint JBPMFCIHKIC = 0u)
	{
		if (CKGCAOMHEGM != null && CKGCAOMHEGM.Count != 0)
		{
			OOBJKCHGIGA.Clear();
			OOBJKCHGIGA.AddRange(CKGCAOMHEGM);
		}
	}

	protected override void CKLOCACLAFG(PHKICOOEBGF[] MJBCLIGOCKL, BJKCBLHBPGJ[] APLHFKABIOE)
	{
		if (OOBJKCHGIGA == null || OOBJKCHGIGA.Count != MJBCLIGOCKL.Length || !CCDDAPJMMOL(MJBCLIGOCKL))
		{
			BGHIHAEBPNE(MJBCLIGOCKL);
		}
		Singleton<MFLIDGNAOFD>.Instance.ECGAKGMMKLK(MJBCLIGOCKL, OOBJKCHGIGA);
	}

	protected override void FKMNHDAJJEB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		base.FKMNHDAJJEB(IHIJNGMLPPK);
		PCOILLAMMGA pCOILLAMMGA = (PCOILLAMMGA)IHIJNGMLPPK.PGLIFEADPLM;
		Singleton<IPEDFCLPJCD>.Instance.DNHLDDJIHAG(NPALPNBOGKG, DLJOBIBOGIM, pCOILLAMMGA.AKKIOHAPEMJ);
	}
}
