using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OHCHOLMLOEG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class JABFODPLILE
	{
		public OHCHOLMLOEG _003C_003E4__this;

		public int type;

		public JABFODPLILE()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void OHKKKFKGBGD()
		{
			if (_003C_003E4__this.DNDCMGGIKJM)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(_003C_003E4__this);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormArchivesCenterSelectPanel, type);
			}
		}
	}

	private bool DNDCMGGIKJM;

	private AJKNCHEJGEA JDALBDOOHMJ;

	private Action LBMGENDDBAI;

	private int PMHPEMGHDOJ;

	private EOICOPLMKAL EPKCNLCKBAA;

	private EBOKHIFNPPP GBABMABCIOM;

	private List<MJHJCPICCOD> NMADCNHILHG = new List<MJHJCPICCOD>();

	private string[] ELNOGLLLELK = new string[3] { "Dorm/Icon_DormArchivesCenter_Story", "Dorm/Icon_DormArchivesCenter_Remember", "Dorm/Icon_DormArchivesCenter_Audio" };

	private RectTransform[] GHDIJBELKNE = new RectTransform[3];

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Text GAPBBEOBNKF;

	private Text EPCMBLPKIEN;

	private Text ALECGJNLLNK;

	private RectTransform MCLHOMGAGEK;

	private Text MNNCEGFBCDB;

	private Text PGNJGOFEKHH;

	private RectTransform MDFIJJNGHLI;

	private RectTransform LIFBIEAFMKN;

	private RectTransform MHJDMHCHIML;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform BNMPJJOHGOG;

	private RectTransform NAONJCPAMCE;

	private RectTransform KAFKAGPALMJ;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		GHDIJBELKNE[0] = MHJDMHCHIML;
		GHDIJBELKNE[1] = NAONJCPAMCE;
		GHDIJBELKNE[2] = KAFKAGPALMJ;
		Singleton<CBKFICBBIIB>.Instance.MPCGILOFKPH = true;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			if (DNDCMGGIKJM)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormLoveUpDialog);
			}
		};
		Singleton<CBKFICBBIIB>.Instance.ADCMHIKNFII = true;
		BFDELNMFFBH();
		KBMPFJKLIEI();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		JNDPAJDDCAE();
		for (int i = 0; i < NMADCNHILHG.Count; i++)
		{
			NMADCNHILHG.get_Item(i).MHEEICBDOEE();
		}
		NMADCNHILHG.Clear();
		LBMGENDDBAI?.Invoke();
		LBMGENDDBAI = null;
	}

	[CompilerGenerated]
	private void GLDBONHCHJN(GameObject MDLJCPCEJCM)
	{
		if (DNDCMGGIKJM)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormLoveUpDialog);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		EPCMBLPKIEN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Attribute");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MCLHOMGAGEK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Attribute2");
		MNNCEGFBCDB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Attribute1");
		PGNJGOFEKHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num1");
		MDFIJJNGHLI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Attribute1");
		LIFBIEAFMKN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ArchivesCenter");
		MHJDMHCHIML = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DormArchivesCenterUnlock1");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		BNMPJJOHGOG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AttributeList");
		NAONJCPAMCE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DormArchivesCenterUnlock2");
		KAFKAGPALMJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DormArchivesCenterUnlock3");
	}

	public OHCHOLMLOEG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		NGHOELNANMG = true;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			LBMGENDDBAI = BLBAOLKJKLI.CEGOMBCLFEM as Action;
		}
	}

	[CompilerGenerated]
	private void CADECJHECCL(object BPHHALPPCME)
	{
		DNDCMGGIKJM = true;
	}

	private void PAILLGAKFJB(int PAPJDGEPNMB, uint NLNIODAMACF)
	{
		JABFODPLILE CS_0024_003C_003E8__locals10 = new JABFODPLILE();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.type = PAPJDGEPNMB;
		RectTransform rectTransform = null;
		if (CS_0024_003C_003E8__locals10.type < GHDIJBELKNE.Length)
		{
			rectTransform = GHDIJBELKNE[CS_0024_003C_003E8__locals10.type];
		}
		if (rectTransform == null)
		{
			return;
		}
		rectTransform.KJKHOEOBEPE(JLDANEKNAAH: true);
		Image component = rectTransform.transform.Find("ImgIcon").GetComponent<Image>();
		Text component2 = rectTransform.transform.Find("Text_Type").GetComponent<Text>();
		GFButton component3 = rectTransform.transform.Find("Btn_Goto").GetComponent<GFButton>();
		HNPDKPBBNJF.EJIOKCJNFOL(component3, JLDANEKNAAH: true);
		component.sprite = APCFNMEIDEM.ELMBHNGLMGJ(ELNOGLLLELK[CS_0024_003C_003E8__locals10.type]);
		if (CS_0024_003C_003E8__locals10.type == 0)
		{
			MLIJHIJMPPP mLIJHIJMPPP = Singleton<CBKFICBBIIB>.Instance.IELFNKBFFPE(EPKCNLCKBAA.OMPKIALFHKL, NLNIODAMACF);
			if (mLIJHIJMPPP != null)
			{
				component2.text = JPKBLHJDOAI.MEKONCAOKFG(mLIJHIJMPPP.FGEANDDHBBM);
			}
		}
		else if (CS_0024_003C_003E8__locals10.type == 1)
		{
			AHBNJLPOPOA aHBNJLPOPOA = Singleton<CBKFICBBIIB>.Instance.AJNCDBKJGNE(EPKCNLCKBAA.OMPKIALFHKL, NLNIODAMACF);
			if (aHBNJLPOPOA != null)
			{
				component2.text = JPKBLHJDOAI.MEKONCAOKFG(aHBNJLPOPOA.LOFOELMBDBM);
			}
		}
		else
		{
			NPMNHFOAPPF nPMNHFOAPPF = Singleton<CBKFICBBIIB>.Instance.OHCKBOKICBP(EPKCNLCKBAA.OMPKIALFHKL, NLNIODAMACF);
			if (nPMNHFOAPPF != null)
			{
				component2.text = JPKBLHJDOAI.MEKONCAOKFG(nPMNHFOAPPF.HCOFMKGEPLK);
			}
		}
		component3.onClick.AddListener(() =>
		{
			if (CS_0024_003C_003E8__locals10._003C_003E4__this.DNDCMGGIKJM)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(CS_0024_003C_003E8__locals10._003C_003E4__this);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormArchivesCenterSelectPanel, CS_0024_003C_003E8__locals10.type);
			}
		});
		PMHPEMGHDOJ++;
	}

	private void KBMPFJKLIEI(float LDFDKFBCNIF = 5f)
	{
		JNDPAJDDCAE();
		JDALBDOOHMJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(LDFDKFBCNIF, (object BPHHALPPCME) =>
		{
			DNDCMGGIKJM = true;
		});
	}

	private void BFDELNMFFBH()
	{
		EPKCNLCKBAA = Singleton<CBKFICBBIIB>.Instance.HBIKIDDDINF();
		GBABMABCIOM = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(EPKCNLCKBAA.GNJKHHNHNDO.IKFEJIEOGIP);
		MDFIJJNGHLI.gameObject.SetActive(value: false);
		MCLHOMGAGEK.gameObject.SetActive(value: false);
		if (GBABMABCIOM == null)
		{
			return;
		}
		GAPBBEOBNKF.text = EPKCNLCKBAA.GNJKHHNHNDO.IKFEJIEOGIP.ToString();
		List<string> list = Singleton<CBKFICBBIIB>.Instance.KCILCJMKPKK(GBABMABCIOM.FKHILEHKBOL);
		List<string> list2 = Singleton<CBKFICBBIIB>.Instance.KPDALLMGIGI();
		if (list.Count > 0)
		{
			EPCMBLPKIEN.text = list.get_Item(0);
			ALECGJNLLNK.text = $"+{list2.get_Item(0)}";
			MDFIJJNGHLI.gameObject.SetActive(value: true);
		}
		if (list.Count > 1)
		{
			MNNCEGFBCDB.text = list.get_Item(1);
			PGNJGOFEKHH.text = $"+{list2.get_Item(1)}";
			MCLHOMGAGEK.gameObject.SetActive(value: true);
		}
		BNMPJJOHGOG.gameObject.SetActive(list.Count > 0);
		List<uint> list3 = Singleton<CBKFICBBIIB>.Instance.BLINFIKNOML(GBABMABCIOM);
		List<uint> list4 = Singleton<CBKFICBBIIB>.Instance.FPOKJMNDGJJ();
		for (int i = 0; i < list3.Count; i++)
		{
			MJHJCPICCOD mJHJCPICCOD;
			if (NMADCNHILHG.Count > i)
			{
				mJHJCPICCOD = NMADCNHILHG.get_Item(i);
			}
			else
			{
				mJHJCPICCOD = new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD());
				NMADCNHILHG.Add(mJHJCPICCOD);
			}
			mJHJCPICCOD.AGBIEHDPONB(HOMJKCMHFCE.OMFPOKKFHHO(list3.get_Item(i)), (int)list4.get_Item(i), 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			mJHJCPICCOD.EIMHGINGCII(JMIBAFKJDJF: true);
		}
		if (NMADCNHILHG.Count > list3.Count)
		{
			for (int j = list3.Count; j < NMADCNHILHG.Count; j++)
			{
				NMADCNHILHG.get_Item(j).EIMHGINGCII(JMIBAFKJDJF: false);
			}
		}
		PMHPEMGHDOJ = 0;
		RectTransform[] gHDIJBELKNE = GHDIJBELKNE;
		for (int k = 0; k < gHDIJBELKNE.Length; k++)
		{
			gHDIJBELKNE[k].KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (GBABMABCIOM.IHLBHNFAMGG != 0 && Singleton<CBKFICBBIIB>.Instance.IELFNKBFFPE(EPKCNLCKBAA.OMPKIALFHKL, GBABMABCIOM.IHLBHNFAMGG) != null)
		{
			PAILLGAKFJB(0, GBABMABCIOM.IHLBHNFAMGG);
		}
		if (GBABMABCIOM.LLDNGHMDOKF != 0 && Singleton<CBKFICBBIIB>.Instance.AJNCDBKJGNE(EPKCNLCKBAA.OMPKIALFHKL, GBABMABCIOM.LLDNGHMDOKF) != null)
		{
			PAILLGAKFJB(1, GBABMABCIOM.LLDNGHMDOKF);
		}
		if (GBABMABCIOM.CFOCGEJILOI != 0 && Singleton<CBKFICBBIIB>.Instance.OHCKBOKICBP(EPKCNLCKBAA.OMPKIALFHKL, GBABMABCIOM.CFOCGEJILOI) != null)
		{
			PAILLGAKFJB(2, GBABMABCIOM.CFOCGEJILOI);
		}
		LIFBIEAFMKN.gameObject.SetActive(PMHPEMGHDOJ > 0);
	}

	protected override void EHGDEJNJBGA()
	{
		base.EHGDEJNJBGA();
		DNDCMGGIKJM = true;
	}

	private void JNDPAJDDCAE()
	{
		JDALBDOOHMJ?.OFCHJEBIIKP();
		JDALBDOOHMJ = null;
	}
}
