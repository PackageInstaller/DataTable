using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HCICDJBBHHP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum KIKEHDNOIMJ
	{
		None,
		Friend,
		Guild,
		Self,
		Formation
	}

	public class AGDKGFKEDHO
	{
		public KIKEHDNOIMJ FKKMHBMBBPB;

		public HashSet<uint> PCFHDIMGNFG = new HashSet<uint>();

		public JKJMBBELLHG GNPAKPLOAJI;

		public Action<JKJMBBELLHG> OKNCBDCEOOA;

		public Action<JKJMBBELLHG> HCAFKEAKGKI;

		public Action<JKJMBBELLHG> LJILIPJECIE;

		public AGDKGFKEDHO(KIKEHDNOIMJ CPAIPOOCJEP, HashSet<uint> GCIJBLLMMLC = null, JKJMBBELLHG NLIPDDOHNCH = null, Action<JKJMBBELLHG> KIEEAJENALP = null, Action<JKJMBBELLHG> PPPAILKEDLB = null, Action<JKJMBBELLHG> NGLJILJHOGI = null)
		{
			FKKMHBMBBPB = CPAIPOOCJEP;
			PCFHDIMGNFG = GCIJBLLMMLC;
			GNPAKPLOAJI = NLIPDDOHNCH;
			OKNCBDCEOOA = KIEEAJENALP;
			HCAFKEAKGKI = PPPAILKEDLB;
			LJILIPJECIE = NGLJILJHOGI;
		}
	}

	[CompilerGenerated]
	private sealed class CEDJAKNIGAH
	{
		public HCICDJBBHHP _003C_003E4__this;

		public ulong uid;

		public uint gunId;

		public uint formationId;

		internal void HCGDNKAIAJB(int ret)
		{
			if (_003C_003E4__this.BFNMHCFDELN == APPKLJPNHMB.Show)
			{
				if (Singleton<PDAFHONNGIH>.Instance.LBPHPCGLMPA(uid, gunId, formationId) != null)
				{
					_003C_003E4__this.MDHECLECFDB();
				}
				else
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(211005u, null);
				}
			}
		}

		public CEDJAKNIGAH()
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
	private sealed class APOAJDGEDBM
	{
		public HCICDJBBHHP _003C_003E4__this;

		public ulong uid;

		public uint gunId;

		public uint formationId;

		internal void NBNBOGHGJIC(int ret)
		{
			if (_003C_003E4__this.BFNMHCFDELN == APPKLJPNHMB.Show)
			{
				if (Singleton<PDAFHONNGIH>.Instance.LBPHPCGLMPA(uid, gunId, formationId) != null)
				{
					_003C_003E4__this.IGMPJMMPODE();
				}
				else
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(211005u, null);
				}
			}
		}

		public APOAJDGEDBM()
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

	private KIKEHDNOIMJ CPAIPOOCJEP;

	private HashSet<uint> GCIJBLLMMLC = new HashSet<uint>();

	private List<HFCKPIMEEOP> HGIHBCLMEKB = new List<HFCKPIMEEOP>();

	private List<RolePublicCmdData> CLFJICNHJHO = new List<RolePublicCmdData>();

	private List<JKJMBBELLHG> NAAAPOHFHMB = new List<JKJMBBELLHG>();

	private List<JKJMBBELLHG> FACMNFJFJBI = new List<JKJMBBELLHG>();

	private MDMJDHJHNHF OCAJLKFLGHK;

	private ComScreenItemV2Assist JKIOEAEGBAP;

	private Action<JKJMBBELLHG> KIEEAJENALP;

	private Action<JKJMBBELLHG> PPPAILKEDLB;

	private Action<JKJMBBELLHG> NGLJILJHOGI;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Text DCLHIBHKHKB;

	private Button GDAFPBPJKPG;

	private GFButton HIGLKNNEFLP;

	private Button MDOKDHOMPNJ;

	private Button AHPKDCHMMLK;

	private Button BLJOMMMLNOP;

	private Button HBFPGLICPFN;

	private RectTransform INDJIGPILHB;

	private ScrollListChild PJELKAAHGML;

	private ScrollListChild KKNFAEHGLGF;

	private ScrollListChild KGLIKDKECGD;

	private SuperGridScrollerController JGEMGFBLDLH;

	private SuperGridScrollerController HCAMGOAMCBD;

	private Text MDPHBEDHNFI;

	private RectTransform ABDALNLHEPI;

	private RectTransform OBOEPKHJEBJ;

	private Animator EOBHELMIIEL;

	private Button EKLHLCICAGO;

	[CompilerGenerated]
	private void BEJCLGHDGKA(object BPHHALPPCME)
	{
		if (PPPAILKEDLB != null)
		{
			PPPAILKEDLB(IGHDDMDBAMI.OFFDEEJPOFD);
		}
		PMFPKGHKKNI(null);
	}

	private void BCDJGAOPHJP(GameObject PJIBLJBPEAO)
	{
		APOAJDGEDBM CS_0024_003C_003E8__locals10 = new APOAJDGEDBM();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		if (IGHDDMDBAMI.OFFDEEJPOFD == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals10.uid = IGHDDMDBAMI.OFFDEEJPOFD.FMMHLGLPKKM;
		CS_0024_003C_003E8__locals10.gunId = IGHDDMDBAMI.OFFDEEJPOFD.GPNEDNDNELJ;
		CS_0024_003C_003E8__locals10.formationId = IGHDDMDBAMI.OFFDEEJPOFD.BOFNDDFNGMD;
		Singleton<PDAFHONNGIH>.Instance.FANABCAICIM(CS_0024_003C_003E8__locals10.uid, (int)CPAIPOOCJEP, (int ret) =>
		{
			if (CS_0024_003C_003E8__locals10._003C_003E4__this.BFNMHCFDELN == APPKLJPNHMB.Show)
			{
				if (Singleton<PDAFHONNGIH>.Instance.LBPHPCGLMPA(CS_0024_003C_003E8__locals10.uid, CS_0024_003C_003E8__locals10.gunId, CS_0024_003C_003E8__locals10.formationId) != null)
				{
					CS_0024_003C_003E8__locals10._003C_003E4__this.IGMPJMMPODE();
				}
				else
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(211005u, null);
				}
			}
		});
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (HFCKPIMEEOP item in HGIHBCLMEKB)
		{
			item.MHEEICBDOEE();
		}
		HGIHBCLMEKB.Clear();
		if (JKIOEAEGBAP != null)
		{
			JKIOEAEGBAP.MHEEICBDOEE();
		}
		JKIOEAEGBAP = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(211000u, HBGGAKNMBEP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(211004u, NILIBLKNIGE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(211005u, GGHPEDIJCHD);
	}

	private void DHKANLEIBBF(GameObject PJIBLJBPEAO)
	{
		CEDJAKNIGAH CS_0024_003C_003E8__locals10 = new CEDJAKNIGAH();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		if (IGHDDMDBAMI.OFFDEEJPOFD == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals10.uid = IGHDDMDBAMI.OFFDEEJPOFD.FMMHLGLPKKM;
		CS_0024_003C_003E8__locals10.gunId = IGHDDMDBAMI.OFFDEEJPOFD.GPNEDNDNELJ;
		CS_0024_003C_003E8__locals10.formationId = IGHDDMDBAMI.OFFDEEJPOFD.BOFNDDFNGMD;
		Singleton<PDAFHONNGIH>.Instance.FANABCAICIM(CS_0024_003C_003E8__locals10.uid, (int)CPAIPOOCJEP, (int ret) =>
		{
			if (CS_0024_003C_003E8__locals10._003C_003E4__this.BFNMHCFDELN == APPKLJPNHMB.Show)
			{
				if (Singleton<PDAFHONNGIH>.Instance.LBPHPCGLMPA(CS_0024_003C_003E8__locals10.uid, CS_0024_003C_003E8__locals10.gunId, CS_0024_003C_003E8__locals10.formationId) != null)
				{
					CS_0024_003C_003E8__locals10._003C_003E4__this.MDHECLECFDB();
				}
				else
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(211005u, null);
				}
			}
		});
	}

	private void HBGGAKNMBEP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.PGLIFEADPLM != null)
		{
			IGHDDMDBAMI.OFFDEEJPOFD = DKMPBDOFJNA.PGLIFEADPLM as JKJMBBELLHG;
			MFDGDPIOKFO();
		}
	}

	private void AOGOAJPGFKP(LoopGridViewItem OIAPNLFMIFI)
	{
		HLCCGHLDKFA iMBDBDFDNLH = new HLCCGHLDKFA(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void JLOIKKKBKDG(LoopGridViewItem OIAPNLFMIFI)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0003: Stack underflow*/ >> (int)/*Error near IL_0003: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xEC*/;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public HCICDJBBHHP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	[CompilerGenerated]
	private void JLBCHPNBELL()
	{
		MKIEGHHGOKO();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		HIGLKNNEFLP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CloseInfo");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		BLJOMMMLNOP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnChange");
		HBFPGLICPFN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnRemove");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		PJELKAAHGML = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTabBtn");
		KKNFAEHGLGF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_BtnScreen");
		KGLIKDKECGD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpScreenList");
		JGEMGFBLDLH = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mList_Gun");
		HCAMGOAMCBD = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mList_Role");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
	}

	private void BFMLDBBMELJ()
	{
		PJELKAAHGML.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
		HGIHBCLMEKB.Clear();
		HFCKPIMEEOP hFCKPIMEEOP = new HFCKPIMEEOP(PJELKAAHGML.GHHMGPGKEBD());
		hFCKPIMEEOP.CNOJEBGJKCK(null, JANJCJEIHJC);
		HGIHBCLMEKB.Add(hFCKPIMEEOP);
		foreach (MDMJDHJHNHF item in LKPKEOCIFAI.GJCANLMIECC.GetList())
		{
			if (item.AFOMHPCOFPG)
			{
				HFCKPIMEEOP hFCKPIMEEOP2 = new HFCKPIMEEOP(PJELKAAHGML.GHHMGPGKEBD());
				hFCKPIMEEOP2.CNOJEBGJKCK(item, JANJCJEIHJC);
				HGIHBCLMEKB.Add(hFCKPIMEEOP2);
			}
		}
		JANJCJEIHJC(hFCKPIMEEOP);
	}

	private void DBAJCGGFNIK()
	{
		NAAAPOHFHMB.Clear();
		CLFJICNHJHO.Clear();
		if (CPAIPOOCJEP == KIKEHDNOIMJ.Friend)
		{
			CLFJICNHJHO = LAJIMAHHHCI(Singleton<PDAFHONNGIH>.Instance.IGIGDLOGLDD(KPDHEALJFLN: true));
		}
		else if (CPAIPOOCJEP == KIKEHDNOIMJ.Guild)
		{
			CLFJICNHJHO = LAJIMAHHHCI(Singleton<BGOLELMCJCK>.Instance.BHGLLEALBOH);
		}
		foreach (RolePublicCmdData item in CLFJICNHJHO)
		{
			foreach (JNGHCLDEGDI item2 in item.EAIDKDPDABO)
			{
				JKJMBBELLHG jKJMBBELLHG = new JKJMBBELLHG(item.FMMHLGLPKKM, item2.LKOCAJICBBD);
				jKJMBBELLHG.BOFNDDFNGMD = item2.LKOCAJICBBD.BOFNDDFNGMD;
				NAAAPOHFHMB.Add(jKJMBBELLHG);
			}
		}
		HCAMGOAMCBD.NDHGHLJMJKB = CLFJICNHJHO.Count;
		HCAMGOAMCBD.OOBMAFNFHCM();
	}

	[CompilerGenerated]
	private int BMDEJIONOMC(RolePublicCmdData ACCGGGPIHAM, RolePublicCmdData FMDHHEJLPML)
	{
		if (CPAIPOOCJEP == KIKEHDNOIMJ.Guild && ACCGGGPIHAM.HGLHPMJMKMB != FMDHHEJLPML.HGLHPMJMKMB)
		{
			return FMDHHEJLPML.HGLHPMJMKMB.CompareTo(ACCGGGPIHAM.HGLHPMJMKMB);
		}
		if (ACCGGGPIHAM.GDNMDEGNDEK != FMDHHEJLPML.GDNMDEGNDEK)
		{
			return FMDHHEJLPML.GDNMDEGNDEK.CompareTo(ACCGGGPIHAM.GDNMDEGNDEK);
		}
		if (ACCGGGPIHAM.GJKJMMODDDK != FMDHHEJLPML.GJKJMMODDDK)
		{
			return FMDHHEJLPML.GJKJMMODDDK.CompareTo(ACCGGGPIHAM.GJKJMMODDDK);
		}
		if (ACCGGGPIHAM.AFJIPOIJBMO != FMDHHEJLPML.AFJIPOIJBMO)
		{
			return FMDHHEJLPML.AFJIPOIJBMO - ACCGGGPIHAM.AFJIPOIJBMO;
		}
		if (ACCGGGPIHAM.JPJNHOLMCOI != FMDHHEJLPML.JPJNHOLMCOI)
		{
			return FMDHHEJLPML.JPJNHOLMCOI - ACCGGGPIHAM.JPJNHOLMCOI;
		}
		if (ACCGGGPIHAM.IAHLHNKKMKJ != FMDHHEJLPML.IAHLHNKKMKJ)
		{
			return FMDHHEJLPML.IAHLHNKKMKJ - ACCGGGPIHAM.IAHLHNKKMKJ;
		}
		if (FMDHHEJLPML.FMMHLGLPKKM <= ACCGGGPIHAM.FMMHLGLPKKM)
		{
			return -1;
		}
		return 1;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private bool FOHIOFKJKEH(JKJMBBELLHG ACCGGGPIHAM, JKJMBBELLHG FMDHHEJLPML)
	{
		if (ACCGGGPIHAM.FMMHLGLPKKM == FMDHHEJLPML.FMMHLGLPKKM && ACCGGGPIHAM.GPNEDNDNELJ == FMDHHEJLPML.GPNEDNDNELJ)
		{
			return ACCGGGPIHAM.BOFNDDFNGMD == FMDHHEJLPML.BOFNDDFNGMD;
		}
		return false;
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = DHKANLEIBBF;
		MHCKECCEIAH.DCCGIKDBLPO(BLJOMMMLNOP).onClick = BCDJGAOPHJP;
		MHCKECCEIAH.DCCGIKDBLPO(HBFPGLICPFN).onClick = FEIKLIPGEEG;
	}

	private void MDHECLECFDB()
	{
		List<uint> list = Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP(IGHDDMDBAMI.OFFDEEJPOFD.GPNEDNDNELJ);
		bool flag = false;
		for (int i = 0; i < list.Count; i++)
		{
			flag |= GCIJBLLMMLC.Contains(list.get_Item(i));
		}
		if ((GCIJBLLMMLC != null && IGHDDMDBAMI.OFFDEEJPOFD != null) & flag)
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(391080), MessageBox.MNHIMMPCGOE.eNone, (object)null, (MessageBoxAction)((object BPHHALPPCME) =>
			{
				if (PPPAILKEDLB != null && IGHDDMDBAMI.OFFDEEJPOFD != null)
				{
					PPPAILKEDLB(IGHDDMDBAMI.OFFDEEJPOFD);
				}
				PMFPKGHKKNI(null);
			}), (MessageBoxAction)null, 0);
		}
		else
		{
			if (KIEEAJENALP != null && IGHDDMDBAMI.OFFDEEJPOFD != null)
			{
				KIEEAJENALP(IGHDDMDBAMI.OFFDEEJPOFD);
			}
			PMFPKGHKKNI(null);
		}
	}

	private void LJKFGOEHCIG(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < CLFJICNHJHO.Count && OIAPNLFMIFI.DMLAAAJAFLL is HLCCGHLDKFA hLCCGHLDKFA)
		{
			RolePublicCmdData fOKCCMBPPMC = CLFJICNHJHO.get_Item(JFDBEBMJNEE);
			hLCCGHLDKFA.CNOJEBGJKCK(JFDBEBMJNEE, fOKCCMBPPMC, CPAIPOOCJEP, CPAIPOOCJEP != KIKEHDNOIMJ.Guild);
		}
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

	private void KLCEIJNCGIN()
	{
		if (!(JKIOEAEGBAP != null))
		{
			JKIOEAEGBAP = Singleton<NNHAJKKJGGJ>.Instance.JKHPCDEFFDK(KKNFAEHGLGF.gameObject, NAAAPOHFHMB, () =>
			{
				MKIEGHHGOKO();
			}, null, MJFOEKIIKNI: true);
			JKIOEAEGBAP.EEPHCCGGNCD(DNKBNPIIJHJ: true);
		}
	}

	private void PEFEECLIDJG()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(211000u, HBGGAKNMBEP);
		Singleton<MessageSystemEx>.Instance.AddListener(211004u, NILIBLKNIGE);
		Singleton<MessageSystemEx>.Instance.AddListener(211005u, GGHPEDIJCHD);
	}

	private void JANJCJEIHJC(HFCKPIMEEOP OIAPNLFMIFI)
	{
		EOBHELMIIEL.SetTrigger("Tab_FadeIn");
		OCAJLKFLGHK = OIAPNLFMIFI.MDOEPDEILIN;
		IGHDDMDBAMI.OFFDEEJPOFD = null;
		foreach (HFCKPIMEEOP item in HGIHBCLMEKB)
		{
			if (OCAJLKFLGHK == null)
			{
				item.OCJHPGDFPFE(item.MDOEPDEILIN == null);
			}
			else
			{
				item.OCJHPGDFPFE(item.MDOEPDEILIN != null && item.MDOEPDEILIN.BJHIGAPDGBP == OCAJLKFLGHK.BJHIGAPDGBP);
			}
		}
		if (OCAJLKFLGHK == null)
		{
			JGEMGFBLDLH.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			ABDALNLHEPI.gameObject.KLCJCELOAKB(CLFJICNHJHO.Count == 0);
			HCAMGOAMCBD.gameObject.KLCJCELOAKB(CLFJICNHJHO.Count > 0);
			if (CLFJICNHJHO.Count > 0)
			{
				HCAMGOAMCBD.ACJOBJIEFBO();
			}
			if (JKIOEAEGBAP != null)
			{
				JKIOEAEGBAP.ELJBEGGFCNM(new List<JKJMBBELLHG>(NAAAPOHFHMB));
			}
		}
		else
		{
			HCAMGOAMCBD.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			FACMNFJFJBI.Clear();
			foreach (JKJMBBELLHG item2 in NAAAPOHFHMB)
			{
				if (EOICOPLMKAL.OMGACANCKJM(item2.BGNGHDPGLFL, OCAJLKFLGHK.IHCHOJFOAAJ))
				{
					FACMNFJFJBI.Add(item2);
				}
			}
			ABDALNLHEPI.gameObject.KLCJCELOAKB(FACMNFJFJBI.Count == 0);
			JGEMGFBLDLH.gameObject.KLCJCELOAKB(FACMNFJFJBI.Count > 0);
			if (JKIOEAEGBAP != null)
			{
				JKIOEAEGBAP.ELJBEGGFCNM(new List<JKJMBBELLHG>(FACMNFJFJBI));
				FACMNFJFJBI.Clear();
				if (JKIOEAEGBAP.FNOOFEDENDP() is List<JKJMBBELLHG> collection)
				{
					FACMNFJFJBI.AddRange(collection);
				}
			}
			JGEMGFBLDLH.NDHGHLJMJKB = FACMNFJFJBI.Count;
			JGEMGFBLDLH.OOBMAFNFHCM();
		}
		MFDGDPIOKFO();
	}

	private List<RolePublicCmdData> LAJIMAHHHCI(List<RolePublicCmdData> LAOCNDJGLHF)
	{
		List<RolePublicCmdData> list = new List<RolePublicCmdData>();
		foreach (RolePublicCmdData item in LAOCNDJGLHF)
		{
			if (item.EAIDKDPDABO.Count > 0)
			{
				list.Add(item);
			}
		}
		list.Sort((RolePublicCmdData ACCGGGPIHAM, RolePublicCmdData FMDHHEJLPML) =>
		{
			if (CPAIPOOCJEP == KIKEHDNOIMJ.Guild && ACCGGGPIHAM.HGLHPMJMKMB != FMDHHEJLPML.HGLHPMJMKMB)
			{
				return FMDHHEJLPML.HGLHPMJMKMB.CompareTo(ACCGGGPIHAM.HGLHPMJMKMB);
			}
			if (ACCGGGPIHAM.GDNMDEGNDEK != FMDHHEJLPML.GDNMDEGNDEK)
			{
				return FMDHHEJLPML.GDNMDEGNDEK.CompareTo(ACCGGGPIHAM.GDNMDEGNDEK);
			}
			if (ACCGGGPIHAM.GJKJMMODDDK != FMDHHEJLPML.GJKJMMODDDK)
			{
				return FMDHHEJLPML.GJKJMMODDDK.CompareTo(ACCGGGPIHAM.GJKJMMODDDK);
			}
			if (ACCGGGPIHAM.AFJIPOIJBMO != FMDHHEJLPML.AFJIPOIJBMO)
			{
				return FMDHHEJLPML.AFJIPOIJBMO - ACCGGGPIHAM.AFJIPOIJBMO;
			}
			if (ACCGGGPIHAM.JPJNHOLMCOI != FMDHHEJLPML.JPJNHOLMCOI)
			{
				return FMDHHEJLPML.JPJNHOLMCOI - ACCGGGPIHAM.JPJNHOLMCOI;
			}
			if (ACCGGGPIHAM.IAHLHNKKMKJ != FMDHHEJLPML.IAHLHNKKMKJ)
			{
				return FMDHHEJLPML.IAHLHNKKMKJ - ACCGGGPIHAM.IAHLHNKKMKJ;
			}
			return (FMDHHEJLPML.FMMHLGLPKKM > ACCGGGPIHAM.FMMHLGLPKKM) ? 1 : (-1);
		});
		return list;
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

	private void GGHPEDIJCHD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(391092));
		IGHDDMDBAMI.OFFDEEJPOFD = null;
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void KPALKOKPGMA(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < FACMNFJFJBI.Count && OIAPNLFMIFI.DMLAAAJAFLL is POHHMJFNEAD pOHHMJFNEAD)
		{
			JKJMBBELLHG gMNGLOIHKNN = FACMNFJFJBI.get_Item(JFDBEBMJNEE);
			pOHHMJFNEAD.CNOJEBGJKCK(gMNGLOIHKNN, CPAIPOOCJEP, CPAIPOOCJEP != KIKEHDNOIMJ.Guild);
		}
	}

	private void IGMPJMMPODE()
	{
		if (IGHDDMDBAMI.OFFDEEJPOFD == null)
		{
			return;
		}
		List<uint> list = Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP(IGHDDMDBAMI.OFFDEEJPOFD.GPNEDNDNELJ);
		bool flag = false;
		for (int i = 0; i < list.Count; i++)
		{
			flag |= GCIJBLLMMLC.Contains(list.get_Item(i));
		}
		if ((GCIJBLLMMLC != null) & flag)
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(391080), MessageBox.MNHIMMPCGOE.eNone, (object)null, (MessageBoxAction)((object BPHHALPPCME) =>
			{
				if (PPPAILKEDLB != null)
				{
					PPPAILKEDLB(IGHDDMDBAMI.OFFDEEJPOFD);
				}
				PMFPKGHKKNI(null);
			}), (MessageBoxAction)null, 0);
		}
		else
		{
			if (KIEEAJENALP != null)
			{
				KIEEAJENALP(IGHDDMDBAMI.OFFDEEJPOFD);
			}
			PMFPKGHKKNI(null);
		}
	}

	[CompilerGenerated]
	private void BBCNJBGPIME(object BPHHALPPCME)
	{
		if (PPPAILKEDLB != null && IGHDDMDBAMI.OFFDEEJPOFD != null)
		{
			PPPAILKEDLB(IGHDDMDBAMI.OFFDEEJPOFD);
		}
		PMFPKGHKKNI(null);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		AGDKGFKEDHO aGDKGFKEDHO = MMCIMBBDCPD.CEGOMBCLFEM as AGDKGFKEDHO;
		CPAIPOOCJEP = aGDKGFKEDHO.FKKMHBMBBPB;
		GCIJBLLMMLC = aGDKGFKEDHO.PCFHDIMGNFG;
		KIEEAJENALP = aGDKGFKEDHO.OKNCBDCEOOA;
		PPPAILKEDLB = aGDKGFKEDHO.HCAFKEAKGKI;
		NGLJILJHOGI = aGDKGFKEDHO.LJILIPJECIE;
		IGHDDMDBAMI.OFFDEEJPOFD = null;
		IGHDDMDBAMI.BBJIAFDMCAF = aGDKGFKEDHO.GNPAKPLOAJI;
		CABFAEFNFJI();
		EAIELJDFLDI();
		PEFEECLIDJG();
		HCAMGOAMCBD.FNDPOPNPFMI = AOGOAJPGFKP;
		HCAMGOAMCBD.PLPAJEHLGFB = LJKFGOEHCIG;
		JGEMGFBLDLH.FNDPOPNPFMI = JLOIKKKBKDG;
		JGEMGFBLDLH.PLPAJEHLGFB = KPALKOKPGMA;
		DBAJCGGFNIK();
		BFMLDBBMELJ();
		KLCEIJNCGIN();
		MDPHBEDHNFI.text = ((CPAIPOOCJEP == KIKEHDNOIMJ.Friend) ? HOMJKCMHFCE.OEFJKLGKDEC(391057) : HOMJKCMHFCE.OEFJKLGKDEC(391056));
		if (aGDKGFKEDHO.GNPAKPLOAJI != null)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(211000u, aGDKGFKEDHO.GNPAKPLOAJI);
		}
	}

	private void MFDGDPIOKFO()
	{
		OBOEPKHJEBJ.gameObject.KLCJCELOAKB(IGHDDMDBAMI.OFFDEEJPOFD == null && IGHDDMDBAMI.BBJIAFDMCAF == null);
		AHPKDCHMMLK.transform.parent.gameObject.KLCJCELOAKB(IGHDDMDBAMI.OFFDEEJPOFD != null && IGHDDMDBAMI.BBJIAFDMCAF == null);
		BLJOMMMLNOP.transform.parent.gameObject.KLCJCELOAKB(IGHDDMDBAMI.OFFDEEJPOFD != null && IGHDDMDBAMI.BBJIAFDMCAF != null && !FOHIOFKJKEH(IGHDDMDBAMI.OFFDEEJPOFD, IGHDDMDBAMI.BBJIAFDMCAF));
		HBFPGLICPFN.transform.parent.gameObject.KLCJCELOAKB(IGHDDMDBAMI.OFFDEEJPOFD != null && IGHDDMDBAMI.BBJIAFDMCAF != null && FOHIOFKJKEH(IGHDDMDBAMI.OFFDEEJPOFD, IGHDDMDBAMI.BBJIAFDMCAF));
		if (OCAJLKFLGHK == null)
		{
			foreach (LoopGridViewItem item in HCAMGOAMCBD.MPMPDFCPKKC())
			{
				((HLCCGHLDKFA)item.DMLAAAJAFLL).GEIKCBLOHBK();
			}
		}
		foreach (LoopGridViewItem item2 in JGEMGFBLDLH.MPMPDFCPKKC())
		{
			((POHHMJFNEAD)item2.DMLAAAJAFLL).GEIKCBLOHBK();
		}
	}

	private void MKIEGHHGOKO()
	{
		FACMNFJFJBI.Clear();
		if (JKIOEAEGBAP.FNOOFEDENDP() is List<JKJMBBELLHG> collection)
		{
			FACMNFJFJBI.AddRange(collection);
		}
		JGEMGFBLDLH.NDHGHLJMJKB = FACMNFJFJBI.Count;
		JGEMGFBLDLH.OOBMAFNFHCM();
		PJELKAAHGML.gameObject.KLCJCELOAKB(JKIOEAEGBAP.FilterId == 0);
		HCAMGOAMCBD.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		JGEMGFBLDLH.gameObject.KLCJCELOAKB(FACMNFJFJBI.Count > 0);
		ABDALNLHEPI.gameObject.KLCJCELOAKB(FACMNFJFJBI.Count == 0);
		IGHDDMDBAMI.OFFDEEJPOFD = null;
		MFDGDPIOKFO();
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		IGHDDMDBAMI.BBJIAFDMCAF = null;
		IGHDDMDBAMI.OFFDEEJPOFD = null;
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void NILIBLKNIGE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JANJCJEIHJC(HGIHBCLMEKB.get_Item(0));
	}

	private void FEIKLIPGEEG(GameObject PJIBLJBPEAO)
	{
		if (NGLJILJHOGI != null)
		{
			NGLJILJHOGI(IGHDDMDBAMI.BBJIAFDMCAF);
		}
		IGHDDMDBAMI.BBJIAFDMCAF = null;
		MFDGDPIOKFO();
	}
}
