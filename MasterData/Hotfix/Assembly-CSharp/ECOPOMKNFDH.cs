using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class ECOPOMKNFDH : DBDLPOGKNHK
{
	private float ALEKNBAGAPN;

	private List<KAJALKHNKII> CAPBONICFCP = new List<KAJALKHNKII>();

	private float JHAPPEPODDK;

	private const float PGKAHIEKFLB = 5f;

	private List<GEHLNJOEFPL> BFAGGMGGMNJ = new List<GEHLNJOEFPL>();

	protected override void NCKDOOGFGHJ()
	{
		ALEKNBAGAPN = 0f;
		JHAPPEPODDK = 0f;
		PJMCJFAEDFP pJMCJFAEDFP = null;
		foreach (GEHLNJOEFPL item2 in BFAGGMGGMNJ)
		{
			uint aDGAEJOCILH = item2.ADGAEJOCILH;
			if (pJMCJFAEDFP == null)
			{
				pJMCJFAEDFP = PEIMNEINELE.JINMJKMEGOE.ICELANLPIMM(aDGAEJOCILH);
			}
			long id = item2.DONIJOKCEHD;
			NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.EFNOKNLJFLE(aDGAEJOCILH);
			OCIFEJLGGIK dataById = LKPKEOCIFAI.HCHDPELNDEK.GetDataById(id);
			ELCJBMGILCA eLCJBMGILCA = null;
			KIGIFPPMDJM kIGIFPPMDJM = null;
			foreach (uint item3 in dataById.CJMNKOPNMGO)
			{
				eLCJBMGILCA = HOMJKCMHFCE.JBPLKBONFMA((int)item3);
				if (eLCJBMGILCA == null)
				{
					continue;
				}
				foreach (uint item4 in eLCJBMGILCA.OFGOLHHNPDF)
				{
					if (nCNLJOAEJGK.GPNEDNDNELJ == item4)
					{
						kIGIFPPMDJM = HOMJKCMHFCE.BCAMEMFLENF(eLCJBMGILCA.JMMBCAFFMFE);
					}
				}
			}
			if (kIGIFPPMDJM != null)
			{
				KAJALKHNKII item = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.JCEJGKIFNHB(kIGIFPPMDJM.IHCHOJFOAAJ, JPNENBBAEPN, null);
				CAPBONICFCP.Add(item);
				ALEKNBAGAPN++;
			}
			else
			{
				NKPCJIMOOLG.NHADPLDNKPF("EventSpawnWarningPreload 表找不到对应数据");
			}
		}
		if (ALEKNBAGAPN <= 0f)
		{
			HHJFKIFEALP();
		}
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableDirectorLog))
		{
			AHIHNDPHAFC.ONGEBMFMDIK.BNPBOAHPEJA(false, "[BattleDirector] {0} Start frameCount = {1}", GetType(), Time.frameCount);
		}
	}

	private void JPNENBBAEPN(Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		((GameObject)BPNAMLNEDMJ).SetActive(value: false);
		ALEKNBAGAPN--;
	}

	protected override void INKIBAGGHGI()
	{
		JHAPPEPODDK += Time.deltaTime;
		if (ALEKNBAGAPN <= 0f)
		{
			foreach (KAJALKHNKII item in CAPBONICFCP)
			{
				item.KHLIIDKDIIM();
			}
			CAPBONICFCP.Clear();
			HHJFKIFEALP();
		}
		else if (JHAPPEPODDK >= 5f)
		{
			NKPCJIMOOLG.HCACLDKOOCC("EventSpawnWarningPreload预加载超时");
			HHJFKIFEALP();
		}
	}

	public ECOPOMKNFDH(JPMCKLGCGJI GFOEDMDCOFD)
	{
		if (GFOEDMDCOFD.BMNIEEOHEIA == JPMCKLGCGJI.HABAEPBOPBM.EventSpawnWarning)
		{
			IBNMKMMAJFP.ELOBBBBMOCF eLOBBBBMOCF = LKPKEOCIFAI.PIOKPAOAMHC.GetDataById(GFOEDMDCOFD.FDGBMNHFJAL).IDBIBJIHOJG;
			BFAGGMGGMNJ.AddRange(eLOBBBBMOCF.BNFCAIOMNKI);
		}
		else
		{
			if (GFOEDMDCOFD.BMNIEEOHEIA != JPMCKLGCGJI.HABAEPBOPBM.EventSub2MainSpawnWarning)
			{
				return;
			}
			foreach (HBOBPFFKFAM item in GFOEDMDCOFD.JLCLINICOCA.CGEIPFNNNGC)
			{
				BFAGGMGGMNJ.Add(new GEHLNJOEFPL
				{
					ADGAEJOCILH = item.BMIIGAFHLBN,
					DONIJOKCEHD = (int)item.NIGNAOPNOIE,
					MGHIEECMJPG = item.KKKOOFAJKLH,
					CKMIEHPKJPO = item.LOPFNMMPNPH,
					MICLJJNHJEA = new Vector2(item.OCIPEFDNGOB, item.OCIPEFDNGOB)
				});
			}
		}
	}
}
