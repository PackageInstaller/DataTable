using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KNCAJILCDDN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class NONBCLGKBMP
	{
		public List<MHJIIPMGNOD.LFIOCCOEFEO> pickInfos;

		public KNCAJILCDDN _003C_003E4__this;

		public Action<Action> _003C_003E9__1;

		public NONBCLGKBMP()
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

		internal void IFCONAABBEB(Action close)
		{
			NHLMFJLLGBF CS_0024_003C_003E8__locals5 = new NHLMFJLLGBF();
			CS_0024_003C_003E8__locals5.CS_0024_003C_003E8__locals1 = this;
			CS_0024_003C_003E8__locals5.close = close;
			Singleton<MHJIIPMGNOD>.Instance.HOKCELLBIOB(pickInfos, (int againRet) =>
			{
				if (againRet == -1000001)
				{
					CS_0024_003C_003E8__locals5.close?.Invoke();
					CS_0024_003C_003E8__locals5.CS_0024_003C_003E8__locals1._003C_003E4__this.CEDHLGMEAPK();
					CS_0024_003C_003E8__locals5.CS_0024_003C_003E8__locals1._003C_003E4__this.MKDPDNKBCNM(KOIOGLNOFPH: true);
				}
			});
		}

		internal void MDALELIHNFG(int ret)
		{
			if (ret != -1000001)
			{
				return;
			}
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(MHJIIPMGNOD.PGOLDNCBFOK((Action close) =>
			{
				NHLMFJLLGBF CS_0024_003C_003E8__locals5 = new NHLMFJLLGBF();
				CS_0024_003C_003E8__locals5.CS_0024_003C_003E8__locals1 = this;
				CS_0024_003C_003E8__locals5.close = close;
				Singleton<MHJIIPMGNOD>.Instance.HOKCELLBIOB(pickInfos, (int againRet) =>
				{
					if (againRet == -1000001)
					{
						CS_0024_003C_003E8__locals5.close?.Invoke();
						CS_0024_003C_003E8__locals5.CS_0024_003C_003E8__locals1._003C_003E4__this.CEDHLGMEAPK();
						CS_0024_003C_003E8__locals5.CS_0024_003C_003E8__locals1._003C_003E4__this.MKDPDNKBCNM(KOIOGLNOFPH: true);
					}
				});
			}));
			_003C_003E4__this.CEDHLGMEAPK();
			_003C_003E4__this.MKDPDNKBCNM(KOIOGLNOFPH: true);
		}
	}

	[CompilerGenerated]
	private sealed class NHLMFJLLGBF
	{
		public Action close;

		public NONBCLGKBMP CS_0024_003C_003E8__locals1;

		public NHLMFJLLGBF()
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

		internal void EFOLDLPEMDG(int againRet)
		{
			if (againRet == -1000001)
			{
				close?.Invoke();
				CS_0024_003C_003E8__locals1._003C_003E4__this.CEDHLGMEAPK();
				CS_0024_003C_003E8__locals1._003C_003E4__this.MKDPDNKBCNM(KOIOGLNOFPH: true);
			}
		}
	}

	private static readonly EBOAPJKHDLL[] ECILBJMPIMI = new EBOAPJKHDLL[3]
	{
		EBOAPJKHDLL.MaterialsDepart,
		EBOAPJKHDLL.MedicalDepart,
		EBOAPJKHDLL.FireDepart
	};

	private readonly List<EANHAHAOEPM> KKBNALICNBC = new List<EANHAHAOEPM>();

	private PBNDMDNGMNM CDKILELMPOK;

	private PBNDMDNGMNM FKEENPMLPAF;

	private PBNDMDNGMNM JOCFANOEAMP;

	private PBNDMDNGMNM KHHKIHHODLI;

	private bool EHGDIDDLOJP;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private Button NLHEFBAELJH;

	private GFButton EPMHPHBDKAA;

	private Button FDEGCFAHPAL;

	private Button CNPBNDFIAGB;

	private RectTransform JEABLIPGEKE;

	private Text DBPKNMOPANF;

	private Text JJFCKIEKLGH;

	private GFButton PEEHCMAOIKJ;

	private Text MEFLEKMBNAN;

	private Text KNJLIHCBGCI;

	private RectTransform JOIIOCNAGMJ;

	private Button GGPMFIEAIDD;

	private Button PMMFBBGKJJG;

	private ScrollListChild KAJIADBBMCL;

	private Button NMLEDDFACCG;

	private RectTransform HPODMMFDFJN;

	private RectTransform DLJPLDAIKCF;

	private RectTransform IOEGJBHDJDP;

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		for (int i = 0; i < KKBNALICNBC.Count; i++)
		{
			KKBNALICNBC.get_Item(i)?.LKOLLIOIEBI();
		}
		MKDPDNKBCNM();
	}

	[CompilerGenerated]
	private void GNMKGGGENIE(GameObject BPHHALPPCME)
	{
		BECKCELCNCG();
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

	private void MCOPJDOKLGN()
	{
		NBKJMPDELLJ(EBOAPJKHDLL.EngineerDepart, JJFCKIEKLGH, DBPKNMOPANF, JEABLIPGEKE, HPODMMFDFJN);
		NBKJMPDELLJ(EBOAPJKHDLL.TradeDepart, KNJLIHCBGCI, MEFLEKMBNAN, JOIIOCNAGMJ, DLJPLDAIKCF);
	}

	private void BECKCELCNCG()
	{
		NONBCLGKBMP CS_0024_003C_003E8__locals10 = new NONBCLGKBMP();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.pickInfos = Singleton<MHJIIPMGNOD>.Instance.BNPAIFLNOLA();
		if (CS_0024_003C_003E8__locals10.pickInfos.Count == 0)
		{
			MKDPDNKBCNM(KOIOGLNOFPH: true);
			return;
		}
		Dictionary<uint, List<uint>> jECBGEOBEFN = Singleton<MHJIIPMGNOD>.Instance.EPKJCGLALKO();
		Singleton<MHJIIPMGNOD>.Instance.GGNAHOIANCI(jECBGEOBEFN, (int ret) =>
		{
			if (ret == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(MHJIIPMGNOD.PGOLDNCBFOK((Action close) =>
				{
					NHLMFJLLGBF CS_0024_003C_003E8__locals13 = new NHLMFJLLGBF();
					CS_0024_003C_003E8__locals13.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals10;
					CS_0024_003C_003E8__locals13.close = close;
					Singleton<MHJIIPMGNOD>.Instance.HOKCELLBIOB(CS_0024_003C_003E8__locals10.pickInfos, (int againRet) =>
					{
						if (againRet == -1000001)
						{
							CS_0024_003C_003E8__locals13.close?.Invoke();
							CS_0024_003C_003E8__locals13.CS_0024_003C_003E8__locals1._003C_003E4__this.CEDHLGMEAPK();
							CS_0024_003C_003E8__locals13.CS_0024_003C_003E8__locals1._003C_003E4__this.MKDPDNKBCNM(KOIOGLNOFPH: true);
						}
					});
				}));
				CS_0024_003C_003E8__locals10._003C_003E4__this.CEDHLGMEAPK();
				CS_0024_003C_003E8__locals10._003C_003E4__this.MKDPDNKBCNM(KOIOGLNOFPH: true);
			}
		});
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public KNCAJILCDDN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	private void JEPFDPCMPBN(EBOAPJKHDLL GGACIOJMJKF)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESScienceInfoPanel, new LNAKGHOPKDK.MCOEBPDLMKC
		{
			JICIJBDLFBG = GGACIOJMJKF
		});
	}

	private void DLOFEACKEEJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = (GameObject BPHHALPPCME) =>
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
		};
		if (FDEGCFAHPAL != null)
		{
			CDKILELMPOK = new PBNDMDNGMNM(FDEGCFAHPAL.transform);
			CDKILELMPOK.PKBKGFGNFBL(null, !Singleton<MHJIIPMGNOD>.Instance.BPHKMBEEBCD(), () =>
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideRepairComposePanel, new HMHPKGBJFGP.NGPDOKHJNEP
				{
					JEBDKCMNPJG = HMHPKGBJFGP.MDPOKOFAADF.Repair
				});
			}, 2018067, PDJCJKCBEOC.CLIAKGFMLPI(EBOAPJKHDLL.EngineerDepart), LPFDAOHDINO.Repair);
		}
		if (CNPBNDFIAGB != null)
		{
			FKEENPMLPAF = new PBNDMDNGMNM(CNPBNDFIAGB.transform);
			FKEENPMLPAF.PKBKGFGNFBL(null, !Singleton<MHJIIPMGNOD>.Instance.JENGMCLELLH(), () =>
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideRepairComposePanel, new HMHPKGBJFGP.NGPDOKHJNEP
				{
					JEBDKCMNPJG = HMHPKGBJFGP.MDPOKOFAADF.Decompose
				});
			}, 2018067, PDJCJKCBEOC.CLIAKGFMLPI(EBOAPJKHDLL.EngineerDepart), LPFDAOHDINO.Disassemble);
		}
		if (GGPMFIEAIDD != null)
		{
			JOCFANOEAMP = new PBNDMDNGMNM(GGPMFIEAIDD.transform);
			JOCFANOEAMP.PKBKGFGNFBL(null, !Singleton<MHJIIPMGNOD>.Instance.OOMGDALMDOJ(), () =>
			{
				EEDOPBBPJBL.KHEKKIGBBLK lCHDHKPOFMB = EEDOPBBPJBL.KHEKKIGBBLK.CBPPBBIJIFP(EEDOPBBPJBL.KDIDNGECNOF.Buy, 0uL);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideStorePanel, lCHDHKPOFMB);
			}, 2018067, PDJCJKCBEOC.CLIAKGFMLPI(EBOAPJKHDLL.TradeDepart), LPFDAOHDINO.Buy);
			JOCFANOEAMP.FNHOIPPPNIL("ESMainPanelRedRoot/ESMainPanel_Science/StoreBuy");
		}
		if (PMMFBBGKJJG != null)
		{
			KHHKIHHODLI = new PBNDMDNGMNM(PMMFBBGKJJG.transform);
			KHHKIHHODLI.PKBKGFGNFBL(null, !Singleton<MHJIIPMGNOD>.Instance.NAJEJFKNOED(), () =>
			{
				EEDOPBBPJBL.KHEKKIGBBLK lCHDHKPOFMB = EEDOPBBPJBL.KHEKKIGBBLK.CBPPBBIJIFP(EEDOPBBPJBL.KDIDNGECNOF.Sell, 0uL);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideStorePanel, lCHDHKPOFMB);
			}, 2018052);
		}
		MHCKECCEIAH.DCCGIKDBLPO(EPMHPHBDKAA).onClick = (GameObject BPHHALPPCME) =>
		{
			JEPFDPCMPBN(EBOAPJKHDLL.EngineerDepart);
		};
		MHCKECCEIAH.DCCGIKDBLPO(PEEHCMAOIKJ).onClick = (GameObject BPHHALPPCME) =>
		{
			JEPFDPCMPBN(EBOAPJKHDLL.TradeDepart);
		};
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = (GameObject BPHHALPPCME) =>
		{
			BECKCELCNCG();
		};
		FJGHKPFKEFH();
		MKDPDNKBCNM(KOIOGLNOFPH: true);
	}

	[CompilerGenerated]
	private void HBILOHMAPBG(GameObject BPHHALPPCME)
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

	private void CEDHLGMEAPK()
	{
		foreach (EANHAHAOEPM item in KKBNALICNBC)
		{
			item?.PKBKGFGNFBL(item.GDJJFDDDKFC, JEPFDPCMPBN);
		}
	}

	private void NBKJMPDELLJ(EBOAPJKHDLL GGACIOJMJKF, Text MBJKPBJBOIJ, Text IJFNEHONNKO, RectTransform KHFOIOILBKN, RectTransform OCBKKPNBJFD)
	{
		uint num = Singleton<MHJIIPMGNOD>.Instance.AKHNMLFBABO((uint)GGACIOJMJKF);
		JIDKHMPHPCB dataById = LKPKEOCIFAI.KOCENLDCNGP.GetDataById((uint)GGACIOJMJKF);
		if (dataById != null && MBJKPBJBOIJ != null)
		{
			MBJKPBJBOIJ.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
		}
		if (IJFNEHONNKO != null)
		{
			IJFNEHONNKO.text = "Lv." + num;
		}
		KHFOIOILBKN.KJKHOEOBEPE(num == 0);
		OCBKKPNBJFD.KJKHOEOBEPE(PDJCJKCBEOC.MAEJABEIJJM((uint)GGACIOJMJKF));
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DLOFEACKEEJ();
		MCOPJDOKLGN();
		COANOAJNHDJ();
		Singleton<MHJIIPMGNOD>.Instance.FMAMLBCNBHD(IOEGJBHDJDP);
		Singleton<FFCPJMPJBKK>.Instance.DAJPGIENCHA();
	}

	private void FJGHKPFKEFH()
	{
		CDKILELMPOK?.ILNKJDLPCLL(!Singleton<MHJIIPMGNOD>.Instance.BPHKMBEEBCD());
		FKEENPMLPAF?.ILNKJDLPCLL(!Singleton<MHJIIPMGNOD>.Instance.JENGMCLELLH());
		JOCFANOEAMP?.ILNKJDLPCLL(!Singleton<MHJIIPMGNOD>.Instance.OOMGDALMDOJ());
		KHHKIHHODLI?.ILNKJDLPCLL(!Singleton<MHJIIPMGNOD>.Instance.NAJEJFKNOED());
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		CEDHLGMEAPK();
		FJGHKPFKEFH();
		MKDPDNKBCNM(KOIOGLNOFPH: true);
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		MCOPJDOKLGN();
		CEDHLGMEAPK();
		FJGHKPFKEFH();
		MKDPDNKBCNM(KOIOGLNOFPH: true);
	}

	[CompilerGenerated]
	private void ELHMEFOGAPH(GameObject BPHHALPPCME)
	{
		JEPFDPCMPBN(EBOAPJKHDLL.TradeDepart);
	}

	[CompilerGenerated]
	private void BBMCBKMCKOJ(GameObject BPHHALPPCME)
	{
		JEPFDPCMPBN(EBOAPJKHDLL.EngineerDepart);
	}

	private void MKDPDNKBCNM(bool KOIOGLNOFPH = false)
	{
		if (!(NMLEDDFACCG == null))
		{
			bool flag = Singleton<MHJIIPMGNOD>.Instance.FJBLAIHPLAM();
			if (KOIOGLNOFPH || flag != EHGDIDDLOJP)
			{
				EHGDIDDLOJP = flag;
				NMLEDDFACCG.KJKHOEOBEPE(flag);
			}
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		CEDHLGMEAPK();
		FJGHKPFKEFH();
		MKDPDNKBCNM(KOIOGLNOFPH: true);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		EPMHPHBDKAA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Engineering");
		FDEGCFAHPAL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnRepair");
		CNPBNDFIAGB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnResolve");
		JEABLIPGEKE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EngineeringLock");
		DBPKNMOPANF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_EngineeringLevel");
		JJFCKIEKLGH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_EngineeringDesc");
		PEEHCMAOIKJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Trade");
		MEFLEKMBNAN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TradeLv");
		KNJLIHCBGCI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TradeDesc");
		JOIIOCNAGMJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TradeLock");
		GGPMFIEAIDD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBuy");
		PMMFBBGKJJG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnSale");
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		HPODMMFDFJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EngineeringRedPoint");
		DLJPLDAIKCF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TradeRedPoint");
		IOEGJBHDJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTitle");
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FALCDMCOLAO()
	{
		foreach (EANHAHAOEPM item in KKBNALICNBC)
		{
			item?.MHEEICBDOEE();
		}
		KKBNALICNBC.Clear();
		CDKILELMPOK?.MHEEICBDOEE();
		FKEENPMLPAF?.MHEEICBDOEE();
		JOCFANOEAMP?.MHEEICBDOEE();
		KHHKIHHODLI?.MHEEICBDOEE();
		CDKILELMPOK = null;
		FKEENPMLPAF = null;
		JOCFANOEAMP = null;
		KHHKIHHODLI = null;
		base.FALCDMCOLAO();
	}

	private void COANOAJNHDJ()
	{
		if (KAJIADBBMCL == null)
		{
			return;
		}
		foreach (Transform item in KAJIADBBMCL.transform)
		{
			if (item.gameObject.activeSelf)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}
		KKBNALICNBC.Clear();
		EBOAPJKHDLL[] eCILBJMPIMI = ECILBJMPIMI;
		foreach (EBOAPJKHDLL gGACIOJMJKF in eCILBJMPIMI)
		{
			EANHAHAOEPM eANHAHAOEPM = new EANHAHAOEPM(KAJIADBBMCL.GHHMGPGKEBD());
			eANHAHAOEPM.PKBKGFGNFBL(gGACIOJMJKF, JEPFDPCMPBN);
			KKBNALICNBC.Add(eANHAHAOEPM);
		}
	}
}
