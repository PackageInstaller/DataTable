using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MNLKKIEGMFE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class PEDHOHOHFJM : global::EDELCGCIDME<uint>
	{
		[CompilerGenerated]
		private sealed class DIBKNPALPKP
		{
			public bool ascend;

			public DIBKNPALPKP()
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

			internal int LAHGCCKLGOD(uint l_id, uint r_id)
			{
				int num = l_id.CompareTo(r_id);
				if (!ascend)
				{
					num = -num;
				}
				return num;
			}
		}

		public string MOLMKCBPIAH => HOMJKCMHFCE.OEFJKLGKDEC(802656);

		public void JDFJOKBIIHK(List<uint> JPFCMHEDDEJ, bool JOOGCPECIOF)
		{
			DIBKNPALPKP CS_0024_003C_003E8__locals2 = new DIBKNPALPKP();
			CS_0024_003C_003E8__locals2.ascend = JOOGCPECIOF;
			JPFCMHEDDEJ.Sort((uint l_id, uint r_id) =>
			{
				int num = l_id.CompareTo(r_id);
				if (!CS_0024_003C_003E8__locals2.ascend)
				{
					num = -num;
				}
				return num;
			});
		}

		public PEDHOHOHFJM()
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
	}

	private const int DMMDEGJGPCG = 204;

	private const int HJFCLKFCPIH = 290;

	private List<uint> IDFODBOEDOM = new List<uint>();

	private List<OEBBAJHGBAE> GENDOEGDHOI;

	private List<uint> HCOAPNJGIEM = new List<uint>();

	private bool GGJNFFHLHAC = true;

	private bool DPDNHGIDFJA;

	private List<EJMJEEIHKKG> AFJIIJCDILB = new List<EJMJEEIHKKG>();

	private uint NPOCONLNCGL;

	private ComScreenItemV2 LHANGKNAJIE;

	private global::LGNCCELJDJA<uint> OIPDCCINAEA;

	private global::KKOINPFMOIF<uint> LDKFAALMELB;

	private global::MBKFJEICOHH<uint> HHGJGKPMJKE;

	private bool GFPFNLDKILD;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private RectTransform OGEBFIPKOAK;

	private Component MBPHBAAFNMB;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController FNPEFHIBJNF;

	private Text ALECGJNLLNK;

	private RectTransform ABDALNLHEPI;

	private Button GNDFPJKMCKC;

	private ScrollListChild EIOLKJPFNDD;

	private RectTransform MGMBEFAGNKC;

	private GFButton DICILHGIAEK;

	private RectTransform MNIMDPJAEFF;

	private RectTransform PLANLEMDGMC;

	private RectTransform KBLNGHNAPPD;

	private Animator OKIEPKDGEAK;

	private RectTransform BHKOOKHEOHA;

	private RectTransform OEJJFBBMOGN;

	private AutoScrollFade DGCBHFJCAIB;

	private void MCLMDBMMILG(GameObject ILBHDFODPJI)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void HPIMBFAJFDN()
	{
		bool dPDNHGIDFJA = HCOAPNJGIEM.Count == GENDOEGDHOI.Count;
		DPDNHGIDFJA = dPDNHGIDFJA;
		if (DPDNHGIDFJA)
		{
			OEJJFBBMOGN.KJKHOEOBEPE(JLDANEKNAAH: true);
			BHKOOKHEOHA.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			OEJJFBBMOGN.KJKHOEOBEPE(JLDANEKNAAH: false);
			BHKOOKHEOHA.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		ELIDJNOHEMK();
		FNPEFHIBJNF.FHFAPLPACHG(IDFODBOEDOM.Count);
		FNPEFHIBJNF.OOBMAFNFHCM();
	}

	private void FADDLOCNOIE()
	{
		OIPDCCINAEA = new global::LGNCCELJDJA<uint>(EIOLKJPFNDD.JBJILGPFMHJ());
		OIPDCCINAEA.NKLIGFJCJCC(DJJFHDEKPOL);
		OIPDCCINAEA.NPHECELDONK(JMIBAFKJDJF: false);
		LDKFAALMELB = new global::KKOINPFMOIF<uint>();
		LDKFAALMELB.OMFFJCOCGIF(new PEDHOHOHFJM());
		OIPDCCINAEA.PJPEGLDDFMD(LDKFAALMELB);
	}

	private void LGIGDFMAHLA()
	{
		foreach (OEBBAJHGBAE item in GENDOEGDHOI)
		{
			item.OCJHPGDFPFE(BBIDFCCAKMM: false);
			if (HCOAPNJGIEM.Contains(item.JCOCFDLFOAG))
			{
				HCOAPNJGIEM.Remove(item.JCOCFDLFOAG);
			}
		}
		HCOAPNJGIEM.Clear();
		ELIDJNOHEMK();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		ELIDJNOHEMK();
		FNPEFHIBJNF.FHFAPLPACHG(IDFODBOEDOM.Count);
		FNPEFHIBJNF.OOBMAFNFHCM();
	}

	private void DJJFHDEKPOL()
	{
		CNOJEBGJKCK(BIOFNCIAKDI: true);
		OOBMAFNFHCM();
	}

	private void DCOMCMODNMG(LoopGridViewItem OIAPNLFMIFI)
	{
		OEBBAJHGBAE oEBBAJHGBAE = (OEBBAJHGBAE)(OIAPNLFMIFI.DMLAAAJAFLL = new OEBBAJHGBAE(OIAPNLFMIFI.transform));
		oEBBAJHGBAE.EGPJBLEJBEO(COIINJFIHAN);
		oEBBAJHGBAE.MAOGACEKHFH(COIINJFIHAN);
		if (DPDNHGIDFJA)
		{
			oEBBAJHGBAE.OCJHPGDFPFE(BBIDFCCAKMM: true);
			HCOAPNJGIEM.Add(oEBBAJHGBAE.JCOCFDLFOAG);
		}
		else
		{
			oEBBAJHGBAE.OCJHPGDFPFE(BBIDFCCAKMM: false);
			HCOAPNJGIEM.Remove(oEBBAJHGBAE.JCOCFDLFOAG);
		}
	}

	protected override void CGECMKLPJAO()
	{
		base.CGECMKLPJAO();
		if (FNPEFHIBJNF != null)
		{
			FNPEFHIBJNF.OOBMAFNFHCM();
		}
		foreach (OEBBAJHGBAE item in GENDOEGDHOI)
		{
			item.OCJHPGDFPFE(BBIDFCCAKMM: false);
			if (HCOAPNJGIEM.Contains(item.JCOCFDLFOAG))
			{
				item.OCJHPGDFPFE(BBIDFCCAKMM: true);
			}
			else
			{
				item.OCJHPGDFPFE(BBIDFCCAKMM: false);
			}
		}
		if (DGCBHFJCAIB != null)
		{
			DGCBHFJCAIB.JIIOAIEHLDE();
		}
	}

	private void HCLBGANPGAM(GameObject ILBHDFODPJI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void CNOJEBGJKCK(bool BIOFNCIAKDI)
	{
		if (BIOFNCIAKDI)
		{
			LDKFAALMELB.JLJGBFMEMMH(0, GFPFNLDKILD);
			GFPFNLDKILD = !GFPFNLDKILD;
		}
		LDKFAALMELB.JDFJOKBIIHK(IDFODBOEDOM);
	}

	private void GMKMHIOEIHG(GameObject ILBHDFODPJI)
	{
		if (DPDNHGIDFJA)
		{
			LGIGDFMAHLA();
		}
		else
		{
			PMFFNBGBNJG();
		}
		HPIMBFAJFDN();
	}

	private void PMFFNBGBNJG()
	{
		foreach (OEBBAJHGBAE item in GENDOEGDHOI)
		{
			item.OCJHPGDFPFE(BBIDFCCAKMM: true);
			if (!HCOAPNJGIEM.Contains(item.JCOCFDLFOAG))
			{
				HCOAPNJGIEM.Add(item.JCOCFDLFOAG);
			}
		}
		ELIDJNOHEMK();
	}

	private void AJADEGGCNOK()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(DICILHGIAEK).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(GNDFPJKMCKC).onClick = null;
		FNPEFHIBJNF.FNDPOPNPFMI = null;
		FNPEFHIBJNF.PLPAJEHLGFB = null;
	}

	public MNLKKIEGMFE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		NGHOELNANMG = true;
		EIJFLKEIEOB = false;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		IDFODBOEDOM.Clear();
		AEKOIHBMCMD();
		GENDOEGDHOI = new List<OEBBAJHGBAE>(20);
		HCOAPNJGIEM.Clear();
		DPDNHGIDFJA = false;
		OEJJFBBMOGN.KJKHOEOBEPE(JLDANEKNAAH: false);
		BHKOOKHEOHA.KJKHOEOBEPE(JLDANEKNAAH: true);
		ELIDJNOHEMK();
		PEFEECLIDJG();
		FADDLOCNOIE();
		OOBMAFNFHCM();
	}

	private void AEKOIHBMCMD()
	{
		IDFODBOEDOM.Clear();
		IDFODBOEDOM.AddRange(Singleton<JOLLHDEEDJL>.Instance.IDKHPJJGNED());
		int num = 204;
		FNPEFHIBJNF.CMDGJDNFBFF().EADEJGFFEEP(new Vector2(290f, num));
		FNPEFHIBJNF.NBMOCKPCHGI();
		FNPEFHIBJNF.GKBBFCABKLL();
		FNPEFHIBJNF.FHFAPLPACHG(IDFODBOEDOM.Count);
		FNPEFHIBJNF.OOBMAFNFHCM();
		ELIDJNOHEMK();
		ABDALNLHEPI.KJKHOEOBEPE(IDFODBOEDOM.Count == 0);
		MGMBEFAGNKC.KJKHOEOBEPE(IDFODBOEDOM.Count != 0);
		MNIMDPJAEFF.KJKHOEOBEPE(IDFODBOEDOM.Count != 0);
		PLANLEMDGMC.KJKHOEOBEPE(IDFODBOEDOM.Count != 0);
		KBLNGHNAPPD.KJKHOEOBEPE(IDFODBOEDOM.Count != 0);
		FNPEFHIBJNF.HCGEOCMKBIB();
	}

	protected override void FALCDMCOLAO()
	{
		AJADEGGCNOK();
		for (int i = 0; i < GENDOEGDHOI.Count; i++)
		{
			GENDOEGDHOI.get_Item(i).EGPJBLEJBEO(null);
			GENDOEGDHOI.get_Item(i).MAOGACEKHFH(null);
			GENDOEGDHOI.get_Item(i).MHEEICBDOEE();
		}
		GENDOEGDHOI.Clear();
		HCOAPNJGIEM.Clear();
		OIPDCCINAEA.MHEEICBDOEE();
		base.FALCDMCOLAO();
	}

	private void IAPJGGJEOAP(GameObject ILBHDFODPJI)
	{
		if (HCOAPNJGIEM.Count == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802653)));
			return;
		}
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802654), HCOAPNJGIEM.Count), null, (object GLMFLEDLPEK) =>
		{
			if (HCOAPNJGIEM.Count == GENDOEGDHOI.Count)
			{
				Singleton<MCNEIJBDNHP>.Instance.PJNALKPJIKK();
				GENDOEGDHOI = new List<OEBBAJHGBAE>(20);
			}
			else
			{
				foreach (uint item in HCOAPNJGIEM)
				{
					Singleton<MCNEIJBDNHP>.Instance.PLALHMFOBMM(Singleton<JOLLHDEEDJL>.Instance.HEPNHCFCBKO(item));
				}
			}
			GENDOEGDHOI.Clear();
			IDFODBOEDOM.Clear();
			AEKOIHBMCMD();
			HCOAPNJGIEM.Clear();
			DPDNHGIDFJA = false;
			OEJJFBBMOGN.KJKHOEOBEPE(JLDANEKNAAH: false);
			BHKOOKHEOHA.KJKHOEOBEPE(JLDANEKNAAH: true);
			ELIDJNOHEMK();
			CNOJEBGJKCK(BIOFNCIAKDI: false);
			OOBMAFNFHCM();
			Singleton<JOLLHDEEDJL>.Instance.NOGBPBPDGID();
		}, null, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	private void DJPCCKMOKOI(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is OEBBAJHGBAE oEBBAJHGBAE)
		{
			uint iHCHOJFOAAJ = IDFODBOEDOM.get_Item(JFDBEBMJNEE);
			oEBBAJHGBAE.PKBKGFGNFBL(iHCHOJFOAAJ, Singleton<JOLLHDEEDJL>.Instance.ELHOLCEDKCM(iHCHOJFOAAJ, GGJNFFHLHAC), GGJNFFHLHAC, JFDBEBMJNEE);
			oEBBAJHGBAE.GHFBIPNAGJM(NGADOECMJMP: true);
			oEBBAJHGBAE.OCJHPGDFPFE(BBIDFCCAKMM: false);
			if (HCOAPNJGIEM.Contains(oEBBAJHGBAE.JCOCFDLFOAG))
			{
				oEBBAJHGBAE.OCJHPGDFPFE(BBIDFCCAKMM: true);
			}
			else
			{
				oEBBAJHGBAE.OCJHPGDFPFE(BBIDFCCAKMM: false);
			}
			if (GENDOEGDHOI.Count < IDFODBOEDOM.Count)
			{
				GENDOEGDHOI.Add(oEBBAJHGBAE);
			}
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		OGEBFIPKOAK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpPic");
		MBPHBAAFNMB = EBPOFLJGDIC.GMBACJEEACH<Component>("mScrollListChild_GrpTopBtn");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		FNPEFHIBJNF = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpContent");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		GNDFPJKMCKC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Delete");
		EIOLKJPFNDD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpScreen");
		MGMBEFAGNKC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTopRightBtn");
		DICILHGIAEK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Sel");
		MNIMDPJAEFF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Num");
		PLANLEMDGMC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpScreen");
		KBLNGHNAPPD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Delete");
		OKIEPKDGEAK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Sel");
		BHKOOKHEOHA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgNormal");
		OEJJFBBMOGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgSel");
		DGCBHFJCAIB = EBPOFLJGDIC.GMBACJEEACH<AutoScrollFade>("mAutoScrollFade_Content");
	}

	private void PEFEECLIDJG()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = HCLBGANPGAM;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = MCLMDBMMILG;
		FNPEFHIBJNF.FNDPOPNPFMI = DCOMCMODNMG;
		FNPEFHIBJNF.PLPAJEHLGFB = DJPCCKMOKOI;
		MHCKECCEIAH.DCCGIKDBLPO(DICILHGIAEK).onClick = GMKMHIOEIHG;
		MHCKECCEIAH.DCCGIKDBLPO(GNDFPJKMCKC).onClick = IAPJGGJEOAP;
	}

	[CompilerGenerated]
	private void JAJIPEIELBO(object GLMFLEDLPEK)
	{
		if (HCOAPNJGIEM.Count == GENDOEGDHOI.Count)
		{
			Singleton<MCNEIJBDNHP>.Instance.PJNALKPJIKK();
			GENDOEGDHOI = new List<OEBBAJHGBAE>(20);
		}
		else
		{
			foreach (uint item in HCOAPNJGIEM)
			{
				Singleton<MCNEIJBDNHP>.Instance.PLALHMFOBMM(Singleton<JOLLHDEEDJL>.Instance.HEPNHCFCBKO(item));
			}
		}
		GENDOEGDHOI.Clear();
		IDFODBOEDOM.Clear();
		AEKOIHBMCMD();
		HCOAPNJGIEM.Clear();
		DPDNHGIDFJA = false;
		OEJJFBBMOGN.KJKHOEOBEPE(JLDANEKNAAH: false);
		BHKOOKHEOHA.KJKHOEOBEPE(JLDANEKNAAH: true);
		ELIDJNOHEMK();
		CNOJEBGJKCK(BIOFNCIAKDI: false);
		OOBMAFNFHCM();
		Singleton<JOLLHDEEDJL>.Instance.NOGBPBPDGID();
	}

	private void ELIDJNOHEMK()
	{
		ALECGJNLLNK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802655), HCOAPNJGIEM.Count);
	}

	private void COIINJFIHAN(uint PEHHNJEDGLP, OEBBAJHGBAE LCBIKJLIHFI)
	{
		LCBIKJLIHFI.EPFDIAOCMEC();
		if (LCBIKJLIHFI.IGCFMDGKKEH)
		{
			HCOAPNJGIEM.Add(LCBIKJLIHFI.JCOCFDLFOAG);
		}
		else
		{
			HCOAPNJGIEM.Remove(LCBIKJLIHFI.JCOCFDLFOAG);
		}
		HPIMBFAJFDN();
		ELIDJNOHEMK();
	}
}
