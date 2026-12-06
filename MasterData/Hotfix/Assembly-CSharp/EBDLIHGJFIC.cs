using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EBDLIHGJFIC
{
	public enum CAEADPNMPCN
	{
		Attribute,
		Benefit
	}

	private uint JDFKIAJKFMN;

	private List<DOJMNCEFIOO> OCGAEIILJKI;

	private List<BKECPHEFIFD> JDGEIAFLBIK;

	private List<JKOHMKFLPDG> NLPJLCIDNHF;

	private List<BKECPHEFIFD> IFFOJAOJKKD;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private ScrollListChild EKBECEAEEKC;

	private void PCPPIAALODP()
	{
		OCGAEIILJKI = new List<DOJMNCEFIOO>();
		for (int i = 0; i < LKPKEOCIFAI.GFJAIFMDLKN.Count; i++)
		{
			DOJMNCEFIOO dOJMNCEFIOO = LKPKEOCIFAI.GFJAIFMDLKN[i];
			if (dOJMNCEFIOO.HCNDCOHGKAL != 0)
			{
				OCGAEIILJKI.Add(dOJMNCEFIOO);
			}
		}
		OCGAEIILJKI = OCGAEIILJKI.OrderBy((DOJMNCEFIOO o) => o.HCNDCOHGKAL).ToList();
		LIFLJIOIMNM();
	}

	private void PGHKDDFPCPB()
	{
		IFFOJAOJKKD = new List<BKECPHEFIFD>();
		HNPDKPBBNJF.ABABFFDGNDJ(EKBECEAEEKC.transform, ECACABAAFDJ: false);
		KIFDANJGOBA dataById = LKPKEOCIFAI.MLHEFHLGCJD.GetDataById(JDFKIAJKFMN);
		KIFDANJGOBA dataById2 = LKPKEOCIFAI.MLHEFHLGCJD.GetDataById(JDFKIAJKFMN + 1);
		bool flag = false;
		for (int i = 0; i < NLPJLCIDNHF.Count; i++)
		{
			int num = i + 1;
			JKOHMKFLPDG jKOHMKFLPDG = NLPJLCIDNHF.get_Item(i);
			Transform iIHMKDNGOAA = ((num < EKBECEAEEKC.transform.childCount) ? EKBECEAEEKC.transform.GetChild(num) : EKBECEAEEKC.GHHMGPGKEBD());
			BKECPHEFIFD bKECPHEFIFD = new BKECPHEFIFD(iIHMKDNGOAA);
			IFFOJAOJKKD.Add(bKECPHEFIFD);
			bKECPHEFIFD.AGHHMENBCAK(IDJOLHPECMD: true);
			string hPIJOGCMPPH = "";
			string kONABJEOPHJ = "";
			bool bMJAFMNBFGE = false;
			switch (jKOHMKFLPDG.PAPJDGEPNMB)
			{
			case 1u:
			{
				double num10 = dataById.MCPDEKIHDHG * 100.0;
				double num11 = dataById2.MCPDEKIHDHG * 100.0;
				hPIJOGCMPPH = "+" + num10.ToString("F2") + "%";
				kONABJEOPHJ = "+" + num11.ToString("F2") + "%";
				bMJAFMNBFGE = Math.Abs(num10 - num11) < 1.0000000116860974E-07;
				break;
			}
			case 2u:
			{
				uint num12 = dataById.BJBKKCKJEGE;
				uint num13 = dataById2.BJBKKCKJEGE;
				hPIJOGCMPPH = "+" + num12;
				kONABJEOPHJ = "+" + num13;
				bMJAFMNBFGE = num12 == num13;
				break;
			}
			case 3u:
			{
				JJMJDLIJMJC dataById3 = LKPKEOCIFAI.MIAEMMHHKIA.GetDataById(jKOHMKFLPDG.FJOHFBDLKDH);
				uint num6 = Singleton<MAIACLPCDLN>.Instance.EDNKFJONEOC(dataById3, JDFKIAJKFMN);
				uint num7 = Singleton<MAIACLPCDLN>.Instance.EDNKFJONEOC(dataById3, JDFKIAJKFMN + 1);
				hPIJOGCMPPH = "+" + num6;
				kONABJEOPHJ = "+" + num7;
				bMJAFMNBFGE = num6 == num7;
				break;
			}
			case 4u:
			{
				JJMJDLIJMJC dataById3 = LKPKEOCIFAI.MIAEMMHHKIA.GetDataById(jKOHMKFLPDG.FJOHFBDLKDH);
				uint num8 = Singleton<MAIACLPCDLN>.Instance.HNFCGNMKFNL(dataById3, JDFKIAJKFMN);
				uint num9 = Singleton<MAIACLPCDLN>.Instance.HNFCGNMKFNL(dataById3, JDFKIAJKFMN + 1);
				hPIJOGCMPPH = "+" + num8;
				kONABJEOPHJ = "+" + num9;
				bMJAFMNBFGE = num8 == num9;
				break;
			}
			case 5u:
			{
				uint num4 = ((dataById.BPGLKMJMMJL.Count > 0) ? dataById.BPGLKMJMMJL.Values.First() : 0u);
				uint num5 = ((dataById2.BPGLKMJMMJL.Count > 0) ? dataById2.BPGLKMJMMJL.Values.First() : 0u);
				hPIJOGCMPPH = "+" + num4;
				kONABJEOPHJ = "+" + num5;
				bMJAFMNBFGE = num4 == num5;
				break;
			}
			case 6u:
			{
				uint num2 = ((dataById.KOGMLIGIJCJ.Count > 0) ? dataById.KOGMLIGIJCJ.Values.First() : 0u);
				uint num3 = ((dataById2.KOGMLIGIJCJ.Count > 0) ? dataById2.KOGMLIGIJCJ.Values.First() : 0u);
				hPIJOGCMPPH = "+" + num2;
				kONABJEOPHJ = "+" + num3;
				bMJAFMNBFGE = num2 == num3;
				break;
			}
			}
			Sprite iFECOKPIPNB = APCFNMEIDEM.LJKFCBPIPDA(jKOHMKFLPDG.HJANMMINPGN);
			flag |= bKECPHEFIFD.KMAJBCADAHD(iFECOKPIPNB, jKOHMKFLPDG.LOFOELMBDBM.EFBNCCHMFCE, hPIJOGCMPPH, kONABJEOPHJ, bMJAFMNBFGE);
		}
		EKBECEAEEKC.transform.GetChild(0).KJKHOEOBEPE(flag);
	}

	public void PKBKGFGNFBL(int KFHKDLHKMLC, uint JNBGDIEACLI, CAEADPNMPCN MDMKEIPPAKE)
	{
		JDFKIAJKFMN = JNBGDIEACLI;
		ALECGJNLLNK.text = HOMJKCMHFCE.OEFJKLGKDEC(KFHKDLHKMLC);
		switch (MDMKEIPPAKE)
		{
		case CAEADPNMPCN.Attribute:
			PCPPIAALODP();
			break;
		case CAEADPNMPCN.Benefit:
			GICLCAGJPHP();
			break;
		default:
			throw new ArgumentOutOfRangeException("benefit", MDMKEIPPAKE, null);
		}
	}

	private void GICLCAGJPHP()
	{
		NLPJLCIDNHF = new List<JKOHMKFLPDG>();
		for (int i = 0; i < LKPKEOCIFAI.DPGDEIKJCLB.Count; i++)
		{
			JKOHMKFLPDG item = LKPKEOCIFAI.DPGDEIKJCLB[i];
			NLPJLCIDNHF.Add(item);
		}
		NLPJLCIDNHF = NLPJLCIDNHF.OrderBy((JKOHMKFLPDG o) => o.CJNEODFGAGP).ToList();
		PGHKDDFPCPB();
	}

	public EBDLIHGJFIC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		EKBECEAEEKC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ControlRoomLvSettlementTitleItem");
	}

	private void LIFLJIOIMNM()
	{
		JDGEIAFLBIK = new List<BKECPHEFIFD>();
		HNPDKPBBNJF.ABABFFDGNDJ(EKBECEAEEKC.transform, ECACABAAFDJ: false);
		KIFDANJGOBA dataById = LKPKEOCIFAI.MLHEFHLGCJD.GetDataById(JDFKIAJKFMN);
		KIFDANJGOBA dataById2 = LKPKEOCIFAI.MLHEFHLGCJD.GetDataById(JDFKIAJKFMN + 1);
		bool flag = false;
		for (int i = 0; i < OCGAEIILJKI.Count; i++)
		{
			int num = i + 1;
			Transform iIHMKDNGOAA = ((num < EKBECEAEEKC.transform.childCount) ? EKBECEAEEKC.transform.GetChild(num) : EKBECEAEEKC.GHHMGPGKEBD());
			BKECPHEFIFD bKECPHEFIFD = new BKECPHEFIFD(iIHMKDNGOAA);
			JDGEIAFLBIK.Add(bKECPHEFIFD);
			int hPIJOGCMPPH = DHCBOKOAOOE.ILBMMLIJCGI(dataById.EFKLPICPEEE, OCGAEIILJKI.get_Item(i).MGAHHAMNLIM);
			int kONABJEOPHJ = DHCBOKOAOOE.ILBMMLIJCGI(dataById2.EFKLPICPEEE, OCGAEIILJKI.get_Item(i).MGAHHAMNLIM);
			bKECPHEFIFD.AGHHMENBCAK(IDJOLHPECMD: true);
			flag |= bKECPHEFIFD.GPMBLAPNMHN(OCGAEIILJKI.get_Item(i), hPIJOGCMPPH, kONABJEOPHJ, BMJAFMNBFGE: true);
		}
		EKBECEAEEKC.transform.GetChild(0).KJKHOEOBEPE(flag);
	}
}
