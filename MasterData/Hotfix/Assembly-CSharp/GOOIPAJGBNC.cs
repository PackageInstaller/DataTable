using System.Collections.Generic;
using System.Linq;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GOOIPAJGBNC
{
	private List<BKFNNDPKAKI> JHDPIBOPNHD;

	private List<BKFNNDPKAKI> APHLJLLIDGM;

	private FDNIAPHOKEI LNDCCIBEGNN;

	private List<uint> KFFLBPJKACP;

	private int MGODLAIPBLM;

	private BKFNNDPKAKI NIIFCJDDGJE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text HFNPHAELKID;

	private Text ALECGJNLLNK;

	private ScrollListChild KIPENOHGOCE;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HFNPHAELKID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTitle");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		KIPENOHGOCE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpInfo");
	}

	private void IJFLEMHKFGF(MNBCNOONEKO BPOEJJDOANE)
	{
		HFNPHAELKID.text = HOMJKCMHFCE.OEFJKLGKDEC(251023);
		List<int> list = LKPKEOCIFAI.NFHGNKKDPII.ECDFLGMONEO.ToList();
		JHDPIBOPNHD = OKPBBFCEMIP(list.Count);
		for (int i = 0; i < JHDPIBOPNHD.Count; i++)
		{
			int num = list.get_Item(i);
			if (BPOEJJDOANE.IHCHOJFOAAJ != 0 && num == 10)
			{
				JHDPIBOPNHD.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
				continue;
			}
			JHDPIBOPNHD.get_Item(i).AONJLCPNJDK(num, DFGILNCLHPP);
			JHDPIBOPNHD.get_Item(i).OCJHPGDFPFE(KFFLBPJKACP.Contains((uint)num));
		}
	}

	public GOOIPAJGBNC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void HBPPJDDEJNN(FDNIAPHOKEI GEGNGKAEBIN, MNBCNOONEKO BPOEJJDOANE)
	{
		LNDCCIBEGNN = GEGNGKAEBIN;
		MGODLAIPBLM = (int)LNDCCIBEGNN.EGCOAJNHLFH;
		if (APHLJLLIDGM == null)
		{
			AINHMJIIPDP(BPOEJJDOANE);
		}
		ALECGJNLLNK.text = "1/1";
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void DFGILNCLHPP(BKFNNDPKAKI OPLHBGDOGLG)
	{
		OPLHBGDOGLG.OCJHPGDFPFE(!OPLHBGDOGLG.LNHBGBEAHIP);
		uint nJAPFKJDJBP = (uint)OPLHBGDOGLG.NJAPFKJDJBP;
		if (OPLHBGDOGLG.LNHBGBEAHIP)
		{
			if (KFFLBPJKACP.Contains(nJAPFKJDJBP))
			{
				LoggerHelper.Error($"mylog:{nJAPFKJDJBP}已经选过了");
			}
			else
			{
				uint item = nJAPFKJDJBP;
				KFFLBPJKACP.Add(nJAPFKJDJBP);
				LNDCCIBEGNN.CCCAPBJCJFE.Add(item);
			}
		}
		else if (!KFFLBPJKACP.Contains(nJAPFKJDJBP))
		{
			LoggerHelper.Error($"mylog:{nJAPFKJDJBP}没有选过");
		}
		else
		{
			LNDCCIBEGNN.CCCAPBJCJFE.Remove(nJAPFKJDJBP);
			KFFLBPJKACP.Remove(nJAPFKJDJBP);
		}
		ALECGJNLLNK.text = $"{KFFLBPJKACP.Count}/{MNIOAOCIIFE()}";
	}

	public void CFICCADAICH(FDNIAPHOKEI GEGNGKAEBIN, MNBCNOONEKO BPOEJJDOANE)
	{
		LNDCCIBEGNN = GEGNGKAEBIN;
		KFFLBPJKACP = new List<uint>();
		foreach (uint item in LNDCCIBEGNN.CCCAPBJCJFE)
		{
			if (BPOEJJDOANE.IHCHOJFOAAJ == 0 || item != 10)
			{
				KFFLBPJKACP.Add(item);
			}
		}
		if (JHDPIBOPNHD == null)
		{
			IJFLEMHKFGF(BPOEJJDOANE);
		}
		ALECGJNLLNK.text = $"{KFFLBPJKACP.Count}/{MNIOAOCIIFE()}";
	}

	private void FGKKDGMEPPC(BKFNNDPKAKI OPLHBGDOGLG)
	{
		if (OPLHBGDOGLG != null)
		{
			NIIFCJDDGJE?.OCJHPGDFPFE(AEGBDPPNNHC: false);
			NIIFCJDDGJE = OPLHBGDOGLG;
			NIIFCJDDGJE?.OCJHPGDFPFE(AEGBDPPNNHC: true);
			if (NIIFCJDDGJE != null)
			{
				LNDCCIBEGNN.EGCOAJNHLFH = (uint)(MGODLAIPBLM = NIIFCJDDGJE.EGCOAJNHLFH);
			}
		}
	}

	private int MNIOAOCIIFE()
	{
		int num = 0;
		foreach (BKFNNDPKAKI item in JHDPIBOPNHD)
		{
			if (item.IIOABMACGMK.gameObject.activeSelf)
			{
				num++;
			}
		}
		return num;
	}

	private List<BKFNNDPKAKI> OKPBBFCEMIP(int INBEPFFJIJG)
	{
		List<BKFNNDPKAKI> list = new List<BKFNNDPKAKI>();
		Transform transform = KIPENOHGOCE.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		for (int j = 0; j < INBEPFFJIJG; j++)
		{
			Transform transform2 = null;
			transform2 = ((transform.childCount <= j) ? KIPENOHGOCE.GHHMGPGKEBD() : transform.GetChild(j));
			BKFNNDPKAKI bKFNNDPKAKI = new BKFNNDPKAKI(transform2);
			list.Add(bKFNNDPKAKI);
			bKFNNDPKAKI.IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		return list;
	}

	public void MHEEICBDOEE()
	{
	}

	private void AINHMJIIPDP(MNBCNOONEKO BPOEJJDOANE)
	{
		HFNPHAELKID.text = HOMJKCMHFCE.OEFJKLGKDEC(251024);
		if (BPOEJJDOANE == null || BPOEJJDOANE.IHCHOJFOAAJ == 0)
		{
			APHLJLLIDGM = OKPBBFCEMIP(4);
		}
		else
		{
			APHLJLLIDGM = OKPBBFCEMIP(3);
		}
		string format = HOMJKCMHFCE.OEFJKLGKDEC(251037);
		for (int i = 0; i < APHLJLLIDGM.Count; i++)
		{
			APHLJLLIDGM.get_Item(i).PKBKGFGNFBL(FGKKDGMEPPC, string.Format(format, i + 1));
			APHLJLLIDGM.get_Item(i).HBPPJDDEJNN(i + 1);
			bool flag = MGODLAIPBLM == i + 1;
			APHLJLLIDGM.get_Item(i).OCJHPGDFPFE(flag);
			if (flag)
			{
				NIIFCJDDGJE = APHLJLLIDGM.get_Item(i);
			}
		}
	}
}
