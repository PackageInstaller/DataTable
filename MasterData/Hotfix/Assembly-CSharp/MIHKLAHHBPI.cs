using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MIHKLAHHBPI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<EOICOPLMKAL> GNDDBFCGKMN = new List<EOICOPLMKAL>();

	private ComScreenItemV2LobbyGun PADBMGPLEPK;

	private List<uint> CFJNONMOGME = new List<uint>();

	private uint JNMDPPOBDKD;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Text IBHJBEJPCGH;

	private RectTransform CAILJJFNBBN;

	private RectTransform PPDMMCNHDJA;

	private SuperGridScrollerController BJNODLHHOPO;

	private ScrollListChild AEHJMOJHBPF;

	private Button EKLHLCICAGO;

	private Button JPEDFMKLAKP;

	private Text MEEEMHEBNOF;

	private RectTransform PEJKICLDGMI;

	private RectTransform MCICICNEPDL;

	private Text ALECGJNLLNK;

	private int FCBMJMOOALK()
	{
		for (int i = 0; i < CFJNONMOGME.Count; i++)
		{
			if (i < FHBNACNALEO.HMLAALELLIB && CFJNONMOGME.get_Item(i) == 0)
			{
				return i;
			}
		}
		return -1;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILobbyChrSelDialog);
	}

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopGridViewItem FJBGLHBOJJI)
	{
		LNHECHIEIEM lNHECHIEIEM = FJBGLHBOJJI.DMLAAAJAFLL as LNHECHIEIEM;
		EOICOPLMKAL eOICOPLMKAL = GNDDBFCGKMN.get_Item(JFDBEBMJNEE);
		if (lNHECHIEIEM != null)
		{
			int num = CFJNONMOGME.IndexOf(eOICOPLMKAL.OMPKIALFHKL);
			lNHECHIEIEM.JCCCOIDAKJJ(IDJOLHPECMD: false);
			lNHECHIEIEM.OCJHPGDFPFE(num > -1 && num >= FHBNACNALEO.HMLAALELLIB);
			lNHECHIEIEM.EMHCKCOAOMA(num > -1 && num < FHBNACNALEO.HMLAALELLIB);
			lNHECHIEIEM.KBAKEFCFKAF(IDJOLHPECMD: true);
			lNHECHIEIEM.PPKPAOCJDDE(num > -1 && num < FHBNACNALEO.HMLAALELLIB);
			lNHECHIEIEM.NOCOECGLCHM(num > -1 && num < FHBNACNALEO.HMLAALELLIB);
			lNHECHIEIEM.MJIJOLHFLIB(eOICOPLMKAL, EHBFICGNFFB);
			lNHECHIEIEM.CNDIAJBCCCM(JHCEDHODBOE: false);
		}
	}

	private void BDKNOKGCHKB()
	{
		if (PADBMGPLEPK != null && PADBMGPLEPK.FNOOFEDENDP() is List<EOICOPLMKAL> gNDDBFCGKMN)
		{
			GNDDBFCGKMN = gNDDBFCGKMN;
		}
		GGDIOGELLHC();
	}

	private void GMEFNBIMCGK(LoopGridViewItem OIAPNLFMIFI)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void MPCNKJNKGOL()
	{
		IEHMBOJDDEJ();
		for (int i = 0; i < Singleton<FHBNACNALEO>.Instance.GPLECCNCKMN.Count; i++)
		{
			CFJNONMOGME.Add(Singleton<FHBNACNALEO>.Instance.GPLECCNCKMN.get_Item(i));
		}
		JNMDPPOBDKD = Singleton<FHBNACNALEO>.Instance.OBHENBLCGHL();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		IBHJBEJPCGH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_VowNum");
		CAILJJFNBBN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrp_Empty");
		PPDMMCNHDJA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrp_ChrList");
		BJNODLHHOPO = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScrollView_ChrList");
		AEHJMOJHBPF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Screen");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		JPEDFMKLAKP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_OneKey");
		MEEEMHEBNOF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NormalNum");
		PEJKICLDGMI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChr");
		MCICICNEPDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChoose");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}

	public MIHKLAHHBPI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void EHBFICGNFFB(LNHECHIEIEM GHKPJBPOGLC)
	{
		(int, int) tuple = LNACOANGAAM();
		int item = tuple.Item1;
		int item2 = tuple.Item2;
		EOICOPLMKAL eOICOPLMKAL = GHKPJBPOGLC.EOICOPLMKAL;
		if (eOICOPLMKAL.GNJKHHNHNDO == null)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(300062));
			return;
		}
		int num = CFJNONMOGME.IndexOf(eOICOPLMKAL.OMPKIALFHKL);
		if (num > -1)
		{
			if (num < FHBNACNALEO.HMLAALELLIB)
			{
				CFJNONMOGME.set_Item(num, 0u);
				GHKPJBPOGLC.OCJHPGDFPFE(AEGBDPPNNHC: false);
				GHKPJBPOGLC.EMHCKCOAOMA(AEGBDPPNNHC: false);
			}
			else if (item < FHBNACNALEO.HMLAALELLIB)
			{
				int num2 = FCBMJMOOALK();
				if (num2 < 0)
				{
					CFJNONMOGME.Add(eOICOPLMKAL.OMPKIALFHKL);
				}
				else
				{
					CFJNONMOGME.set_Item(num2, eOICOPLMKAL.OMPKIALFHKL);
					CFJNONMOGME.RemoveAt(num);
				}
				GHKPJBPOGLC.OCJHPGDFPFE(AEGBDPPNNHC: false);
				GHKPJBPOGLC.EMHCKCOAOMA(AEGBDPPNNHC: true);
			}
			else
			{
				CFJNONMOGME.Remove(eOICOPLMKAL.OMPKIALFHKL);
				GHKPJBPOGLC.OCJHPGDFPFE(AEGBDPPNNHC: false);
				GHKPJBPOGLC.EMHCKCOAOMA(AEGBDPPNNHC: false);
			}
		}
		else
		{
			if (item + item2 >= JNMDPPOBDKD)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(40064));
				return;
			}
			if (item < FHBNACNALEO.HMLAALELLIB)
			{
				int num3 = FCBMJMOOALK();
				if (num3 < 0)
				{
					CFJNONMOGME.Add(eOICOPLMKAL.OMPKIALFHKL);
				}
				else
				{
					CFJNONMOGME.set_Item(num3, eOICOPLMKAL.OMPKIALFHKL);
				}
				GHKPJBPOGLC.OCJHPGDFPFE(AEGBDPPNNHC: false);
				GHKPJBPOGLC.EMHCKCOAOMA(AEGBDPPNNHC: true);
			}
			else
			{
				CFJNONMOGME.Add(eOICOPLMKAL.OMPKIALFHKL);
				GHKPJBPOGLC.OCJHPGDFPFE(AEGBDPPNNHC: true);
				GHKPJBPOGLC.EMHCKCOAOMA(AEGBDPPNNHC: false);
			}
		}
		PHOAAGHLDAN();
		for (int i = 0; i < GNDDBFCGKMN.Count; i++)
		{
			if (GNDDBFCGKMN.get_Item(i).OMPKIALFHKL == eOICOPLMKAL.OMPKIALFHKL)
			{
				BJNODLHHOPO.OOBMAFNFHCM(i);
				break;
			}
		}
	}

	private void GGDIOGELLHC()
	{
		GNDDBFCGKMN = GNDDBFCGKMN.OrderBy((EOICOPLMKAL BPHHALPPCME) =>
		{
			int num2 = CFJNONMOGME.IndexOf(BPHHALPPCME.OMPKIALFHKL);
			if (num2 < 0)
			{
				return int.MaxValue;
			}
			return (num2 >= FHBNACNALEO.HMLAALELLIB) ? FHBNACNALEO.HMLAALELLIB : 0;
		}).ToList();
		BJNODLHHOPO.NDHGHLJMJKB = GNDDBFCGKMN.Count;
		BJNODLHHOPO.OOBMAFNFHCM();
		List<uint> list = new List<uint>();
		for (int num = 0; num < GNDDBFCGKMN.Count; num++)
		{
			list.Add(GNDDBFCGKMN.get_Item(num).OMPKIALFHKL);
		}
		BJNODLHHOPO.EIIEDBELKHI(list);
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

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void IEHMBOJDDEJ()
	{
		foreach (EOICOPLMKAL item in Singleton<JPNCPBHPNLA>.Instance.JOCJKMLDPKK())
		{
			GNDDBFCGKMN.Add(item);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void PHOAAGHLDAN()
	{
		var (num, num2) = LNACOANGAAM();
		IBHJBEJPCGH.text = $"<color=#F26C1C>{num}</color>/{FHBNACNALEO.HMLAALELLIB}";
		MEEEMHEBNOF.text = $"<color=#F26C1C>{num2}</color>/{JNMDPPOBDKD - FHBNACNALEO.HMLAALELLIB}";
	}

	private void LDHEBOHNDDC()
	{
		PADBMGPLEPK = Singleton<NNHAJKKJGGJ>.Instance.BDLGCKNEJJF(AEHJMOJHBPF.gameObject, GNDDBFCGKMN, BDKNOKGCHKB);
		if (PADBMGPLEPK != null)
		{
			PADBMGPLEPK.IsDown = false;
		}
		GNDDBFCGKMN = (List<EOICOPLMKAL>)PADBMGPLEPK.FNOOFEDENDP();
	}

	private void DNBBEIKFFEO()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = DHKANLEIBBF;
		MHCKECCEIAH.DCCGIKDBLPO(JPEDFMKLAKP).onClick = ICJJMKJDJOB;
		BJNODLHHOPO.FNDPOPNPFMI = GMEFNBIMCGK;
		BJNODLHHOPO.PLPAJEHLGFB = LONFKADMIAH;
		LDHEBOHNDDC();
		PHOAAGHLDAN();
		GGDIOGELLHC();
	}

	private bool MMKBFJCAOIF(uint GLMHFKJLMDP)
	{
		for (int i = 0; i < CFJNONMOGME.Count; i++)
		{
			if (i < FHBNACNALEO.HMLAALELLIB && CFJNONMOGME.get_Item(i) == GLMHFKJLMDP)
			{
				return true;
			}
		}
		return false;
	}

	[CompilerGenerated]
	private int AGLJDPPDJPM(EOICOPLMKAL BPHHALPPCME)
	{
		int num = CFJNONMOGME.IndexOf(BPHHALPPCME.OMPKIALFHKL);
		if (num < 0)
		{
			return int.MaxValue;
		}
		if (num < FHBNACNALEO.HMLAALELLIB)
		{
			return 0;
		}
		return FHBNACNALEO.HMLAALELLIB;
	}

	private void ICJJMKJDJOB(GameObject PJIBLJBPEAO)
	{
		ECELNMCINFH sortId = (ECELNMCINFH)PADBMGPLEPK.SortId;
		CFJNONMOGME = Singleton<FHBNACNALEO>.Instance.MPEMAFCMOKO(sortId);
		PHOAAGHLDAN();
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(810142));
		BJNODLHHOPO.OOBMAFNFHCM();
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MPCNKJNKGOL();
		DNBBEIKFFEO();
	}

	private void DHKANLEIBBF(GameObject PJIBLJBPEAO)
	{
		Dictionary<int, uint> dictionary = new Dictionary<int, uint>();
		List<uint> gPLECCNCKMN = Singleton<FHBNACNALEO>.Instance.GPLECCNCKMN;
		int num = Mathf.Max(gPLECCNCKMN.Count, CFJNONMOGME.Count);
		for (int i = 0; i < num; i++)
		{
			if (CFJNONMOGME.Count <= i)
			{
				dictionary.Add(i, 0u);
			}
			else if (gPLECCNCKMN.Count <= i || CFJNONMOGME.get_Item(i) != gPLECCNCKMN.get_Item(i))
			{
				dictionary.Add(i, CFJNONMOGME.get_Item(i));
			}
		}
		Singleton<FHBNACNALEO>.Instance.EDELAIGKCBE(dictionary);
		if (dictionary.Count > 0)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnChrSelDialogClose, null, null);
		}
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILobbyChrSelDialog);
	}

	private (int, int) LNACOANGAAM()
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < CFJNONMOGME.Count; i++)
		{
			if (CFJNONMOGME.get_Item(i) != 0)
			{
				if (i < FHBNACNALEO.HMLAALELLIB)
				{
					num++;
				}
				else
				{
					num2++;
				}
			}
		}
		return (num, num2);
	}
}
