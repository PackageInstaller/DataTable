using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GF2.Message;
using GF2.UI;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FEBHFDNKIDM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public sealed class PPLMNIGMNKK
	{
		[CompilerGenerated]
		private int BNBHEABIOEO__BackingField;

		[CompilerGenerated]
		private uint JCHJJBHKMOC__BackingField;

		[CompilerGenerated]
		private uint GFCOBKJGGLL__BackingField;

		[CompilerGenerated]
		private uint ALOFDNJJIJA__BackingField;

		[CompilerGenerated]
		private uint ACEILEDCCFJ__BackingField;

		[CompilerGenerated]
		private uint LPKOMEKOPKB__BackingField;

		public int BOKMEOAGADF
		{
			[CompilerGenerated]
			get
			{
				return BNBHEABIOEO__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				BNBHEABIOEO__BackingField = value;
			}
		}

		public uint PHFCPKNENHD
		{
			[CompilerGenerated]
			get
			{
				return JCHJJBHKMOC__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				JCHJJBHKMOC__BackingField = value;
			}
		}

		public uint PFINJNBFBFG
		{
			[CompilerGenerated]
			get
			{
				return GFCOBKJGGLL__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				GFCOBKJGGLL__BackingField = value;
			}
		}

		public uint LLGOKCKNIAB
		{
			[CompilerGenerated]
			get
			{
				return ALOFDNJJIJA__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				ALOFDNJJIJA__BackingField = value;
			}
		}

		public uint DMNBCJNPHAK
		{
			[CompilerGenerated]
			get
			{
				return ACEILEDCCFJ__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				ACEILEDCCFJ__BackingField = value;
			}
		}

		public uint DCDKMMAOHKO
		{
			[CompilerGenerated]
			get
			{
				return LPKOMEKOPKB__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				LPKOMEKOPKB__BackingField = value;
			}
		}

		public PPLMNIGMNKK(uint EMOAEIIAJCD, int BJBCKDNDJKF, uint OAENJCJJELG, uint ELNBMEBDGKJ, uint GEBDPIOBLEE, uint OILOCBFJNAI)
		{
			BOKMEOAGADF = BJBCKDNDJKF;
			PHFCPKNENHD = EMOAEIIAJCD;
			PFINJNBFBFG = OAENJCJJELG;
			LLGOKCKNIAB = ELNBMEBDGKJ;
			DMNBCJNPHAK = GEBDPIOBLEE;
			DCDKMMAOHKO = OILOCBFJNAI;
		}
	}

	private class EKFINBAECJB : global::IEHFMHJIOKH<(LDEKHMNHICJ PazzleStageData, uint PlanId)>
	{
		private class NLGKFJAAMNF : global::IEHFMHJIOKH<bool>
		{
			private RectTransform MCHOICDNPNE;

			private RectTransform OABIFKGKJJJ;

			public NLGKFJAAMNF(RectTransform IIHMKDNGOAA)
				: base(IIHMKDNGOAA)
			{
				LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
				MCHOICDNPNE = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_StarOff");
				OABIFKGKJJJ = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_StarOn");
			}

			public override void OOBMAFNFHCM()
			{
				MCHOICDNPNE.gameObject.BOCNBCKMHOI(!JPCDKDEOKMG);
				OABIFKGKJJJ.gameObject.BOCNBCKMHOI(JPCDKDEOKMG);
			}
		}

		private Text ALECGJNLLNK;

		private Text DCLHIBHKHKB;

		private Text AMFPGGLMNAH;

		private GFButton FFMKONOGMHJ;

		private RectTransform HCCCMKBBEIF;

		private ScrollListChild KBKGFHFLALC;

		private RectTransform NGAHDLCHJLE;

		private RectTransform GNJMGPEPKGP;

		[CompilerGenerated]
		private int KIDODLABFEO__BackingField;

		private readonly ADDIJLKJCAG KDBGJKMEHDG = ADDIJLKJCAG.CPHAJOBJLKL();

		private readonly List<NLGKFJAAMNF> ADBJKJOEGLH = new List<NLGKFJAAMNF>();

		private Action<EKFINBAECJB> OBCBPFPFOEO;

		public new RectTransform MEEDMDMIPFM
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0003: Stack underflow*/% /*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xA7*/;
			}
		}

		public int JGHOMMNALCB
		{
			[CompilerGenerated]
			get
			{
				return KIDODLABFEO__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				KIDODLABFEO__BackingField = value;
			}
		}

		public LDEKHMNHICJ CEGHOMEANGG()
		{
			return JPCDKDEOKMG.Item1;
		}

		private void INHLOOACEBH(OJKLJBHFLLF LJFHMANBFNC)
		{
			if (JPCDKDEOKMG.Item1 == null)
			{
				return;
			}
			HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(JPCDKDEOKMG.Item1.FGFDEEDIBAO);
			if (dataById == null)
			{
				return;
			}
			if (ADBJKJOEGLH.Count == 0)
			{
				for (int i = 0; i < dataById.EODFAJBFABI.Count; i++)
				{
					RectTransform rectTransform = KBKGFHFLALC.AGKMMNILDEP();
					if ((bool)rectTransform)
					{
						NLGKFJAAMNF item = new NLGKFJAAMNF(rectTransform);
						ADBJKJOEGLH.Add(item);
					}
				}
			}
			foreach (NLGKFJAAMNF item2 in ADBJKJOEGLH)
			{
				item2.PKBKGFGNFBL(DMLAAAJAFLL: false);
			}
			for (int j = 0; j < LJFHMANBFNC.IFLDLMDLHID; j++)
			{
				ADBJKJOEGLH.get_Item(j).PKBKGFGNFBL(DMLAAAJAFLL: true);
			}
			foreach (NLGKFJAAMNF item3 in ADBJKJOEGLH)
			{
				item3.OOBMAFNFHCM();
			}
		}

		public HNOIJIAPLAD AFEFBLCNOHI()
		{
			return LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(JPCDKDEOKMG.Item1.FGFDEEDIBAO);
		}

		public void EDAMEKHKCFC(int JFDBEBMJNEE)
		{
			JGHOMMNALCB = JFDBEBMJNEE;
		}

		private void PHKMMPGAKNC(GameObject PJIBLJBPEAO)
		{
			OBCBPFPFOEO?.Invoke(this);
		}

		public EKFINBAECJB(RectTransform IIHMKDNGOAA)
			: base(IIHMKDNGOAA)
		{
			LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			ALECGJNLLNK = componentInChildren.GMBACJEEACH<Text>("mText_Num");
			DCLHIBHKHKB = componentInChildren.GMBACJEEACH<Text>("mText_Name");
			AMFPGGLMNAH = componentInChildren.GMBACJEEACH<Text>("mText_Progress");
			FFMKONOGMHJ = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Root");
			HCCCMKBBEIF = componentInChildren.GMBACJEEACH<RectTransform>("mObj_RedPoint");
			NGAHDLCHJLE = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Locked");
			GNJMGPEPKGP = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_NowProgress");
			KBKGFHFLALC = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_Star");
			MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = PHKMMPGAKNC;
		}

		public override void OOBMAFNFHCM()
		{
			if (JPCDKDEOKMG.Item1 == null)
			{
				return;
			}
			HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(JPCDKDEOKMG.Item1.FGFDEEDIBAO);
			if (dataById != null)
			{
				OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(dataById.IHCHOJFOAAJ);
				if (oJKLJBHFLLF != null && LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(JPCDKDEOKMG.Item2) != null)
				{
					DCLHIBHKHKB.text = JPCDKDEOKMG.Item1.NAHDCIPLDHF.EFBNCCHMFCE;
					ALECGJNLLNK.text = (JGHOMMNALCB + 1).ToString();
					bool flag = Singleton<NBEEPPJNIOP>.Instance.IMPGHCAPJFD(JPCDKDEOKMG.Item2, JPCDKDEOKMG.Item1.DHKHKODMHFB, out var EIDDALLNDMF);
					AMFPGGLMNAH.text = EIDDALLNDMF;
					NGAHDLCHJLE.gameObject.BOCNBCKMHOI(!flag);
					DCLHIBHKHKB.gameObject.BOCNBCKMHOI(flag);
					ALECGJNLLNK.gameObject.BOCNBCKMHOI(flag);
					INHLOOACEBH(oJKLJBHFLLF);
					ACMBGKDJJFE();
					bool eCACABAAFDJ = Singleton<NBEEPPJNIOP>.Instance.PDFFMDEKCHO(JPCDKDEOKMG.Item2, JPCDKDEOKMG.Item1.DHKHKODMHFB);
					HCCCMKBBEIF.gameObject.BOCNBCKMHOI(eCACABAAFDJ);
				}
			}
		}

		public void NKKEJDKGIKJ(bool GFDABLKFBKG)
		{
			FFMKONOGMHJ.interactable = !GFDABLKFBKG;
		}

		public void JPPFKIJODAG(Action<EKFINBAECJB> JJKNCOLEFOO)
		{
			OBCBPFPFOEO = JJKNCOLEFOO;
		}

		protected override void IBFLLHDMMKE()
		{
			KDBGJKMEHDG.AGCPPIPFKNE();
			foreach (NLGKFJAAMNF item in ADBJKJOEGLH)
			{
				item.GCOIBHGFMOC();
			}
			ADBJKJOEGLH.Clear();
		}

		private void ACMBGKDJJFE()
		{
			Singleton<NBEEPPJNIOP>.Instance.LDPHGFDIFGG(JPCDKDEOKMG.Item2, JPCDKDEOKMG.Item1.DHKHKODMHFB);
		}

		public void DEPMLNAEOHB(bool FFCOPOCHOGL)
		{
			GNJMGPEPKGP.gameObject.BOCNBCKMHOI(FFCOPOCHOGL);
		}
	}

	public class EBIJFFDHIGA : ENNDBGGHLEC
	{
		private readonly uint LCHBIFICKIB;

		private readonly uint OILOCBFJNAI;

		private readonly ELNKOHHDJII AMMIMNMLBLG;

		private readonly MNCHEBGKFDC MEMPIGOEGII;

		private readonly List<IList<KeyValuePair<uint, uint>>> LBEFMMINHBI;

		public async void BKLOADMHJGG(int PPPGJIJLPFN, FPMEMJGMAJF JJKNCOLEFOO = null)
		{
			uint cJMOHNKPPKA = LFFJOHFFLLD(PPPGJIJLPFN);
			global::GCIKIDGGLHL<MNBFMKKAMHF> gCIKIDGGLHL = await Singleton<NBEEPPJNIOP>.Instance.IMNNBMIHOMP(LCHBIFICKIB, OILOCBFJNAI, cJMOHNKPPKA);
			JJKNCOLEFOO?.Invoke((int)gCIKIDGGLHL.KFBBKDNAHNC);
		}

		public List<IList<KeyValuePair<uint, uint>>> EIELEOEGMFC()
		{
			return LBEFMMINHBI;
		}

		public uint FDIAGPAKCPI()
		{
			if (AMMIMNMLBLG == null)
			{
				return 0u;
			}
			int num = 0;
			foreach (uint item in AMMIMNMLBLG.PFDFBLLGMIF)
			{
				LDEKHMNHICJ dataById = LKPKEOCIFAI.DBHJCKNNKKC.GetDataById(item);
				if (dataById != null)
				{
					HNOIJIAPLAD dataById2 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(dataById.FGFDEEDIBAO);
					if (dataById2 != null)
					{
						num += dataById2.EODFAJBFABI.Count;
					}
				}
			}
			return (uint)num;
		}

		public EBIJFFDHIGA(uint LCHBIFICKIB, uint OILOCBFJNAI, uint EMOAEIIAJCD)
		{
			this.LCHBIFICKIB = LCHBIFICKIB;
			this.OILOCBFJNAI = OILOCBFJNAI;
			AMMIMNMLBLG = LKPKEOCIFAI.NJALCOALAOC.GetDataById(EMOAEIIAJCD);
			if (AMMIMNMLBLG != null)
			{
				MEMPIGOEGII = LKPKEOCIFAI.OBCDCCCGFOG.GetDataById(AMMIMNMLBLG.IHHCGFHDAOF);
				if (MEMPIGOEGII != null)
				{
					LBEFMMINHBI = MEMPIGOEGII.FEJHPDMBNJH.ANEDDKNNLBC<uint, uint>(';', ',', ':');
				}
			}
		}

		private uint LFFJOHFFLLD(int PPPGJIJLPFN)
		{
			if (MEMPIGOEGII == null)
			{
				return 0u;
			}
			if (PPPGJIJLPFN < 0 || PPPGJIJLPFN >= MEMPIGOEGII.CJMOHNKPPKA.Count)
			{
				LoggerHelper.Error("IndexOutOfRangeException puzzleStarRewardData.star");
				return 0u;
			}
			return MEMPIGOEGII.CJMOHNKPPKA[PPPGJIJLPFN];
		}

		public EBMJOALOLCG FJIFFLAONCF(int PPPGJIJLPFN)
		{
			if (KJLPJPCEGBF() < FEFGHHIJJJL(PPPGJIJLPFN))
			{
				return EBMJOALOLCG.CannotReceive;
			}
			uint cJMOHNKPPKA = LFFJOHFFLLD(PPPGJIJLPFN);
			if (!Singleton<NBEEPPJNIOP>.Instance.EDLALKJILIH(cJMOHNKPPKA))
			{
				return EBMJOALOLCG.CanReceive;
			}
			return EBMJOALOLCG.Received;
		}

		public uint NCEFMIFJJIE(int PPPGJIJLPFN)
		{
			if (PPPGJIJLPFN < 0 || PPPGJIJLPFN >= LBEFMMINHBI.Count)
			{
				LoggerHelper.Error("IndexOutOfRangeException allRewardGroupList");
				return 0u;
			}
			IList<KeyValuePair<uint, uint>> list = LBEFMMINHBI.get_Item(PPPGJIJLPFN);
			if (list.Count <= 0)
			{
				return 0u;
			}
			return list.get_Item(0).Key;
		}

		public uint KJLPJPCEGBF()
		{
			if (AMMIMNMLBLG == null)
			{
				return 0u;
			}
			return Singleton<NBEEPPJNIOP>.Instance.KJLPJPCEGBF(AMMIMNMLBLG.EHONGMEIAIK);
		}

		public uint FEFGHHIJJJL(int PPPGJIJLPFN)
		{
			if (MEMPIGOEGII == null)
			{
				LoggerHelper.Error("puzzleStarRewardData is null");
				return uint.MaxValue;
			}
			if (PPPGJIJLPFN < 0 || PPPGJIJLPFN >= MEMPIGOEGII.CJMOHNKPPKA.Count)
			{
				LoggerHelper.Error("IndexOutOfRangeException allRewardGroupList");
				return uint.MaxValue;
			}
			return MEMPIGOEGII.CJMOHNKPPKA[PPPGJIJLPFN];
		}

		public IList<KeyValuePair<uint, uint>> MPNGOBNBKAE(int PPPGJIJLPFN)
		{
			if (LBEFMMINHBI == null)
			{
				return null;
			}
			if (PPPGJIJLPFN < 0 || PPPGJIJLPFN >= LBEFMMINHBI.Count)
			{
				LoggerHelper.Error("IndexOutOfRangeException allRewardGroupList");
				return null;
			}
			return LBEFMMINHBI.get_Item(PPPGJIJLPFN);
		}

		public int PIILJHGJDLO()
		{
			if (LBEFMMINHBI == null)
			{
				return 0;
			}
			return LBEFMMINHBI.Count;
		}

		public bool OCHOBNJJEEC()
		{
			if (AMMIMNMLBLG == null)
			{
				return false;
			}
			return Singleton<NBEEPPJNIOP>.Instance.CCKBLIOKMFD(AMMIMNMLBLG.EHONGMEIAIK);
		}
	}

	private RectTransform HCCCMKBBEIF;

	private RectTransform FNPNENMNDCB;

	private GFButton GIGJPDDLAFF;

	private Text DCLHIBHKHKB;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private SuperGridScrollerController CMKMNMPAKDE;

	private BgScrollHelper PIDFNONKNAN;

	private Button GMDIKMGMOOP;

	private PPLMNIGMNKK ADDKIFNONCJ;

	private readonly List<uint> OBCCFMOIHMP = new List<uint>();

	private int NEBBAOFNJNH = -1;

	private int NAECDLFKEGI = -1;

	private LDEKHMNHICJ IOHNHKINLJE;

	private readonly List<EKFINBAECJB> NMADCNHILHG = new List<EKFINBAECJB>();

	private EBIJFFDHIGA OINGEAGOEFI;

	private CJMJBDHBCNK JKBFEMDFPDI;

	private JCFFAFKNLBB LIGLPPABCNJ;

	private TweenerCore<Vector3, Vector3, VectorOptions> NPCHHNHDMCO;

	private Tweener DNFGFNJHNFF;

	private EKFINBAECJB KFENNIENHFB()
	{
		foreach (EKFINBAECJB item in NMADCNHILHG)
		{
			if (item.JGHOMMNALCB == NAECDLFKEGI)
			{
				return item;
			}
		}
		return null;
	}

	private void PLPAJEHLGFB(int JFDBEBMJNEE, LoopGridViewItem FJBGLHBOJJI)
	{
		if (FJBGLHBOJJI.DMLAAAJAFLL is EKFINBAECJB eKFINBAECJB)
		{
			uint num = OBCCFMOIHMP.get_Item(JFDBEBMJNEE);
			LDEKHMNHICJ dataById = LKPKEOCIFAI.DBHJCKNNKKC.GetDataById(num);
			eKFINBAECJB.PKBKGFGNFBL((dataById, ADDKIFNONCJ.PFINJNBFBFG));
			eKFINBAECJB.EDAMEKHKCFC(JFDBEBMJNEE);
			eKFINBAECJB.OOBMAFNFHCM();
			if (IOHNHKINLJE != null)
			{
				bool fFCOPOCHOGL = eKFINBAECJB.CEGHOMEANGG().DHKHKODMHFB == IOHNHKINLJE.DHKHKODMHFB && JFDBEBMJNEE != NAECDLFKEGI;
				eKFINBAECJB.DEPMLNAEOHB(fFCOPOCHOGL);
			}
			eKFINBAECJB.NKKEJDKGIKJ(JFDBEBMJNEE == NAECDLFKEGI);
		}
	}

	private void GIEOBPPMBMK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GMDIKMGMOOP.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
	}

	private void LFPKAMKDNLC(EKFINBAECJB OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI != null && !IHCCBBPKKLG())
		{
			int num = OIAPNLFMIFI.JGHOMMNALCB;
			if (NAECDLFKEGI == num)
			{
				LoggerHelper.Error("尝试选中已选中的Tab!!");
			}
			else if (num >= 0 && num < OBCCFMOIHMP.Count)
			{
				EGOHICFILGN(OIAPNLFMIFI);
				NEBBAOFNJNH = NAECDLFKEGI;
				NAECDLFKEGI = num;
				FMCAHELBHNJ(OIAPNLFMIFI);
			}
		}
	}

	public FEBHFDNKIDM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	protected override void HEKGDJBHLCE()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)checked(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xBB*/;
	}

	protected override void CADMIGPKNIM()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (sbyte)/*Error near IL_0002: ldloc 3 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xBB*/;
	}

	private void FNDPOPNPFMI(LoopGridViewItem FJBGLHBOJJI)
	{
		EKFINBAECJB eKFINBAECJB = new EKFINBAECJB(FJBGLHBOJJI.HEBBAPGFALO);
		eKFINBAECJB.JPPFKIJODAG(LFPKAMKDNLC);
		FJBGLHBOJJI.DMLAAAJAFLL = eKFINBAECJB;
		NMADCNHILHG.Add(eKFINBAECJB);
	}

	protected override void FALCDMCOLAO()
	{
		if (NPCHHNHDMCO != null)
		{
			UITweenManager.KIGGLBFMIML(NPCHHNHDMCO);
			NPCHHNHDMCO = null;
		}
		if (DNFGFNJHNFF != null)
		{
			UITweenManager.KIGGLBFMIML(DNFGFNJHNFF);
			DNFGFNJHNFF = null;
		}
		CMKMNMPAKDE.NENPBJGEFNC();
		CMKMNMPAKDE.FNDPOPNPFMI = null;
		CMKMNMPAKDE.PLPAJEHLGFB = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(1802u, GIEOBPPMBMK);
		NAECDLFKEGI = -1;
		NEBBAOFNJNH = -1;
		foreach (EKFINBAECJB item in NMADCNHILHG)
		{
			item.GCOIBHGFMOC();
		}
		NMADCNHILHG.Clear();
		OBCCFMOIHMP.Clear();
		JKBFEMDFPDI.GCOIBHGFMOC();
		base.FALCDMCOLAO();
	}

	private void AEEILKBIADE(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		CGECMKLPJAO();
		int jFDBEBMJNEE = LEMEGFGHHAB();
		CMKMNMPAKDE.CHMBEHKCGJE(jFDBEBMJNEE);
		CMKMNMPAKDE.HCGEOCMKBIB();
	}

	[CompilerGenerated]
	private void AHIMBOFLJIE(bool FMDHHEJLPML)
	{
		LHBCDAODAKN();
	}

	protected override void CGECMKLPJAO()
	{
		uint num = ADDKIFNONCJ.PHFCPKNENHD;
		ELNKOHHDJII dataById = LKPKEOCIFAI.NJALCOALAOC.GetDataById(num);
		if (dataById != null)
		{
			DCLHIBHKHKB.text = dataById.KPFGHFMGOMD.EFBNCCHMFCE;
			bool eCACABAAFDJ = Singleton<NBEEPPJNIOP>.Instance.CCKBLIOKMFD(num);
			HCCCMKBBEIF.gameObject.BOCNBCKMHOI(eCACABAAFDJ);
			IOHNHKINLJE = Singleton<NBEEPPJNIOP>.Instance.BEIHDKPBNJD(ADDKIFNONCJ.PFINJNBFBFG, ADDKIFNONCJ.PHFCPKNENHD);
			JKBFEMDFPDI.OOBMAFNFHCM();
			OBCCFMOIHMP.Clear();
			OBCCFMOIHMP.AddRange(dataById.PFDFBLLGMIF);
			OBCCFMOIHMP.Sort();
			CMKMNMPAKDE.FHFAPLPACHG(OBCCFMOIHMP.Count);
			CMKMNMPAKDE.OOBMAFNFHCM();
		}
	}

	private void OONPCFFJLGJ(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void IGIDLPMAELI(Vector2 IHOCPHIEBCH, int FBLOLLOFEGM)
	{
		if (NPCHHNHDMCO != null)
		{
			UITweenManager.KIGGLBFMIML(NPCHHNHDMCO);
			NPCHHNHDMCO = null;
		}
		if (DNFGFNJHNFF != null)
		{
			UITweenManager.KIGGLBFMIML(DNFGFNJHNFF);
			DNFGFNJHNFF = null;
		}
		CMKMNMPAKDE.LIENBGFOBEN();
		DNFGFNJHNFF = CMKMNMPAKDE.OEHKGIICFEE(FBLOLLOFEGM);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		NEBBAOFNJNH = -1;
		NAECDLFKEGI = -1;
		OABCBKACBDC oABCBKACBDC = OABCBKACBDC.ActivityPazzleStage;
		CDPIKJODCFN.CJOBGLMBHBN hPEBKADCKGA = Singleton<NAPNGFEDADM>.Instance.DKBLOCMJINJ(ADDKIFNONCJ.LLGOKCKNIAB);
		uint iHPOKEPBKPG = Singleton<NAPNGFEDADM>.Instance.ICFLMLPCGLO(oABCBKACBDC, ADDKIFNONCJ.LLGOKCKNIAB, hPEBKADCKGA);
		uint nJEEJDIOPKA = 2u;
		CPCHHGOFGPK.ALFGLFCAOLK(MJNHLHOIFMD, ADDKIFNONCJ.LLGOKCKNIAB, nJEEJDIOPKA, (uint)oABCBKACBDC, iHPOKEPBKPG);
		CMKMNMPAKDE.FNDPOPNPFMI = FNDPOPNPFMI;
		CMKMNMPAKDE.PLPAJEHLGFB = PLPAJEHLGFB;
		GMDIKMGMOOP.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
		Singleton<MessageSystemEx>.Instance.AddListener(1802u, GIEOBPPMBMK);
		uint eMOAEIIAJCD = ADDKIFNONCJ.PHFCPKNENHD;
		uint lCHBIFICKIB = ADDKIFNONCJ.DMNBCJNPHAK;
		uint oILOCBFJNAI = ADDKIFNONCJ.DCDKMMAOHKO;
		OINGEAGOEFI = new EBIJFFDHIGA(lCHBIFICKIB, oILOCBFJNAI, eMOAEIIAJCD);
		JKBFEMDFPDI.PKBKGFGNFBL(OINGEAGOEFI);
	}

	[CompilerGenerated]
	private void OPAFEHCOKIC()
	{
		LHBCDAODAKN();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		CGECMKLPJAO();
		int jFDBEBMJNEE = LEMEGFGHHAB();
		CMKMNMPAKDE.CHMBEHKCGJE(jFDBEBMJNEE);
		CMKMNMPAKDE.HCGEOCMKBIB();
	}

	private void LHBCDAODAKN()
	{
		if (NPCHHNHDMCO != null)
		{
			UITweenManager.KIGGLBFMIML(NPCHHNHDMCO);
			NPCHHNHDMCO = null;
		}
		if (DNFGFNJHNFF != null)
		{
			UITweenManager.KIGGLBFMIML(DNFGFNJHNFF);
			DNFGFNJHNFF = null;
		}
		DNFGFNJHNFF = CMKMNMPAKDE.CLKJNOICLFK();
		int nAECDLFKEGI = NAECDLFKEGI;
		NAECDLFKEGI = -1;
		CMKMNMPAKDE.OOBMAFNFHCM(nAECDLFKEGI);
	}

	private void AHKCPGGFOPC(GameObject PJIBLJBPEAO)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1393u, null);
		GMDIKMGMOOP.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
	}

	private int LEMEGFGHHAB()
	{
		if (IOHNHKINLJE == null)
		{
			return 0;
		}
		for (int i = 0; i < OBCCFMOIHMP.Count; i++)
		{
			if (OBCCFMOIHMP.get_Item(i) == IOHNHKINLJE.DHKHKODMHFB)
			{
				return i;
			}
		}
		return OBCCFMOIHMP.Count - 1;
	}

	private bool IHCCBBPKKLG()
	{
		return Singleton<MGAKAMGODCN>.Instance.GCBGJNMEKEH(ADDKIFNONCJ.PFINJNBFBFG, () =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		});
	}

	private void FMCAHELBHNJ(EKFINBAECJB OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.AFEFBLCNOHI() == null)
		{
			LoggerHelper.Error("stageData is null!");
			return;
		}
		LDEKHMNHICJ lDEKHMNHICJ = OIAPNLFMIFI.CEGHOMEANGG();
		if (lDEKHMNHICJ == null)
		{
			LoggerHelper.Error("stageData is null!");
			return;
		}
		LIGLPPABCNJ.PKBKGFGNFBL(ADDKIFNONCJ.PFINJNBFBFG, ADDKIFNONCJ.DMNBCJNPHAK, lDEKHMNHICJ.DHKHKODMHFB);
		FKBLBPKCFMH.MEGDCOIDKJF(119, (bool FMDHHEJLPML) =>
		{
			LHBCDAODAKN();
		}, JAEMDMDODPI: true, LIGLPPABCNJ);
		CMKMNMPAKDE.OOBMAFNFHCM(NEBBAOFNJNH);
		CMKMNMPAKDE.OOBMAFNFHCM(NAECDLFKEGI);
		IGIDLPMAELI(OIAPNLFMIFI.MEEDMDMIPFM.transform.localPosition, OIAPNLFMIFI.JGHOMMNALCB);
	}

	private void CJFNKOGCCOK()
	{
		if (!IHCCBBPKKLG())
		{
			PJILJEEGLJP.NIGEHPMMCGI lCHDHKPOFMB = new PJILJEEGLJP.NIGEHPMMCGI(OINGEAGOEFI);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStageProgressRewardDialog, lCHDHKPOFMB);
		}
	}

	protected override void INBCAKGPCNG()
	{
		base.INBCAKGPCNG();
		LuaBindingNew componentInChildren = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = componentInChildren.GMBACJEEACH<Text>("mText_Name");
		GMDIKMGMOOP = componentInChildren.GMBACJEEACH<Button>("mBtn_BattleClose");
		GIGJPDDLAFF = componentInChildren.GMBACJEEACH<GFButton>("mBtn_GrpList");
		NLHEFBAELJH = componentInChildren.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = componentInChildren.GMBACJEEACH<Button>("mBtn_BtnHome");
		HCCCMKBBEIF = componentInChildren.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		FNPNENMNDCB = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_ProgressReward");
		CMKMNMPAKDE = componentInChildren.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		JKBFEMDFPDI = new CJMJBDHBCNK(FNPNENMNDCB);
		JKBFEMDFPDI.KFEHMMKEJLO(CJFNKOGCCOK);
		LIGLPPABCNJ = new JCFFAFKNLBB();
		ADDKIFNONCJ = (PPLMNIGMNKK)MMCIMBBDCPD.CEGOMBCLFEM;
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = OONPCFFJLGJ;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = AEEILKBIADE;
		MHCKECCEIAH.DCCGIKDBLPO(GMDIKMGMOOP).onClick = AHKCPGGFOPC;
		MHCKECCEIAH.DCCGIKDBLPO(GIGJPDDLAFF).onClick = AHKCPGGFOPC;
	}

	private void EGOHICFILGN(EKFINBAECJB OIAPNLFMIFI)
	{
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.JIIIBLICHJO();
		if (mCCHHLJGDBF != null && mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == 586)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(mCCHHLJGDBF);
			LHBCDAODAKN();
		}
	}
}
