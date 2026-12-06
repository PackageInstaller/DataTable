using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GNBBBHIPGKC
{
	private List<BJLAGBANJAE> JNJGLIOCOBE;

	private List<BJLAGBANJAE> APHLJLLIDGM;

	private ONAFGOPJOGC KEMEODCHEAD;

	private List<uint> JAGGAEGLEFH = new List<uint>();

	private List<uint> KMNOMCGOCMG = new List<uint>();

	private int MGODLAIPBLM;

	private BJLAGBANJAE NIIFCJDDGJE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text HFNPHAELKID;

	private Text ALECGJNLLNK;

	private ScrollListChild KIPENOHGOCE;

	private int MNIOAOCIIFE()
	{
		int num = 0;
		foreach (BJLAGBANJAE item in JNJGLIOCOBE)
		{
			if (item.IIOABMACGMK.gameObject.activeSelf)
			{
				num++;
			}
		}
		return num;
	}

	private List<BJLAGBANJAE> OKPBBFCEMIP(int INBEPFFJIJG)
	{
		List<BJLAGBANJAE> list = new List<BJLAGBANJAE>();
		Transform transform = KIPENOHGOCE.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		for (int j = 0; j < INBEPFFJIJG; j++)
		{
			Transform transform2 = null;
			transform2 = ((transform.childCount <= j) ? KIPENOHGOCE.GHHMGPGKEBD() : transform.GetChild(j));
			BJLAGBANJAE bJLAGBANJAE = new BJLAGBANJAE(transform2);
			list.Add(bJLAGBANJAE);
			bJLAGBANJAE.IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		return list;
	}

	public GNBBBHIPGKC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HFNPHAELKID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTitle");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		KIPENOHGOCE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpInfo");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void IJFLEMHKFGF(uint NLICOIEBJDC, bool DIAIGAPGEKG)
	{
		HFNPHAELKID.text = HOMJKCMHFCE.OEFJKLGKDEC(DIAIGAPGEKG ? 398124 : 398125);
		List<uint> list = (DIAIGAPGEKG ? JAGGAEGLEFH : KMNOMCGOCMG);
		NLICOIEBJDC = (DIAIGAPGEKG ? NLICOIEBJDC : 0u);
		List<KNILHBPDLDO> list2 = Singleton<LIKELBFEHGG>.Instance.CMCPECCJPLP(DIAIGAPGEKG, NLICOIEBJDC);
		JNJGLIOCOBE = OKPBBFCEMIP(list2.Count);
		for (int i = 0; i < JNJGLIOCOBE.Count; i++)
		{
			uint nIGNAOPNOIE = list2.get_Item(i).NIGNAOPNOIE;
			JNJGLIOCOBE.get_Item(i).AONJLCPNJDK(nIGNAOPNOIE, DFGILNCLHPP, DIAIGAPGEKG);
			JNJGLIOCOBE.get_Item(i).OCJHPGDFPFE(list.Contains(nIGNAOPNOIE));
		}
	}

	public void MHEEICBDOEE()
	{
	}

	private void DFGILNCLHPP(BJLAGBANJAE HHMCCFCAJCG)
	{
		HHMCCFCAJCG.OCJHPGDFPFE(!HHMCCFCAJCG.LNHBGBEAHIP);
		List<uint> list = (HHMCCFCAJCG.OKJMIKHFDCD ? JAGGAEGLEFH : KMNOMCGOCMG);
		uint nIGNAOPNOIE = HHMCCFCAJCG.NIGNAOPNOIE;
		if (HHMCCFCAJCG.LNHBGBEAHIP)
		{
			if (list.Contains(nIGNAOPNOIE))
			{
				LoggerHelper.Error($"mylog:{nIGNAOPNOIE}已经选过了");
			}
			else
			{
				list.Add(nIGNAOPNOIE);
				if (HHMCCFCAJCG.OKJMIKHFDCD)
				{
					KEMEODCHEAD.FGACGPHLKOD.Add(nIGNAOPNOIE);
				}
				else
				{
					KEMEODCHEAD.CPEGMHICFBN.Add(nIGNAOPNOIE);
				}
			}
		}
		else if (!list.Contains(nIGNAOPNOIE))
		{
			LoggerHelper.Error($"mylog:{nIGNAOPNOIE}没有选过");
		}
		else
		{
			list.Remove(nIGNAOPNOIE);
			if (HHMCCFCAJCG.OKJMIKHFDCD)
			{
				KEMEODCHEAD.FGACGPHLKOD.Remove(nIGNAOPNOIE);
			}
			else
			{
				KEMEODCHEAD.CPEGMHICFBN.Remove(nIGNAOPNOIE);
			}
		}
		ALECGJNLLNK.text = $"{list.Count}/{MNIOAOCIIFE()}";
	}

	public void CFICCADAICH(ONAFGOPJOGC DOCKJAJGOPH, uint NLICOIEBJDC, bool DIAIGAPGEKG)
	{
		KEMEODCHEAD = DOCKJAJGOPH;
		if (DIAIGAPGEKG)
		{
			JAGGAEGLEFH.Clear();
			JAGGAEGLEFH.AddRange(KEMEODCHEAD.FGACGPHLKOD);
		}
		else
		{
			KMNOMCGOCMG.Clear();
			KMNOMCGOCMG.AddRange(KEMEODCHEAD.CPEGMHICFBN);
		}
		if (JNJGLIOCOBE == null)
		{
			IJFLEMHKFGF(NLICOIEBJDC, DIAIGAPGEKG);
		}
		int num = (DIAIGAPGEKG ? JAGGAEGLEFH.Count : KMNOMCGOCMG.Count);
		ALECGJNLLNK.text = $"{num}/{MNIOAOCIIFE()}";
	}

	public void HBPPJDDEJNN(ONAFGOPJOGC DLDKJMJDFMD)
	{
		KEMEODCHEAD = DLDKJMJDFMD;
		MGODLAIPBLM = (int)KEMEODCHEAD.HAPGIMCMEOO;
		if (APHLJLLIDGM == null)
		{
			AINHMJIIPDP();
		}
		ALECGJNLLNK.text = "1/2";
	}

	private void FGKKDGMEPPC(BJLAGBANJAE OPLHBGDOGLG)
	{
		if (OPLHBGDOGLG != null)
		{
			NIIFCJDDGJE?.OCJHPGDFPFE(AEGBDPPNNHC: false);
			NIIFCJDDGJE = OPLHBGDOGLG;
			NIIFCJDDGJE?.OCJHPGDFPFE(AEGBDPPNNHC: true);
			if (NIIFCJDDGJE != null)
			{
				KEMEODCHEAD.HAPGIMCMEOO = (uint)(MGODLAIPBLM = NIIFCJDDGJE.EGCOAJNHLFH);
			}
		}
	}

	private void AINHMJIIPDP()
	{
		HFNPHAELKID.text = HOMJKCMHFCE.OEFJKLGKDEC(398126);
		APHLJLLIDGM = OKPBBFCEMIP(2);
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
