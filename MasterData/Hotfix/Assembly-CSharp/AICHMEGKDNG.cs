using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AICHMEGKDNG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private enum PNDINAIBDAM
	{
		BossChallenge,
		SupportGun
	}

	private class ODKGPMLKMFL : global::ILIPKMFINDP<PNDINAIBDAM>
	{
		private ALGMBMKKMHF GBHEEMBOAEC;

		public void MEGBENKDIPG(string OBGCHNBPGJP)
		{
			GBHEEMBOAEC.MEGBENKDIPG(OBGCHNBPGJP);
		}

		public void FNHOIPPPNIL(string JOKMLKMJMFD)
		{
			GBHEEMBOAEC.FNHOIPPPNIL(JOKMLKMJMFD);
		}

		public ODKGPMLKMFL(RectTransform IIHMKDNGOAA)
			: base(IIHMKDNGOAA)
		{
			GBHEEMBOAEC = new ALGMBMKKMHF(IIHMKDNGOAA);
		}
	}

	public class LFDFFKGEFIO
	{
		public uint BBADBPKMNDA;

		public LFDFFKGEFIO()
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

	[CompilerGenerated]
	private sealed class DBAHOIHCBGN
	{
		public AICHMEGKDNG _003C_003E4__this;

		public KLIKAKFHHHP data;

		public uint autoVouchItemNum;

		public DBAHOIHCBGN()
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

		internal void EMMJOCAMAGM(int errorCode)
		{
			if (errorCode == -1000001)
			{
				COPPLAFCIPG.GGNOJPKCBPK gGNOJPKCBPK = new COPPLAFCIPG.GGNOJPKCBPK
				{
					BBADBPKMNDA = _003C_003E4__this.BBADBPKMNDA,
					FNGJHDLNGBP = false,
					OJBMCNJGCGI = HOMJKCMHFCE.OEFJKLGKDEC(570189, data.KLCKEEDOBPO.PEGGPCFLEEN.EFBNCCHMFCE)
				};
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(data.KLCKEEDOBPO.OLDNKPFDELN);
				gGNOJPKCBPK.ALKCACIKION = HOMJKCMHFCE.OEFJKLGKDEC(570191, dataById.LOFOELMBDBM.EFBNCCHMFCE);
				gGNOJPKCBPK.AGIAEBKPEIM = new MPCAEBJJGFD
				{
					IMJMMNPMIEH = (int)data.KLCKEEDOBPO.OLDNKPFDELN,
					INBEPFFJIJG = (int)autoVouchItemNum
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWorldBossAutomaticVotingDialog, gGNOJPKCBPK);
			}
		}
	}

	private uint BBADBPKMNDA;

	private global::EPGIOMOOBAK<PNDINAIBDAM, KLIKAKFHHHP> IIHOKAHIMOC;

	private PNDINAIBDAM COPILCPNCCE;

	protected AJKNCHEJGEA PHECBAECKCM;

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private Button CNIINIAEBBJ;

	private ScrollListChild LLKJNOPPFOK;

	private RectTransform CEFAJLFAJBD;

	private RectTransform DNJFDHJPKFM;

	private UIReplaceSkin PHCECPODPJA;

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		if (CEHPAIFMFEJ)
		{
			HEKGDJBHLCE();
		}
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		IIHOKAHIMOC.CNMPMJAMKAG.MBIMCDNKBDI?.HEKGDJBHLCE();
	}

	private global::ONKMKGKDLOA<KLIKAKFHHHP> PAJLEMDGHCA(PNDINAIBDAM PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			PNDINAIBDAM.BossChallenge => (global::ONKMKGKDLOA<KLIKAKFHHHP>)new NHEMNKLIKLN(CEFAJLFAJBD), 
			PNDINAIBDAM.SupportGun => new NMNCEOEMKMF(DNJFDHJPKFM), 
			_ => null, 
		};
	}

	public AICHMEGKDNG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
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

	protected override void FALCDMCOLAO()
	{
		if (PHECBAECKCM != null)
		{
			PHECBAECKCM.OFCHJEBIIKP();
			PHECBAECKCM = null;
		}
		GIJKHKOKNJF();
		IIHOKAHIMOC.GCOIBHGFMOC();
		base.FALCDMCOLAO();
	}

	private void HBAGJAEPFOG(object BPNAMLNEDMJ)
	{
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(3210018), HOMJKCMHFCE.OEFJKLGKDEC(260007), MessageBox.MNHIMMPCGOE.eMidBtn, (object o) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		});
	}

	private void NBNHIFEDPLG(PNDINAIBDAM OKGKBFHAJIE, PNDINAIBDAM ODLGJBEFNKN)
	{
		COPILCPNCCE = ODLGJBEFNKN;
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		IIHOKAHIMOC.CNMPMJAMKAG.MBIMCDNKBDI?.CADMIGPKNIM();
	}

	private global::ILIPKMFINDP<PNDINAIBDAM> CPKHKOELDJD(PNDINAIBDAM PAPJDGEPNMB)
	{
		ODKGPMLKMFL oDKGPMLKMFL = new ODKGPMLKMFL(LLKJNOPPFOK.AGKMMNILDEP());
		switch (PAPJDGEPNMB)
		{
		case PNDINAIBDAM.BossChallenge:
			oDKGPMLKMFL.MEGBENKDIPG(HOMJKCMHFCE.OEFJKLGKDEC(570039));
			oDKGPMLKMFL.FNHOIPPPNIL("Main/Activity/WorldBoss/Battle/BossChallenge");
			break;
		case PNDINAIBDAM.SupportGun:
			oDKGPMLKMFL.MEGBENKDIPG(HOMJKCMHFCE.OEFJKLGKDEC(570040));
			oDKGPMLKMFL.FNHOIPPPNIL("Main/Activity/WorldBoss/Battle/GunSupport");
			break;
		}
		return oDKGPMLKMFL;
	}

	private KLIKAKFHHHP INGJMMLAFHO(PNDINAIBDAM PAPJDGEPNMB)
	{
		return Singleton<BNDNAEHHCIL>.Instance.GEMGHFMPHGI(BBADBPKMNDA);
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = null;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (MMCIMBBDCPD.CEGOMBCLFEM is LFDFFKGEFIO lFDFFKGEFIO)
		{
			BBADBPKMNDA = lFDFFKGEFIO.BBADBPKMNDA;
		}
		IIHOKAHIMOC = new global::EPGIOMOOBAK<PNDINAIBDAM, KLIKAKFHHHP>();
		IIHOKAHIMOC.LPGHBBNLIFA(CPKHKOELDJD, PAJLEMDGHCA, INGJMMLAFHO, NBNHIFEDPLG);
		CEFAJLFAJBD.KJKHOEOBEPE(JLDANEKNAAH: false);
		DNJFDHJPKFM.KJKHOEOBEPE(JLDANEKNAAH: false);
		BAPLPIKFMKH();
		IIHOKAHIMOC.MLOGMAKDOEA(PNDINAIBDAM.BossChallenge);
		HFKAEGCLGKO.HODENJDBHLB(BBADBPKMNDA, PHCECPODPJA);
		ABODIJCIPCF aBODIJCIPCF = Singleton<AGGGDPHMFMI>.Instance.HMJBLFCBCGG(BBADBPKMNDA);
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		PHECBAECKCM = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(aBODIJCIPCF.ONICPOLHFEP - num, HBAGJAEPFOG);
	}

	private void HGKJNAIAPCI(GameObject ILBHDFODPJI)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = DAPKOOKGNKM;
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = HGKJNAIAPCI;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		CNIINIAEBBJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Description");
		LLKJNOPPFOK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Tab");
		CEFAJLFAJBD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BossChallenge");
		DNJFDHJPKFM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GunSupport");
		PHCECPODPJA = EBPOFLJGDIC.GMBACJEEACH<UIReplaceSkin>("mSkin_Theme");
	}

	private void DAPKOOKGNKM(GameObject ILBHDFODPJI)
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

	protected override void ALOHINJCNFG()
	{
		DBAHOIHCBGN CS_0024_003C_003E8__locals10 = new DBAHOIHCBGN();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.data = Singleton<BNDNAEHHCIL>.Instance.GEMGHFMPHGI(BBADBPKMNDA);
		CS_0024_003C_003E8__locals10.autoVouchItemNum = CS_0024_003C_003E8__locals10.data.BLOKCALBNAF();
		if (CS_0024_003C_003E8__locals10.autoVouchItemNum != 0)
		{
			Singleton<BNDNAEHHCIL>.Instance.JDDHLCIPMPN(BBADBPKMNDA, (int errorCode) =>
			{
				if (errorCode == -1000001)
				{
					COPPLAFCIPG.GGNOJPKCBPK gGNOJPKCBPK = new COPPLAFCIPG.GGNOJPKCBPK
					{
						BBADBPKMNDA = CS_0024_003C_003E8__locals10._003C_003E4__this.BBADBPKMNDA,
						FNGJHDLNGBP = false,
						OJBMCNJGCGI = HOMJKCMHFCE.OEFJKLGKDEC(570189, CS_0024_003C_003E8__locals10.data.KLCKEEDOBPO.PEGGPCFLEEN.EFBNCCHMFCE)
					};
					OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(CS_0024_003C_003E8__locals10.data.KLCKEEDOBPO.OLDNKPFDELN);
					gGNOJPKCBPK.ALKCACIKION = HOMJKCMHFCE.OEFJKLGKDEC(570191, dataById.LOFOELMBDBM.EFBNCCHMFCE);
					gGNOJPKCBPK.AGIAEBKPEIM = new MPCAEBJJGFD
					{
						IMJMMNPMIEH = (int)CS_0024_003C_003E8__locals10.data.KLCKEEDOBPO.OLDNKPFDELN,
						INBEPFFJIJG = (int)CS_0024_003C_003E8__locals10.autoVouchItemNum
					};
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWorldBossAutomaticVotingDialog, gGNOJPKCBPK);
				}
			});
		}
		base.ALOHINJCNFG();
	}
}
