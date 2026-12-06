using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class GridFieldCtrl : MonoBehaviour
{
	private static Vector3 PAPBOLOAGPJ = new Vector3(0f, 10000f, 0f);

	private string JDHHEDIIMFM = "evacuate_AllyArea_02";

	private string LFOOCEBKBLB = "evacuate_AllyArea_line";

	private string MKEJCKNHPAK = "evacuate_AllyArea_02_disable";

	private string KCPIGNDGDMA = "evacuate_AllyArea_line_disable";

	private List<uint> PNEELKOINDA = new List<uint>();

	private List<uint> FPGOOILMEBJ = new List<uint>();

	private Dictionary<uint, bool> LIFHJGMDOPE = new Dictionary<uint, bool>();

	private List<List<uint>> EHKEFAJOGGF = new List<List<uint>>();

	private List<GameObject> JEGIHHEGJHF = new List<GameObject>();

	private List<GameObject> NOKLKIIGGKK = new List<GameObject>();

	private List<GameObject> HKOHJEBOHHL = new List<GameObject>();

	private List<GameObject> OANFCHIBNGM = new List<GameObject>();

	private List<GameObject> ANGGKIJCKDP = new List<GameObject>();

	private Transform EANLGNOHIBE;

	private bool MKGBCNBJFMH;

	private MLGCBFDMNPA PEIMNEINELE;

	private void IMGBACNGJMG(uint HBHJPAJAFIH, List<uint> CJGGMGEDAPJ, List<uint> FCAIOEIGMBL)
	{
		NCNLJOAEJGK nCNLJOAEJGK = PEIMNEINELE.JINMJKMEGOE.ICELANLPIMM(HBHJPAJAFIH).EFNOKNLJFLE(HBHJPAJAFIH);
		EGNBHKDMBNK(EFIDEGBNBLN: true, LIFHJGMDOPE.get_Item(HBHJPAJAFIH)).transform.position = nCNLJOAEJGK.DNDDFBCEICN;
		FCAIOEIGMBL.Remove(HBHJPAJAFIH);
		NLGEFKJAEBJ(nCNLJOAEJGK, PHIKKEPADGA.eLeft, CJGGMGEDAPJ, FCAIOEIGMBL);
		NLGEFKJAEBJ(nCNLJOAEJGK, PHIKKEPADGA.eRight, CJGGMGEDAPJ, FCAIOEIGMBL);
		NLGEFKJAEBJ(nCNLJOAEJGK, PHIKKEPADGA.eUp, CJGGMGEDAPJ, FCAIOEIGMBL);
		NLGEFKJAEBJ(nCNLJOAEJGK, PHIKKEPADGA.eDown, CJGGMGEDAPJ, FCAIOEIGMBL);
	}

	public void GCOIBHGFMOC()
	{
		NIJCKENBIHJ();
		foreach (GameObject item in ANGGKIJCKDP)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item);
		}
		UnityEngine.Object.Destroy(gameObject);
	}

	private bool CEEBGDKANPI(uint ADGAEJOCILH, List<uint> CJGGMGEDAPJ)
	{
		foreach (uint item in CJGGMGEDAPJ)
		{
			if (item == ADGAEJOCILH)
			{
				return true;
			}
		}
		return false;
	}

	private bool KFOEKKANAMP(NCNLJOAEJGK JCMPGFFGENB)
	{
		PJMCJFAEDFP pJMCJFAEDFP = PEIMNEINELE.JINMJKMEGOE.HEKPCLACADD(JCMPGFFGENB);
		if (JCMPGFFGENB == null || !pJMCJFAEDFP.BJLHJLFKMMM(JCMPGFFGENB) || !pJMCJFAEDFP.NDINPIDCIKK(JCMPGFFGENB) || JCMPGFFGENB.AFLEEEPAHJC)
		{
			return false;
		}
		return true;
	}

	private GameObject EGNBHKDMBNK(bool EFIDEGBNBLN = true, bool JLDANEKNAAH = true)
	{
		string text = "";
		List<GameObject> list;
		if (JLDANEKNAAH)
		{
			if (EFIDEGBNBLN)
			{
				text = JDHHEDIIMFM;
				list = JEGIHHEGJHF;
			}
			else
			{
				text = LFOOCEBKBLB;
				list = NOKLKIIGGKK;
			}
		}
		else if (EFIDEGBNBLN)
		{
			text = MKEJCKNHPAK;
			list = HKOHJEBOHHL;
		}
		else
		{
			text = KCPIGNDGDMA;
			list = OANFCHIBNGM;
		}
		if (list.Count > 0)
		{
			GameObject result = list.get_Item(list.Count - 1);
			list.RemoveAt(list.Count - 1);
			return result;
		}
		return OKPMJBNKIHO(text);
	}

	public void LPGHBBNLIFA(INNEPKDCCGK LBAGFFMFJLC)
	{
		PEIMNEINELE = LBAGFFMFJLC as MLGCBFDMNPA;
		EANLGNOHIBE = gameObject.transform;
		EANLGNOHIBE.position = Vector3.zero;
	}

	private GameObject OKPMJBNKIHO(string LOFOELMBDBM)
	{
		GameObject gameObject = (GameObject)Singleton<JIHMNDGPNMF>.Instance.IEEBABMKJGB(LOFOELMBDBM);
		gameObject.transform.SetParent(EANLGNOHIBE);
		gameObject.transform.position = PAPBOLOAGPJ;
		ANGGKIJCKDP.Add(gameObject);
		return gameObject;
	}

	public void GPNFPMLCOFO()
	{
		FPGOOILMEBJ.Clear();
		EHKEFAJOGGF.Clear();
		foreach (uint pNEELKOINDum in PNEELKOINDA)
		{
			FPGOOILMEBJ.Add(pNEELKOINDum);
		}
		NBPMIOJICJK();
		MKGBCNBJFMH = true;
	}

	public void IEJALGLFCJK(List<uint> GAPOKEMFKGJ, bool JLDANEKNAAH)
	{
		PNEELKOINDA.AddRange(GAPOKEMFKGJ);
		foreach (uint item in GAPOKEMFKGJ)
		{
			LIFHJGMDOPE.Add(item, JLDANEKNAAH);
		}
	}

	private void Update()
	{
		if (!MKGBCNBJFMH)
		{
			return;
		}
		foreach (List<uint> item in EHKEFAJOGGF)
		{
			if (item.Count <= 0)
			{
				continue;
			}
			List<uint> list = new List<uint>(item.Count);
			foreach (uint item2 in item)
			{
				list.Add(item2);
			}
			IMGBACNGJMG(item.get_Item(0), item, list);
		}
		MKGBCNBJFMH = false;
	}

	private bool NLOEAJAKHFF(uint ADGAEJOCILH, int MAAAEGGLGON, List<uint> OGBONODFEDA, ref int CCFNJIAIHMB)
	{
		bool result = false;
		PJMCJFAEDFP pJMCJFAEDFP = PEIMNEINELE.JINMJKMEGOE.ICELANLPIMM(ADGAEJOCILH);
		NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.EFNOKNLJFLE(ADGAEJOCILH);
		NCNLJOAEJGK nCNLJOAEJGK2 = pJMCJFAEDFP.BOGCIJHBKPK(nCNLJOAEJGK, PHIKKEPADGA.eLeft);
		if (KFOEKKANAMP(nCNLJOAEJGK2) && CEEBGDKANPI(nCNLJOAEJGK2.GPNEDNDNELJ, FPGOOILMEBJ) && HHFPPKFPLID(nCNLJOAEJGK.GPNEDNDNELJ, nCNLJOAEJGK2.GPNEDNDNELJ))
		{
			CCFNJIAIHMB++;
			OGBONODFEDA.Add(nCNLJOAEJGK2.GPNEDNDNELJ);
			FPGOOILMEBJ.Remove(nCNLJOAEJGK2.GPNEDNDNELJ);
			result = true;
		}
		NCNLJOAEJGK nCNLJOAEJGK3 = pJMCJFAEDFP.BOGCIJHBKPK(nCNLJOAEJGK, PHIKKEPADGA.eRight);
		if (KFOEKKANAMP(nCNLJOAEJGK3) && CEEBGDKANPI(nCNLJOAEJGK3.GPNEDNDNELJ, FPGOOILMEBJ) && HHFPPKFPLID(nCNLJOAEJGK.GPNEDNDNELJ, nCNLJOAEJGK3.GPNEDNDNELJ))
		{
			CCFNJIAIHMB++;
			OGBONODFEDA.Add(nCNLJOAEJGK3.GPNEDNDNELJ);
			FPGOOILMEBJ.Remove(nCNLJOAEJGK3.GPNEDNDNELJ);
			result = true;
		}
		NCNLJOAEJGK nCNLJOAEJGK4 = pJMCJFAEDFP.BOGCIJHBKPK(nCNLJOAEJGK, PHIKKEPADGA.eUp);
		if (KFOEKKANAMP(nCNLJOAEJGK4) && CEEBGDKANPI(nCNLJOAEJGK4.GPNEDNDNELJ, FPGOOILMEBJ) && HHFPPKFPLID(nCNLJOAEJGK.GPNEDNDNELJ, nCNLJOAEJGK4.GPNEDNDNELJ))
		{
			CCFNJIAIHMB++;
			OGBONODFEDA.Add(nCNLJOAEJGK4.GPNEDNDNELJ);
			FPGOOILMEBJ.Remove(nCNLJOAEJGK4.GPNEDNDNELJ);
			result = true;
		}
		NCNLJOAEJGK nCNLJOAEJGK5 = pJMCJFAEDFP.BOGCIJHBKPK(nCNLJOAEJGK, PHIKKEPADGA.eDown);
		if (KFOEKKANAMP(nCNLJOAEJGK5) && CEEBGDKANPI(nCNLJOAEJGK5.GPNEDNDNELJ, FPGOOILMEBJ) && HHFPPKFPLID(nCNLJOAEJGK.GPNEDNDNELJ, nCNLJOAEJGK5.GPNEDNDNELJ))
		{
			CCFNJIAIHMB++;
			OGBONODFEDA.Add(nCNLJOAEJGK5.GPNEDNDNELJ);
			FPGOOILMEBJ.Remove(nCNLJOAEJGK5.GPNEDNDNELJ);
			result = true;
		}
		return result;
	}

	public void DLNDBBIBGJH(uint ADGAEJOCILH, bool JLDANEKNAAH)
	{
		PNEELKOINDA.Add(ADGAEJOCILH);
		LIFHJGMDOPE.Add(ADGAEJOCILH, JLDANEKNAAH);
	}

	private void JIFJCJHEIFG(GameObject PJIBLJBPEAO, bool EFIDEGBNBLN = true, bool JLDANEKNAAH = true)
	{
		List<GameObject> list;
		if (JLDANEKNAAH)
		{
			list = ((!EFIDEGBNBLN) ? NOKLKIIGGKK : JEGIHHEGJHF);
		}
		else
		{
			list = ((!EFIDEGBNBLN) ? OANFCHIBNGM : HKOHJEBOHHL);
		}
		list.Add(PJIBLJBPEAO);
	}

	public void NIJCKENBIHJ()
	{
		PNEELKOINDA.Clear();
		LIFHJGMDOPE.Clear();
		FPGOOILMEBJ.Clear();
		EHKEFAJOGGF.Clear();
		JEGIHHEGJHF.Clear();
		NOKLKIIGGKK.Clear();
		HKOHJEBOHHL.Clear();
		OANFCHIBNGM.Clear();
		foreach (GameObject item in ANGGKIJCKDP)
		{
			item.transform.position = PAPBOLOAGPJ;
			if (item.name.IndexOf(MKEJCKNHPAK, StringComparison.Ordinal) >= 0)
			{
				HKOHJEBOHHL.Add(item);
			}
			else if (item.name.IndexOf(KCPIGNDGDMA, StringComparison.Ordinal) >= 0)
			{
				OANFCHIBNGM.Add(item);
			}
			else if (item.name.IndexOf(JDHHEDIIMFM, StringComparison.Ordinal) >= 0)
			{
				JEGIHHEGJHF.Add(item);
			}
			else if (item.name.IndexOf(LFOOCEBKBLB, StringComparison.Ordinal) >= 0)
			{
				NOKLKIIGGKK.Add(item);
			}
		}
	}

	private bool HHFPPKFPLID(uint ADGAEJOCILH, uint JONLJMEHNAM)
	{
		if (LIFHJGMDOPE.ContainsKey(ADGAEJOCILH) && LIFHJGMDOPE.ContainsKey(JONLJMEHNAM) && LIFHJGMDOPE.get_Item(ADGAEJOCILH) == LIFHJGMDOPE.get_Item(JONLJMEHNAM))
		{
			return true;
		}
		return false;
	}

	public void KGMBOHALCFO(string OEKBDIEELED, string KNELCIEDFOI, string IKEGEMHHBDA, string KIAIPBHOIMA)
	{
		JDHHEDIIMFM = (string.IsNullOrWhiteSpace(OEKBDIEELED) ? JDHHEDIIMFM : OEKBDIEELED);
		MKEJCKNHPAK = (string.IsNullOrWhiteSpace(KNELCIEDFOI) ? MKEJCKNHPAK : KNELCIEDFOI);
		LFOOCEBKBLB = (string.IsNullOrWhiteSpace(IKEGEMHHBDA) ? LFOOCEBKBLB : IKEGEMHHBDA);
		KCPIGNDGDMA = (string.IsNullOrWhiteSpace(KIAIPBHOIMA) ? KCPIGNDGDMA : KIAIPBHOIMA);
	}

	private void NLGEFKJAEBJ(NCNLJOAEJGK JCMPGFFGENB, PHIKKEPADGA JHFANBOIACB, List<uint> CJGGMGEDAPJ, List<uint> FCAIOEIGMBL)
	{
		PJMCJFAEDFP pJMCJFAEDFP = PEIMNEINELE.JINMJKMEGOE.HEKPCLACADD(JCMPGFFGENB);
		NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.BOGCIJHBKPK(JCMPGFFGENB, JHFANBOIACB);
		if (nCNLJOAEJGK == null || !pJMCJFAEDFP.BJLHJLFKMMM(nCNLJOAEJGK) || !pJMCJFAEDFP.NDINPIDCIKK(nCNLJOAEJGK) || nCNLJOAEJGK.AFLEEEPAHJC || !CEEBGDKANPI(nCNLJOAEJGK.GPNEDNDNELJ, CJGGMGEDAPJ) || !HHFPPKFPLID(JCMPGFFGENB.GPNEDNDNELJ, nCNLJOAEJGK.GPNEDNDNELJ))
		{
			GameObject gameObject = EGNBHKDMBNK(EFIDEGBNBLN: false, LIFHJGMDOPE.get_Item(JCMPGFFGENB.GPNEDNDNELJ));
			int num = 0;
			switch (JHFANBOIACB)
			{
			case PHIKKEPADGA.eUp:
				num = 180;
				break;
			case PHIKKEPADGA.eDown:
				num = 0;
				break;
			case PHIKKEPADGA.eLeft:
				num = 90;
				break;
			case PHIKKEPADGA.eRight:
				num = 270;
				break;
			}
			gameObject.transform.eulerAngles = new Vector3(0f, num, 0f);
			gameObject.transform.position = JCMPGFFGENB.DNDDFBCEICN;
		}
		else if (CEEBGDKANPI(nCNLJOAEJGK.GPNEDNDNELJ, FCAIOEIGMBL))
		{
			IMGBACNGJMG(nCNLJOAEJGK.GPNEDNDNELJ, CJGGMGEDAPJ, FCAIOEIGMBL);
		}
	}

	private void NBPMIOJICJK()
	{
		if (FPGOOILMEBJ.Count <= 0)
		{
			return;
		}
		uint item = FPGOOILMEBJ.get_Item(FPGOOILMEBJ.Count - 1);
		List<uint> list = new List<uint>();
		list.Add(item);
		FPGOOILMEBJ.RemoveAt(FPGOOILMEBJ.Count - 1);
		List<uint> list2 = list;
		EHKEFAJOGGF.Add(list);
		int num = FPGOOILMEBJ.Count - 1;
		while (num >= 0)
		{
			if (CEEBGDKANPI(FPGOOILMEBJ.get_Item(num), list2))
			{
				FPGOOILMEBJ.RemoveAt(num);
				num--;
				continue;
			}
			int num2 = 0;
			for (int i = 0; i < list2.Count; i++)
			{
				int CCFNJIAIHMB = 0;
				uint aDGAEJOCILH = list2.get_Item(i);
				bool flag = NLOEAJAKHFF(aDGAEJOCILH, num, list2, ref CCFNJIAIHMB);
				num2 = CCFNJIAIHMB;
				if (CCFNJIAIHMB != 0 || flag)
				{
					num -= CCFNJIAIHMB;
				}
			}
			if (num < 0 || num >= FPGOOILMEBJ.Count)
			{
				break;
			}
			if (num2 == 0)
			{
				num--;
			}
		}
		if (FPGOOILMEBJ.Count > 0)
		{
			NBPMIOJICJK();
		}
	}

	private int IABOOBFIBLA(uint ADGAEJOCILH, List<uint> CJGGMGEDAPJ)
	{
		for (int i = 0; i < CJGGMGEDAPJ.Count; i++)
		{
			if (CJGGMGEDAPJ.get_Item(i) == ADGAEJOCILH)
			{
				return i;
			}
		}
		return -1;
	}
}
