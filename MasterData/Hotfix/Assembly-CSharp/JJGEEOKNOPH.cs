using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JJGEEOKNOPH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	protected class ANIGFGHPNLG
	{
		public uint HOGCFNNGDGE;

		public ScrollListChild BMDKEHLFNBJ;

		public EIJLNOGKPNE DOOKDDOEPED;

		public bool GFPJLNCJDIM;

		public bool PHPGGFCBMDD;

		public Func<bool> PCEGJIBDJFM;

		public Action<ANIGFGHPNLG> DKDBAFAFGDL;

		public ANIGFGHPNLG()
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

		public void LFCBMIBDMFP()
		{
			if (DOOKDDOEPED == null)
			{
				if (DKDBAFAFGDL != null)
				{
					DKDBAFAFGDL?.Invoke(this);
					return;
				}
				DOOKDDOEPED = new EIJLNOGKPNE();
				DOOKDDOEPED.LPGHBBNLIFA(BMDKEHLFNBJ, BMDKEHLFNBJ.transform);
				DOOKDDOEPED.FCHGPGONDMM(KGLHBNLBMMA: false);
			}
		}

		public void FCHGPGONDMM(bool KGLHBNLBMMA)
		{
			if (GFPJLNCJDIM != KGLHBNLBMMA)
			{
				DOOKDDOEPED.FCHGPGONDMM(KGLHBNLBMMA);
				GFPJLNCJDIM = KGLHBNLBMMA;
				if (GFPJLNCJDIM)
				{
					DOOKDDOEPED?.OHFINPJHGHO();
				}
				else
				{
					DOOKDDOEPED?.CBNHIAGIGNK();
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class FAFCEJKPJBJ
	{
		public bool isTop;

		internal void NDCOBEAFJIE(EIJLNOGKPNE p)
		{
			p.IMMBAAMFMKB(isTop);
		}

		public FAFCEJKPJBJ()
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

	public List<JLLEFFABKCB> DPKFGODJLPE = new List<JLLEFFABKCB>();

	protected Dictionary<uint, ANIGFGHPNLG> IAJOMCGIFGC = new Dictionary<uint, ANIGFGHPNLG>();

	private uint JPIKMLHHFPN = 1u;

	private Action EJIJNIFKDJP;

	private KODPINBNBEM JNENHIICPIH;

	private bool CHPMGOPNHNL;

	private AJKNCHEJGEA MMGMEGLLECJ;

	private bool BMBCNKOMJIB;

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private RectTransform NDMNNPLNCFO;

	private Animator KNLOEPNJDIK;

	private ScrollRect HBMGLMINDLG;

	private RectTransform JOHNDPBGMCK;

	private GFButton OHLFAIIJBOC;

	private ScrollListChild LKCHGOHCICM;

	private ScrollListChild NPNAHJFCGMJ;

	private ScrollListChild IMECOHEGFEF;

	private ScrollListChild IPDOMGLLBLF;

	private ScrollListChild PGDLMADKBNL;

	private ScrollListChild LAAFPKIIJNJ;

	private GFButton CIEDMCHDBFN;

	private UICountdown AEAEMNGPIFA;

	private RectTransform EGIBNHPJIEG;

	public void CNDBBOIPNFJ(uint POGIKLKLNON, uint HOGCFNNGDGE)
	{
		BGKEPCDBJJE(POGIKLKLNON)?.FCHGPGONDMM(KGLHBNLBMMA: false);
		BGKEPCDBJJE(HOGCFNNGDGE)?.FCHGPGONDMM(KGLHBNLBMMA: true);
	}

	[CompilerGenerated]
	private void BNHGEKDNOJE(object NAPOICNDPCB)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid calli metadata token*/;
	}

	private new void GCOIBHGFMOC()
	{
		PHBLLDEOCJL();
		foreach (JLLEFFABKCB item in DPKFGODJLPE)
		{
			item.MHEEICBDOEE();
		}
		DPKFGODJLPE.Clear();
		foreach (KeyValuePair<uint, ANIGFGHPNLG> item2 in IAJOMCGIFGC)
		{
			if (item2.Value.PHPGGFCBMDD && item2.Value.DOOKDDOEPED != null)
			{
				item2.Value.DOOKDDOEPED.MHEEICBDOEE();
			}
		}
		IAJOMCGIFGC.Clear();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void KLOBBIDDGGE(Action<EIJLNOGKPNE> JJKNCOLEFOO)
	{
		if (IAJOMCGIFGC.TryGetValue(JPIKMLHHFPN, out var value) && value.DOOKDDOEPED != null)
		{
			JJKNCOLEFOO(value.DOOKDDOEPED);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		PHBLLDEOCJL();
		EJIJNIFKDJP?.Invoke();
		GCOIBHGFMOC();
	}

	protected ANIGFGHPNLG FNPALBLBBHC()
	{
		if (IAJOMCGIFGC.TryGetValue(JPIKMLHHFPN, out var value))
		{
			return value;
		}
		return null;
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		BMBCNKOMJIB = true;
		CHOALAOIBAK();
		KLOBBIDDGGE((EIJLNOGKPNE p) =>
		{
			p.CADMIGPKNIM();
		});
	}

	protected override void BLCJCOKPOPD()
	{
		base.BLCJCOKPOPD();
		BMBCNKOMJIB = false;
		PHBLLDEOCJL();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		FNPALBLBBHC()?.DOOKDDOEPED?.ALOHINJCNFG();
	}

	private void ECEHAIPPCCM()
	{
		if (MMGMEGLLECJ != null)
		{
			return;
		}
		MMGMEGLLECJ = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(1f, (object NAPOICNDPCB) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid calli metadata token*/;
		});
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		NIIEKHJPPDF();
		NKMKAMAAGBN();
		JPACMFJFKLL();
		ECEHAIPPCCM();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		BMBCNKOMJIB = false;
		FNPALBLBBHC()?.DOOKDDOEPED?.ILPFDNLOLKC();
	}

	private void JANJCJEIHJC(uint GNJAAEFKLJF)
	{
		if (GOKFIPKPEFL(GNJAAEFKLJF))
		{
			uint num = OILBOLJAPAD();
			if (num != 0 && num != GNJAAEFKLJF)
			{
				JNENHIICPIH.HMPNBAFFJKK = 0u;
				JNENHIICPIH.LNPHMFPIMCN = 0L;
				JANJCJEIHJC(num);
			}
			return;
		}
		uint jPIKMLHHFPN = JPIKMLHHFPN;
		JPIKMLHHFPN = GNJAAEFKLJF;
		foreach (JLLEFFABKCB item in DPKFGODJLPE)
		{
			item.MLOGMAKDOEA(item.GAGKJCMBJHJ == GNJAAEFKLJF);
		}
		CNDBBOIPNFJ(jPIKMLHHFPN, JPIKMLHHFPN);
		JNENHIICPIH.FNFKMKKAFLK = GNJAAEFKLJF;
		if (jPIKMLHHFPN != GNJAAEFKLJF && !CHPMGOPNHNL)
		{
			JNENHIICPIH.HMPNBAFFJKK = 0u;
			JNENHIICPIH.LNPHMFPIMCN = 0L;
		}
		if (GNJAAEFKLJF == 3)
		{
			Singleton<MKEEOCNKMMM>.Instance.DHKLBKCFFOK();
		}
	}

	private bool GOKFIPKPEFL(uint HOGCFNNGDGE)
	{
		return !(OBDOCDPCOJG(HOGCFNNGDGE)?.Invoke() ?? true);
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		FAFCEJKPJBJ CS_0024_003C_003E8__locals3 = new FAFCEJKPJBJ();
		CS_0024_003C_003E8__locals3.isTop = CEHPAIFMFEJ;
		base.IMMBAAMFMKB(CS_0024_003C_003E8__locals3.isTop);
		BMBCNKOMJIB = true;
		CHOALAOIBAK();
		KLOBBIDDGGE((EIJLNOGKPNE p) =>
		{
			p.IMMBAAMFMKB(CS_0024_003C_003E8__locals3.isTop);
		});
	}

	private void NNHIIEKMBGE(GameObject BPNAMLNEDMJ)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void GHCMIBDGKHG()
	{
		uint num = OILBOLJAPAD();
		if (num != 0 && num != JPIKMLHHFPN)
		{
			JANJCJEIHJC(num);
		}
	}

	[CompilerGenerated]
	private void NGDPNJNJPPH(ANIGFGHPNLG PBJNMIALFIJ)
	{
		IOAHPGBIFOF<CNFCHEPHMGP>(PBJNMIALFIJ, IPDOMGLLBLF);
		((CNFCHEPHMGP)PBJNMIALFIJ.DOOKDDOEPED).JCJADPKHECA = GHCMIBDGKHG;
		((CNFCHEPHMGP)PBJNMIALFIJ.DOOKDDOEPED).BEMEONBGEAC(JNENHIICPIH);
	}

	private uint OILBOLJAPAD()
	{
		uint num = 0u;
		foreach (JLLEFFABKCB item in DPKFGODJLPE)
		{
			bool flag = item.FFCPKNEIDJI();
			item.AGHHMENBCAK(flag);
			if (flag && num == 0)
			{
				num = item.GAGKJCMBJHJ;
			}
		}
		return num;
	}

	[CompilerGenerated]
	private void JFIPINKGNBB(object NAPOICNDPCB)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid calli metadata token*/;
	}

	private Func<bool> OBDOCDPCOJG(uint HOGCFNNGDGE)
	{
		if (IAJOMCGIFGC.TryGetValue(HOGCFNNGDGE, out var value))
		{
			return value.PCEGJIBDJFM;
		}
		return null;
	}

	private void JPACMFJFKLL()
	{
		AEAEMNGPIFA.GMBABDPHHIL(Singleton<MKEEOCNKMMM>.Instance.DMOHGDOLALP());
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = NNHIIEKMBGE;
		MHCKECCEIAH.DCCGIKDBLPO(CIEDMCHDBFN).onClick = JMGIKGPMNPE;
		UIRedPointWatcher.FNHOIPPPNIL(EGIBNHPJIEG, "Main/Activity/RegressTree/Gift");
	}

	private void PHBLLDEOCJL()
	{
		if (MMGMEGLLECJ != null)
		{
			MMGMEGLLECJ.OFCHJEBIIKP();
			MMGMEGLLECJ = null;
		}
	}

	private ANIGFGHPNLG BGKEPCDBJJE(uint CDELEFFMPDL)
	{
		if (IAJOMCGIFGC.TryGetValue(CDELEFFMPDL, out var value))
		{
			if (value.PHPGGFCBMDD)
			{
				return value;
			}
			value.LFCBMIBDMFP();
			DKBEAICPIBB(value.DOOKDDOEPED.MEEDMDMIPFM.transform);
			value.PHPGGFCBMDD = true;
			return value;
		}
		return null;
	}

	private void BCDKKHDPKGK()
	{
		CHOALAOIBAK();
		if (MMGMEGLLECJ == null)
		{
			return;
		}
		MMGMEGLLECJ = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(1f, (object NAPOICNDPCB) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid calli metadata token*/;
		});
	}

	[CompilerGenerated]
	private void ODIBCFCGMOF(ANIGFGHPNLG PBJNMIALFIJ)
	{
		IOAHPGBIFOF<DIOFHLOAAPI>(PBJNMIALFIJ, NPNAHJFCGMJ);
	}

	public JJGEEOKNOPH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		IMMLLBMFILL = true;
		if (BLBAOLKJKLI.CEGOMBCLFEM is Action eJIJNIFKDJP)
		{
			EJIJNIFKDJP = eJIJNIFKDJP;
		}
		JNENHIICPIH = BLBAOLKJKLI.CEGOMBCLFEM as KODPINBNBEM;
		if (JNENHIICPIH == null)
		{
			JNENHIICPIH = new KODPINBNBEM();
			HJGPCDGAALJ(JNENHIICPIH);
		}
	}

	private bool NPBCALHCOJJ()
	{
		IKGAFMPCJGI dataById = LKPKEOCIFAI.FAANMFFIKHM.GetDataById(4L);
		if (dataById != null && Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(dataById.IDHNKHMOEHN))
		{
			return true;
		}
		List<MFPBCEEADJK> list = HOMJKCMHFCE.MFBPKLAOAOC();
		if (list != null)
		{
			foreach (MFPBCEEADJK item in list)
			{
				if (item.BJHIGAPDGBP == 32 && Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(item.IDHNKHMOEHN))
				{
					return true;
				}
			}
		}
		return false;
	}

	protected override void OIEOBHAPMEJ()
	{
		base.OIEOBHAPMEJ();
		BMBCNKOMJIB = false;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		BMBCNKOMJIB = true;
		CHOALAOIBAK();
	}

	private void JMGIKGPMNPE(GameObject BPNAMLNEDMJ)
	{
		PMFKKOLKOEO.LEAPIPKKACH lCHDHKPOFMB = new PMFKKOLKOEO.LEAPIPKKACH
		{
			MICMKHPPDJB = 1u,
			IALKBGCDBPM = 13u,
			NINHHMJAJCI = 117u
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStorePanelV2, lCHDHKPOFMB);
	}

	private void CHOALAOIBAK()
	{
		if (BMBCNKOMJIB && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= Singleton<MKEEOCNKMMM>.Instance.DMOHGDOLALP())
		{
			PHBLLDEOCJL();
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void INODFCKNAIF(ANIGFGHPNLG PBJNMIALFIJ)
	{
		IOAHPGBIFOF<JOINLIHIKHA>(PBJNMIALFIJ, LAAFPKIIJNJ);
		((JOINLIHIKHA)PBJNMIALFIJ.DOOKDDOEPED).JCJADPKHECA = GHCMIBDGKHG;
		((JOINLIHIKHA)PBJNMIALFIJ.DOOKDDOEPED).BEMEONBGEAC(JNENHIICPIH);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		NDMNNPLNCFO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LeftTabContent");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		HBMGLMINDLG = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScroll_LeftTab");
		JOHNDPBGMCK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WishListStore");
		OHLFAIIJBOC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_WishListStore");
		LKCHGOHCICM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTab_ScrollListChild");
		NPNAHJFCGMJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_Sign");
		IMECOHEGFEF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_Quest");
		IPDOMGLLBLF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_Activity");
		PGDLMADKBNL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_Cultivation");
		LAAFPKIIJNJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_Chr");
		CIEDMCHDBFN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Gift");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		EGIBNHPJIEG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GiftRed");
	}

	private void NKMKAMAAGBN()
	{
		foreach (MIFEONEIAMC item in LKPKEOCIFAI.MJEILJEALGN.GetList())
		{
			JLLEFFABKCB jLLEFFABKCB = new JLLEFFABKCB(LKCHGOHCICM.JBJILGPFMHJ());
			jLLEFFABKCB.FFLDFHMCCHN(item.LKFJHJDEBON);
			jLLEFFABKCB.GPCELFAFJFO(OBDOCDPCOJG(item.LKFJHJDEBON));
			jLLEFFABKCB.MLOGMAKDOEA(BBIDFCCAKMM: false);
			jLLEFFABKCB.NKKEJDKGIKJ(JANJCJEIHJC);
			DPKFGODJLPE.Add(jLLEFFABKCB);
		}
		OILBOLJAPAD();
		CHPMGOPNHNL = true;
		JANJCJEIHJC((JNENHIICPIH.FNFKMKKAFLK != 0) ? JNENHIICPIH.FNFKMKKAFLK : JPIKMLHHFPN);
		CHPMGOPNHNL = false;
	}

	protected void NIIEKHJPPDF()
	{
		IAJOMCGIFGC.Add(1u, new ANIGFGHPNLG
		{
			HOGCFNNGDGE = 1u,
			BMDKEHLFNBJ = NPNAHJFCGMJ,
			DKDBAFAFGDL = (ANIGFGHPNLG PBJNMIALFIJ) =>
			{
				IOAHPGBIFOF<DIOFHLOAAPI>(PBJNMIALFIJ, NPNAHJFCGMJ);
			}
		});
		IAJOMCGIFGC.Add(2u, new ANIGFGHPNLG
		{
			HOGCFNNGDGE = 2u,
			BMDKEHLFNBJ = IMECOHEGFEF,
			DKDBAFAFGDL = (ANIGFGHPNLG PBJNMIALFIJ) =>
			{
				IOAHPGBIFOF<IDBKLDPJFCB>(PBJNMIALFIJ, IMECOHEGFEF);
				((IDBKLDPJFCB)PBJNMIALFIJ.DOOKDDOEPED).BEMEONBGEAC(JNENHIICPIH);
			}
		});
		IAJOMCGIFGC.Add(3u, new ANIGFGHPNLG
		{
			HOGCFNNGDGE = 3u,
			BMDKEHLFNBJ = IPDOMGLLBLF,
			DKDBAFAFGDL = (ANIGFGHPNLG PBJNMIALFIJ) =>
			{
				IOAHPGBIFOF<CNFCHEPHMGP>(PBJNMIALFIJ, IPDOMGLLBLF);
				((CNFCHEPHMGP)PBJNMIALFIJ.DOOKDDOEPED).JCJADPKHECA = GHCMIBDGKHG;
				((CNFCHEPHMGP)PBJNMIALFIJ.DOOKDDOEPED).BEMEONBGEAC(JNENHIICPIH);
			}
		});
		IAJOMCGIFGC.Add(4u, new ANIGFGHPNLG
		{
			HOGCFNNGDGE = 4u,
			BMDKEHLFNBJ = PGDLMADKBNL,
			PCEGJIBDJFM = NPBCALHCOJJ,
			DKDBAFAFGDL = (ANIGFGHPNLG PBJNMIALFIJ) =>
			{
				IOAHPGBIFOF<OOKMCNFJBBP>(PBJNMIALFIJ, PGDLMADKBNL);
			}
		});
		IAJOMCGIFGC.Add(5u, new ANIGFGHPNLG
		{
			HOGCFNNGDGE = 5u,
			BMDKEHLFNBJ = LAAFPKIIJNJ,
			PCEGJIBDJFM = MJHFJKDLEID,
			DKDBAFAFGDL = (ANIGFGHPNLG PBJNMIALFIJ) =>
			{
				IOAHPGBIFOF<JOINLIHIKHA>(PBJNMIALFIJ, LAAFPKIIJNJ);
				((JOINLIHIKHA)PBJNMIALFIJ.DOOKDDOEPED).JCJADPKHECA = GHCMIBDGKHG;
				((JOINLIHIKHA)PBJNMIALFIJ.DOOKDDOEPED).BEMEONBGEAC(JNENHIICPIH);
			}
		});
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		BMBCNKOMJIB = true;
		CHOALAOIBAK();
		KLOBBIDDGGE((EIJLNOGKPNE p) =>
		{
			p.HEKGDJBHLCE();
		});
	}

	[CompilerGenerated]
	private void LOMAPFHNEBG(ANIGFGHPNLG PBJNMIALFIJ)
	{
		IOAHPGBIFOF<IDBKLDPJFCB>(PBJNMIALFIJ, IMECOHEGFEF);
		((IDBKLDPJFCB)PBJNMIALFIJ.DOOKDDOEPED).BEMEONBGEAC(JNENHIICPIH);
	}

	protected void IOAHPGBIFOF<T>(ANIGFGHPNLG DMLAAAJAFLL, ScrollListChild JIHMCCFANPK) where T : EIJLNOGKPNE, new()
	{
		if (DMLAAAJAFLL.DOOKDDOEPED == null)
		{
			T val = new T();
			val.LPGHBBNLIFA(JIHMCCFANPK, JIHMCCFANPK.transform);
			val.FCHGPGONDMM(KGLHBNLBMMA: false);
			DMLAAAJAFLL.DOOKDDOEPED = val;
		}
	}

	[CompilerGenerated]
	private void HINIFPBMAOH(ANIGFGHPNLG PBJNMIALFIJ)
	{
		IOAHPGBIFOF<OOKMCNFJBBP>(PBJNMIALFIJ, PGDLMADKBNL);
	}

	private bool MJHFJKDLEID()
	{
		List<ABODIJCIPCF> list = Singleton<AGGGDPHMFMI>.Instance.MGPFDIJGPCG();
		if (list != null)
		{
			foreach (ABODIJCIPCF item in list)
			{
				IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(item.BJHIGAPDGBP);
				if (dataById != null && dataById.BDOACHPHOKE == 0 && dataById.PAPJDGEPNMB == 7 && LKPKEOCIFAI.DIBAAMMFDBF.GetDataById(item.BJHIGAPDGBP) != null)
				{
					return true;
				}
			}
		}
		HBEHJGBBNDB dataById2 = LKPKEOCIFAI.PFCLPIBLOFE.GetDataById(1L);
		if (dataById2 != null)
		{
			foreach (uint item2 in dataById2.BJHIGAPDGBP)
			{
				FOJHPAKEMGD dataById3 = LKPKEOCIFAI.GHKKHBMCDKO.GetDataById(item2);
				if (dataById3 != null)
				{
					LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(dataById3.FPLAAHCJOOB);
					if (lDLDDKKCPLH != null && lDLDDKKCPLH.AOJLKMGGJCD())
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		GCOIBHGFMOC();
	}
}
