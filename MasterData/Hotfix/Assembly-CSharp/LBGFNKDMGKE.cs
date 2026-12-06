using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using WXB;
using XLua.LuaUiBind;

public class LBGFNKDMGKE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class JAHJJBFGOCP
	{
		public LBGFNKDMGKE _003C_003E4__this;

		public NCFIPKOINPJ item;

		public JAHJJBFGOCP()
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

		internal void AEOIBNEOCPD(int ret)
		{
			if (ret == -1000001)
			{
				_003C_003E4__this.IFDOLALENLD();
				_003C_003E4__this.BEDLBIDPNCB = item.JGHOMMNALCB;
				_003C_003E4__this.IKHILLPJINN = (uint)item.JHLALPEHAJA.IHCHOJFOAAJ;
				ALMDPHINCBM eCNCGICGDGO = Singleton<BPFIACAHPME>.Instance.NHOCJENHNGK((uint)item.JHLALPEHAJA.IHCHOJFOAAJ);
				item.CNOJEBGJKCK(eCNCGICGDGO);
				item.NKKEJDKGIKJ(GFDABLKFBKG: true);
				_003C_003E4__this.IJCJPNJAIMN = item;
				_003C_003E4__this.ELNKNPFNOGC(item);
				_003C_003E4__this.ODLLPDKKPCO(item);
				_003C_003E4__this.NHDHMPIHHDA.NFENBNCLNCP();
			}
			_003C_003E4__this.HJEDLAKFEPN = true;
		}
	}

	private IPBIAMNDLFH NHDHMPIHHDA;

	private List<ALMDPHINCBM> OCHKKNFCPCL = new List<ALMDPHINCBM>();

	private ALMDPHINCBM MBCIAKOMHFP;

	private uint IKHILLPJINN;

	private NCFIPKOINPJ IJCJPNJAIMN;

	private int BEDLBIDPNCB = -1;

	private bool HJEDLAKFEPN = true;

	private const float FOBHAPMCCEJ = 0.5f;

	private float JPPPDAFKHPK = -0.5f;

	private bool PKJGNOLOEAG;

	private AJKNCHEJGEA LLLMAEJGGMD;

	private List<MPCAEBJJGFD> GMCMNBJPDAC = new List<MPCAEBJJGFD>();

	private LuaBindingNew EBPOFLJGDIC;

	private Animator EOBHELMIIEL;

	private Button AHNOOAFFHDD;

	private Button INEGNHDAGEO;

	private Button LCDBGDDPBOK;

	private ScrollListChild PNCGHFIDPEC;

	private RectTransform POFMFFFKCCF;

	private VirtualList ELNIFPGLPPO;

	private SuperGridScrollerController PBFOAHEKHPH;

	private Text BNKGODPBAEC;

	private SymbolText JNIFLDMOINM;

	private Text MLLMGNLPKAF;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private Text AEAEMNGPIFA;

	private Text MDPHBEDHNFI;

	private RectTransform FFILPKPMCIB;

	private RectTransform MKLLFHOCHEB;

	private RectTransform GDIHIGHALCP;

	private RectTransform OBOEPKHJEBJ;

	private RectTransform FADLIAOMDFA;

	private RectTransform BBJBJCKAMIL;

	private Button FHLOAEECOAM;

	private Button KEMBODFIGIC;

	private RectTransform KBLNGHNAPPD;

	private Button GNDFPJKMCKC;

	private Scrollbar PFNCIPJLOJK;

	private Text MNEPKPFCIKA;

	private SymbolTextEvent NDGCAAAHHCN;

	private RectTransform DIAJNKLELBB;

	private RectTransform LCGFNGDEALC;

	private RectTransform KPAAFCNOPKL;

	private RectTransform IBFHHIKPOPG;

	private RectTransform OLBIPKJNFNH;

	private GFButton JFNKMPCHCGI;

	private Animator IPJHPFOHMKH;

	private Button DLGIJCBELIG;

	private RectTransform LCJBOPKNICI;

	private ScrollListChild FBINIAKODIG;

	private RectTransform MKHIDAGGAKH;

	private Text LHBGDMAEFDN;

	private Text FJEAONFIMDO;

	private RectTransform BALKOEBCOJL;

	private RectTransform EBICMFDCEFC;

	private UIEmptyClickHelper NCALBMOAGLI;

	private MNOBPFMDNOB HNFHNEMOLBF => NHDHMPIHHDA.HNFHNEMOLBF;

	private void ELNKNPFNOGC(NCFIPKOINPJ OIAPNLFMIFI)
	{
		if (!(MLLNNPOCEDM == null) && OIAPNLFMIFI != null && !OIAPNLFMIFI.FBBDKLOMGJA())
		{
			OIAPNLFMIFI.IMLCGPFBBMJ(LBPHALIGJNP: true);
		}
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		if (LLLMAEJGGMD != null)
		{
			LLLMAEJGGMD.OFCHJEBIIKP();
			LLLMAEJGGMD = null;
		}
	}

	private List<ALMDPHINCBM> ECKPIPNKCHB()
	{
		return Singleton<BPFIACAHPME>.Instance.PCJKOPCIGGJ(HNFHNEMOLBF);
	}

	private void AGFAGCHLBPB(MNOBPFMDNOB EIGKOBLENEM)
	{
		PBFOAHEKHPH.CHMBEHKCGJE(0, IBNEEGGFFAD: false);
		FLGKMBHJNCN();
		HIIEDIHPJJN();
		BGJNGHCHGLC();
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(FHLOAEECOAM).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(KEMBODFIGIC).onClick = FFIHABJCMFF;
		MHCKECCEIAH.DCCGIKDBLPO(GNDFPJKMCKC).onClick = EFDJGKKOAAA;
		MHCKECCEIAH.DCCGIKDBLPO(INEGNHDAGEO).onClick = OJCCDAKGFGH;
		MHCKECCEIAH.DCCGIKDBLPO(LCDBGDDPBOK).onClick = BECKCELCNCG;
		MHCKECCEIAH.DCCGIKDBLPO(AHNOOAFFHDD).onClick = OJIHMLCDPGG;
		MHCKECCEIAH.DCCGIKDBLPO(DLGIJCBELIG).onClick = DDBHKMCIAFC;
		MHCKECCEIAH.DCCGIKDBLPO(JFNKMPCHCGI).onClick = NJLGBKHLIEO;
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, OONLPLPJHMF FDMMKGKDJHI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < GMCMNBJPDAC.Count && FDMMKGKDJHI.DMLAAAJAFLL is MJHJCPICCOD mJHJCPICCOD)
		{
			MPCAEBJJGFD mPCAEBJJGFD = GMCMNBJPDAC.get_Item(JFDBEBMJNEE);
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(mPCAEBJJGFD.IMJMMNPMIEH);
			int iNBEPFFJIJG = mPCAEBJJGFD.INBEPFFJIJG;
			if (oIJFLKHENML.PAPJDGEPNMB == LGKMAACCKOO.Stamina.GetHashCode())
			{
				mJHJCPICCOD.AGBIEHDPONB(oIJFLKHENML, iNBEPFFJIJG, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
				mJHJCPICCOD.FJMNGEOGJKF(MBCIAKOMHFP.JAOENJACNJC > 0);
			}
			else
			{
				mJHJCPICCOD.OEFDOBHINHI((uint)mPCAEBJJGFD.IMJMMNPMIEH, iNBEPFFJIJG, 0L);
				mJHJCPICCOD.FJMNGEOGJKF(MBCIAKOMHFP.JAOENJACNJC > 0);
			}
		}
	}

	[CompilerGenerated]
	private void OBNAMCLDLJH(object BPHHALPPCME)
	{
		List<uint> list = new List<uint>();
		foreach (ALMDPHINCBM item in OCHKKNFCPCL)
		{
			if (item.DGHKDPIENPC != 1)
			{
				continue;
			}
			if (item.NOPGNEDPOFJ)
			{
				if (item.JAOENJACNJC == 1)
				{
					list.Add((uint)item.IHCHOJFOAAJ);
				}
			}
			else
			{
				list.Add((uint)item.IHCHOJFOAAJ);
			}
		}
		HJEDLAKFEPN = false;
		Singleton<BPFIACAHPME>.Instance.OFIDPJFMFDH(list.ToArray(), (int FBALCCPOKGO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error near IL_0002: Not a type handle*/;
			}
			if (/*Error near IL_001d: Stack underflow*/ >= /*Error near IL_001d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_001d: Metadata token must be either a methoddef, memberref or methodspec*/;
		});
	}

	private void IBIJIFIECBJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.PGLIFEADPLM.ToString() == "Mails")
		{
			FLGKMBHJNCN();
			NHDHMPIHHDA.NFENBNCLNCP();
		}
	}

	private void OJCCDAKGFGH(GameObject PJIBLJBPEAO)
	{
		if (!HJEDLAKFEPN || MBCIAKOMHFP == null)
		{
			return;
		}
		if (MBCIAKOMHFP.COICNIOPOCG)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(60052));
			return;
		}
		bool flag = false;
		List<uint> list = new List<uint>();
		List<MPCAEBJJGFD> list2 = MBCIAKOMHFP.KGJBGDBKDCO();
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		foreach (MPCAEBJJGFD item in list2)
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(item.IMJMMNPMIEH);
			long num = oIJFLKHENML.MIBCGNGAJNJ;
			if (num == 0L || (num > 0 && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < num))
			{
				flag = true;
			}
			if (dictionary.ContainsKey((uint)item.IMJMMNPMIEH))
			{
				dictionary.get_Item((uint)item.IMJMMNPMIEH) += (uint)item.INBEPFFJIJG;
			}
			else
			{
				dictionary.Add((uint)item.IMJMMNPMIEH, (uint)item.INBEPFFJIJG);
			}
			dictionary2.Add(item.IMJMMNPMIEH, (int)dictionary.get_Item((uint)item.IMJMMNPMIEH));
			if ((MBCIAKOMHFP.HCMGLKPJBFK == 3001 || MBCIAKOMHFP.HCMGLKPJBFK == 2107 || MBCIAKOMHFP.HCMGLKPJBFK == 93001) && oIJFLKHENML.PAPJDGEPNMB == LGKMAACCKOO.Giftpick.GetHashCode())
			{
				for (int i = 0; i < item.INBEPFFJIJG; i++)
				{
					list.Add((uint)item.IMJMMNPMIEH);
				}
			}
		}
		if (!flag)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(60052));
		}
		else
		{
			if (Singleton<KPCJJPMADCP>.Instance.LKHHJPNPPCF(dictionary2, 0, JHCNPDJBJLA: true))
			{
				return;
			}
			if (list.Count > 0)
			{
				GGPDEHLKGJJ gGPDEHLKGJJ = new GGPDEHLKGJJ();
				for (int j = 0; j < list.Count; j++)
				{
					PPHIKOMMHJB pPHIKOMMHJB = new PPHIKOMMHJB();
					pPHIKOMMHJB.HFECNFHCGGM = list.get_Item(j);
					pPHIKOMMHJB.BAGOAGCKDPI = false;
					pPHIKOMMHJB.CBLHHMLLKCE = j + 1;
					gGPDEHLKGJJ.LFMDPFKOOMA.Add(pPHIKOMMHJB);
				}
				CBLGHACLOKH.KFOOOLHCLCN(IKHILLPJINN, PIJJFCKMIAC);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattlePassRewardBoxDialog, gGPDEHLKGJJ);
			}
			else
			{
				HJEDLAKFEPN = false;
				Singleton<BPFIACAHPME>.Instance.LNPGEHJBIDL(IKHILLPJINN, null, (int FBALCCPOKGO) =>
				{
					PIJJFCKMIAC(FBALCCPOKGO);
					NHDHMPIHHDA.NFENBNCLNCP();
					HJEDLAKFEPN = true;
				});
			}
		}
	}

	private void BGJNGHCHGLC()
	{
		if (HNFHNEMOLBF == MNOBPFMDNOB.Collect)
		{
			MNEPKPFCIKA.text = $"/{LKPKEOCIFAI.NFHGNKKDPII.ECFJJLPCOKE}";
		}
		else
		{
			MNEPKPFCIKA.text = $"/{LKPKEOCIFAI.NFHGNKKDPII.JJPHDHBBFDD + LKPKEOCIFAI.NFHGNKKDPII.IPEAKBACPEH}";
		}
	}

	private void HFJFMFKGOBP()
	{
		if (!MBCIAKOMHFP.LCHOCBLOBMK())
		{
			HNPDKPBBNJF.EJIOKCJNFOL(INEGNHDAGEO, !MBCIAKOMHFP.MDKPJFNHADN);
			if (MBCIAKOMHFP.MDKPJFNHADN)
			{
				HNPDKPBBNJF.EJIOKCJNFOL(BBJBJCKAMIL, JLDANEKNAAH: false);
			}
			else if (!MBCIAKOMHFP.MMHKPEPPICO())
			{
				HNPDKPBBNJF.EJIOKCJNFOL(KBLNGHNAPPD, JLDANEKNAAH: true);
				HNPDKPBBNJF.EJIOKCJNFOL(FFILPKPMCIB, JLDANEKNAAH: false);
			}
			else
			{
				BBJBJCKAMIL.gameObject.KLCJCELOAKB(MBCIAKOMHFP.NOPGNEDPOFJ && MBCIAKOMHFP.JAOENJACNJC == 1);
				if (MBCIAKOMHFP.JAOENJACNJC == 0 && MBCIAKOMHFP.NOPGNEDPOFJ)
				{
					HNPDKPBBNJF.EJIOKCJNFOL(KBLNGHNAPPD, JLDANEKNAAH: false);
					HNPDKPBBNJF.EJIOKCJNFOL(FFILPKPMCIB, JLDANEKNAAH: true);
				}
				else
				{
					HNPDKPBBNJF.EJIOKCJNFOL(KBLNGHNAPPD, JLDANEKNAAH: true);
					HNPDKPBBNJF.EJIOKCJNFOL(FFILPKPMCIB, JLDANEKNAAH: false);
				}
			}
			HNPDKPBBNJF.EJIOKCJNFOL(OLBIPKJNFNH, MBCIAKOMHFP.FFNNLKDOCHN());
		}
		else
		{
			HNPDKPBBNJF.EJIOKCJNFOL(BBJBJCKAMIL, JLDANEKNAAH: false);
			HNPDKPBBNJF.EJIOKCJNFOL(KBLNGHNAPPD, JLDANEKNAAH: false);
			HNPDKPBBNJF.EJIOKCJNFOL(FFILPKPMCIB, JLDANEKNAAH: false);
			HNPDKPBBNJF.EJIOKCJNFOL(OLBIPKJNFNH, JLDANEKNAAH: true);
		}
		IPJHPFOHMKH.SetBool("Bool", MBCIAKOMHFP.LCHOCBLOBMK());
		LJKAONNAMOB lJKAONNAMOB = LKPKEOCIFAI.FJHELPGOLFH(MBCIAKOMHFP.LCHOCBLOBMK() ? 199004 : 199003);
		if (lJKAONNAMOB != null)
		{
			LHBGDMAEFDN.text = lJKAONNAMOB.EIMFKKINHMG.EFBNCCHMFCE;
		}
	}

	private void EFDJGKKOAAA(GameObject PJIBLJBPEAO)
	{
		if (!HJEDLAKFEPN)
		{
			return;
		}
		ALMDPHINCBM aLMDPHINCBM = Singleton<BPFIACAHPME>.Instance.NHOCJENHNGK(IKHILLPJINN);
		if (aLMDPHINCBM == null || (aLMDPHINCBM.NOPGNEDPOFJ && aLMDPHINCBM.JAOENJACNJC == 0))
		{
			return;
		}
		uint[] cJNGNFKPNBF = new uint[1] { IKHILLPJINN };
		HJEDLAKFEPN = false;
		Singleton<BPFIACAHPME>.Instance.OFIDPJFMFDH(cJNGNFKPNBF, (int FBALCCPOKGO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error near IL_0002: Not a type handle*/;
			}
			if (/*Error near IL_001d: Stack underflow*/ >= /*Error near IL_001d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_001d: Metadata token must be either a methoddef, memberref or methodspec*/;
		});
	}

	private void KCMEFLEMPGL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(60051), HOMJKCMHFCE.OEFJKLGKDEC(60050), MessageBox.MNHIMMPCGOE.eMidBtn, (object)null, (MessageBoxAction)((object BPHHALPPCME) =>
		{
			FLGKMBHJNCN();
		}), (MessageBoxAction)null, 0);
	}

	private int OPPEDEJLOLG()
	{
		if (HNFHNEMOLBF == MNOBPFMDNOB.Mail)
		{
			return 60070;
		}
		return 199008;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		NKMKAMAAGBN();
		EAIELJDFLDI();
		PEFEECLIDJG();
		CPMLPAGEAJO();
		GADLMICDGFB();
		BGJNGHCHGLC();
	}

	private void DDBHKMCIAFC(GameObject BPNAMLNEDMJ)
	{
		EGKKJLGHMMA(!PKJGNOLOEAG);
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		IAHKININOHI(KOIOGLNOFPH: true);
	}

	private void HHBJKLHFGCL(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= OCHKKNFCPCL.Count || !(OIAPNLFMIFI.DMLAAAJAFLL is NCFIPKOINPJ nCFIPKOINPJ))
		{
			return;
		}
		ALMDPHINCBM aLMDPHINCBM = OCHKKNFCPCL.get_Item(JFDBEBMJNEE);
		nCFIPKOINPJ.PKBKGFGNFBL(JFDBEBMJNEE, aLMDPHINCBM, DNNLNFLEMFD);
		nCFIPKOINPJ.NKKEJDKGIKJ(JFDBEBMJNEE == BEDLBIDPNCB);
		if (!aLMDPHINCBM.COICNIOPOCG)
		{
			if (BEDLBIDPNCB == -1)
			{
				BEDLBIDPNCB = JFDBEBMJNEE;
				DNNLNFLEMFD(nCFIPKOINPJ);
			}
			else if (BEDLBIDPNCB == JFDBEBMJNEE)
			{
				IJCJPNJAIMN = nCFIPKOINPJ;
			}
		}
	}

	private void NMKEHOLDLMF()
	{
		if (LLLMAEJGGMD != null)
		{
			LLLMAEJGGMD.OFCHJEBIIKP();
			LLLMAEJGGMD = null;
		}
		if (!MBCIAKOMHFP.LCHOCBLOBMK())
		{
			LLLMAEJGGMD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
			{
				BNKGODPBAEC.text = MBCIAKOMHFP.CACOKALFJDF;
			}, null, -1);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		IAHKININOHI(KOIOGLNOFPH: true);
		BEDLBIDPNCB = -1;
		MBCIAKOMHFP = null;
		IFDOLALENLD();
		OCHKKNFCPCL.Clear();
		if (LLLMAEJGGMD != null)
		{
			LLLMAEJGGMD.OFCHJEBIIKP();
			LLLMAEJGGMD = null;
		}
		NHDHMPIHHDA.GCOIBHGFMOC();
		NHDHMPIHHDA = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(290004u, EOOJGEHEFLK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(260000u, IBIJIFIECBJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(290000u, KCMEFLEMPGL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(290005u, PDNANFHEOMB);
	}

	private bool NOEDDCIHMAO()
	{
		foreach (ALMDPHINCBM item in OCHKKNFCPCL)
		{
			if (item.DGHKDPIENPC == 1)
			{
				if (!item.NOPGNEDPOFJ)
				{
					return true;
				}
				if (item.JAOENJACNJC == 1)
				{
					return true;
				}
			}
		}
		return false;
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

	protected override void HEKGDJBHLCE()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ < -58)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Invalid branch target*/;
	}

	[CompilerGenerated]
	private void PFELCGMJAGE(int FBALCCPOKGO)
	{
		PBFOAHEKHPH.OOBMAFNFHCM();
		HJEDLAKFEPN = true;
	}

	private void FLGKMBHJNCN()
	{
		BEDLBIDPNCB = -1;
		IFDOLALENLD();
		OCHKKNFCPCL = ECKPIPNKCHB();
		IJCJPNJAIMN = null;
		PBFOAHEKHPH.NDHGHLJMJKB = OCHKKNFCPCL.Count;
		BNKGODPBAEC.text = string.Empty;
		if (OCHKKNFCPCL.Count > 0)
		{
			ALMDPHINCBM aLMDPHINCBM = OCHKKNFCPCL.get_Item(0);
			if (aLMDPHINCBM.HJJDJGBFOGA)
			{
				PBFOAHEKHPH.OOBMAFNFHCM();
			}
			else
			{
				HJEDLAKFEPN = false;
				Singleton<BPFIACAHPME>.Instance.PHPOIGPLBBA((uint)aLMDPHINCBM.IHCHOJFOAAJ, (int FBALCCPOKGO) =>
				{
					PBFOAHEKHPH.OOBMAFNFHCM();
					HJEDLAKFEPN = true;
				});
			}
		}
		else
		{
			PBFOAHEKHPH.OOBMAFNFHCM();
		}
		PFNCIPJLOJK.value = 1f;
		GDIHIGHALCP.gameObject.KLCJCELOAKB(OCHKKNFCPCL.Count > 0);
		OBOEPKHJEBJ.gameObject.KLCJCELOAKB(OCHKKNFCPCL.Count <= 0);
		ALECGJNLLNK.text = OCHKKNFCPCL.Count.ToString();
		IAHKININOHI();
	}

	protected override void CADMIGPKNIM()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ < -58)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Invalid branch target*/;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
		IAHKININOHI(KOIOGLNOFPH: true);
	}

	private void PIJJFCKMIAC(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(IMJPFNEEIJE);
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			IMJPFNEEIJE();
			NHDHMPIHHDA.NFENBNCLNCP();
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		AHNOOAFFHDD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Left3Item");
		INEGNHDAGEO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_PowerUp");
		LCDBGDDPBOK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Right3Item");
		PNCGHFIDPEC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mContent_Item");
		POFMFFFKCCF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mContent_Material");
		ELNIFPGLPPO = EBPOFLJGDIC.GMBACJEEACH<VirtualList>("mList_Item");
		PBFOAHEKHPH = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mList_Material");
		BNKGODPBAEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CountDown");
		JNIFLDMOINM = EBPOFLJGDIC.GMBACJEEACH<SymbolText>("mText_Description");
		MLLMGNLPKAF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MailName");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		FFILPKPMCIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CanReceive");
		MKLLFHOCHEB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Line");
		GDIHIGHALCP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MailList");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		FADLIAOMDFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reward");
		BBJBJCKAMIL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UnLocked");
		FHLOAEECOAM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BackItem");
		KEMBODFIGIC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_HomeItem");
		KBLNGHNAPPD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Delete");
		GNDFPJKMCKC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Delete");
		PFNCIPJLOJK = EBPOFLJGDIC.GMBACJEEACH<Scrollbar>("mScrollbar_Material");
		MNEPKPFCIKA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumAll");
		NDGCAAAHHCN = EBPOFLJGDIC.GMBACJEEACH<SymbolTextEvent>("mTextEvent_DescriptionEvent");
		DIAJNKLELBB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MailListGrid");
		LCGFNGDEALC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MailContentGrid");
		KPAAFCNOPKL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MailRewardGrid");
		IBFHHIKPOPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PsContentBind");
		OLBIPKJNFNH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Collect");
		JFNKMPCHCGI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Collect");
		IPJHPFOHMKH = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Collect");
		DLGIJCBELIG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Details");
		LCJBOPKNICI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Tips");
		FBINIAKODIG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScroll_Tab");
		MKHIDAGGAKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAction");
		LHBGDMAEFDN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Collect");
		FJEAONFIMDO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_None");
		BALKOEBCOJL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_IconMail");
		EBICMFDCEFC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_IconCollect");
		NCALBMOAGLI = EBPOFLJGDIC.GMBACJEEACH<UIEmptyClickHelper>("mClickHelper_Tips");
	}

	private void NKMKAMAAGBN()
	{
		NHDHMPIHHDA = new IPBIAMNDLFH(FBINIAKODIG);
		NHDHMPIHHDA.FGIOAOKNIGC(MNOBPFMDNOB.Mail);
		NHDHMPIHHDA.JMBIMIDECAE(JANJCJEIHJC);
		NHDHMPIHHDA.AIJGFJCAJHB(NBNHIFEDPLG);
	}

	private void IFDOLALENLD()
	{
		if (IJCJPNJAIMN != null)
		{
			IJCJPNJAIMN.NKKEJDKGIKJ(GFDABLKFBKG: false);
		}
		IJCJPNJAIMN = null;
	}

	private void HIIEDIHPJJN()
	{
		MKHIDAGGAKH.KJKHOEOBEPE(HNFHNEMOLBF == MNOBPFMDNOB.Mail);
		BALKOEBCOJL.KJKHOEOBEPE(HNFHNEMOLBF == MNOBPFMDNOB.Mail);
		EBICMFDCEFC.KJKHOEOBEPE(HNFHNEMOLBF == MNOBPFMDNOB.Collect);
		DLGIJCBELIG.KJKHOEOBEPE(HNFHNEMOLBF == MNOBPFMDNOB.Mail);
		if (LKPKEOCIFAI.FJHELPGOLFH(OPPEDEJLOLG()) != null)
		{
			FJEAONFIMDO.text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(OPPEDEJLOLG())?.EIMFKKINHMG);
		}
		else
		{
			FJEAONFIMDO.text = "None";
		}
	}

	private void EGKKJLGHMMA(bool IDJOLHPECMD)
	{
		if (PKJGNOLOEAG != IDJOLHPECMD)
		{
			PKJGNOLOEAG = IDJOLHPECMD;
			LCJBOPKNICI.gameObject.GetComponent<Animator>()?.SetTrigger(PKJGNOLOEAG ? "FadeIn" : "FadeOut");
			NCALBMOAGLI.KJKHOEOBEPE(PKJGNOLOEAG);
		}
	}

	[CompilerGenerated]
	private void GMELFNJAIEE(int FBALCCPOKGO)
	{
		PIJJFCKMIAC(FBALCCPOKGO);
		NHDHMPIHHDA.NFENBNCLNCP();
		HJEDLAKFEPN = true;
	}

	[CompilerGenerated]
	private void MPEOBCFBMKM(object BPHHALPPCME)
	{
		FLGKMBHJNCN();
	}

	private OONLPLPJHMF IMEGMNLEKDE()
	{
		Transform transform = PNCGHFIDPEC.GHHMGPGKEBD();
		MJHJCPICCOD dMLAAAJAFLL = new MJHJCPICCOD(transform);
		return new OONLPLPJHMF
		{
			DNGMPHCIJAM = transform.gameObject,
			DMLAAAJAFLL = dMLAAAJAFLL
		};
	}

	private void LBILOJEICCF(LoopGridViewItem OIAPNLFMIFI)
	{
		NCFIPKOINPJ iMBDBDFDNLH = new NCFIPKOINPJ(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void EOOJGEHEFLK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		switch ((int)/*Error near IL_0016: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		case 0:
			/*Error: Invalid branch target*/;
		case 1:
			/*Error: Invalid branch target*/;
		case 2:
			/*Error: Invalid branch target*/;
		}
	}

	private void LDEAPGGOEGN()
	{
		if (PKJGNOLOEAG)
		{
			EGKKJLGHMMA(IDJOLHPECMD: false);
		}
	}

	private void NBNHIFEDPLG(MNOBPFMDNOB IEILGMKCPBD)
	{
		AGFAGCHLBPB(IEILGMKCPBD);
	}

	private bool JANJCJEIHJC(MNOBPFMDNOB IEILGMKCPBD)
	{
		if (HNFHNEMOLBF == IEILGMKCPBD)
		{
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private void IAKNBMPGLDP(object BPHHALPPCME)
	{
		BNKGODPBAEC.text = MBCIAKOMHFP.CACOKALFJDF;
	}

	private void DNNLNFLEMFD(NCFIPKOINPJ OIAPNLFMIFI)
	{
		JAHJJBFGOCP CS_0024_003C_003E8__locals26 = new JAHJJBFGOCP();
		CS_0024_003C_003E8__locals26._003C_003E4__this = this;
		CS_0024_003C_003E8__locals26.item = OIAPNLFMIFI;
		if (CS_0024_003C_003E8__locals26.item.JHLALPEHAJA.HJJDJGBFOGA)
		{
			IFDOLALENLD();
			BEDLBIDPNCB = CS_0024_003C_003E8__locals26.item.JGHOMMNALCB;
			IKHILLPJINN = (uint)CS_0024_003C_003E8__locals26.item.JHLALPEHAJA.IHCHOJFOAAJ;
			CS_0024_003C_003E8__locals26.item.NKKEJDKGIKJ(GFDABLKFBKG: true);
			IJCJPNJAIMN = CS_0024_003C_003E8__locals26.item;
			ELNKNPFNOGC(CS_0024_003C_003E8__locals26.item);
			ODLLPDKKPCO(CS_0024_003C_003E8__locals26.item);
			NHDHMPIHHDA.NFENBNCLNCP();
			return;
		}
		HJEDLAKFEPN = false;
		Singleton<BPFIACAHPME>.Instance.PHPOIGPLBBA((uint)CS_0024_003C_003E8__locals26.item.JHLALPEHAJA.IHCHOJFOAAJ, (int ret) =>
		{
			if (ret == -1000001)
			{
				CS_0024_003C_003E8__locals26._003C_003E4__this.IFDOLALENLD();
				CS_0024_003C_003E8__locals26._003C_003E4__this.BEDLBIDPNCB = CS_0024_003C_003E8__locals26.item.JGHOMMNALCB;
				CS_0024_003C_003E8__locals26._003C_003E4__this.IKHILLPJINN = (uint)CS_0024_003C_003E8__locals26.item.JHLALPEHAJA.IHCHOJFOAAJ;
				ALMDPHINCBM eCNCGICGDGO = Singleton<BPFIACAHPME>.Instance.NHOCJENHNGK((uint)CS_0024_003C_003E8__locals26.item.JHLALPEHAJA.IHCHOJFOAAJ);
				CS_0024_003C_003E8__locals26.item.CNOJEBGJKCK(eCNCGICGDGO);
				CS_0024_003C_003E8__locals26.item.NKKEJDKGIKJ(GFDABLKFBKG: true);
				CS_0024_003C_003E8__locals26._003C_003E4__this.IJCJPNJAIMN = CS_0024_003C_003E8__locals26.item;
				CS_0024_003C_003E8__locals26._003C_003E4__this.ELNKNPFNOGC(CS_0024_003C_003E8__locals26.item);
				CS_0024_003C_003E8__locals26._003C_003E4__this.ODLLPDKKPCO(CS_0024_003C_003E8__locals26.item);
				CS_0024_003C_003E8__locals26._003C_003E4__this.NHDHMPIHHDA.NFENBNCLNCP();
			}
			CS_0024_003C_003E8__locals26._003C_003E4__this.HJEDLAKFEPN = true;
		});
	}

	[CompilerGenerated]
	private void DCMJDHAEEJP(int FBALCCPOKGO)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Not a type handle*/;
		}
		if (/*Error near IL_001d: Stack underflow*/ >= /*Error near IL_001d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_001d: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	private void NJLGBKHLIEO(GameObject BPNAMLNEDMJ)
	{
		if (Time.realtimeSinceStartup - JPPPDAFKHPK < 0.5f)
		{
			return;
		}
		JPPPDAFKHPK = Time.realtimeSinceStartup;
		if (MBCIAKOMHFP == null)
		{
			return;
		}
		if (MBCIAKOMHFP.LCHOCBLOBMK())
		{
			if (Singleton<BPFIACAHPME>.Instance.MBBNKPOKAAK())
			{
				PDOCNHDPILG.MEHAAEBGLAJ(199006);
				return;
			}
		}
		else if (Singleton<BPFIACAHPME>.Instance.EODANJBENPN())
		{
			PDOCNHDPILG.MEHAAEBGLAJ(199005);
			return;
		}
		Singleton<BPFIACAHPME>.Instance.BBHMHEGGPMN(IKHILLPJINN, !MBCIAKOMHFP.LCHOCBLOBMK());
	}

	private void GADLMICDGFB()
	{
		HJEDLAKFEPN = true;
		BEDLBIDPNCB = -1;
		OCHKKNFCPCL = ECKPIPNKCHB();
		PBFOAHEKHPH.NDHGHLJMJKB = OCHKKNFCPCL.Count;
		PBFOAHEKHPH.OOBMAFNFHCM();
		GDIHIGHALCP.gameObject.KLCJCELOAKB(OCHKKNFCPCL.Count > 0);
		OBOEPKHJEBJ.gameObject.KLCJCELOAKB(OCHKKNFCPCL.Count <= 0);
		ALECGJNLLNK.text = OCHKKNFCPCL.Count.ToString();
	}

	private void OJIHMLCDPGG(GameObject PJIBLJBPEAO)
	{
		if (!HJEDLAKFEPN)
		{
			return;
		}
		if (NOEDDCIHMAO())
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(60003), HOMJKCMHFCE.OEFJKLGKDEC(60004), MessageBox.MNHIMMPCGOE.eNone, (object)null, (MessageBoxAction)((object BPHHALPPCME) =>
			{
				List<uint> list = new List<uint>();
				foreach (ALMDPHINCBM item in OCHKKNFCPCL)
				{
					if (item.DGHKDPIENPC == 1)
					{
						if (item.NOPGNEDPOFJ)
						{
							if (item.JAOENJACNJC == 1)
							{
								list.Add((uint)item.IHCHOJFOAAJ);
							}
						}
						else
						{
							list.Add((uint)item.IHCHOJFOAAJ);
						}
					}
				}
				HJEDLAKFEPN = false;
				Singleton<BPFIACAHPME>.Instance.OFIDPJFMFDH(list.ToArray(), (int FBALCCPOKGO) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error near IL_0002: Not a type handle*/;
					}
					if (/*Error near IL_001d: Stack underflow*/ >= /*Error near IL_001d: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_001d: Metadata token must be either a methoddef, memberref or methodspec*/;
				});
			}), (MessageBoxAction)null, 0);
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(60057));
		}
	}

	public LBGFNKDMGKE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	private void IMJPFNEEIJE()
	{
		if (MBCIAKOMHFP.COICNIOPOCG)
		{
			PBFOAHEKHPH.CHMBEHKCGJE(0, IBNEEGGFFAD: false);
			FLGKMBHJNCN();
			return;
		}
		MBCIAKOMHFP = Singleton<BPFIACAHPME>.Instance.NHOCJENHNGK(IKHILLPJINN);
		IJCJPNJAIMN.CNOJEBGJKCK(MBCIAKOMHFP);
		ELNKNPFNOGC(IJCJPNJAIMN);
		ODLLPDKKPCO(IJCJPNJAIMN);
	}

	[CompilerGenerated]
	private void FEBKEBGGKNC(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			if (Singleton<BPFIACAHPME>.Instance.HEJEEAPONCC().Count == 0)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(60056));
			}
			else
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(FLGKMBHJNCN);
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
		}
		NHDHMPIHHDA.NFENBNCLNCP();
		HJEDLAKFEPN = true;
	}

	[CompilerGenerated]
	private void OCFBFNOEKDG(int FBALCCPOKGO)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Not a type handle*/;
		}
		if (/*Error near IL_001d: Stack underflow*/ >= /*Error near IL_001d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_001d: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	private void FFIHABJCMFF(GameObject PJIBLJBPEAO)
	{
		if (HJEDLAKFEPN)
		{
			Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
		}
	}

	private void BECKCELCNCG(GameObject PJIBLJBPEAO)
	{
		if (!HJEDLAKFEPN)
		{
			return;
		}
		HJEDLAKFEPN = false;
		Singleton<BPFIACAHPME>.Instance.HMFDABAIKNN((int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				if (Singleton<BPFIACAHPME>.Instance.HEJEEAPONCC().Count == 0)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(60056));
				}
				else
				{
					PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(FLGKMBHJNCN);
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
				}
			}
			NHDHMPIHHDA.NFENBNCLNCP();
			HJEDLAKFEPN = true;
		});
	}

	private void IAHKININOHI(bool KOIOGLNOFPH = false)
	{
		EGKKJLGHMMA(IDJOLHPECMD: false);
	}

	private void ODLLPDKKPCO(NCFIPKOINPJ OIAPNLFMIFI)
	{
		MBCIAKOMHFP = OIAPNLFMIFI.JHLALPEHAJA;
		MDPHBEDHNFI.text = MBCIAKOMHFP.FGEANDDHBBM;
		JNIFLDMOINM.text = MBCIAKOMHFP.FCMKJABEDAA;
		AEAEMNGPIFA.text = MBCIAKOMHFP.LLAJEFFFNCD;
		BNKGODPBAEC.text = (MBCIAKOMHFP.LCHOCBLOBMK() ? "" : MBCIAKOMHFP.CACOKALFJDF);
		MLLMGNLPKAF.text = MBCIAKOMHFP.GIMFCCCJFAN;
		NDGCAAAHHCN.PFMOFIBAPNO(MBCIAKOMHFP.PKOEKOJIIGL);
		NDGCAAAHHCN.EEOAEHHPBKD(MBCIAKOMHFP.PGBLDKNGFDJ);
		NMKEHOLDLMF();
		List<MPCAEBJJGFD> list = MBCIAKOMHFP.KGJBGDBKDCO();
		GMCMNBJPDAC.Clear();
		foreach (MPCAEBJJGFD item in list)
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(item.IMJMMNPMIEH);
			if (LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(oIJFLKHENML.PAPJDGEPNMB).HIOLAOAHEHF == 0)
			{
				int iNBEPFFJIJG = item.INBEPFFJIJG;
				for (int i = 0; i < iNBEPFFJIJG; i++)
				{
					GMCMNBJPDAC.Add(new MPCAEBJJGFD
					{
						IMJMMNPMIEH = item.IMJMMNPMIEH,
						INBEPFFJIJG = 1
					});
				}
			}
			else
			{
				GMCMNBJPDAC.Add(item);
			}
		}
		FADLIAOMDFA.GetComponent<LayoutElement>().ignoreLayout = GMCMNBJPDAC.Count == 0;
		HNPDKPBBNJF.EJIOKCJNFOL(FADLIAOMDFA, list.Count > 0);
		ELNIFPGLPPO.NDHGHLJMJKB = GMCMNBJPDAC.Count;
		ELNIFPGLPPO.OOBMAFNFHCM();
		EOBHELMIIEL.SetTrigger("Switch");
		HFJFMFKGOBP();
		IAHKININOHI();
	}

	private void CPMLPAGEAJO()
	{
		SuperGridScrollerController pBFOAHEKHPH = PBFOAHEKHPH;
		pBFOAHEKHPH.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(pBFOAHEKHPH.FNDPOPNPFMI, new Action<LoopGridViewItem>(LBILOJEICCF));
		SuperGridScrollerController pBFOAHEKHPH2 = PBFOAHEKHPH;
		pBFOAHEKHPH2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(pBFOAHEKHPH2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(HHBJKLHFGCL));
		ELNIFPGLPPO.itemProvider = IMEGMNLEKDE;
		ELNIFPGLPPO.itemRenderer = IBKHNIKNMJB;
		NCALBMOAGLI.CLDHMDLKHHP(LDEAPGGOEGN);
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		if (HJEDLAKFEPN)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
	}

	private void PEFEECLIDJG()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(290004u, EOOJGEHEFLK);
		Singleton<MessageSystemEx>.Instance.AddListener(260000u, IBIJIFIECBJ);
		Singleton<MessageSystemEx>.Instance.AddListener(290000u, KCMEFLEMPGL);
		Singleton<MessageSystemEx>.Instance.AddListener(290005u, PDNANFHEOMB);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void PDNANFHEOMB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		switch ((int)/*Error near IL_0016: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		case 0:
			/*Error: Invalid branch target*/;
		case 1:
			/*Error: Invalid branch target*/;
		case 2:
			/*Error: Invalid branch target*/;
		}
	}
}
