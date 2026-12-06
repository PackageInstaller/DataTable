using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FPIBPFIJOGD : MNHDMEHGBAF
{
	private PPOFDLCHHBM ONKBLALEFJE;

	private PLDGFKKLLHF KHCDLFHADIF;

	private int DJFOJKKFLHG;

	private int PKMMLDBNLIH;

	private int OCBFIJCBENF;

	private OIJFLKHENML PGBNACGCJBD;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Text OIEFHCGAAOA;

	private Text IEPKCLBBHAJ;

	private Text NMOACOHKBKM;

	private Button ALNKLDFBHJE;

	private Button PFEHCCOMGJO;

	private Button EKOHMAECCPM;

	private Button MLKABBOOIOF;

	private Button NAOPLPCDNLK;

	private ScrollListChild KOAOKFEEHHA;

	private GFButton FCMNOBCFLKI;

	private Slider LOGBNPNPLOM;

	private Text LDIMAGLOLCN;

	private int LBMONJJLOHK
	{
		get
		{
			if (OCBFIJCBENF > 0)
			{
				return 1;
			}
			return 0;
		}
	}

	private void BCMGLEJMOKJ()
	{
		if (KHCDLFHADIF == null)
		{
			Transform iIHMKDNGOAA = ((KOAOKFEEHHA.transform.childCount <= 0) ? KOAOKFEEHHA.GHHMGPGKEBD() : KOAOKFEEHHA.transform.GetChild(0));
			KHCDLFHADIF = new PLDGFKKLLHF(iIHMKDNGOAA);
			PGBNACGCJBD = HOMJKCMHFCE.OMFPOKKFHHO(101L);
			KHCDLFHADIF.AGBIEHDPONB(PGBNACGCJBD);
		}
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
		OIEFHCGAAOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CompoundNum");
		IEPKCLBBHAJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MinNum");
		NMOACOHKBKM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MaxNum");
		ALNKLDFBHJE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpBtnMinimum");
		PFEHCCOMGJO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpBtnReduce");
		EKOHMAECCPM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpBtnIncrease");
		MLKABBOOIOF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpBtnMaximum");
		NAOPLPCDNLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnAction");
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		FCMNOBCFLKI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Check");
		LOGBNPNPLOM = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider_Slider");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
	}

	[CompilerGenerated]
	private void APAPALCGKGI(GameObject PJIBLJBPEAO)
	{
		MDBJOEGEDNP(LBMONJJLOHK);
	}

	[CompilerGenerated]
	private void KAHGCEKGDEI(GameObject PJIBLJBPEAO)
	{
		ONPPAIPJJDE(-1);
	}

	private void MDBJOEGEDNP(int INBEPFFJIJG)
	{
		DJFOJKKFLHG = Mathf.Clamp(INBEPFFJIJG, LBMONJJLOHK, OCBFIJCBENF);
		PJAJDMHKDDN(DJFOJKKFLHG);
	}

	public void LKOLLIOIEBI()
	{
		CNOJEBGJKCK();
	}

	public void EINEAMBNHAB(uint KOKKEMABOMA)
	{
	}

	[CompilerGenerated]
	private void GLFEMAOLEIN(GameObject PJIBLJBPEAO)
	{
		if (DJFOJKKFLHG == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(400121));
			return;
		}
		int num = Singleton<EEDEOLNDCFF>.Instance.HGFLMPLBCBD(101u);
		uint num2 = PLNOKHGIEKN.DHHGAJOIBII(PGBNACGCJBD.IHCHOJFOAAJ);
		if (num + DJFOJKKFLHG > num2)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(400122));
			return;
		}
		ONKBLALEFJE.DLODMMBEMDK(NGADOECMJMP: false);
		Singleton<MAIACLPCDLN>.Instance.EGGHFCGLLBO((uint)DJFOJKKFLHG, (int ONIFPOFFDEJ) =>
		{
			if (ONIFPOFFDEJ == -1000001)
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(400120));
				Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
			}
			ONKBLALEFJE.DLODMMBEMDK(NGADOECMJMP: true);
			JHMNCBEOBDG();
		});
	}

	private void ONPPAIPJJDE(int DMPPOHIHHBJ)
	{
		MDBJOEGEDNP(DJFOJKKFLHG + DMPPOHIHHBJ);
	}

	public string NJNINFDJEBH()
	{
		return HOMJKCMHFCE.OEFJKLGKDEC(400112);
	}

	public void FALCDMCOLAO()
	{
	}

	public void MOEEEKONKLD()
	{
		OCBFIJCBENF = (int)Singleton<MAIACLPCDLN>.Instance.INEHBDGDOEG();
		if (OCBFIJCBENF == 0)
		{
			DJFOJKKFLHG = 0;
			LOGBNPNPLOM.minValue = 1f;
			LOGBNPNPLOM.value = 1f;
			IEPKCLBBHAJ.text = "1";
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(9007u, null);
		JHMNCBEOBDG();
		MDBJOEGEDNP(DJFOJKKFLHG);
		MPCNKJNKGOL();
	}

	private void PKBKGFGNFBL()
	{
		LOGBNPNPLOM.minValue = 1f;
		LOGBNPNPLOM.value = OCBFIJCBENF;
		IEPKCLBBHAJ.text = "1";
		MDBJOEGEDNP(OCBFIJCBENF);
	}

	public FPIBPFIJOGD(Transform IIHMKDNGOAA, PPOFDLCHHBM KJOGFPDLOKG)
	{
		ONKBLALEFJE = KJOGFPDLOKG;
		CABFAEFNFJI(IIHMKDNGOAA);
		PCPANOLKFGF();
		BCMGLEJMOKJ();
	}

	[CompilerGenerated]
	private void BKOBHCFLPOE(GameObject PJIBLJBPEAO)
	{
		MDBJOEGEDNP(PKMMLDBNLIH);
	}

	public void HEIOIBOCHLK()
	{
		MPCNKJNKGOL();
		PKBKGFGNFBL();
	}

	[CompilerGenerated]
	private void FONBCOPLBNF(GameObject PJIBLJBPEAO)
	{
		ONPPAIPJJDE(1);
	}

	private void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(FCMNOBCFLKI.gameObject).onClick = (GameObject go) =>
		{
			_ = 6;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(ALNKLDFBHJE.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			MDBJOEGEDNP(LBMONJJLOHK);
		};
		ButtonEventTriggerListener.GMBACJEEACH(MLKABBOOIOF.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			MDBJOEGEDNP(PKMMLDBNLIH);
		};
		ButtonEventTriggerListener.GMBACJEEACH(PFEHCCOMGJO.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			ONPPAIPJJDE(-1);
		};
		ButtonEventTriggerListener.GMBACJEEACH(EKOHMAECCPM.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			ONPPAIPJJDE(1);
		};
		ButtonEventTriggerListener.GMBACJEEACH(NAOPLPCDNLK.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (DJFOJKKFLHG == 0)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(400121));
			}
			else
			{
				int num = Singleton<EEDEOLNDCFF>.Instance.HGFLMPLBCBD(101u);
				uint num2 = PLNOKHGIEKN.DHHGAJOIBII(PGBNACGCJBD.IHCHOJFOAAJ);
				if (num + DJFOJKKFLHG > num2)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(400122));
				}
				else
				{
					ONKBLALEFJE.DLODMMBEMDK(NGADOECMJMP: false);
					Singleton<MAIACLPCDLN>.Instance.EGGHFCGLLBO((uint)DJFOJKKFLHG, (int ONIFPOFFDEJ) =>
					{
						if (ONIFPOFFDEJ == -1000001)
						{
							PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(400120));
							Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
						}
						ONKBLALEFJE.DLODMMBEMDK(NGADOECMJMP: true);
						JHMNCBEOBDG();
					});
				}
			}
		};
		LOGBNPNPLOM.onValueChanged.AddListener(PJAJDMHKDDN);
	}

	private void PJAJDMHKDDN(float EEFOLGDBFGN)
	{
		int iMBDBDFDNLH = (int)EEFOLGDBFGN;
		PJAJDMHKDDN(iMBDBDFDNLH);
	}

	private void MPCNKJNKGOL()
	{
		PKMMLDBNLIH = (int)Singleton<MAIACLPCDLN>.Instance.AFPKAGHEDDP();
		OCBFIJCBENF = (int)Singleton<MAIACLPCDLN>.Instance.INEHBDGDOEG();
		OCBFIJCBENF = Mathf.Min(OCBFIJCBENF, PKMMLDBNLIH);
		LOGBNPNPLOM.interactable = OCBFIJCBENF != 0;
		if (OCBFIJCBENF == 0)
		{
			NMOACOHKBKM.text = "1";
			LOGBNPNPLOM.maxValue = 1f;
			LOGBNPNPLOM.value = 0f;
		}
		else
		{
			NMOACOHKBKM.text = OCBFIJCBENF.ToString();
			LOGBNPNPLOM.maxValue = OCBFIJCBENF;
			LOGBNPNPLOM.value = OCBFIJCBENF;
		}
		DGILLMKHKMP dGILLMKHKMP = Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG;
		if (KHCDLFHADIF != null)
		{
			int num = BNGMAKOMKFF.NJCMLCPDGMK(101u);
			int num2 = Singleton<EEDEOLNDCFF>.Instance.HGFLMPLBCBD(101u);
			if (dGILLMKHKMP != null && dGILLMKHKMP.MNLPMGLNLEE != null && num2 >= num)
			{
				KHCDLFHADIF.FDFBBFEJIFM(HAGLNLAFGNA: true);
			}
			else
			{
				KHCDLFHADIF.FDFBBFEJIFM(HAGLNLAFGNA: false);
			}
		}
		int num3 = (int)Math.Round(Singleton<MAIACLPCDLN>.Instance.AEEJHNPJICI.MCPDEKIHDHG * 100.0);
		LDIMAGLOLCN.text = HOMJKCMHFCE.OEFJKLGKDEC(400174, num3.ToString());
	}

	[CompilerGenerated]
	private void MPJFJNAFCGC(int ONIFPOFFDEJ)
	{
		if (ONIFPOFFDEJ == -1000001)
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(400120));
			Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
		}
		ONKBLALEFJE.DLODMMBEMDK(NGADOECMJMP: true);
		JHMNCBEOBDG();
	}

	private void CNOJEBGJKCK()
	{
		OCBFIJCBENF = (int)Singleton<MAIACLPCDLN>.Instance.INEHBDGDOEG();
		OCBFIJCBENF = Mathf.Min(OCBFIJCBENF, PKMMLDBNLIH);
		if (OCBFIJCBENF == 0)
		{
			KHCDLFHADIF.EFNODPDPDBH(0f);
		}
		else
		{
			KHCDLFHADIF.EFNODPDPDBH(1f * (float)OCBFIJCBENF / (float)PKMMLDBNLIH);
		}
		ALECGJNLLNK.text = HOMJKCMHFCE.OEFJKLGKDEC(400115, OCBFIJCBENF, PKMMLDBNLIH);
	}

	private void PJAJDMHKDDN(int IMBDBDFDNLH)
	{
		DJFOJKKFLHG = IMBDBDFDNLH;
		LOGBNPNPLOM.value = IMBDBDFDNLH;
		if (OCBFIJCBENF == 0)
		{
			OIEFHCGAAOA.text = "0";
		}
		else
		{
			OIEFHCGAAOA.text = IMBDBDFDNLH.ToString();
		}
		PFEHCCOMGJO.interactable = DJFOJKKFLHG > LBMONJJLOHK;
		ALNKLDFBHJE.interactable = DJFOJKKFLHG > LBMONJJLOHK;
		EKOHMAECCPM.interactable = DJFOJKKFLHG < OCBFIJCBENF;
		MLKABBOOIOF.interactable = DJFOJKKFLHG < OCBFIJCBENF;
	}

	private void JHMNCBEOBDG()
	{
		PKMMLDBNLIH = (int)Singleton<MAIACLPCDLN>.Instance.AFPKAGHEDDP();
		OCBFIJCBENF = (int)Singleton<MAIACLPCDLN>.Instance.INEHBDGDOEG();
		int num = Mathf.Min(OCBFIJCBENF, PKMMLDBNLIH);
		if (OCBFIJCBENF != 0)
		{
			NMOACOHKBKM.text = num.ToString();
			LOGBNPNPLOM.maxValue = num;
		}
	}
}
