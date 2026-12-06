using System.Collections.Generic;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DAPBGFJDHMA
{
	private List<OGKIFNHKFNA> JNJGLIOCOBE;

	private List<OGKIFNHKFNA> APHLJLLIDGM;

	private KBCDOBMMMBL PLGCICKFEDF;

	private List<uint> KMNOMCGOCMG = new List<uint>();

	private int KFLMKKFLFMM;

	private uint MGODLAIPBLM = 1u;

	private OGKIFNHKFNA NIIFCJDDGJE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text HFNPHAELKID;

	private Text ALECGJNLLNK;

	private ScrollListChild KIPENOHGOCE;

	public void CFICCADAICH(KBCDOBMMMBL NPAOHFHOOCM, int KAJCKBJBJPD)
	{
		if (NPAOHFHOOCM != null)
		{
			PLGCICKFEDF = NPAOHFHOOCM;
			KFLMKKFLFMM = KAJCKBJBJPD;
			KMNOMCGOCMG.Clear();
			KMNOMCGOCMG.AddRange(PLGCICKFEDF.IBMDJBHLJBM);
			if (JNJGLIOCOBE == null)
			{
				IJFLEMHKFGF(KAJCKBJBJPD);
			}
			int count = KMNOMCGOCMG.Count;
			ALECGJNLLNK.text = $"{count}/{MNIOAOCIIFE()}";
		}
	}

	private void DFGILNCLHPP(OGKIFNHKFNA HHMCCFCAJCG)
	{
		if (PLGCICKFEDF == null)
		{
			return;
		}
		HHMCCFCAJCG.OCJHPGDFPFE(!HHMCCFCAJCG.LNHBGBEAHIP);
		List<uint> kMNOMCGOCMG = KMNOMCGOCMG;
		uint nIGNAOPNOIE = HHMCCFCAJCG.NIGNAOPNOIE;
		if (HHMCCFCAJCG.LNHBGBEAHIP)
		{
			if (kMNOMCGOCMG.Contains(nIGNAOPNOIE))
			{
				LoggerHelper.Error($"mylog:{nIGNAOPNOIE}已经选过了");
			}
			else
			{
				kMNOMCGOCMG.Add(nIGNAOPNOIE);
				if (!PLGCICKFEDF.IBMDJBHLJBM.Contains(nIGNAOPNOIE))
				{
					PLGCICKFEDF.IBMDJBHLJBM.Add(nIGNAOPNOIE);
				}
			}
		}
		else if (!kMNOMCGOCMG.Contains(nIGNAOPNOIE))
		{
			LoggerHelper.Error($"mylog:{nIGNAOPNOIE}没有选过");
		}
		else
		{
			kMNOMCGOCMG.Remove(nIGNAOPNOIE);
			PLGCICKFEDF.IBMDJBHLJBM.Remove(nIGNAOPNOIE);
		}
		ALECGJNLLNK.text = $"{kMNOMCGOCMG.Count}/{MNIOAOCIIFE()}";
	}

	private void IJFLEMHKFGF(int KAJCKBJBJPD)
	{
		HFNPHAELKID.text = HOMJKCMHFCE.OEFJKLGKDEC(398125);
		List<uint> kMNOMCGOCMG = KMNOMCGOCMG;
		List<uint> list = new List<uint>();
		switch (KAJCKBJBJPD)
		{
		case 1:
		{
			for (int i = 1; i <= 6; i++)
			{
				list.Add((uint)i);
			}
			break;
		}
		case 2:
			list.AddRange(LKPKEOCIFAI.CMKMBAFGHCP.JIBCFOOFJLB);
			break;
		}
		JNJGLIOCOBE = OKPBBFCEMIP(list.Count);
		for (int j = 0; j < JNJGLIOCOBE.Count; j++)
		{
			uint num = list.get_Item(j);
			JNJGLIOCOBE.get_Item(j).AONJLCPNJDK(num, DFGILNCLHPP, KAJCKBJBJPD);
			JNJGLIOCOBE.get_Item(j).AAOAEPIBKOI(kMNOMCGOCMG.Contains(num));
		}
	}

	public void MHEEICBDOEE()
	{
	}

	private void FGKKDGMEPPC(OGKIFNHKFNA OPLHBGDOGLG)
	{
		if (OPLHBGDOGLG != null)
		{
			NIIFCJDDGJE?.OCJHPGDFPFE(AEGBDPPNNHC: false);
			NIIFCJDDGJE = OPLHBGDOGLG;
			NIIFCJDDGJE?.OCJHPGDFPFE(AEGBDPPNNHC: true);
			if (NIIFCJDDGJE != null)
			{
				PLGCICKFEDF.FPKMLNMLAIN = (MGODLAIPBLM = NIIFCJDDGJE.EGCOAJNHLFH);
			}
		}
	}

	private List<OGKIFNHKFNA> OKPBBFCEMIP(int INBEPFFJIJG)
	{
		List<OGKIFNHKFNA> list = new List<OGKIFNHKFNA>();
		Transform transform = KIPENOHGOCE.transform;
		int childCount = transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Object.Destroy(transform.GetChild(i).gameObject);
		}
		for (int j = 0; j < INBEPFFJIJG; j++)
		{
			OGKIFNHKFNA oGKIFNHKFNA = new OGKIFNHKFNA(KIPENOHGOCE.GHHMGPGKEBD());
			list.Add(oGKIFNHKFNA);
			oGKIFNHKFNA.IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		return list;
	}

	public void HBPPJDDEJNN(KBCDOBMMMBL OBEPKIONOOC, int KAJCKBJBJPD)
	{
		if (OBEPKIONOOC != null)
		{
			PLGCICKFEDF = OBEPKIONOOC;
			MGODLAIPBLM = OBEPKIONOOC.FPKMLNMLAIN;
			if (APHLJLLIDGM == null)
			{
				AINHMJIIPDP(KAJCKBJBJPD);
			}
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HFNPHAELKID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTitle");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		KIPENOHGOCE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpInfo");
	}

	public DAPBGFJDHMA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private int MNIOAOCIIFE()
	{
		if (KFLMKKFLFMM == 1)
		{
			return 6;
		}
		if (KFLMKKFLFMM == 2)
		{
			return LKPKEOCIFAI.CMKMBAFGHCP.JIBCFOOFJLB.Count;
		}
		return 0;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void AINHMJIIPDP(int KAJCKBJBJPD)
	{
		HFNPHAELKID.text = HOMJKCMHFCE.OEFJKLGKDEC(398126);
		uint num = 0u;
		switch (KAJCKBJBJPD)
		{
		case 1:
			num = LKPKEOCIFAI.CMKMBAFGHCP.PCCJJODANIC;
			break;
		case 2:
			num = LKPKEOCIFAI.CMKMBAFGHCP.OHLCHNIHNKL;
			break;
		}
		if (num == 0)
		{
			return;
		}
		APHLJLLIDGM = OKPBBFCEMIP((int)num);
		string format = HOMJKCMHFCE.OEFJKLGKDEC(251037);
		for (int i = 0; i < APHLJLLIDGM.Count; i++)
		{
			APHLJLLIDGM.get_Item(i).HBPPJDDEJNN((uint)(i + 1), FGKKDGMEPPC, string.Format(format, i + 1));
			bool flag = MGODLAIPBLM == i + 1;
			APHLJLLIDGM.get_Item(i).AAOAEPIBKOI(flag);
			if (flag)
			{
				NIIFCJDDGJE = APHLJLLIDGM.get_Item(i);
			}
		}
		ALECGJNLLNK.text = $"1/{num}";
	}
}
