using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HBIOKPKCDMA
{
	private List<KAPPHFHODGF> OFGLMGCPLDA = new List<KAPPHFHODGF>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text AEAEMNGPIFA;

	private Text DBFHOHHAFIG;

	private Text LOAACKJFAJN;

	private Text MNACDILONIK;

	private ScrollListChild FLNODGIOMLN;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		DBFHOHHAFIG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv1");
		LOAACKJFAJN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv2");
		MNACDILONIK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv3");
		FLNODGIOMLN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpIconList");
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, LMKIDGKIIJK.GIMPBLEILCE KLIPFPMCJPP)
	{
		LNIJADLJNDL dataById = LKPKEOCIFAI.GJABBFHCAJN.GetDataById(KLIPFPMCJPP.LMCKFHOGJDO, ignoreEmpty: true);
		DCLHIBHKHKB.text = dataById.EDBPMPJLBPE.EFBNCCHMFCE;
		AEAEMNGPIFA.text = "";
		FIIHKPPPKLA dataById2 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(KLIPFPMCJPP.PFINJNBFBFG, ignoreEmpty: true);
		if (dataById2 != null)
		{
			string text = DKPKAKAEJLO.ODOGCFLNIEM(dataById2.INGKKACELNO).ToString("yyyy.MM.dd");
			string text2 = DKPKAKAEJLO.ODOGCFLNIEM(dataById2.ONICPOLHFEP).ToString("yyyy.MM.dd");
			AEAEMNGPIFA.text = text + " - " + text2;
		}
		string text3 = HOMJKCMHFCE.OEFJKLGKDEC(560034);
		DBFHOHHAFIG.text = text3;
		LOAACKJFAJN.text = text3;
		MNACDILONIK.text = text3;
		for (int i = 0; i < KLIPFPMCJPP.DMBKKKNJHJG.Count; i++)
		{
			switch (i)
			{
			case 0:
				DBFHOHHAFIG.text = KLIPFPMCJPP.DMBKKKNJHJG.get_Item(i).BMEIDPOBFAE.ToString();
				break;
			case 1:
				LOAACKJFAJN.text = KLIPFPMCJPP.DMBKKKNJHJG.get_Item(i).BMEIDPOBFAE.ToString();
				break;
			case 2:
				MNACDILONIK.text = KLIPFPMCJPP.DMBKKKNJHJG.get_Item(i).BMEIDPOBFAE.ToString();
				break;
			}
		}
		for (int j = 0; j < 3; j++)
		{
			KAPPHFHODGF item;
			if (j >= OFGLMGCPLDA.Count)
			{
				item = new KAPPHFHODGF(FLNODGIOMLN.GHHMGPGKEBD());
				OFGLMGCPLDA.Add(item);
			}
			item = OFGLMGCPLDA.get_Item(j);
			if (j < KLIPFPMCJPP.DMBKKKNJHJG.Count)
			{
				HOALBBIDICP dataById3 = LKPKEOCIFAI.PFANBALMIKP.GetDataById(KLIPFPMCJPP.DMBKKKNJHJG.get_Item(j).PHFCPKNENHD);
				int mHAPDALGMGH = Singleton<LMKIDGKIIJK>.Instance.KEMCBHIADKE(KLIPFPMCJPP.DMBKKKNJHJG.get_Item(j).PHFCPKNENHD);
				item.LMMHONDNKMH(KLIPFPMCJPP.DMBKKKNJHJG.get_Item(j).BMEIDPOBFAE, dataById3?.ACAPCNCFILK ?? Singleton<LMKIDGKIIJK>.Instance.DEBEOJOJCBJ, (uint)mHAPDALGMGH);
			}
			else
			{
				item.LMMHONDNKMH(0u, Singleton<LMKIDGKIIJK>.Instance.DEBEOJOJCBJ, Singleton<LMKIDGKIIJK>.Instance.JKOFKNOABDG);
			}
		}
	}

	public HBIOKPKCDMA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
