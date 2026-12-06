using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GIFJOMLDKML : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private bool CHNDOGIALKA;

	private bool CAMAMJPHEMM;

	private bool EPBHCNGGLDL;

	private bool JDMGDLDANHI;

	private int CEOLGGGIPKH;

	private int HGOAFKCFAAJ;

	private LGDONJHMKFM DJKDJJHFAPD;

	private List<MJHJCPICCOD> CPIDLOIOMLE;

	private List<EEPMLGDKPOF> PAIHPFLMMKN;

	private List<FNIHGBMGDEG> MBEBHMAJOBL;

	public const string BMNBKNHGFPL = "_MileQuestRedPoint_";

	private List<LGDONJHMKFM> ONJOKOEBCBM = new List<LGDONJHMKFM>();

	private uint MFOMFNALAEI;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton OMBLGEKENFA;

	private GFButton EOEFCKDNDBN;

	private GFButton HKPLDKGHDFM;

	private Text HJNBCLDAPNF;

	private Text GDKAKFCHMFP;

	private Text LJGCEGMONJL;

	private Image HODLILECNIA;

	private Text ICLHJHBLDEA;

	private Text LJPGIFIBENA;

	private ScrollListChild IABLNFDDMDN;

	private Image JBDJLPCFLOH;

	private Text EGFBNDGCJOD;

	private ScrollListChild KFEEKDJCKGC;

	private GFButton HHLCCPMCHCB;

	private GFButton CGKIGDPEGBM;

	private RectTransform GNGBKEIOEGC;

	private RectTransform OHKAIAMIHAE;

	private GFButton OIMCJKPANNL;

	private Text DIECGJFBLIE;

	private RectTransform GMJGMENDLDL;

	private Animator IDLAJJAHAJI;

	private Image EELEOFMFGEI;

	private Image KEMNHCENOKI;

	private Animator DHJJJLCNHBA;

	private RectTransform JHDCMNKNMNF;

	private RectTransform IOPCOFJDBGH;

	private GFButton EBJPHBCIJJO;

	private RectTransform OHAIHHHMKEA;

	private HIDInputBindPage NCDNHMGMMNP;

	private RectTransform BFOOKOHMLPL;

	private RectTransform OHKMBHIGNEL;

	private Button KGBCMHPKFJI;

	private RectTransform HOGCKGNCCJC;

	private void OCBNOFGNIJN()
	{
		uint num = JPOKLPIGEBM();
		uint num2 = GHOHHGNBOBH();
		for (int i = 1; i <= num2; i++)
		{
			EEPMLGDKPOF eEPMLGDKPOF = ((i - 1 >= PAIHPFLMMKN.Count) ? null : PAIHPFLMMKN.get_Item(i - 1));
			if (eEPMLGDKPOF == null)
			{
				eEPMLGDKPOF = new EEPMLGDKPOF(OHKAIAMIHAE.transform, OHKAIAMIHAE.transform.parent);
				PAIHPFLMMKN.Add(eEPMLGDKPOF);
			}
			eEPMLGDKPOF.PKBKGFGNFBL(i <= num);
			if (i == num)
			{
				eEPMLGDKPOF.HJCHHKHHIBM(PJNKFFFHGFO: true);
			}
		}
		OHKAIAMIHAE.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void MMDDGLGNFPG(bool CEBFNMDHFAA)
	{
		foreach (MJHJCPICCOD item in CPIDLOIOMLE)
		{
			item.OEHACFHOMIH(CEBFNMDHFAA);
		}
	}

	private bool INFJCHFKDBE()
	{
		uint gEGHENLENEF = JPOKLPIGEBM();
		int count = Singleton<MGPGAIFINMN>.Instance.FLNEGAHMBIE(gEGHENLENEF).Count;
		int num = KMDAJAOCABH();
		if (count == num)
		{
			PDOCNHDPILG.LMKOMGKCLJH(HOMJKCMHFCE.OEFJKLGKDEC(112031), (object BPHHALPPCME) =>
			{
				JDODBAOFDOD();
			});
			return true;
		}
		return false;
	}

	protected override void ALOHINJCNFG()
	{
		if (MBEBHMAJOBL != null)
		{
			foreach (FNIHGBMGDEG item in MBEBHMAJOBL)
			{
				item.OOBMAFNFHCM();
			}
		}
		GNGBKEIOEGC.transform.SetAsLastSibling();
	}

	[CompilerGenerated]
	private void AAJEGICECEK(GameObject BPHHALPPCME)
	{
		OIMCJKPANNL.GetComponent<Button>().interactable = false;
		JDKLJLOCEKL();
	}

	private uint JPOKLPIGEBM()
	{
		return Singleton<MGPGAIFINMN>.Instance.JPOKLPIGEBM();
	}

	private void JDODBAOFDOD()
	{
		if (CHNDOGIALKA)
		{
			return;
		}
		uint num = JPOKLPIGEBM();
		BGLPIEGMLGM dataById = LKPKEOCIFAI.FPNGIGMFBFG.GetDataById(num);
		EGFBNDGCJOD.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.BFMLOLHOLPC);
		CPIDLOIOMLE = BIEKEGOJIEK();
		Sprite sprite = APCFNMEIDEM.DJPIJMGCPPB(dataById.DCKHJEPAPOG);
		int length = dataById.DCKHJEPAPOG.Length;
		string[] array = dataById.DCKHJEPAPOG.Split('_');
		IOPCOFJDBGH.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (array.Length > 2)
		{
			int startIndex = length - array[2].Length;
			if (dataById.DCKHJEPAPOG.Substring(startIndex, "Avatar".Length) == "Avatar")
			{
				JBDJLPCFLOH.sprite = sprite;
				JBDJLPCFLOH.KJKHOEOBEPE(JLDANEKNAAH: true);
				KEMNHCENOKI.KJKHOEOBEPE(JLDANEKNAAH: false);
				KEMNHCENOKI.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			else
			{
				KEMNHCENOKI.GetComponent<Image>().sprite = sprite;
				JBDJLPCFLOH.KJKHOEOBEPE(JLDANEKNAAH: false);
				KEMNHCENOKI.KJKHOEOBEPE(JLDANEKNAAH: true);
				KEMNHCENOKI.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}
		EBPOFLJGDIC.GPOJEDNBGIM(OHKMBHIGNEL);
		MMDDGLGNFPG(CEBFNMDHFAA: false);
		int num2 = KMDAJAOCABH();
		int count = Singleton<MGPGAIFINMN>.Instance.FLNEGAHMBIE(num).Count;
		if (num2 == count)
		{
			if (Singleton<MGPGAIFINMN>.Instance.EABELMJBJIH(num))
			{
				OHAIHHHMKEA.KJKHOEOBEPE(JLDANEKNAAH: false);
				HHLCCPMCHCB.KJKHOEOBEPE(JLDANEKNAAH: false);
				if (num == GHOHHGNBOBH())
				{
					MMDDGLGNFPG(CEBFNMDHFAA: true);
				}
			}
			else
			{
				OHAIHHHMKEA.KJKHOEOBEPE(JLDANEKNAAH: false);
				bool flag = false;
				if (!HHLCCPMCHCB.gameObject.activeInHierarchy)
				{
					flag = true;
				}
				HHLCCPMCHCB.KJKHOEOBEPE(JLDANEKNAAH: true);
				if (flag)
				{
					DHJJJLCNHBA.SetTrigger("FadeIn");
				}
				EBPOFLJGDIC.BKHIIOLAPEG(OHKMBHIGNEL);
				EBPOFLJGDIC.DHNDPMHPEJB(BFOOKOHMLPL);
			}
		}
		else
		{
			OHAIHHHMKEA.KJKHOEOBEPE(JLDANEKNAAH: true);
			HHLCCPMCHCB.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		GDKAKFCHMFP.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(112047), $"{num:00}");
		OCBNOFGNIJN();
		KBIJAOCMCKB();
		HLHJJJMJAAP();
		HOGCKGNCCJC.KJKHOEOBEPE(PFOBDEFKNDJ());
	}

	private void HLHJJJMJAAP()
	{
		uint gEGHENLENEF = JPOKLPIGEBM();
		ONJOKOEBCBM.Clear();
		Singleton<MGPGAIFINMN>.Instance.PICCMMAIKFP(gEGHENLENEF, 2, ONJOKOEBCBM);
		for (int i = 0; i < ONJOKOEBCBM.Count; i++)
		{
			FNIHGBMGDEG fNIHGBMGDEG = ((i < MBEBHMAJOBL.Count) ? MBEBHMAJOBL.get_Item(i) : null);
			if (fNIHGBMGDEG == null)
			{
				fNIHGBMGDEG = new FNIHGBMGDEG(IABLNFDDMDN.childItem, IABLNFDDMDN.transform);
				MBEBHMAJOBL.Add(fNIHGBMGDEG);
			}
			fNIHGBMGDEG.PKBKGFGNFBL(ONJOKOEBCBM.get_Item(i), i + 1, ENFMHMAMMGL, (int)JPOKLPIGEBM());
		}
	}

	private void OENGPAGBFFL(object IHIJNGMLPPK)
	{
		EPBHCNGGLDL = true;
	}

	protected override void CADMIGPKNIM()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (sbyte)checked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void BEBGIJPHOLK(int FBALCCPOKGO)
	{
		DNBAFNLIGFB(FBALCCPOKGO);
	}

	private uint GHOHHGNBOBH()
	{
		List<BGLPIEGMLGM> list = LKPKEOCIFAI.FPNGIGMFBFG.GetList();
		return list.get_Item(list.Count - 1).IHCHOJFOAAJ;
	}

	protected override void FALCDMCOLAO()
	{
		Debug.Log("执行OnClose");
		CHNDOGIALKA = true;
		EPBHCNGGLDL = false;
		JDMGDLDANHI = false;
		Singleton<MessageSystemEx>.Instance.RemoveListener(1138u, OENGPAGBFFL);
		for (int i = 0; i < CPIDLOIOMLE.Count; i++)
		{
			CPIDLOIOMLE.get_Item(i).MHEEICBDOEE();
		}
		for (int j = 0; j < MBEBHMAJOBL.Count; j++)
		{
			MBEBHMAJOBL.get_Item(j).GCOIBHGFMOC();
		}
		for (int k = 0; k < PAIHPFLMMKN.Count; k++)
		{
			PAIHPFLMMKN.get_Item(k).MHEEICBDOEE();
		}
		CPIDLOIOMLE.Clear();
		MBEBHMAJOBL.Clear();
		PAIHPFLMMKN.Clear();
	}

	[CompilerGenerated]
	private void PGMKKEICJLK(GameObject BPHHALPPCME)
	{
		LEJHHDNCMEE();
	}

	[CompilerGenerated]
	private void IEHKGNDEDBB()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			((int[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0008: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ < ~/*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0010: Stack underflow*/ <= /*Error near IL_0010: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0010: Unknown opcode: 0x24*/;
		}
		/*Error near IL_0013: Unknown opcode: 0xE5*/;
	}

	private void JDKLJLOCEKL()
	{
		foreach (KeyValuePair<uint, uint> item in DJKDJJHFAPD.EMPMEEGDDMO)
		{
			if (Singleton<KPCJJPMADCP>.Instance.NIDEONHKDAO((int)item.Key, (int)item.Value))
			{
				OIMCJKPANNL.GetComponent<Button>().interactable = true;
				return;
			}
		}
		Singleton<MGPGAIFINMN>.Instance.JCNNMALPNOG(new uint[1] { DJKDJJHFAPD.BJHIGAPDGBP }, (int FBALCCPOKGO) =>
		{
			PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_MileQuestRedPoint_" + DJKDJJHFAPD.BJHIGAPDGBP, 1);
			GNGBKEIOEGC.KJKHOEOBEPE(JLDANEKNAAH: false);
			ENFMHMAMMGL(FBALCCPOKGO);
			OIMCJKPANNL.GetComponent<Button>().interactable = true;
		});
	}

	private void LEJHHDNCMEE()
	{
		Singleton<MGPGAIFINMN>.Instance.OGCGMPJLLOK(JPOKLPIGEBM(), (int FBALCCPOKGO) =>
		{
			DNBAFNLIGFB(FBALCCPOKGO);
		});
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EAIELJDFLDI();
		CHNDOGIALKA = false;
		DHJJJLCNHBA.GetComponent<Animator>().keepAnimatorControllerStateOnDisable = true;
		JHDCMNKNMNF.KJKHOEOBEPE(JLDANEKNAAH: true);
		CEOLGGGIPKH = 2;
		CAMAMJPHEMM = true;
		MPOAKOBGLAA();
		MPCNKJNKGOL();
	}

	private void EELALDONJGE()
	{
		uint num = GHOHHGNBOBH();
		int num2 = EFBAKFBEODP();
		if (num == num2)
		{
			PDOCNHDPILG.NEEMJBJHLHD(HOMJKCMHFCE.OEFJKLGKDEC(112021));
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UINewTaskNewStageDialog, num2 + 1);
		}
	}

	private void DNBAFNLIGFB(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO != -1000001)
		{
			return;
		}
		CAMAMJPHEMM = false;
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				((int[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
				if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0008: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000b: Stack underflow*/ < ~/*Error near IL_0009: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0010: Stack underflow*/ <= /*Error near IL_0010: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0010: Unknown opcode: 0x24*/;
			}
			/*Error near IL_0013: Unknown opcode: 0xE5*/;
		});
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
	}

	public GIFJOMLDKML(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	private int KMDAJAOCABH()
	{
		int num = 0;
		foreach (LGDONJHMKFM item in Singleton<MGPGAIFINMN>.Instance.FLNEGAHMBIE(JPOKLPIGEBM()))
		{
			if (item.CEBFNMDHFAA)
			{
				num++;
			}
		}
		return num;
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = (GameObject o) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UINewTaskPanel);
		};
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = (GameObject o) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(CGKIGDPEGBM).onClick = (GameObject BPHHALPPCME) =>
		{
			FFOJADFDAHF();
		};
		MHCKECCEIAH.DCCGIKDBLPO(OIMCJKPANNL).onClick = (GameObject BPHHALPPCME) =>
		{
			OIMCJKPANNL.GetComponent<Button>().interactable = false;
			JDKLJLOCEKL();
		};
		MHCKECCEIAH.DCCGIKDBLPO(HHLCCPMCHCB).onClick = (GameObject BPHHALPPCME) =>
		{
			LEJHHDNCMEE();
		};
		MHCKECCEIAH.DCCGIKDBLPO(EBJPHBCIJJO).onClick = (GameObject o) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UINewTaskRewardDialog);
		};
		MHCKECCEIAH.DCCGIKDBLPO(KGBCMHPKFJI).onClick = ODFNEFLALPH;
	}

	private void MPCNKJNKGOL()
	{
		CPIDLOIOMLE = new List<MJHJCPICCOD>();
		PAIHPFLMMKN = new List<EEPMLGDKPOF>();
		MBEBHMAJOBL = new List<FNIHGBMGDEG>();
		DJKDJJHFAPD = null;
		EPBHCNGGLDL = false;
		JDMGDLDANHI = false;
		DIECGJFBLIE.text = HOMJKCMHFCE.OEFJKLGKDEC(112025);
		HJNBCLDAPNF.text = HOMJKCMHFCE.OEFJKLGKDEC(112030);
		JDODBAOFDOD();
		GNGBKEIOEGC.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	protected override void HEKGDJBHLCE()
	{
		if (EPBHCNGGLDL)
		{
			EELALDONJGE();
		}
		bool flag = false;
		if (JDMGDLDANHI)
		{
			flag = INFJCHFKDBE();
			JDMGDLDANHI = false;
		}
		int num = OFIEPGPEHOL();
		if (HGOAFKCFAAJ != num && !EPBHCNGGLDL && num == 1)
		{
			IDLAJJAHAJI.SetTrigger("RefreshAll");
		}
		else if (HGOAFKCFAAJ != num && !EPBHCNGGLDL)
		{
			IDLAJJAHAJI.SetTrigger("Refresh");
		}
		if (EPBHCNGGLDL)
		{
			EPBHCNGGLDL = false;
			HHLCCPMCHCB.KJKHOEOBEPE(JLDANEKNAAH: false);
			IOPCOFJDBGH.KJKHOEOBEPE(JLDANEKNAAH: true);
			OHAIHHHMKEA.KJKHOEOBEPE(JLDANEKNAAH: false);
			MMDDGLGNFPG(CEBFNMDHFAA: true);
		}
		else if (flag)
		{
			KBIJAOCMCKB();
			HLHJJJMJAAP();
		}
		else
		{
			JDODBAOFDOD();
		}
		HOGCKGNCCJC.KJKHOEOBEPE(PFOBDEFKNDJ());
	}

	private bool PFOBDEFKNDJ()
	{
		if (DJKDJJHFAPD != null && DJKDJJHFAPD.PNPKGJGDIMB && !DJKDJJHFAPD.CEBFNMDHFAA)
		{
			return true;
		}
		for (int i = 0; i < ONJOKOEBCBM.Count; i++)
		{
			LGDONJHMKFM lGDONJHMKFM = ONJOKOEBCBM.get_Item(i);
			if (lGDONJHMKFM.PNPKGJGDIMB && !lGDONJHMKFM.CEBFNMDHFAA)
			{
				return true;
			}
		}
		return false;
	}

	private void ENFMHMAMMGL(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO != -1000001)
		{
			return;
		}
		CAMAMJPHEMM = false;
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				((int[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
				if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0008: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000b: Stack underflow*/ < ~/*Error near IL_0009: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0010: Stack underflow*/ <= /*Error near IL_0010: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0010: Unknown opcode: 0x24*/;
			}
			/*Error near IL_0013: Unknown opcode: 0xE5*/;
		});
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		Debug.Log("onSlotReceived last");
		JDMGDLDANHI = true;
	}

	private List<MJHJCPICCOD> BIEKEGOJIEK()
	{
		uint num = JPOKLPIGEBM();
		if (MFOMFNALAEI != 0 && MFOMFNALAEI == num)
		{
			return CPIDLOIOMLE;
		}
		MFOMFNALAEI = num;
		for (int i = 0; i < CPIDLOIOMLE.Count; i++)
		{
			CPIDLOIOMLE.get_Item(i).MHEEICBDOEE();
		}
		CPIDLOIOMLE.Clear();
		List<MJHJCPICCOD> list = new List<MJHJCPICCOD>();
		JHCFGJPMEPJ jHCFGJPMEPJ = LKPKEOCIFAI.FPNGIGMFBFG.GetDataById(num).EMPMEEGDDMO;
		for (int j = 0; j < jHCFGJPMEPJ.OMLJOLDNBOE.Count; j++)
		{
			uint iHCHOJFOAAJ = jHCFGJPMEPJ.OMLJOLDNBOE[j];
			uint iNBEPFFJIJG = jHCFGJPMEPJ.DNKINNAGKKE[j];
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(KFEEKDJCKGC.transform, OCGOGGDCOFE: true);
			mJHJCPICCOD.OEFDOBHINHI(iHCHOJFOAAJ, (int)iNBEPFFJIJG, 0L);
			list.Add(mJHJCPICCOD);
		}
		return list;
	}

	[CompilerGenerated]
	private void ELAJPONDFPF(GameObject BPHHALPPCME)
	{
		FFOJADFDAHF();
	}

	private LGDONJHMKFM KLFKNBLEPDK()
	{
		return Singleton<MGPGAIFINMN>.Instance.KLFKNBLEPDK();
	}

	[CompilerGenerated]
	private void NJFFBNCJIPE(int FBALCCPOKGO)
	{
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_MileQuestRedPoint_" + DJKDJJHFAPD.BJHIGAPDGBP, 1);
		GNGBKEIOEGC.KJKHOEOBEPE(JLDANEKNAAH: false);
		ENFMHMAMMGL(FBALCCPOKGO);
		OIMCJKPANNL.GetComponent<Button>().interactable = true;
	}

	private void MPOAKOBGLAA()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1138u, OENGPAGBFFL);
	}

	[CompilerGenerated]
	private void LMKEDFINFJI(object BPHHALPPCME)
	{
		JDODBAOFDOD();
	}

	private uint IAAFEOBGLGK()
	{
		return Singleton<MGPGAIFINMN>.Instance.IAAFEOBGLGK();
	}

	private void FFOJADFDAHF()
	{
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_MileQuestRedPoint_" + DJKDJJHFAPD.BJHIGAPDGBP, 1);
		GNGBKEIOEGC.KJKHOEOBEPE(JLDANEKNAAH: false);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UINewTaskSeeDialog, DJKDJJHFAPD);
	}

	private int EFBAKFBEODP()
	{
		return Singleton<MGPGAIFINMN>.Instance.EFBAKFBEODP();
	}

	private int OFIEPGPEHOL()
	{
		return Singleton<MGPGAIFINMN>.Instance.OFIEPGPEHOL();
	}

	private void ODFNEFLALPH(GameObject ILBHDFODPJI)
	{
		List<uint> list = new List<uint>();
		if (DJKDJJHFAPD != null && DJKDJJHFAPD.PNPKGJGDIMB && !DJKDJJHFAPD.CEBFNMDHFAA)
		{
			foreach (KeyValuePair<uint, uint> item in DJKDJJHFAPD.EMPMEEGDDMO)
			{
				if (Singleton<KPCJJPMADCP>.Instance.NIDEONHKDAO((int)item.Key, (int)item.Value))
				{
					return;
				}
			}
			list.Add(DJKDJJHFAPD.BJHIGAPDGBP);
		}
		for (int i = 0; i < ONJOKOEBCBM.Count; i++)
		{
			LGDONJHMKFM lGDONJHMKFM = ONJOKOEBCBM.get_Item(i);
			if (!lGDONJHMKFM.PNPKGJGDIMB || lGDONJHMKFM.CEBFNMDHFAA)
			{
				continue;
			}
			foreach (KeyValuePair<uint, uint> item2 in lGDONJHMKFM.EMPMEEGDDMO)
			{
				if (Singleton<KPCJJPMADCP>.Instance.NIDEONHKDAO((int)item2.Key, (int)item2.Value))
				{
					return;
				}
			}
			list.Add(lGDONJHMKFM.BJHIGAPDGBP);
		}
		Singleton<MGPGAIFINMN>.Instance.JCNNMALPNOG(list.ToArray(), ENFMHMAMMGL);
	}

	private new bool INENOKDFMBI()
	{
		return CAMAMJPHEMM;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Home");
		HKPLDKGHDFM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Desc");
		HJNBCLDAPNF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PhaseName");
		GDKAKFCHMFP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PhaseProgress");
		LJGCEGMONJL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MileageReward");
		HODLILECNIA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_MileageReward");
		ICLHJHBLDEA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MileagePhase");
		LJPGIFIBENA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MileageTarget");
		IABLNFDDMDN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Mileage");
		JBDJLPCFLOH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_PhaseReward");
		EGFBNDGCJOD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PhaseRewardName");
		KFEEKDJCKGC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Item");
		HHLCCPMCHCB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Receive");
		CGKIGDPEGBM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_See");
		GNGBKEIOEGC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mMile_RedPoint");
		OHKAIAMIHAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLine");
		OIMCJKPANNL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_MileReceive");
		DIECGJFBLIE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Receive");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		IDLAJJAHAJI = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Refresh");
		EELEOFMFGEI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconItem");
		KEMNHCENOKI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_PhaseRewardItem");
		DHJJJLCNHBA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Receive");
		JHDCMNKNMNF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_State");
		IOPCOFJDBGH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PhaseFinish");
		EBJPHBCIJJO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mTrans_TopSee");
		OHAIHHHMKEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_No");
		NCDNHMGMMNP = EBPOFLJGDIC.GMBACJEEACH<HIDInputBindPage>("mHIDInputBindPage_GrpCurrentTask");
		BFOOKOHMLPL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpItem");
		OHKMBHIGNEL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRight");
		KGBCMHPKFJI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_ReceiveAll");
		HOGCKGNCCJC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ReceiveAll");
	}

	[CompilerGenerated]
	private void PGJMCIMJAHF()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			((int[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0008: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ < ~/*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0010: Stack underflow*/ <= /*Error near IL_0010: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0010: Unknown opcode: 0x24*/;
		}
		/*Error near IL_0013: Unknown opcode: 0xE5*/;
	}

	private void KBIJAOCMCKB()
	{
		int num = (HGOAFKCFAAJ = OFIEPGPEHOL());
		uint num2 = IAAFEOBGLGK();
		LGDONJHMKFM lGDONJHMKFM = (DJKDJJHFAPD = KLFKNBLEPDK());
		LGDONJHMKFM lGDONJHMKFM2 = lGDONJHMKFM;
		string[] array = lGDONJHMKFM2.GIEMIDBBNDA.Split(':');
		EELEOFMFGEI.KJKHOEOBEPE(JLDANEKNAAH: false);
		HODLILECNIA.KJKHOEOBEPE(JLDANEKNAAH: false);
		string key = Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_MileQuestRedPoint_" + DJKDJJHFAPD.BJHIGAPDGBP;
		if (array != null)
		{
			PlayerPrefs.GetInt(key);
			int num3 = int.Parse(array[0]);
			int num4 = int.Parse(array[1].Substring(0, array[1].Length - 1));
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num3);
			if (dataById.PAPJDGEPNMB == 20)
			{
				HODLILECNIA.sprite = APCFNMEIDEM.OMHIIHAEJCI(dataById.HJANMMINPGN);
				HODLILECNIA.KJKHOEOBEPE(JLDANEKNAAH: true);
				LJGCEGMONJL.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
			}
			else
			{
				EELEOFMFGEI.KJKHOEOBEPE(JLDANEKNAAH: true);
				EELEOFMFGEI.sprite = APCFNMEIDEM.JDOODAFMHIC(num3);
				LJGCEGMONJL.text = dataById.LOFOELMBDBM.EFBNCCHMFCE + "×" + num4;
			}
		}
		LJPGIFIBENA.text = lGDONJHMKFM2.JNKJGPLPKNN;
		ICLHJHBLDEA.text = $"{num}/{num2}";
		GMJGMENDLDL.KJKHOEOBEPE(JLDANEKNAAH: false);
		OIMCJKPANNL.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		CGKIGDPEGBM.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		RectTransform component = CGKIGDPEGBM.transform.Find("BtnSee_PS").transform.GetComponent<RectTransform>();
		EBPOFLJGDIC.PCADGMCDCHB(NCDNHMGMMNP, NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, CGKIGDPEGBM, component);
		RectTransform component2 = OIMCJKPANNL.transform.Find("BtnReceive_PS").transform.GetComponent<RectTransform>();
		EBPOFLJGDIC.PCADGMCDCHB(NCDNHMGMMNP, NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, OIMCJKPANNL, component2);
		if (lGDONJHMKFM.CEBFNMDHFAA)
		{
			GMJGMENDLDL.KJKHOEOBEPE(JLDANEKNAAH: true);
			PlayerPrefs.SetInt(key, 1);
			NCDNHMGMMNP.enabled = false;
		}
		else if (lGDONJHMKFM.PNPKGJGDIMB)
		{
			OIMCJKPANNL.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			NCDNHMGMMNP.enabled = true;
		}
		else
		{
			CGKIGDPEGBM.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			NCDNHMGMMNP.enabled = true;
		}
	}
}
