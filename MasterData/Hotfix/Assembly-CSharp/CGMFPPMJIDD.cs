using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CGMFPPMJIDD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private Button GDAFPBPJKPG;

	private Transform JLANDIPLNBF;

	private GFButton NDHJMEADGPD;

	private GFButton NMLPJKFKOEG;

	private Transform FMBOPHDJJMC;

	private Text ALECGJNLLNK;

	private ScrollListChild KNIGAPFJIHE;

	private ScrollListChild HELHNKHPJAG;

	private Transform MDOKDHOMPNJ;

	private Image JGDHMANGNLG;

	private Image KNKKIMNLOKI;

	private Animation IPGJPMKCKAC;

	private Animation JMCIBAJDJLC;

	private Transform OBOEPKHJEBJ;

	private Transform LAAFPKIIJNJ;

	private Transform JIBDDCOBJGP;

	private Transform OIKGLPHCIEN;

	private JDENBPILABA BAPDFOEIGBL;

	private bool CLPOHNBMGKP;

	private List<CNIGIFHDMHL> COJCEDMEHEB = new List<CNIGIFHDMHL>();

	private List<NKCMCPLPOCO> LFLPOCBLHOA = new List<NKCMCPLPOCO>();

	private RepeatedField<uint> FCMDMHLJJAP;

	private int CIHMJFPLGGF;

	private int MHGDJIMDONI;

	private List<JDENBPILABA> BJPFPDEKFFA = new List<JDENBPILABA>();

	private List<AGOFPLGPKPD> KLPCMPIOING = new List<AGOFPLGPKPD>();

	private Color IMOMKFODLNF = new Color32(87, 119, 132, byte.MaxValue);

	private Color CMLPEDPLHHG = new Color32(50, 85, 99, 179);

	private Color GKIPMPCLNFO = new Color32(242, 108, 28, byte.MaxValue);

	private void FOMAJFFBGMK(LOMLPPMLFJB ILIEJECHCID)
	{
		if (ILIEJECHCID == null)
		{
			return;
		}
		if (CIHMJFPLGGF == MHGDJIMDONI)
		{
			ALECGJNLLNK.text = HOMJKCMHFCE.OEFJKLGKDEC(310017);
			KNKKIMNLOKI.color = GKIPMPCLNFO;
			JGDHMANGNLG.color = GKIPMPCLNFO;
		}
		else
		{
			if (ILIEJECHCID.JJDBINEHHEK[0] == ILIEJECHCID.JJDBINEHHEK[1])
			{
				ALECGJNLLNK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(310098), ILIEJECHCID.JJDBINEHHEK[0]);
			}
			else
			{
				ALECGJNLLNK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(310018), ILIEJECHCID.JJDBINEHHEK[0], ILIEJECHCID.JJDBINEHHEK[1]);
			}
			KNKKIMNLOKI.color = IMOMKFODLNF;
			JGDHMANGNLG.color = CMLPEDPLHHG;
		}
		if (FMBOPHDJJMC.gameObject.activeSelf)
		{
			FMBOPHDJJMC.gameObject.SetActive(value: false);
		}
		int count = ILIEJECHCID.CJMOHNKPPKA.Count;
		int count2 = LFLPOCBLHOA.Count;
		string[] array = ILIEJECHCID.FEJHPDMBNJH.Split(';');
		if (count >= count2)
		{
			for (int i = 0; i < count; i++)
			{
				if (i >= count2)
				{
					MPALHBJAGOM((int)ILIEJECHCID.CJMOHNKPPKA[i], array[i]);
				}
				else
				{
					KHJNDPLFLLP(LFLPOCBLHOA.get_Item(i), (int)ILIEJECHCID.CJMOHNKPPKA[i], array[i]);
				}
			}
		}
		else
		{
			for (int j = 0; j < count2; j++)
			{
				if (j < count)
				{
					KHJNDPLFLLP(LFLPOCBLHOA.get_Item(j), (int)ILIEJECHCID.CJMOHNKPPKA[j], array[j]);
				}
				else
				{
					LFLPOCBLHOA.get_Item(j).KKOIANBFKKA();
				}
			}
		}
		EEKGFPMCLEP();
	}

	private void DAHOMMONDGD(GameObject BPHHALPPCME)
	{
		if (CIHMJFPLGGF > 0)
		{
			CIHMJFPLGGF--;
			LOMLPPMLFJB dataById = LKPKEOCIFAI.FBLJGIGHLOF.GetDataById(FCMDMHLJJAP[CIHMJFPLGGF]);
			FOMAJFFBGMK(dataById);
		}
	}

	private void NJGGDFPAENN(int JFDBEBMJNEE)
	{
		if (BAPDFOEIGBL != null && BAPDFOEIGBL.PHFCPKNENHD == BJPFPDEKFFA.get_Item(JFDBEBMJNEE).PHFCPKNENHD)
		{
			return;
		}
		KLPCMPIOING.get_Item(JFDBEBMJNEE).OHCIPMJEGKO(KGLHBNLBMMA: false);
		BAPDFOEIGBL = BJPFPDEKFFA.get_Item(JFDBEBMJNEE);
		NMLPJKFKOEG.interactable = true;
		NDHJMEADGPD.interactable = true;
		LLMMGJLJJMJ();
		for (int i = 0; i < KLPCMPIOING.Count; i++)
		{
			if (i == JFDBEBMJNEE)
			{
				KLPCMPIOING.get_Item(i).LIFGEAPPCNK(NGADOECMJMP: false);
			}
			else
			{
				KLPCMPIOING.get_Item(i).LIFGEAPPCNK(NGADOECMJMP: true);
			}
		}
	}

	private void KHJNDPLFLLP(NKCMCPLPOCO GLDNHPMNLLD, int CJMOHNKPPKA, string GPGOMKHAMLK)
	{
		INJMCFEFLPP iNJMCFEFLPP = GLDNHPMNLLD.OMFPOKKFHHO();
		iNJMCFEFLPP.BMEIDPOBFAE = CJMOHNKPPKA;
		iNJMCFEFLPP.JABHDJIOGKD = GPGOMKHAMLK;
		GLDNHPMNLLD.NDKIIECELIC(iNJMCFEFLPP);
	}

	private void DAFMJFJEIHG()
	{
		uint num = BAPDFOEIGBL.FKJBEHMNAPM;
		if (num != 0)
		{
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.FPMLKKGBGNE.GetDataById(num)?.BJHIGAPDGBP;
			if (repeatedField != null)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIUniteChrDialog, repeatedField);
			}
		}
	}

	private void OKCFENAJICA(object BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void EEKGFPMCLEP()
	{
		if (FCMDMHLJJAP.Count <= 1)
		{
			NMLPJKFKOEG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			NDHJMEADGPD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
		else
		{
			NMLPJKFKOEG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			NDHJMEADGPD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		}
		if (CIHMJFPLGGF <= 0)
		{
			NDHJMEADGPD.interactable = false;
			if (CIHMJFPLGGF >= FCMDMHLJJAP.Count - 1)
			{
				NMLPJKFKOEG.interactable = false;
			}
		}
		else if (CIHMJFPLGGF >= FCMDMHLJJAP.Count - 1)
		{
			NMLPJKFKOEG.interactable = false;
		}
		else
		{
			NMLPJKFKOEG.interactable = true;
			NDHJMEADGPD.interactable = true;
		}
	}

	protected override bool HCDKEKMLENA()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void NODMPBIEKNK(GameObject BPHHALPPCME)
	{
		_ = 6;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	private void KPMHAFBJMKL(GameObject BPHHALPPCME)
	{
		if (CIHMJFPLGGF < FCMDMHLJJAP.Count - 1)
		{
			CIHMJFPLGGF++;
			LOMLPPMLFJB dataById = LKPKEOCIFAI.FBLJGIGHLOF.GetDataById(FCMDMHLJJAP[CIHMJFPLGGF]);
			FOMAJFFBGMK(dataById);
		}
	}

	private void NNMLHBFDEBB()
	{
		uint num = BAPDFOEIGBL.FKJBEHMNAPM;
		JIBDDCOBJGP.gameObject.JMHGAPHAOEO(num == 0);
		OIKGLPHCIEN.gameObject.JMHGAPHAOEO(num != 0);
		if (num == 0)
		{
			return;
		}
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.FPMLKKGBGNE.GetDataById(num)?.BJHIGAPDGBP;
		if (repeatedField != null)
		{
			if (repeatedField.Count >= COJCEDMEHEB.Count)
			{
				for (int i = 0; i < repeatedField.Count; i++)
				{
					if (i >= COJCEDMEHEB.Count)
					{
						KMDKHNEJFMN((int)repeatedField[i]);
					}
					else
					{
						HELGKOOFAHC((int)repeatedField[i], COJCEDMEHEB.get_Item(i));
					}
				}
				return;
			}
			for (int j = 0; j < COJCEDMEHEB.Count; j++)
			{
				if (j < repeatedField.Count)
				{
					HELGKOOFAHC((int)repeatedField[j], COJCEDMEHEB.get_Item(j));
				}
				else
				{
					COJCEDMEHEB.get_Item(j).KKOIANBFKKA();
				}
			}
		}
		else
		{
			for (int k = 0; k < COJCEDMEHEB.Count; k++)
			{
				COJCEDMEHEB.get_Item(k).KKOIANBFKKA();
			}
		}
	}

	protected override void INBCAKGPCNG()
	{
		base.INBCAKGPCNG();
		LuaBindingNew componentInChildren = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = componentInChildren.GMBACJEEACH<Button>("mBtn_Close");
		JLANDIPLNBF = componentInChildren.GMBACJEEACH<Transform>("mText_Info");
		NDHJMEADGPD = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Left");
		NMLPJKFKOEG = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Right");
		FMBOPHDJJMC = componentInChildren.GMBACJEEACH<Transform>("mGrpReWard");
		ALECGJNLLNK = componentInChildren.GMBACJEEACH<Text>("mText_Num");
		KNIGAPFJIHE = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_Figure");
		HELHNKHPJAG = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTabList");
		JGDHMANGNLG = componentInChildren.GMBACJEEACH<Image>("mGrpText_Bg");
		KNKKIMNLOKI = componentInChildren.GMBACJEEACH<Image>("mTopLine_Bg");
		IPGJPMKCKAC = componentInChildren.GMBACJEEACH<Animation>("mGrp_Left");
		JMCIBAJDJLC = componentInChildren.GMBACJEEACH<Animation>("mGrp_Right");
		OBOEPKHJEBJ = componentInChildren.GMBACJEEACH<Transform>("mTrans_None");
		LAAFPKIIJNJ = componentInChildren.GMBACJEEACH<Transform>("mTrans_Chr");
		JIBDDCOBJGP = componentInChildren.GMBACJEEACH<Transform>("mTrans_None_new");
		OIKGLPHCIEN = componentInChildren.GMBACJEEACH<Transform>("mTrans_Chr_new");
		MDOKDHOMPNJ = componentInChildren.GMBACJEEACH<Transform>("mBtn_GrpClose");
		MDOKDHOMPNJ.GetComponent<UIContainer>().BAELAHFIHKD().onClick.AddListener(AHBFDFNEPFG);
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = NODMPBIEKNK;
		MHCKECCEIAH.DCCGIKDBLPO(NMLPJKFKOEG).onClick = KPMHAFBJMKL;
		MHCKECCEIAH.DCCGIKDBLPO(NDHJMEADGPD).onClick = DAHOMMONDGD;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		GDAFPBPJKPG = null;
		JLANDIPLNBF = null;
		NDHJMEADGPD = null;
		NMLPJKFKOEG = null;
		FMBOPHDJJMC = null;
		ALECGJNLLNK = null;
		KNIGAPFJIHE = null;
		HELHNKHPJAG = null;
		BAPDFOEIGBL = null;
		CLPOHNBMGKP = false;
		for (int i = 0; i < COJCEDMEHEB.Count; i++)
		{
			COJCEDMEHEB.get_Item(i).MHEEICBDOEE();
		}
		for (int j = 0; j < LFLPOCBLHOA.Count; j++)
		{
			LFLPOCBLHOA.get_Item(j).MHEEICBDOEE();
		}
		COJCEDMEHEB = null;
		LFLPOCBLHOA = null;
		FCMDMHLJJAP = null;
		CIHMJFPLGGF = 0;
		MHGDJIMDONI = 0;
		BJPFPDEKFFA = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(1801u, OKCFENAJICA);
	}

	private void KMDKHNEJFMN(int IHCHOJFOAAJ)
	{
		CNIGIFHDMHL cNIGIFHDMHL = new CNIGIFHDMHL(KNIGAPFJIHE.GHHMGPGKEBD(), DAFMJFJEIHG);
		if (IHCHOJFOAAJ < 0)
		{
			cNIGIFHDMHL.NDKIIECELIC(NJNJDFOMPLD.None, null);
		}
		else
		{
			GPAKKFDFFEB dataById = LKPKEOCIFAI.HOPMHMKGPMH.GetDataById(IHCHOJFOAAJ);
			PCODPEIDJAH dataById2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(dataById.KOPEKKOAHAD);
			cNIGIFHDMHL.NDKIIECELIC(NJNJDFOMPLD.ShowName, dataById2);
		}
		COJCEDMEHEB.Add(cNIGIFHDMHL);
	}

	private void LLMMGJLJJMJ()
	{
		IPGJPMKCKAC.Play();
		JMCIBAJDJLC.Play();
		LOMLPPMLFJB iLIEJECHCID = null;
		if (JLANDIPLNBF.gameObject.activeSelf)
		{
			JLANDIPLNBF.gameObject.SetActive(value: false);
		}
		uint num = BAPDFOEIGBL.JDKOBKHPMNP;
		List<string> list = new List<string>();
		uint num2 = Singleton<KILGDGPEMBF>.Instance.EEACBDHKFNO()?.PFINJNBFBFG ?? 0;
		long bNAJLNADEPE = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(num2)?.DPNEGCDHJHI ?? 0;
		list.Add(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(310010), NJLJGIPKOMP.DPNHHMCGAOC(bNAJLNADEPE)));
		list.Add(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(310011), num));
		list.Add(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(310012), num));
		uint num3 = BAPDFOEIGBL.EGMICGKCMMH;
		FCMDMHLJJAP = LKPKEOCIFAI.OLOCHPFLEGH.GetDataById(num3)?.BJHIGAPDGBP;
		if (FCMDMHLJJAP != null)
		{
			for (int i = 0; i < FCMDMHLJJAP.Count; i++)
			{
				LOMLPPMLFJB dataById = LKPKEOCIFAI.FBLJGIGHLOF.GetDataById(FCMDMHLJJAP[i]);
				if (num >= dataById.JJDBINEHHEK[0] && num <= dataById.JJDBINEHHEK[1])
				{
					iLIEJECHCID = dataById;
					CIHMJFPLGGF = i;
					MHGDJIMDONI = i;
					if (dataById.JJDBINEHHEK[0] == dataById.JJDBINEHHEK[1])
					{
						list.Add(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(310099), dataById.JJDBINEHHEK[0]));
					}
					else
					{
						list.Add(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(310013), dataById.JJDBINEHHEK[0], dataById.JJDBINEHHEK[1]));
					}
				}
			}
		}
		if (CLPOHNBMGKP)
		{
			for (int j = 0; j < list.Count; j++)
			{
				JLANDIPLNBF.parent.GetChild(j + 1).GetComponentInChildren<Text>().text = list.get_Item(j);
			}
		}
		else
		{
			for (int k = 0; k < list.Count; k++)
			{
				Transform transform = Object.Instantiate(JLANDIPLNBF, JLANDIPLNBF.parent);
				transform.gameObject.SetActive(value: true);
				transform.GetComponentInChildren<Text>().text = list.get_Item(k);
			}
		}
		NNMLHBFDEBB();
		FOMAJFFBGMK(iLIEJECHCID);
		CLPOHNBMGKP = true;
	}

	private void HELGKOOFAHC(int IHCHOJFOAAJ, CNIGIFHDMHL BENEINDKNMA)
	{
		GPAKKFDFFEB dataById = LKPKEOCIFAI.HOPMHMKGPMH.GetDataById(IHCHOJFOAAJ);
		PCODPEIDJAH dataById2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(dataById.KOPEKKOAHAD);
		BENEINDKNMA.NDKIIECELIC(NJNJDFOMPLD.ShowName, dataById2);
	}

	private void CJLEFLLHAIG()
	{
		MapField<uint, JDENBPILABA> mapField = Singleton<KILGDGPEMBF>.Instance.IIAIANNHIIN;
		List<uint> list = new List<uint>();
		foreach (KeyValuePair<uint, JDENBPILABA> item in mapField)
		{
			list.Add(item.Key);
		}
		list.Sort();
		for (int i = 0; i < list.Count; i++)
		{
			if (mapField.TryGetValue(list.get_Item(i), out var value))
			{
				BJPFPDEKFFA.Add(value);
			}
		}
		for (int j = 0; j < BJPFPDEKFFA.Count; j++)
		{
			Transform iIHMKDNGOAA = HELHNKHPJAG.GHHMGPGKEBD();
			FJCGPAFIHFP dataById = LKPKEOCIFAI.FPKOMFAIDIE.GetDataById(BJPFPDEKFFA.get_Item(j).PHFCPKNENHD);
			FADFLBJMJCN dMLAAAJAFLL = new FADFLBJMJCN
			{
				JGHOMMNALCB = j,
				BPNKIHNBAED = NJGGDFPAENN,
				MOLMKCBPIAH = dataById.CGEPCHNCGHL.EFBNCCHMFCE
			};
			AGOFPLGPKPD aGOFPLGPKPD = new AGOFPLGPKPD(iIHMKDNGOAA, dMLAAAJAFLL);
			aGOFPLGPKPD.OHCIPMJEGKO(KGLHBNLBMMA: true);
			KLPCMPIOING.Add(aGOFPLGPKPD);
		}
		NJGGDFPAENN(0);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		Singleton<MessageSystemEx>.Instance.AddListener(1801u, OKCFENAJICA);
		CJLEFLLHAIG();
	}

	private void AHBFDFNEPFG()
	{
		_ = 6;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	private void MPALHBJAGOM(int CJMOHNKPPKA, string GPGOMKHAMLK)
	{
		NKCMCPLPOCO nKCMCPLPOCO = new NKCMCPLPOCO(Object.Instantiate(FMBOPHDJJMC, FMBOPHDJJMC.parent));
		INJMCFEFLPP dMLAAAJAFLL = new INJMCFEFLPP
		{
			BMEIDPOBFAE = CJMOHNKPPKA,
			JABHDJIOGKD = GPGOMKHAMLK
		};
		nKCMCPLPOCO.NDKIIECELIC(dMLAAAJAFLL);
		LFLPOCBLHOA.Add(nKCMCPLPOCO);
	}

	public CGMFPPMJIDD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		EIJFLKEIEOB = false;
		NGHOELNANMG = false;
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}
}
