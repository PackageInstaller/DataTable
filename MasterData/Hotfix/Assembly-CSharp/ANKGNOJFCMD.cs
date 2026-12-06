using System;
using System.Collections.Generic;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;

public class ANKGNOJFCMD
{
	public bool LNNLPNAHFGH;

	public LKBAIMDPCLA LICBEEKJNFM;

	private List<GEJDDAMFEIB> GEIOAAGINNP = new List<GEJDDAMFEIB>();

	private List<IPIFBFAEOOO> IINNIIINFEA = new List<IPIFBFAEOOO>();

	private List<AIAMOKHKEJG> FCKGAFNKPNB = new List<AIAMOKHKEJG>();

	private int PPDNMBHGLCH;

	private int KPACPBNDPEJ;

	private Action<int> HDPJEOENDKB;

	private int EJOKONBKFLP;

	private RepeatedField<string> OGCEMFIFGJP;

	private bool OCPDDPEBDFB;

	private float DNFPLPJENID;

	private float KIAHAJOPBGL;

	private int CJICJOBNDIE;

	private List<DOEPHGHHFGM> GFEIKBNBDCC = new List<DOEPHGHHFGM>();

	private List<JMKLFMHKNJN> MIMCFDBNFPH = new List<JMKLFMHKNJN>();

	public void LEHMAPKLIKO(int IKHEPJIDDEP, JMKLFMHKNJN LAHJOIEGHKE)
	{
		LICBEEKJNFM = LKPKEOCIFAI.OFBFHBKKPCA.GetDataById(IKHEPJIDDEP);
		DBLNKDNPLBF(LICBEEKJNFM);
		EJOKONBKFLP = LICBEEKJNFM.CCECLLHLEBO;
		OGCEMFIFGJP = LICBEEKJNFM.JLOMKLDEJEK;
		OCPDDPEBDFB = LICBEEKJNFM.DMIGEIKIBNO;
		for (int i = 0; i < LICBEEKJNFM.GHNIPGEEMII.Count; i++)
		{
			GEJDDAMFEIB gEJDDAMFEIB = EBGNCPADOIL(LICBEEKJNFM.GHNIPGEEMII[i], LAHJOIEGHKE);
			if (gEJDDAMFEIB != null)
			{
				GEIOAAGINNP.Add(gEJDDAMFEIB);
			}
		}
		if (EJOKONBKFLP == 1)
		{
			DNFPLPJENID = HLOFELBABKB.LFJCBBNFKIB(OGCEMFIFGJP[0], new List<JMKLFMHKNJN> { LAHJOIEGHKE }, LAHJOIEGHKE);
		}
		for (int j = 0; j < LICBEEKJNFM.GIJACPNFDLI.Count; j++)
		{
			if (LICBEEKJNFM.BKPBFAHEHOI[j] == 1)
			{
				GFEIKBNBDCC.Add(Singleton<OPBJLPKHLLO>.Instance.GEJCCALCACH((uint)LICBEEKJNFM.GIJACPNFDLI[j], LAHJOIEGHKE, 1, DNFPLPJENID) as DOEPHGHHFGM);
			}
		}
	}

	private bool MAGCKKKMBOH(uint KKJMLHJPFPP, JMKLFMHKNJN EBMBKEMFICN, JMKLFMHKNJN CADAAEOBODM)
	{
		bool result = false;
		switch (Singleton<OPBJLPKHLLO>.Instance.IKAAFDOOLPK(KKJMLHJPFPP))
		{
		case PJAIJCGIBEH.SkillResult:
			if (LICBEEKJNFM.BHJJHABHLIL == 5)
			{
				IINNIIINFEA.Add(Singleton<OPBJLPKHLLO>.Instance.GEJCCALCACH(KKJMLHJPFPP, CADAAEOBODM, 1, 0f, CADAAEOBODM) as IPIFBFAEOOO);
			}
			else if (LICBEEKJNFM.BHJJHABHLIL == 14)
			{
				IINNIIINFEA.Add(Singleton<OPBJLPKHLLO>.Instance.GEJCCALCACH(KKJMLHJPFPP, CADAAEOBODM, 1, 0f, CADAAEOBODM) as IPIFBFAEOOO);
			}
			else
			{
				IINNIIINFEA.Add(Singleton<OPBJLPKHLLO>.Instance.GEJCCALCACH(KKJMLHJPFPP, EBMBKEMFICN, 1, 0f, CADAAEOBODM) as IPIFBFAEOOO);
			}
			result = true;
			break;
		case PJAIJCGIBEH.Buff:
			if (LICBEEKJNFM.BHJJHABHLIL == 5)
			{
				FCKGAFNKPNB.Add(Singleton<OPBJLPKHLLO>.Instance.GEJCCALCACH(KKJMLHJPFPP, CADAAEOBODM) as AIAMOKHKEJG);
			}
			else if (LICBEEKJNFM.BHJJHABHLIL == 14)
			{
				FCKGAFNKPNB.Add(Singleton<OPBJLPKHLLO>.Instance.GEJCCALCACH(KKJMLHJPFPP, CADAAEOBODM) as AIAMOKHKEJG);
			}
			else
			{
				FCKGAFNKPNB.Add(Singleton<OPBJLPKHLLO>.Instance.GEJCCALCACH(KKJMLHJPFPP, EBMBKEMFICN) as AIAMOKHKEJG);
			}
			result = true;
			break;
		}
		return result;
	}

	public void EKAPGCHIKMP(bool HBDBPEHOLAP, bool LCLMAJGCADD = false)
	{
		LNNLPNAHFGH = HBDBPEHOLAP;
		for (int i = 0; i < GFEIKBNBDCC.Count; i++)
		{
			GFEIKBNBDCC.get_Item(i).EKAPGCHIKMP(HBDBPEHOLAP);
		}
		if (LCLMAJGCADD || OCPDDPEBDFB)
		{
			for (int j = 0; j < GEIOAAGINNP.Count; j++)
			{
				if (GEIOAAGINNP.get_Item(j) != null && !GEIOAAGINNP.get_Item(j).LNNLPNAHFGH)
				{
					GEIOAAGINNP.get_Item(j)?.EKAPGCHIKMP(OAOGNLALFOE: true);
				}
			}
			GEIOAAGINNP.Clear();
			for (int k = 0; k < IINNIIINFEA.Count; k++)
			{
				if (IINNIIINFEA.get_Item(k) != null && !IINNIIINFEA.get_Item(k).LNNLPNAHFGH)
				{
					IINNIIINFEA.get_Item(k)?.EKAPGCHIKMP(NECKPKCEBJM: true);
				}
			}
			IINNIIINFEA.Clear();
			for (int l = 0; l < FCKGAFNKPNB.Count; l++)
			{
				if (FCKGAFNKPNB.get_Item(l) != null && !FCKGAFNKPNB.get_Item(l).LNNLPNAHFGH)
				{
					FCKGAFNKPNB.get_Item(l)?.EKAPGCHIKMP(HBDBPEHOLAP: true);
				}
			}
			FCKGAFNKPNB.Clear();
		}
		if (LICBEEKJNFM.NAABFNGMJBN == 1)
		{
			for (int m = 0; m < MIMCFDBNFPH.Count; m++)
			{
				if (!MIMCFDBNFPH.get_Item(m).LNNLPNAHFGH)
				{
					Transform transform = MIMCFDBNFPH.get_Item(m).NPOBPNMFFBB;
					if (transform != null)
					{
						MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
						transform.GetComponentInChildren<Renderer>().GetPropertyBlock(materialPropertyBlock);
						ColorUtility.TryParseHtmlString("#FFFFFF", out var color);
						materialPropertyBlock.SetColor("_MainColor", color);
						transform.GetComponentInChildren<Renderer>().SetPropertyBlock(materialPropertyBlock);
					}
				}
			}
		}
		MIMCFDBNFPH.Clear();
	}

	public void MBPKIKLANAJ(float PBJNMIALFIJ, JMKLFMHKNJN EBMBKEMFICN)
	{
		KIAHAJOPBGL += PBJNMIALFIJ;
		BGHHJBJIBLJ eJOKONBKFLP = (BGHHJBJIBLJ)EJOKONBKFLP;
		if (eJOKONBKFLP != BGHHJBJIBLJ.None && eJOKONBKFLP == BGHHJBJIBLJ.LayerByLayer)
		{
			DNFPLPJENID = HLOFELBABKB.LFJCBBNFKIB(OGCEMFIFGJP[0], new List<JMKLFMHKNJN> { EBMBKEMFICN }, EBMBKEMFICN);
			if (KIAHAJOPBGL >= DNFPLPJENID)
			{
				CJICJOBNDIE = CGEMHMDNGBH.BBENFCPEDII(HLOFELBABKB.LFJCBBNFKIB(OGCEMFIFGJP[1], new List<JMKLFMHKNJN> { EBMBKEMFICN }, EBMBKEMFICN));
				HDPJEOENDKB?.Invoke(-CJICJOBNDIE);
				EKAPGCHIKMP(HBDBPEHOLAP: true);
			}
		}
	}

	public float MLHKADFJLFG()
	{
		return DNFPLPJENID;
	}

	public virtual void DBLNKDNPLBF(LKBAIMDPCLA LJMABNJLPNL)
	{
	}

	private GEJDDAMFEIB EBGNCPADOIL(int KKJMLHJPFPP, JMKLFMHKNJN LAHJOIEGHKE)
	{
		if (KKJMLHJPFPP <= 0)
		{
			return null;
		}
		PJAIJCGIBEH pJAIJCGIBEH = Singleton<OPBJLPKHLLO>.Instance.IKAAFDOOLPK((uint)KKJMLHJPFPP);
		if (pJAIJCGIBEH == PJAIJCGIBEH.SkillResult || pJAIJCGIBEH == PJAIJCGIBEH.Buff)
		{
			return null;
		}
		GECFJGCHJLE dataById = LKPKEOCIFAI.GHKNGIIIPCM.GetDataById(KKJMLHJPFPP);
		if (dataById == null)
		{
			return null;
		}
		GEJDDAMFEIB gEJDDAMFEIB = Singleton<DGECAIEOKKE>.Instance.FHDKFHIALPB((OJMNMLEPNHP)dataById.GHNIPGEEMII);
		if (gEJDDAMFEIB == null)
		{
			return null;
		}
		gEJDDAMFEIB.LEHMAPKLIKO(KKJMLHJPFPP);
		return gEJDDAMFEIB;
	}

	public void MAMKBLLKKKE(Action<int> EKKHGACDHMG)
	{
		HDPJEOENDKB = EKKHGACDHMG;
	}

	public List<GEJDDAMFEIB> LMNNMPKKOAK()
	{
		return GEIOAAGINNP;
	}

	private bool POCFNMBCKEA(JMKLFMHKNJN EBMBKEMFICN, JMKLFMHKNJN CADAAEOBODM)
	{
		bool flag = false;
		if (LICBEEKJNFM.KDPKGABPBMP == 1)
		{
			int index = UnityEngine.Random.Range(0, LICBEEKJNFM.GHNIPGEEMII.Count);
			uint num = (uint)LICBEEKJNFM.GHNIPGEEMII[index];
			flag = MAGCKKKMBOH(num, EBMBKEMFICN, CADAAEOBODM);
			if (flag)
			{
				for (int i = 0; i < GEIOAAGINNP.Count; i++)
				{
					if (GEIOAAGINNP.get_Item(i).EPPBMNECGHD.BJHIGAPDGBP == num)
					{
						flag = GEIOAAGINNP.get_Item(i).PKAOKJDLDDN(CADAAEOBODM, EBMBKEMFICN);
						break;
					}
				}
			}
		}
		else
		{
			for (int j = 0; j < LICBEEKJNFM.GHNIPGEEMII.Count; j++)
			{
				uint kKJMLHJPFPP = (uint)LICBEEKJNFM.GHNIPGEEMII[j];
				flag |= MAGCKKKMBOH(kKJMLHJPFPP, EBMBKEMFICN, CADAAEOBODM);
			}
			for (int k = 0; k < GEIOAAGINNP.Count; k++)
			{
				bool flag2 = false;
				if ((LICBEEKJNFM.BHJJHABHLIL != 11) ? GEIOAAGINNP.get_Item(k).PKAOKJDLDDN(EBMBKEMFICN, CADAAEOBODM) : GEIOAAGINNP.get_Item(k).PKAOKJDLDDN(CADAAEOBODM, EBMBKEMFICN))
				{
					flag = true;
				}
			}
		}
		return flag;
	}

	public void MOCIFMCAHLK(JMKLFMHKNJN EBMBKEMFICN, JMKLFMHKNJN CADAAEOBODM)
	{
		if (!JPGGJIDOMLD(EBMBKEMFICN, CADAAEOBODM))
		{
			return;
		}
		PPDNMBHGLCH = CGEMHMDNGBH.BBENFCPEDII(HLOFELBABKB.LFJCBBNFKIB(LICBEEKJNFM.HNJEMMDPLOI, new List<JMKLFMHKNJN> { EBMBKEMFICN }, CADAAEOBODM));
		if ((PPDNMBHGLCH > 0 && KPACPBNDPEJ >= PPDNMBHGLCH) || !POCFNMBCKEA(EBMBKEMFICN, CADAAEOBODM))
		{
			return;
		}
		for (int i = 0; i < LICBEEKJNFM.GIJACPNFDLI.Count; i++)
		{
			if (LICBEEKJNFM.BKPBFAHEHOI[i] == 3)
			{
				GFEIKBNBDCC.Add(Singleton<OPBJLPKHLLO>.Instance.GEJCCALCACH((uint)LICBEEKJNFM.GIJACPNFDLI[i], EBMBKEMFICN, 1, DNFPLPJENID) as DOEPHGHHFGM);
			}
		}
		KPACPBNDPEJ++;
		if (PPDNMBHGLCH > 0 && KPACPBNDPEJ >= PPDNMBHGLCH)
		{
			HDPJEOENDKB?.Invoke(-1);
			for (int j = 0; j < LICBEEKJNFM.GIJACPNFDLI.Count; j++)
			{
				if (LICBEEKJNFM.BKPBFAHEHOI[j] == 2)
				{
					GFEIKBNBDCC.Add(Singleton<OPBJLPKHLLO>.Instance.GEJCCALCACH((uint)LICBEEKJNFM.GIJACPNFDLI[j], EBMBKEMFICN, 1, DNFPLPJENID) as DOEPHGHHFGM);
				}
			}
		}
		if (LICBEEKJNFM.NAABFNGMJBN == 1)
		{
			Transform transform = EBMBKEMFICN.NPOBPNMFFBB;
			if (transform != null)
			{
				MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
				transform.GetComponentInChildren<Renderer>().GetPropertyBlock(materialPropertyBlock);
				ColorUtility.TryParseHtmlString("#" + LICBEEKJNFM.KFEDBNIBDNK, out var color);
				materialPropertyBlock.SetColor("_MainColor", color);
				transform.GetComponentInChildren<Renderer>().SetPropertyBlock(materialPropertyBlock);
				MIMCFDBNFPH.Add(EBMBKEMFICN);
			}
		}
	}

	public virtual bool JPGGJIDOMLD(JMKLFMHKNJN EBMBKEMFICN, JMKLFMHKNJN CADAAEOBODM)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public int GLLJBIECKMG()
	{
		return LICBEEKJNFM.KNNLEEGHJAI;
	}
}
