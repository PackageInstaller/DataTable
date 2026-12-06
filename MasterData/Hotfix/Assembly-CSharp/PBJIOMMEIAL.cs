using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PBJIOMMEIAL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum JADMOABPJKE
	{
		Write,
		Read
	}

	public class HMLMGCIFDLL
	{
		public uint KOKKEMABOMA;

		public EHHOIKPPCHM IDJCBOFLHHL;

		public HMLMGCIFDLL(uint PJKJJMPGAJL = 0u, EHHOIKPPCHM OFIFIEHFNGL = null)
		{
			KOKKEMABOMA = PJKJJMPGAJL;
			IDJCBOFLHHL = OFIFIEHFNGL;
		}
	}

	private EHHOIKPPCHM HNEDBJJEPJD;

	private uint FPFOLIDNJCA;

	private uint IMECOLOAFOK;

	private uint FLONLLDHKHJ;

	private string JBMIIBCPADG;

	private JADMOABPJKE ONCBOLIFPJK;

	private int EJCDANLNNIG = 100;

	private float KHFAAMLIFAH = 5f;

	private float KPKMKKOOKMB;

	private bool BKEDPNMJELI = true;

	private MJHJCPICCOD HDHLINMDIHB;

	private LuaBindingNew EBPOFLJGDIC;

	private Text JLANDIPLNBF;

	private Text DCLHIBHKHKB;

	private RectTransform JLFPCPPABAN;

	private RectTransform ABDALNLHEPI;

	private GFButton HACJHOFGBCN;

	private RectTransform NFKIDPLLFGA;

	private RectTransform KCLJHJBGHGG;

	private Image LBHEJMDLBEI;

	private GFButton MJJFIFEMOPC;

	private ScrollListChild KOAOKFEEHHA;

	private Text EABBMBCPHCK;

	private Button MFOACPGPPMN;

	private Button GDAFPBPJKPG;

	private RectTransform GEAPJKNGDHP;

	private RectTransform FADLIAOMDFA;

	private GFButton AGEKHAGKJJE;

	private RectTransform JFABOIMIEPG;

	private Text DOHKOIPADPK;

	private RectTransform LIGHKPBNEGM;

	private RectTransform JKFMJBDABGI;

	private RectTransform PLEOELFLJOO;

	private Animator KNLOEPNJDIK;

	private void IFKAMCMHPAC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		bool flag = (bool)DKMPBDOFJNA.PGLIFEADPLM;
		if (DKMPBDOFJNA.NGKDJOAJPGD is string jBMIIBCPADG)
		{
			if (flag)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UICommonSignModifyPanel);
				JBMIIBCPADG = jBMIIBCPADG;
				BLNADMDHGNK();
			}
			else
			{
				JBMIIBCPADG = jBMIIBCPADG;
				BLNADMDHGNK();
			}
		}
	}

	private void MCJILEPNEJM(GameObject PJIBLJBPEAO)
	{
		List<uint> list = new List<uint>();
		if (FPFOLIDNJCA != 0)
		{
			list.Add(FPFOLIDNJCA);
		}
		EFEAFMAHAIN.OFMEJNLIEHO oFMEJNLIEHO = new EFEAFMAHAIN.OFMEJNLIEHO(list, async (IList<uint> EGEPAPIPAOE) =>
		{
			if (EGEPAPIPAOE.Count > 0)
			{
				FPFOLIDNJCA = EGEPAPIPAOE.get_Item(0);
				PFCILGMKBEG();
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(824008));
			}
		}, 1u, HOMJKCMHFCE.OEFJKLGKDEC(824005));
		oFMEJNLIEHO.FDADIKLAIHG = true;
		oFMEJNLIEHO.HCPHHBEOLJF = () =>
		{
			if (FPFOLIDNJCA != 0 && IMECOLOAFOK != FPFOLIDNJCA)
			{
				KCLJHJBGHGG.GetComponent<Animator>().SetTrigger("Light");
				IMECOLOAFOK = FPFOLIDNJCA;
			}
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChooseChrDialog, oFMEJNLIEHO);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnHandmadeLetterGet, IFKAMCMHPAC);
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void NIHACBJDEGO(object BPNAMLNEDMJ)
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

	[CompilerGenerated]
	private void AMGFHPIKCJI()
	{
		if (FPFOLIDNJCA != 0 && IMECOLOAFOK != FPFOLIDNJCA)
		{
			KCLJHJBGHGG.GetComponent<Animator>().SetTrigger("Light");
			IMECOLOAFOK = FPFOLIDNJCA;
		}
	}

	[CompilerGenerated]
	private void BBNJMCKACKC(int JDDALMNFPKL)
	{
		if (JDDALMNFPKL == -1000001)
		{
			OBBAHOMKLNP();
			ABJOGHMAAGF = 2.767f;
			KNLOEPNJDIK.SetTrigger("FadeOut01");
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
		}
	}

	private void JAKNJNODLCO(GameObject PJIBLJBPEAO)
	{
		if (FPFOLIDNJCA == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(824008));
		}
		else if (string.IsNullOrEmpty(JBMIIBCPADG))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(824009));
		}
		else
		{
			if (CPCHHGOFGPK.NADKMOPHAHO())
			{
				return;
			}
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(FPFOLIDNJCA);
			string fCMKJABEDAA = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(824012), eOICOPLMKAL.FFHKAFDGNAD.LOFOELMBDBM.EFBNCCHMFCE);
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), fCMKJABEDAA, null, (object BPNAMLNEDMJ) =>
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				Singleton<JAFOLEPKFME>.Instance.NLBDEICANJF(FLONLLDHKHJ, JBMIIBCPADG, FPFOLIDNJCA, (int JDDALMNFPKL) =>
				{
					if (JDDALMNFPKL == -1000001)
					{
						OBBAHOMKLNP();
						ABJOGHMAAGF = 2.767f;
						KNLOEPNJDIK.SetTrigger("FadeOut01");
						Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
					}
				});
			});
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		JLFPCPPABAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDescribe");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		HACJHOFGBCN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Chr");
		NFKIDPLLFGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmpty");
		KCLJHJBGHGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSel");
		LBHEJMDLBEI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Chr");
		MJJFIFEMOPC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Edit");
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		EABBMBCPHCK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ItemName");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		GEAPJKNGDHP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Edit");
		FADLIAOMDFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reward");
		AGEKHAGKJJE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Input");
		JFABOIMIEPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChange");
		DOHKOIPADPK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextChrName");
		LIGHKPBNEGM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Loading");
		JKFMJBDABGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChrName");
		PLEOELFLJOO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpName");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	[CompilerGenerated]
	private void DFPCLCIHEDJ(object BPNAMLNEDMJ)
	{
		CPCHHGOFGPK.HLOBHDPCLOL();
		Singleton<JAFOLEPKFME>.Instance.NLBDEICANJF(FLONLLDHKHJ, JBMIIBCPADG, FPFOLIDNJCA, (int JDDALMNFPKL) =>
		{
			if (JDDALMNFPKL == -1000001)
			{
				OBBAHOMKLNP();
				ABJOGHMAAGF = 2.767f;
				KNLOEPNJDIK.SetTrigger("FadeOut01");
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			}
		});
	}

	private void BLNADMDHGNK()
	{
		LIGHKPBNEGM.KJKHOEOBEPE(JLDANEKNAAH: false);
		JLFPCPPABAN.KJKHOEOBEPE(!string.IsNullOrEmpty(JBMIIBCPADG) || ONCBOLIFPJK == JADMOABPJKE.Read);
		JLANDIPLNBF.text = JBMIIBCPADG;
		ABDALNLHEPI.KJKHOEOBEPE(string.IsNullOrEmpty(JBMIIBCPADG) && ONCBOLIFPJK == JADMOABPJKE.Write);
		PLEOELFLJOO.KJKHOEOBEPE(JLDANEKNAAH: true);
		DCLHIBHKHKB.text = Singleton<AccountNetCmdHandler>.Instance.GetName();
		GEAPJKNGDHP.KJKHOEOBEPE(ONCBOLIFPJK == JADMOABPJKE.Write && !string.IsNullOrEmpty(JBMIIBCPADG));
		FADLIAOMDFA.KJKHOEOBEPE(ONCBOLIFPJK == JADMOABPJKE.Write);
		if (ONCBOLIFPJK == JADMOABPJKE.Write)
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(FLONLLDHKHJ);
			CNMMKFNGAMN dataById2 = LKPKEOCIFAI.AKBPJDNDBLC.GetDataById(dataById.FJOHFBDLKDH[0]);
			OIJFLKHENML dataById3 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById2.OIAPNLFMIFI);
			HDHLINMDIHB = new MJHJCPICCOD(KOAOKFEEHHA.GHHMGPGKEBD());
			HDHLINMDIHB.OEFDOBHINHI(dataById2.OIAPNLFMIFI, 1, 0L);
			EABBMBCPHCK.text = dataById3.LOFOELMBDBM.EFBNCCHMFCE;
		}
		PFCILGMKBEG();
	}

	public PBJIOMMEIAL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is HMLMGCIFDLL hMLMGCIFDLL)
		{
			HNEDBJJEPJD = hMLMGCIFDLL.IDJCBOFLHHL;
			FLONLLDHKHJ = hMLMGCIFDLL.KOKKEMABOMA;
			if (HNEDBJJEPJD != null)
			{
				ONCBOLIFPJK = JADMOABPJKE.Read;
				FPFOLIDNJCA = HNEDBJJEPJD.LFBGHOFDFDO.OMPKIALFHKL;
			}
			else
			{
				ONCBOLIFPJK = JADMOABPJKE.Write;
			}
		}
	}

	private void KONGANKFBAL()
	{
		LIGHKPBNEGM.KJKHOEOBEPE(JLDANEKNAAH: true);
		JLFPCPPABAN.KJKHOEOBEPE(JLDANEKNAAH: false);
		ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: false);
		JKFMJBDABGI.KJKHOEOBEPE(JLDANEKNAAH: false);
		PLEOELFLJOO.KJKHOEOBEPE(JLDANEKNAAH: false);
		HACJHOFGBCN.KJKHOEOBEPE(JLDANEKNAAH: false);
		GEAPJKNGDHP.KJKHOEOBEPE(JLDANEKNAAH: false);
		FADLIAOMDFA.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void PFCILGMKBEG()
	{
		HACJHOFGBCN.KJKHOEOBEPE(JLDANEKNAAH: true);
		JKFMJBDABGI.KJKHOEOBEPE(JLDANEKNAAH: true);
		HACJHOFGBCN.enabled = ONCBOLIFPJK == JADMOABPJKE.Write;
		NFKIDPLLFGA.KJKHOEOBEPE(FPFOLIDNJCA == 0);
		KCLJHJBGHGG.KJKHOEOBEPE(FPFOLIDNJCA != 0);
		JFABOIMIEPG.KJKHOEOBEPE(ONCBOLIFPJK == JADMOABPJKE.Write);
		if (FPFOLIDNJCA != 0)
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(FPFOLIDNJCA);
			if (eOICOPLMKAL == null)
			{
				return;
			}
			LBHEJMDLBEI.sprite = APCFNMEIDEM.LLABCDOFIJG("Avatar", eOICOPLMKAL.FFHKAFDGNAD.EIKDDGKKAMG);
		}
		if (FPFOLIDNJCA != 0)
		{
			EOICOPLMKAL eOICOPLMKAL2 = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(FPFOLIDNJCA);
			DOHKOIPADPK.text = JPKBLHJDOAI.MEKONCAOKFG(eOICOPLMKAL2.FFHKAFDGNAD.LOFOELMBDBM);
		}
		else
		{
			DOHKOIPADPK.text = "";
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		HJOMJBKODMC();
		KONGANKFBAL();
		if (ONCBOLIFPJK == JADMOABPJKE.Read)
		{
			Singleton<JAFOLEPKFME>.Instance.AICJHDNPFOO(HNEDBJJEPJD.OEEJMMKLOLE);
		}
		else
		{
			BLNADMDHGNK();
		}
	}

	private void HKCJIFHOHBD(string DJNKPIAEFBL)
	{
		if (string.IsNullOrEmpty(DJNKPIAEFBL))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(824009));
		}
		else if (!BKEDPNMJELI)
		{
			int num = Mathf.CeilToInt(KHFAAMLIFAH - KPKMKKOOKMB);
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(824011), num));
		}
		else
		{
			BKEDPNMJELI = false;
			Singleton<JAFOLEPKFME>.Instance.KMNOMLHMCPK(FLONLLDHKHJ, DJNKPIAEFBL);
		}
	}

	private void ELNDJNFKFON(GameObject PJIBLJBPEAO)
	{
		if (ONCBOLIFPJK == JADMOABPJKE.Write && (!string.IsNullOrEmpty(JBMIIBCPADG) || FPFOLIDNJCA != 0))
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(824007), null, (object BPNAMLNEDMJ) =>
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
			});
		}
		else
		{
			OBBAHOMKLNP();
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (BKEDPNMJELI)
		{
			KPKMKKOOKMB = 0f;
			return;
		}
		KPKMKKOOKMB += Time.deltaTime;
		if (KPKMKKOOKMB >= KHFAAMLIFAH)
		{
			BKEDPNMJELI = true;
		}
	}

	[CompilerGenerated]
	private async void PPMLCCGPMLM(IList<uint> EGEPAPIPAOE)
	{
		if (EGEPAPIPAOE.Count > 0)
		{
			FPFOLIDNJCA = EGEPAPIPAOE.get_Item(0);
			PFCILGMKBEG();
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(824008));
		}
	}

	private void HJOMJBKODMC()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnHandmadeLetterGet, IFKAMCMHPAC);
		GDAFPBPJKPG.HNHNMLLJGOI(ELNDJNFKFON);
		HACJHOFGBCN.HNHNMLLJGOI(MCJILEPNEJM);
		MJJFIFEMOPC.HNHNMLLJGOI(MENJKJNFOFB);
		MFOACPGPPMN.HNHNMLLJGOI(JAKNJNODLCO);
		AGEKHAGKJJE.HNHNMLLJGOI(MENJKJNFOFB);
	}

	private void MENJKJNFOFB(GameObject PJIBLJBPEAO)
	{
		JKKBMDDFBFH.LOFCBCMDFHI lOFCBCMDFHI = new JKKBMDDFBFH.LOFCBCMDFHI();
		lOFCBCMDFHI.NJJGBKBEEOJ = HKCJIFHOHBD;
		lOFCBCMDFHI.OHDCDGHMLOG = HOMJKCMHFCE.OEFJKLGKDEC(824010);
		lOFCBCMDFHI.AEKPKNMDGKC = JBMIIBCPADG;
		lOFCBCMDFHI.NDABNHDHFDK = HOMJKCMHFCE.OEFJKLGKDEC(824002);
		lOFCBCMDFHI.AJKFCPJPDHH = EJCDANLNNIG;
		lOFCBCMDFHI.AMJAGHKLPGE = false;
		lOFCBCMDFHI.EPDPKGGLBNF = false;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommonSignModifyPanel, lOFCBCMDFHI);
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

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}
