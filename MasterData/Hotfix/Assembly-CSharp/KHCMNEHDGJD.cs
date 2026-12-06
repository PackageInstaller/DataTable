using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public abstract class KHCMNEHDGJD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private class LCMAEGLBNNA
	{
		public Button NLHEFBAELJH;

		public Button MKFMPMFFOLA;

		public Button HKOJPDINBFE;

		public RectTransform KEHGLNKGCKO;

		public ScrollListChild CAGOOGALKNF;

		public RectTransform ECJJMIACKLD;

		public RectTransform OIHPGAOKIIA;

		public RectTransform NCHPDJBFEPD;

		public RectTransform CDDHEEFMKBJ;

		public RectTransform HMFCJOEIOIM;

		public LCMAEGLBNNA(GameObject LLJMDMEOLKJ)
		{
			LuaBindingNew componentInChildren = LLJMDMEOLKJ.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			NLHEFBAELJH = componentInChildren.GMBACJEEACH<Button>("mBtn_BtnBack");
			MKFMPMFFOLA = componentInChildren.GMBACJEEACH<Button>("mBtn_BtnHome");
			HKOJPDINBFE = componentInChildren.GMBACJEEACH<Button>("mBtn_BtnDescription");
			KEHGLNKGCKO = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Bg");
			CAGOOGALKNF = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
			ECJJMIACKLD = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Title");
			OIHPGAOKIIA = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_StageList");
			NCHPDJBFEPD = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Desc");
			CDDHEEFMKBJ = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_TabList");
			HMFCJOEIOIM = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Mask");
		}
	}

	[CompilerGenerated]
	private sealed class MCADCDAKJEN
	{
		public KHCMNEHDGJD _003C_003E4__this;

		public DIHPDNLGMIN.GNJLHHLJNPO fromState;

		public FPMEMJGMAJF _003C_003E9__1;

		internal void EBOGMGBFBHF(int errorCode)
		{
			IPJEBGDPLAL pAPJDGEPNMB = (IPJEBGDPLAL)Enum.Parse(typeof(IPJEBGDPLAL), _003C_003E4__this.PIKKLLGDAFK.ToString());
			Singleton<APJIDFBGOHG>.Instance.EPFKEMMFLII(pAPJDGEPNMB, (int ret) =>
			{
				if (ret.PDGJBGCPCDD())
				{
					Singleton<KILGDGPEMBF>.Instance.PGPADPFDFAM(_003C_003E4__this.PIKKLLGDAFK);
					_003C_003E4__this.BPHHNBLIDDO.FCHGPGONDMM(KGLHBNLBMMA: true);
					_003C_003E4__this.PHCIBPKGEAC.FCHGPGONDMM(KGLHBNLBMMA: true);
					_003C_003E4__this.IJOHGCGIHKD.FCHGPGONDMM(KGLHBNLBMMA: true);
					_003C_003E4__this.PHCIBPKGEAC.HCGEOCMKBIB();
					uint oKHENJMGFOB = ((DIHPDNLGMIN.BKBNJECHCBE != 0) ? DIHPDNLGMIN.BKBNJECHCBE : _003C_003E4__this.IAEHNIBGAOP);
					_003C_003E4__this.GBLGNOBFEOG.PKBKGFGNFBL(_003C_003E4__this.PIKKLLGDAFK, oKHENJMGFOB, fromState);
					_003C_003E4__this.BPHHNBLIDDO.PKBKGFGNFBL(_003C_003E4__this.PIKKLLGDAFK, _003C_003E4__this.GBLGNOBFEOG.LOEBNMMOAFE(), fromState);
					_003C_003E4__this.BPHHNBLIDDO.OOBMAFNFHCM();
					_003C_003E4__this.GBLGNOBFEOG.OOBMAFNFHCM();
					_003C_003E4__this.IJOHGCGIHKD.OOBMAFNFHCM();
					_003C_003E4__this.CIFLHACKJHO = 0u;
					MFPBCEEADJK dataById = LKPKEOCIFAI.JJLJKOKFEAD.GetDataById(_003C_003E4__this.PIKKLLGDAFK);
					if (dataById != null)
					{
						if (_003C_003E4__this.LHPPMILBDIC != null)
						{
							Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(_003C_003E4__this.LHPPMILBDIC);
						}
						_003C_003E4__this.LHPPMILBDIC = Singleton<JIHMNDGPNMF>.Instance.OAHPBMLOFMB(dataById.CFHPOAKGKNG, _003C_003E4__this.BBMNEBPFMPL.KEHGLNKGCKO);
					}
				}
			}, JCNILDGBKBO: true);
		}

		internal void HNHGAKIJAKC(int ret)
		{
			if (!ret.PDGJBGCPCDD())
			{
				return;
			}
			Singleton<KILGDGPEMBF>.Instance.PGPADPFDFAM(_003C_003E4__this.PIKKLLGDAFK);
			_003C_003E4__this.BPHHNBLIDDO.FCHGPGONDMM(KGLHBNLBMMA: true);
			_003C_003E4__this.PHCIBPKGEAC.FCHGPGONDMM(KGLHBNLBMMA: true);
			_003C_003E4__this.IJOHGCGIHKD.FCHGPGONDMM(KGLHBNLBMMA: true);
			_003C_003E4__this.PHCIBPKGEAC.HCGEOCMKBIB();
			uint oKHENJMGFOB = ((DIHPDNLGMIN.BKBNJECHCBE != 0) ? DIHPDNLGMIN.BKBNJECHCBE : _003C_003E4__this.IAEHNIBGAOP);
			_003C_003E4__this.GBLGNOBFEOG.PKBKGFGNFBL(_003C_003E4__this.PIKKLLGDAFK, oKHENJMGFOB, fromState);
			_003C_003E4__this.BPHHNBLIDDO.PKBKGFGNFBL(_003C_003E4__this.PIKKLLGDAFK, _003C_003E4__this.GBLGNOBFEOG.LOEBNMMOAFE(), fromState);
			_003C_003E4__this.BPHHNBLIDDO.OOBMAFNFHCM();
			_003C_003E4__this.GBLGNOBFEOG.OOBMAFNFHCM();
			_003C_003E4__this.IJOHGCGIHKD.OOBMAFNFHCM();
			_003C_003E4__this.CIFLHACKJHO = 0u;
			MFPBCEEADJK dataById = LKPKEOCIFAI.JJLJKOKFEAD.GetDataById(_003C_003E4__this.PIKKLLGDAFK);
			if (dataById != null)
			{
				if (_003C_003E4__this.LHPPMILBDIC != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(_003C_003E4__this.LHPPMILBDIC);
				}
				_003C_003E4__this.LHPPMILBDIC = Singleton<JIHMNDGPNMF>.Instance.OAHPBMLOFMB(dataById.CFHPOAKGKNG, _003C_003E4__this.BBMNEBPFMPL.KEHGLNKGCKO);
			}
		}

		public MCADCDAKJEN()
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

	private HDCMMFHNICG BPHHNBLIDDO;

	private DBAPLLEPFNG GBLGNOBFEOG;

	protected HAPDABLCHPO PHCIBPKGEAC;

	private NKAFFMHLHAB IJOHGCGIHKD;

	private uint IAEHNIBGAOP;

	private uint CIFLHACKJHO;

	private LCMAEGLBNNA BBMNEBPFMPL;

	private GameObject LHPPMILBDIC;

	protected abstract uint PIKKLLGDAFK { get; }

	public KHCMNEHDGJD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000e: Invalid comparison between I4 and F8
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (3.0 > -4.181865092658723E-162)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ != /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		switch ((int)/*Error near IL_0018: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private void OLECPFLIDOF(object ANDADMGLADH)
	{
		BBMNEBPFMPL.HMFCJOEIOIM.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
	}

	public void FEKGBMFFHNG(OBNDPEFMLBD EKPJIMJCPIE, bool DAOGJLFGNKC)
	{
		IJOHGCGIHKD.PKBKGFGNFBL(PIKKLLGDAFK, EKPJIMJCPIE, DAOGJLFGNKC);
		IJOHGCGIHKD.OOBMAFNFHCM();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		if (MMCIMBBDCPD.CEGOMBCLFEM is int[] array)
		{
			if (array.Length == 2)
			{
				IAEHNIBGAOP = Convert.ToUInt32(array[0]);
				CIFLHACKJHO = Convert.ToUInt32(array[1]);
			}
			else if (array.Length == 1)
			{
				CIFLHACKJHO = Convert.ToUInt32(array[0]);
			}
		}
		Singleton<MessageSystemEx>.Instance.AddListener(1137u, HFONPAIMJKM);
		Singleton<MessageSystemEx>.Instance.AddListener(1423u, ODNDBNKLHEH);
		Singleton<MessageSystemEx>.Instance.AddListener(1805u, CPKFCKIFHBD);
	}

	protected NKAFFMHLHAB PMGAGIDNAGL()
	{
		return IJOHGCGIHKD;
	}

	public new void OBKOIINDKHH()
	{
		JLKBEHNBPPF();
	}

	private void HFONPAIMJKM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(5, (object ANDADMGLADH) =>
		{
			BBMNEBPFMPL.HMFCJOEIOIM.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
		});
		BPHHNBLIDDO.OOBMAFNFHCM();
		IJOHGCGIHKD.OOBMAFNFHCM();
	}

	protected override void FALCDMCOLAO()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1137u, HFONPAIMJKM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1423u, ODNDBNKLHEH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1805u, CPKFCKIFHBD);
		BPHHNBLIDDO.FALCDMCOLAO();
		GBLGNOBFEOG.FALCDMCOLAO();
		PHCIBPKGEAC.FALCDMCOLAO();
		IJOHGCGIHKD.FALCDMCOLAO();
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(LHPPMILBDIC);
		base.FALCDMCOLAO();
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		BPHHNBLIDDO.OOBMAFNFHCM();
		GBLGNOBFEOG.OOBMAFNFHCM();
		IJOHGCGIHKD.OOBMAFNFHCM();
		PHCIBPKGEAC.OOBMAFNFHCM();
	}

	protected override void BLCJCOKPOPD()
	{
		base.BLCJCOKPOPD();
		DIHPDNLGMIN.BKBNJECHCBE = GBLGNOBFEOG.LOEBNMMOAFE();
		DIHPDNLGMIN.MCHKBIGGFKB = PHCIBPKGEAC.KNKAEPAFCLG().PLIAKPIMEOB.IHCHOJFOAAJ;
	}

	private void CPKFCKIFHBD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PHCIBPKGEAC.HCGEOCMKBIB();
	}

	protected HDCMMFHNICG JKIJKMAJNAP()
	{
		return BPHHNBLIDDO;
	}

	public new void CGECMKLPJAO()
	{
		BPHHNBLIDDO.OOBMAFNFHCM();
	}

	protected override bool HCDKEKMLENA()
	{
		LoggerHelper.Info("IsReadyToStartTutorial: " + Singleton<EEDEOLNDCFF>.Instance.JBNMOLFINJJ().ToString() + "    levelDelta: " + Singleton<AccountNetCmdHandler>.Instance.MAACONMLGJM);
		if (Singleton<EEDEOLNDCFF>.Instance.JBNMOLFINJJ().Count > 0)
		{
			return false;
		}
		return Singleton<AccountNetCmdHandler>.Instance.MAACONMLGJM == 0;
	}

	protected override void MHEEICBDOEE()
	{
		BPHHNBLIDDO.GCOIBHGFMOC();
		GBLGNOBFEOG.GCOIBHGFMOC();
		PHCIBPKGEAC.GCOIBHGFMOC();
		IJOHGCGIHKD.GCOIBHGFMOC();
		base.MHEEICBDOEE();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		BPHHNBLIDDO.OOBMAFNFHCM();
		GBLGNOBFEOG.OOBMAFNFHCM();
		IJOHGCGIHKD.OOBMAFNFHCM();
		PHCIBPKGEAC.OOBMAFNFHCM();
	}

	protected override void INBCAKGPCNG()
	{
		base.INBCAKGPCNG();
		BBMNEBPFMPL = new LCMAEGLBNNA(MLLNNPOCEDM);
		CPCHHGOFGPK.JPPFKIJODAG(BBMNEBPFMPL.NLHEFBAELJH.gameObject, GAMHBELBNHH);
		CPCHHGOFGPK.JPPFKIJODAG(BBMNEBPFMPL.MKFMPMFFOLA.gameObject, AEEILKBIADE);
		BPHHNBLIDDO = new HDCMMFHNICG(BBMNEBPFMPL.ECJJMIACKLD, this);
		GBLGNOBFEOG = new DBAPLLEPFNG(BBMNEBPFMPL.CDDHEEFMKBJ);
		GBLGNOBFEOG.HCAPIMBODIG(BMFCNNGCNIO);
		PHCIBPKGEAC = new HAPDABLCHPO(BBMNEBPFMPL.OIHPGAOKIIA);
		PHCIBPKGEAC.ACKDHECIDAL(FEKGBMFFHNG);
		IJOHGCGIHKD = new NKAFFMHLHAB(BBMNEBPFMPL.NCHPDJBFEPD);
	}

	public void EFJCHNAHFOB(uint OKHENJMGFOB)
	{
		GBLGNOBFEOG?.EFJCHNAHFOB(OKHENJMGFOB);
	}

	private void ODNDBNKLHEH(DNJBEJGCEKM DKMPBDOFJNA)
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

	public void AEEILKBIADE()
	{
		LABJEPJAKJB.IDCPGGDODCJ = 0u;
		DIHPDNLGMIN.BKBNJECHCBE = 0u;
		DIHPDNLGMIN.MCHKBIGGFKB = 0u;
		Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
	}

	public void BMFCNNGCNIO(uint IEIBFCDKJDK, bool DAOGJLFGNKC, DIHPDNLGMIN.GNJLHHLJNPO CKNFLAKJNKG)
	{
		PHCIBPKGEAC.PKBKGFGNFBL(IEIBFCDKJDK, CIFLHACKJHO, DAOGJLFGNKC, CKNFLAKJNKG);
		PHCIBPKGEAC.OOBMAFNFHCM();
	}

	public void JLKBEHNBPPF()
	{
		int num = HNPDKPBBNJF.PKJPHFKJKFG(IPJEBGDPLAL.CashStage);
		if (PIKKLLGDAFK != num)
		{
			return;
		}
		_ = DIHPDNLGMIN.MCHKBIGGFKB;
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(DIHPDNLGMIN.MCHKBIGGFKB);
		OBNDPEFMLBD dataById2 = LKPKEOCIFAI.HJACKGNMAOD.GetDataById(DIHPDNLGMIN.MCHKBIGGFKB);
		uint num2 = Singleton<KCNFHMGJJHM>.Instance.NJHPPIIOCBE(dataById.IHCHOJFOAAJ);
		uint num3 = Singleton<KCNFHMGJJHM>.Instance.PCJHHKOCGDF(dataById.IHCHOJFOAAJ);
		KCNFHMGJJHM.NNIMKCEIGBM jNIFDFEANCI = Singleton<KCNFHMGJJHM>.Instance.NMAJMNGGOBL(dataById.IHCHOJFOAAJ);
		KCNFHMGJJHM.NNIMKCEIGBM jNIFDFEANCI2 = Singleton<KCNFHMGJJHM>.Instance.IFEPABCOBPB(dataById.IHCHOJFOAAJ);
		uint mECCPIKNOKP = IJOHGCGIHKD.OLJNGEDNBAC();
		NGKADABBKCO nGKADABBKCO = Singleton<KCNFHMGJJHM>.Instance.KOIDHBJENPC(mECCPIKNOKP, jNIFDFEANCI);
		NGKADABBKCO nGKADABBKCO2 = Singleton<KCNFHMGJJHM>.Instance.KOIDHBJENPC(mECCPIKNOKP, jNIFDFEANCI2);
		if (num2 == 0 && num3 != 0 && nGKADABBKCO2 != null && nGKADABBKCO2.GPFPHACMACH)
		{
			PDOCNHDPILG.LMKOMGKCLJH(HOMJKCMHFCE.OEFJKLGKDEC(103137, dataById2.MOLMKCBPIAH, dataById.LOFOELMBDBM.EFBNCCHMFCE), (object DMLAAAJAFLL) =>
			{
				_ = 8;
				/*Error near IL_0001: Unknown opcode: 0xED*/;
			});
		}
		else if (nGKADABBKCO != null && nGKADABBKCO2 != null && !nGKADABBKCO.GPFPHACMACH && nGKADABBKCO2.GPFPHACMACH)
		{
			PDOCNHDPILG.LMKOMGKCLJH(HOMJKCMHFCE.OEFJKLGKDEC(103137, dataById2.MOLMKCBPIAH, dataById.LOFOELMBDBM.EFBNCCHMFCE), (object DMLAAAJAFLL) =>
			{
				_ = 8;
				/*Error near IL_0001: Unknown opcode: 0xED*/;
			});
		}
	}

	[CompilerGenerated]
	private void GFNFGBIMJNF(object DMLAAAJAFLL)
	{
		_ = 8;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		LDMHEHEFKNL(DIHPDNLGMIN.GNJLHHLJNPO.OnRecover);
	}

	public void CIODAKDLDBJ()
	{
		GBLGNOBFEOG?.CIODAKDLDBJ();
	}

	private void LDMHEHEFKNL(DIHPDNLGMIN.GNJLHHLJNPO CKNFLAKJNKG)
	{
		MCADCDAKJEN CS_0024_003C_003E8__locals25 = new MCADCDAKJEN();
		CS_0024_003C_003E8__locals25._003C_003E4__this = this;
		CS_0024_003C_003E8__locals25.fromState = CKNFLAKJNKG;
		BPHHNBLIDDO.FCHGPGONDMM(KGLHBNLBMMA: false);
		GBLGNOBFEOG.FCHGPGONDMM(KGLHBNLBMMA: false);
		PHCIBPKGEAC.FCHGPGONDMM(KGLHBNLBMMA: false);
		IJOHGCGIHKD.FCHGPGONDMM(KGLHBNLBMMA: false);
		int pAPJDGEPNMB = HNPDKPBBNJF.PKJPHFKJKFG(EAOCDGOHLLM.PlanFunctionSimDailyopen);
		Singleton<KILGDGPEMBF>.Instance.HFFDIMCMJFJ((uint)pAPJDGEPNMB, (int errorCode) =>
		{
			IPJEBGDPLAL pAPJDGEPNMB2 = (IPJEBGDPLAL)Enum.Parse(typeof(IPJEBGDPLAL), CS_0024_003C_003E8__locals25._003C_003E4__this.PIKKLLGDAFK.ToString());
			Singleton<APJIDFBGOHG>.Instance.EPFKEMMFLII(pAPJDGEPNMB2, (int ret) =>
			{
				if (ret.PDGJBGCPCDD())
				{
					Singleton<KILGDGPEMBF>.Instance.PGPADPFDFAM(CS_0024_003C_003E8__locals25._003C_003E4__this.PIKKLLGDAFK);
					CS_0024_003C_003E8__locals25._003C_003E4__this.BPHHNBLIDDO.FCHGPGONDMM(KGLHBNLBMMA: true);
					CS_0024_003C_003E8__locals25._003C_003E4__this.PHCIBPKGEAC.FCHGPGONDMM(KGLHBNLBMMA: true);
					CS_0024_003C_003E8__locals25._003C_003E4__this.IJOHGCGIHKD.FCHGPGONDMM(KGLHBNLBMMA: true);
					CS_0024_003C_003E8__locals25._003C_003E4__this.PHCIBPKGEAC.HCGEOCMKBIB();
					uint oKHENJMGFOB = ((DIHPDNLGMIN.BKBNJECHCBE != 0) ? DIHPDNLGMIN.BKBNJECHCBE : CS_0024_003C_003E8__locals25._003C_003E4__this.IAEHNIBGAOP);
					CS_0024_003C_003E8__locals25._003C_003E4__this.GBLGNOBFEOG.PKBKGFGNFBL(CS_0024_003C_003E8__locals25._003C_003E4__this.PIKKLLGDAFK, oKHENJMGFOB, CS_0024_003C_003E8__locals25.fromState);
					CS_0024_003C_003E8__locals25._003C_003E4__this.BPHHNBLIDDO.PKBKGFGNFBL(CS_0024_003C_003E8__locals25._003C_003E4__this.PIKKLLGDAFK, CS_0024_003C_003E8__locals25._003C_003E4__this.GBLGNOBFEOG.LOEBNMMOAFE(), CS_0024_003C_003E8__locals25.fromState);
					CS_0024_003C_003E8__locals25._003C_003E4__this.BPHHNBLIDDO.OOBMAFNFHCM();
					CS_0024_003C_003E8__locals25._003C_003E4__this.GBLGNOBFEOG.OOBMAFNFHCM();
					CS_0024_003C_003E8__locals25._003C_003E4__this.IJOHGCGIHKD.OOBMAFNFHCM();
					CS_0024_003C_003E8__locals25._003C_003E4__this.CIFLHACKJHO = 0u;
					MFPBCEEADJK dataById = LKPKEOCIFAI.JJLJKOKFEAD.GetDataById(CS_0024_003C_003E8__locals25._003C_003E4__this.PIKKLLGDAFK);
					if (dataById != null)
					{
						if (CS_0024_003C_003E8__locals25._003C_003E4__this.LHPPMILBDIC != null)
						{
							Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CS_0024_003C_003E8__locals25._003C_003E4__this.LHPPMILBDIC);
						}
						CS_0024_003C_003E8__locals25._003C_003E4__this.LHPPMILBDIC = Singleton<JIHMNDGPNMF>.Instance.OAHPBMLOFMB(dataById.CFHPOAKGKNG, CS_0024_003C_003E8__locals25._003C_003E4__this.BBMNEBPFMPL.KEHGLNKGCKO);
					}
				}
			}, JCNILDGBKBO: true);
		});
	}

	public void GAMHBELBNHH()
	{
		DIHPDNLGMIN.BKBNJECHCBE = 0u;
		DIHPDNLGMIN.MCHKBIGGFKB = 0u;
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	[CompilerGenerated]
	private void IIJEGKHFMDK(object DMLAAAJAFLL)
	{
		_ = 8;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		LDMHEHEFKNL(DIHPDNLGMIN.GNJLHHLJNPO.OnShowStart);
	}
}
