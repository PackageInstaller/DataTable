using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public class AAIIIHHJBLM
{
	private class HHBENHPMFGA
	{
		private Text BFDBOIFOODE;

		private RectTransform CCLGGJGMFPJ;

		private GameObject AAFLPOEJELP;

		private Vector3 JHGDCAPEHOA;

		private float FKMKLINIJPD;

		private LayoutGroup[] FBHGMDCCEJC;

		public bool JMPMDLNJKKJ
		{
			get
			{
				return AAFLPOEJELP.activeSelf;
			}
			set
			{
				AAFLPOEJELP.SetActive(value);
			}
		}

		public bool Update(float PBJNMIALFIJ, Camera NKAPEHMHMDB, Camera CHDILGJOOFN, RectTransform NMMILDIJDLE)
		{
			HNPDKPBBNJF.IHNJBBGADJC(CHDILGJOOFN, JHGDCAPEHOA, NMMILDIJDLE, CCLGGJGMFPJ, NKAPEHMHMDB);
			FKMKLINIJPD -= PBJNMIALFIJ;
			return FKMKLINIJPD <= 0f;
		}

		public HHBENHPMFGA(Transform PPJGFEAOAKE)
		{
			AAFLPOEJELP = PPJGFEAOAKE.gameObject;
			BFDBOIFOODE = BJELBPNBMGF.HFDJAMHIMAA<Text>(PPJGFEAOAKE, "BGImage/Text_SkillName");
			CCLGGJGMFPJ = PPJGFEAOAKE.GetComponent<RectTransform>();
			FBHGMDCCEJC = CCLGGJGMFPJ.GetComponentsInChildren<LayoutGroup>();
		}

		public void FJCKNDEFDKB(string LOFOELMBDBM, Vector3 OPADFCOKLIM, float MKLGCENPBKL)
		{
			BFDBOIFOODE.text = LOFOELMBDBM;
			JHGDCAPEHOA = OPADFCOKLIM;
			FKMKLINIJPD = MKLGCENPBKL;
			LayoutGroup[] fBHGMDCCEJC = FBHGMDCCEJC;
			for (int i = 0; i < fBHGMDCCEJC.Length; i++)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(fBHGMDCCEJC[i].GetComponent<RectTransform>());
			}
		}

		public void GCOIBHGFMOC()
		{
			if (AAFLPOEJELP != null)
			{
				Object.Destroy(AAFLPOEJELP);
				AAFLPOEJELP = null;
			}
		}
	}

	private Transform EANLGNOHIBE;

	private GameObject JLLEDMMCBMD;

	private RectTransform NPGLFONEEKO;

	private List<HHBENHPMFGA> CHOFFPGEOAG = new List<HHBENHPMFGA>(4);

	private List<HHBENHPMFGA> PNJJMHOPNHC = new List<HHBENHPMFGA>(4);

	private List<NCNLJOAEJGK> FGFBJDFEJMB = new List<NCNLJOAEJGK>(4);

	private void CLBFLDJCFJG(DNJBEJGCEKM IHIJNGMLPPK)
	{
		NCNLJOAEJGK nCNLJOAEJGK = IHIJNGMLPPK.NGKDJOAJPGD as NCNLJOAEJGK;
		if (IHIJNGMLPPK.PGLIFEADPLM == null || nCNLJOAEJGK == null)
		{
			return;
		}
		long iHCHOJFOAAJ = (long)IHIJNGMLPPK.PGLIFEADPLM;
		BIGJNAILOBD bIGJNAILOBD = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.JPOPHDOMOIH(iHCHOJFOAAJ);
		if (bIGJNAILOBD == null)
		{
			return;
		}
		Vector3 oPADFCOKLIM = nCNLJOAEJGK.DNDDFBCEICN + Vector3.up * (float)LKPKEOCIFAI.CJBBBNEDPJE.ICBHDAFJECM;
		float mKLGCENPBKL = (float)LKPKEOCIFAI.CJBBBNEDPJE.FFPPFKIKPFI;
		string lOFOELMBDBM = JPKBLHJDOAI.MEKONCAOKFG(bIGJNAILOBD.FOHGDAFDCAA.MOLMKCBPIAH);
		int num = FGFBJDFEJMB.IndexOf(nCNLJOAEJGK);
		if (num >= 0)
		{
			PNJJMHOPNHC.get_Item(num).FJCKNDEFDKB(lOFOELMBDBM, oPADFCOKLIM, mKLGCENPBKL);
			return;
		}
		HHBENHPMFGA hHBENHPMFGA;
		if (CHOFFPGEOAG.Count > 0)
		{
			hHBENHPMFGA = CHOFFPGEOAG.get_Item(CHOFFPGEOAG.Count - 1);
			CHOFFPGEOAG.RemoveAt(CHOFFPGEOAG.Count - 1);
		}
		else
		{
			hHBENHPMFGA = new HHBENHPMFGA(Object.Instantiate(JLLEDMMCBMD, EANLGNOHIBE, worldPositionStays: false).transform);
		}
		hHBENHPMFGA.JMPMDLNJKKJ = true;
		hHBENHPMFGA.FJCKNDEFDKB(lOFOELMBDBM, oPADFCOKLIM, mKLGCENPBKL);
		PNJJMHOPNHC.Add(hHBENHPMFGA);
		FGFBJDFEJMB.Add(nCNLJOAEJGK);
	}

	private void CNNKOLNCKKL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		NCNLJOAEJGK nCNLJOAEJGK = IHIJNGMLPPK.NGKDJOAJPGD as NCNLJOAEJGK;
		if (IHIJNGMLPPK.PGLIFEADPLM == null || nCNLJOAEJGK == null)
		{
			return;
		}
		int num = (int)IHIJNGMLPPK.PGLIFEADPLM;
		BIGJNAILOBD bIGJNAILOBD = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.JPOPHDOMOIH(num);
		if (bIGJNAILOBD == null)
		{
			return;
		}
		Vector3 oPADFCOKLIM = nCNLJOAEJGK.DNDDFBCEICN + Vector3.up * (float)LKPKEOCIFAI.CJBBBNEDPJE.ICBHDAFJECM;
		float mKLGCENPBKL = (float)LKPKEOCIFAI.CJBBBNEDPJE.FFPPFKIKPFI;
		string lOFOELMBDBM = JPKBLHJDOAI.MEKONCAOKFG(bIGJNAILOBD.FOHGDAFDCAA.MOLMKCBPIAH);
		int num2 = FGFBJDFEJMB.IndexOf(nCNLJOAEJGK);
		if (num2 >= 0)
		{
			PNJJMHOPNHC.get_Item(num2).FJCKNDEFDKB(lOFOELMBDBM, oPADFCOKLIM, mKLGCENPBKL);
			return;
		}
		HHBENHPMFGA hHBENHPMFGA;
		if (CHOFFPGEOAG.Count > 0)
		{
			hHBENHPMFGA = CHOFFPGEOAG.get_Item(CHOFFPGEOAG.Count - 1);
			CHOFFPGEOAG.RemoveAt(CHOFFPGEOAG.Count - 1);
		}
		else
		{
			hHBENHPMFGA = new HHBENHPMFGA(Object.Instantiate(JLLEDMMCBMD, EANLGNOHIBE, worldPositionStays: false).transform);
		}
		hHBENHPMFGA.JMPMDLNJKKJ = true;
		hHBENHPMFGA.FJCKNDEFDKB(lOFOELMBDBM, oPADFCOKLIM, mKLGCENPBKL);
		PNJJMHOPNHC.Add(hHBENHPMFGA);
		FGFBJDFEJMB.Add(nCNLJOAEJGK);
	}

	public void KBIEPEIGKDF(Camera NKAPEHMHMDB, Camera CHDILGJOOFN)
	{
		float deltaTime = Time.deltaTime;
		if (!(CHDILGJOOFN != null) || !(NKAPEHMHMDB != null))
		{
			return;
		}
		for (int num = PNJJMHOPNHC.Count - 1; num >= 0; num--)
		{
			HHBENHPMFGA hHBENHPMFGA = PNJJMHOPNHC.get_Item(num);
			if (hHBENHPMFGA.Update(deltaTime, NKAPEHMHMDB, CHDILGJOOFN, NPGLFONEEKO))
			{
				PNJJMHOPNHC.RemoveAt(num);
				FGFBJDFEJMB.RemoveAt(num);
				hHBENHPMFGA.JMPMDLNJKKJ = false;
				CHOFFPGEOAG.Add(hHBENHPMFGA);
			}
		}
	}

	public void GCOIBHGFMOC()
	{
		if (JLLEDMMCBMD != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(JLLEDMMCBMD);
			JLLEDMMCBMD = null;
		}
		foreach (HHBENHPMFGA item in CHOFFPGEOAG)
		{
			item.GCOIBHGFMOC();
		}
		CHOFFPGEOAG.Clear();
		foreach (HHBENHPMFGA item2 in PNJJMHOPNHC)
		{
			item2.GCOIBHGFMOC();
		}
		PNJJMHOPNHC.Clear();
		FGFBJDFEJMB.Clear();
	}

	public AAIIIHHJBLM(Transform IIHMKDNGOAA)
	{
		JLLEDMMCBMD = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("Combat/UICombatGridItem.prefab", MOAEJIFDJCF: false);
		GameObject gameObject = new GameObject("SpecialGridCmdInfoRoot");
		gameObject.transform.SetParent(IIHMKDNGOAA, worldPositionStays: false);
		NPGLFONEEKO = gameObject.AddComponent<RectTransform>();
		EANLGNOHIBE = gameObject.transform;
	}
}
