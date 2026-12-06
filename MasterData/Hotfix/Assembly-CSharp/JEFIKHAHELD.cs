using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JEFIKHAHELD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class MLBIMOAHPFF
	{
		public Vector3 deltaPos;

		public JEFIKHAHELD _003C_003E4__this;

		public MLBIMOAHPFF()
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

		internal void JOCOHIDMBOB()
		{
			UITweenManager.LCEIHKKFAJM(_003C_003E4__this.NNOPGIEGMPN, _003C_003E4__this.NNOPGIEGMPN.localPosition, deltaPos, 0.8f, () =>
			{
				_003C_003E4__this.MNKKBCOADOF.movementType = ScrollRect.MovementType.Elastic;
			}, Ease.OutCubic);
		}
	}

	[CompilerGenerated]
	private sealed class ILEAHBANLBJ
	{
		public Vector3 deltaPos;

		public JEFIKHAHELD _003C_003E4__this;

		internal void NCCGBICFDIO()
		{
			UITweenManager.LCEIHKKFAJM(_003C_003E4__this.NNOPGIEGMPN, _003C_003E4__this.NNOPGIEGMPN.localPosition, deltaPos, 0.8f, null, Ease.OutCubic);
		}

		public ILEAHBANLBJ()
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
	private sealed class OALJOPHHFKL
	{
		public bool isUnlockOfDifficulty1;

		public JEFIKHAHELD _003C_003E4__this;

		public OALJOPHHFKL()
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

		internal void CDCNNDPFINJ(object obj)
		{
			_003C_003E4__this.BDPIGGDOLMI.SetBool("UnLocked", isUnlockOfDifficulty1);
		}
	}

	[CompilerGenerated]
	private sealed class PECGOILLPDE
	{
		public bool isUnlockOfDifficulty2;

		public JEFIKHAHELD _003C_003E4__this;

		internal void CKPJAOLKFLI(object obj)
		{
			_003C_003E4__this.BEFCEEDLHJO.SetBool("UnLocked", isUnlockOfDifficulty2);
		}

		public PECGOILLPDE()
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

	private uint EOKKEJFALAJ;

	private uint GHIMGEHGKFB;

	private uint OLKKOBBKJHK;

	private uint MDGMBFOFPGL;

	private uint HPBJMNILNKA;

	private Dictionary<uint, GLMODAAAOHM> KPCNJJDNGEM = new Dictionary<uint, GLMODAAAOHM>();

	private GLMODAAAOHM BIEBGDNCECP;

	private string ENIFMLDMMPI = "_ChapterNewUnlockRedPointKey_";

	private uint GHAKKGHIOOI;

	private bool PCBOBHFDMAN;

	private bool KOBJKFPOPFB;

	private bool HCLBJNDHMPL;

	private float ILIHBMBKMAK;

	private MPMAFBLGAIJ ACECHABGADF;

	private uint HPOCMCCPGLA;

	private bool NFNLBNEDAFK = true;

	private float JMLNEOIMHDG;

	private ELFHGMIKNKC OKPEMBMHCDF;

	private ELFHGMIKNKC OLLKKNNEPBO;

	private MCMAIMLKOCP OHAAPFJNKMC;

	private uint[] IJIDMJJCANC;

	private List<AMNCOLGCLID> CHGMEMAANFC = new List<AMNCOLGCLID>();

	private CKIEDPPKGOA EJLIIOAIEDH;

	private bool OPMKILEGAIL;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform PIFNBHOHFHJ;

	private RectTransform DMIKCECDGDC;

	private Text PEDIPHJIJFI;

	private Text ICKGFLAIPBJ;

	private Text GDBPLBKAJGP;

	private Text FPEEIBOAPIJ;

	private GFButton GJFKJBCODGE;

	private Animator KNLOEPNJDIK;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private GFButton HLMJDFGILIO;

	private Button JIJFBPOCODN;

	private Image FDICMEEPPGO;

	private GFButton NGKJADAJGNH;

	private RectTransform NNOPGIEGMPN;

	private RectTransform EGIEPGNJBLH;

	private BgScrollHelper PIDFNONKNAN;

	private ScrollRect MNKKBCOADOF;

	private RectTransform KJKAMEKDEBF;

	private RectTransform GNMDEMAPHGN;

	private Text LMBHCBGDEGI;

	private Image PECOHJBOCGA;

	private Text GKKAJKLLHJB;

	private RectTransform HDNOCBKKKCH;

	private RectTransform FADLIAOMDFA;

	private GFButton FFMKONOGMHJ;

	private Image PEIJGHAGHEH;

	private CanvasGroup PAFEGIPLCBN;

	private GFButton JODMKEBBKFA;

	private RectTransform HMFCJOEIOIM;

	private Text HFOFFGELEEF;

	private Text PBNALMNMEMM;

	private GFButton NJGMHJCBGPN;

	private GFButton HKPJMOHGEAF;

	private Animator BDPIGGDOLMI;

	private Animator BEFCEEDLHJO;

	private RectTransform CJPOOFMFHDF;

	private RectTransform CEAJEBOGHNH;

	private RectTransform AKOMAJEHGJJ;

	private Button GMDIKMGMOOP;

	private RectTransform POMMBMKFGKD;

	private RectTransform KOKLIGFLFDA;

	private RectTransform MGMPCHPDDLL;

	private RectTransform HPLCJNDIFHB;

	private unsafe uint MADNJGCAPDB
	{
		get
		{
			_ = *(double*)(nint)/*Error near IL_0001: Stack underflow*/;
			/*Error near IL_0001: Unknown opcode: 0xAF*/;
		}
		set
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAF*/;
		}
	}

	private unsafe uint GKOAPIEPFFD
	{
		get
		{
			_ = *(double*)(nint)/*Error near IL_0001: Stack underflow*/;
			/*Error near IL_0001: Unknown opcode: 0xAE*/;
		}
		set
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private void DBBEFPDCBHD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (Singleton<KOOODOBOGBA>.Instance.OPNPKKBKBJG())
		{
			HCLBJNDHMPL = false;
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
			{
				HCLBJNDHMPL = true;
				HMFCJOEIOIM.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			}, EGNEOBEKBEO: true, KGLOKKNMGBF: false, null, null, DBINMACLOFB.Panel);
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
		else
		{
			HMFCJOEIOIM.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
	}

	protected override void MHEEICBDOEE()
	{
		base.FALCDMCOLAO();
		OOGAPINONJL();
		NKMPMKEDGGJ();
	}

	private void DNBBEIKFFEO()
	{
		UIRedPointWatcher.FNHOIPPPNIL(HDNOCBKKKCH, "Main/Chapters/Chapter/Reward");
		GMDIKMGMOOP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		EJLIIOAIEDH = new CKIEDPPKGOA(POMMBMKFGKD);
		EJLIIOAIEDH.EGPJBLEJBEO(MICCPHFKNAO);
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = FNPEFJKOMKG;
		MHCKECCEIAH.DCCGIKDBLPO(JODMKEBBKFA).onClick = GAJHAOBNJHD;
		MHCKECCEIAH.DCCGIKDBLPO(GMDIKMGMOOP).onClick = GAJHAOBNJHD;
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = CFDDNGDEHAC;
		MHCKECCEIAH.DCCGIKDBLPO(GJFKJBCODGE).onClick = IMIBENHPHMI;
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = IMIBENHPHMI;
		MHCKECCEIAH.DCCGIKDBLPO(HLMJDFGILIO).onClick = JKIAOOGDKGN;
		MHCKECCEIAH.DCCGIKDBLPO(JIJFBPOCODN).onClick = ELGCNDJLEPH;
		MHCKECCEIAH.DCCGIKDBLPO(NJGMHJCBGPN).onClick = GKEMFHIKMGD;
		MHCKECCEIAH.DCCGIKDBLPO(HKPJMOHGEAF).onClick = MNABACLAKPG;
		FGJBANIBOHB();
	}

	[CompilerGenerated]
	private void KILOAONOFDD()
	{
		AAPFBEOIBGE();
	}

	private void EJKAFENPAED()
	{
		int count = Singleton<ANLAMDLLMCM>.Instance.CNFOJIADBDA(EOKKEJFALAJ).Count;
		int num = Singleton<ANLAMDLLMCM>.Instance.KBBJNLFKJOG(EOKKEJFALAJ);
		FPEEIBOAPIJ.text = num + "/" + count * HLKODPCMKNO.OGJEJOEIJCB;
		GKKAJKLLHJB.text = string.Concat(num);
		PBNALMNMEMM.text = "/" + count * HLKODPCMKNO.OGJEJOEIJCB;
		GEGAOBODHOE();
	}

	private void FGOAPHEFFMO()
	{
		AOJIEKDCFFN aOJIEKDCFFN = new AOJIEKDCFFN();
		aOJIEKDCFFN.HLGOBEKGCCA = EOKKEJFALAJ;
		aOJIEKDCFFN.BJPGIAFPLDC = false;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoryChapterRewardlDialogV2, aOJIEKDCFFN);
	}

	private void FBJMIPPOLGO(OJKLJBHFLLF LJFHMANBFNC, CNIHEGJDDHA DOIHOGIHGIF, HNOIJIAPLAD PLIAKPIMEOB)
	{
		FKBLBPKCFMH.NOADJCCNJBJ(EOKKEJFALAJ, 563, PLIAKPIMEOB, LJFHMANBFNC, DOIHOGIHGIF, Singleton<ANLAMDLLMCM>.Instance.EGPBMIHPMAH(DOIHOGIHGIF.IHCHOJFOAAJ), (bool HFBMPMPJPHE) =>
		{
			if (HFBMPMPJPHE)
			{
				KOBJKFPOPFB = false;
				PCBOBHFDMAN = false;
				HEIOIBOCHLK();
			}
			else
			{
				KOBJKFPOPFB = false;
				NFNLBNEDAFK = false;
				HEIOIBOCHLK();
				NFNLBNEDAFK = true;
				OOJLEKALKEG();
			}
		}, JAEMDMDODPI: true);
	}

	private void JPNOPOCODEK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1104u, ACFFMDCIHEP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1411u, DBBEFPDCBHD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(10016u, KJHHLACPEDH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(10018u, PFFDIGKPOIJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1802u, OFHCNBPGOEJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1105u, AEPIBJBLBOK);
	}

	private void KCDMJANGECA()
	{
		uint num = Singleton<ANLAMDLLMCM>.Instance.MFOOKHGNMPH(EOKKEJFALAJ);
		CJPOOFMFHDF.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		if (num == 1)
		{
			CJPOOFMFHDF.GetComponent<Animator>().SetInteger("Switch", 0);
		}
		else
		{
			CJPOOFMFHDF.GetComponent<Animator>().SetInteger("Switch", 1);
		}
	}

	private void PFFDIGKPOIJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HMFCJOEIOIM.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
	}

	private void MICCPHFKNAO(GameObject PJIBLJBPEAO)
	{
		DBGBILEOFDF.KEMMMEJEIFG lCHDHKPOFMB = new DBGBILEOFDF.KEMMMEJEIFG
		{
			JBNLGMDCFFI = EOKKEJFALAJ
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoryChapterHeroDialog, lCHDHKPOFMB);
	}

	private void GKEMFHIKMGD(GameObject PJIBLJBPEAO)
	{
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(EOKKEJFALAJ);
		if (dataById == null)
		{
			return;
		}
		AAINJJBBNDM aAINJJBBNDM = Singleton<ANLAMDLLMCM>.Instance.CPBDEJODHNC(dataById, 1u);
		if (aAINJJBBNDM != null)
		{
			string text = MHCKECCEIAH.DDJAFONMJDC(aAINJJBBNDM.AKJFLNJEBCF);
			if (text.Length > 0)
			{
				PDOCNHDPILG.DLPJCGHFIBL(text);
			}
			else if (EOKKEJFALAJ != aAINJJBBNDM.IHCHOJFOAAJ)
			{
				EOKKEJFALAJ = aAINJJBBNDM.IHCHOJFOAAJ;
				GHIMGEHGKFB = (uint)HLKODPCMKNO.FABGEBBEBHI((int)EOKKEJFALAJ);
				MADNJGCAPDB = ((EOKKEJFALAJ == GKOAPIEPFFD) ? MADNJGCAPDB : 0u);
				GKOAPIEPFFD = EOKKEJFALAJ;
				PIDFNONKNAN.enabled = false;
				PCBOBHFDMAN = false;
				KOBJKFPOPFB = false;
				BIEBGDNCECP = null;
				KNLOEPNJDIK.SetTrigger("Previous");
				MNKKBCOADOF.velocity = Vector2.zero;
				HEIOIBOCHLK();
				Singleton<MessageSystemEx>.Instance.SendMessage(1909u, null);
			}
		}
	}

	private void ACADKMODJAD()
	{
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(EOKKEJFALAJ);
		FDICMEEPPGO.sprite = APCFNMEIDEM.ENIJPOIBCBK(dataById.GIMDECGEJFN);
		if (!PIDFNONKNAN.enabled)
		{
			PIDFNONKNAN.enabled = true;
			PIDFNONKNAN.HPDBDPIAAIJ(HNCOOLDLPDC: true);
		}
	}

	private void FGJBANIBOHB()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1104u, ACFFMDCIHEP);
		Singleton<MessageSystemEx>.Instance.AddListener(1411u, DBBEFPDCBHD);
		Singleton<MessageSystemEx>.Instance.AddListener(10016u, KJHHLACPEDH);
		Singleton<MessageSystemEx>.Instance.AddListener(10018u, PFFDIGKPOIJ);
		Singleton<MessageSystemEx>.Instance.AddListener(1802u, OFHCNBPGOEJ);
		Singleton<MessageSystemEx>.Instance.AddListener(1105u, AEPIBJBLBOK);
	}

	private void LIKJIACGDCM()
	{
		NKMPMKEDGGJ();
		MessageBox.KMAIKLFCPGD(HOMJKCMHFCE.OEFJKLGKDEC(270144), (object ACCGGGPIHAM) =>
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
		}, null, MessageBox.MNHIMMPCGOE.eMidBtn);
	}

	private void OFHJIGPFODK(CNIHEGJDDHA LAPECPONGPF, CNIHEGJDDHA NHLLDNKMFMG)
	{
		double num = (double)ILIHBMBKMAK * LKPKEOCIFAI.NFHGNKKDPII.OFDGNHENHMC * 2.0;
		float num2 = NHLLDNKMFMG.GKMELDANOLP.x - LAPECPONGPF.GKMELDANOLP.x;
		PIFNBHOHFHJ.sizeDelta = new Vector2((float)((double)num2 + num), 0f);
	}

	private void DDHNCGOFEIO()
	{
		bool flag = Singleton<ANLAMDLLMCM>.Instance.IPBECCCBJOO(EOKKEJFALAJ);
		EJLIIOAIEDH.EBBFHGMABCH(flag);
		KOKLIGFLFDA.KJKHOEOBEPE(flag);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + ENIFMLDMMPI + EOKKEJFALAJ, 0);
		if (EOKKEJFALAJ != 0)
		{
			ACADKMODJAD();
			KPBHHDCFEFK();
			NKAOAEGNLFJ();
			EJKAFENPAED();
			PPBBKKPLMDP();
			HKGCKPDAKCA();
			if (NFNLBNEDAFK)
			{
				KGPPODCPOOP();
			}
			NBNHIFEDPLG();
			DHIBDIGFJIF();
			KCDMJANGECA();
		}
		DMHGKCKPCJF();
	}

	[CompilerGenerated]
	private void BKFHNCHFKDD(object DMLAAAJAFLL)
	{
		LIKJIACGDCM();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		EJLIIOAIEDH.MHEEICBDOEE();
		JPNOPOCODEK();
		OOGAPINONJL();
		if (OKPEMBMHCDF != null)
		{
			OKPEMBMHCDF.OFCHJEBIIKP();
		}
		if (OLLKKNNEPBO != null)
		{
			OLLKKNNEPBO.OFCHJEBIIKP();
		}
		NKMPMKEDGGJ();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		HEIOIBOCHLK();
		if (Singleton<ANLAMDLLMCM>.Instance.EABJPFAKDGC && Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(596))
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIStoryChapterPanel);
		}
		OPMKILEGAIL = false;
	}

	private void DMHGKCKPCJF()
	{
		NKMPMKEDGGJ();
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(EOKKEJFALAJ);
		if (dataById == null || dataById.PFINJNBFBFG == 0)
		{
			return;
		}
		FIIHKPPPKLA dataById2 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById.PFINJNBFBFG, ignoreEmpty: true);
		if (dataById2 == null)
		{
			return;
		}
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= dataById2.ONICPOLHFEP)
		{
			LIKJIACGDCM();
			return;
		}
		OHAAPFJNKMC = Singleton<GIFAMAJJIJH>.Instance.JFAHMKEFADA(dataById2.ONICPOLHFEP, (object DMLAAAJAFLL) =>
		{
			LIKJIACGDCM();
		});
	}

	private void FNPEFJKOMKG(GameObject PJIBLJBPEAO)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1393u, null);
		GMDIKMGMOOP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		MDGMBFOFPGL = 0u;
		HPBJMNILNKA = 0u;
		GKOAPIEPFFD = 0u;
		ENGADFKMDHK();
	}

	private void ACFFMDCIHEP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MAIFJPCNBGP();
		PPBBKKPLMDP();
		EJKAFENPAED();
		OOJLEKALKEG();
	}

	[CompilerGenerated]
	private void KKNNICHPKOP()
	{
		MNKKBCOADOF.movementType = ScrollRect.MovementType.Elastic;
	}

	private void CFDDNGDEHAC(GameObject PJIBLJBPEAO)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1393u, null);
		MDGMBFOFPGL = 0u;
		HPBJMNILNKA = 0u;
		GKOAPIEPFFD = 0u;
		GMDIKMGMOOP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
	}

	private void PPBBKKPLMDP()
	{
		if (NNOPGIEGMPN == null || KOBJKFPOPFB)
		{
			return;
		}
		foreach (KeyValuePair<uint, GLMODAAAOHM> item in KPCNJJDNGEM)
		{
			GLMODAAAOHM value = item.Value;
			if (value.JAEFHOENKDA != null)
			{
				value.JAEFHOENKDA.GBCCALHEJPD(NMBFAHLNFFF: false);
			}
			if (value.IPOHCNEOJCO != null)
			{
				value.IPOHCNEOJCO.GBCCALHEJPD(NMBFAHLNFFF: false);
			}
		}
		foreach (KeyValuePair<uint, GLMODAAAOHM> item2 in KPCNJJDNGEM)
		{
			GLMODAAAOHM value2 = item2.Value;
			if (value2.DLMPLBKPLHF == null)
			{
				continue;
			}
			for (int i = 0; i < value2.DLMPLBKPLHF.FHGHOBHELNK.Count; i++)
			{
				GLMODAAAOHM gLMODAAAOHM = KIGIGGGAMDF(value2.DLMPLBKPLHF.FHGHOBHELNK[i]);
				if (gLMODAAAOHM == null)
				{
					continue;
				}
				if (value2.DLMPLBKPLHF.IEMMBILBLIH == 2)
				{
					if (value2.DLMPLBKPLHF.LBEDCAADOGB() && gLMODAAAOHM.DLMPLBKPLHF.FGHFNPGKKFM())
					{
						AMNCOLGCLID aMNCOLGCLID = null;
						if (gLMODAAAOHM.IPOHCNEOJCO != null)
						{
							aMNCOLGCLID = gLMODAAAOHM.IPOHCNEOJCO;
							aMNCOLGCLID.GBCCALHEJPD(NMBFAHLNFFF: true);
						}
						else
						{
							aMNCOLGCLID = (gLMODAAAOHM.IPOHCNEOJCO = new AMNCOLGCLID(gLMODAAAOHM.OHFHGEIBEFP));
							CHGMEMAANFC.Add(aMNCOLGCLID);
						}
						Vector3 localPosition = gLMODAAAOHM.OHFHGEIBEFP.localPosition;
						localPosition.x += gLMODAAAOHM.OHFHGEIBEFP.GetComponent<RectTransform>().sizeDelta.x;
						Vector3 localPosition2 = value2.OHFHGEIBEFP.localPosition;
						gLMODAAAOHM.NKICCIJLMBM(localPosition, localPosition2);
					}
					else
					{
						AMNCOLGCLID aMNCOLGCLID3 = null;
						if (gLMODAAAOHM.JAEFHOENKDA != null)
						{
							aMNCOLGCLID3 = gLMODAAAOHM.JAEFHOENKDA;
							aMNCOLGCLID3.GBCCALHEJPD(NMBFAHLNFFF: true);
						}
						else
						{
							aMNCOLGCLID3 = (gLMODAAAOHM.JAEFHOENKDA = new AMNCOLGCLID(gLMODAAAOHM.OHFHGEIBEFP));
							CHGMEMAANFC.Add(aMNCOLGCLID3);
						}
						Vector3 localPosition3 = gLMODAAAOHM.OHFHGEIBEFP.localPosition;
						localPosition3.x += gLMODAAAOHM.OHFHGEIBEFP.GetComponent<RectTransform>().sizeDelta.x;
						Vector3 zero = Vector3.zero;
						if (!value2.DLMPLBKPLHF.HJHNKAMINNI)
						{
							zero = value2.OHFHGEIBEFP.localPosition;
						}
						else
						{
							GLMODAAAOHM gLMODAAAOHM2 = value2.ABNHPANKMDI;
							while (gLMODAAAOHM2.DLMPLBKPLHF.HJHNKAMINNI)
							{
								gLMODAAAOHM2 = gLMODAAAOHM2.ABNHPANKMDI;
							}
							zero = gLMODAAAOHM2.OHFHGEIBEFP.localPosition;
						}
						gLMODAAAOHM.KCKMOHCANIL(localPosition3, zero);
					}
					value2.EDCPAHMMPKP(value2.IGEOKNILOCF);
				}
				else if (value2.DLMPLBKPLHF.IEMMBILBLIH != 1)
				{
					_ = value2.DLMPLBKPLHF.IEMMBILBLIH;
					_ = 3;
				}
			}
		}
		KOBJKFPOPFB = true;
	}

	private void ENGADFKMDHK()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIStoryChapterPanel);
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		EJKAFENPAED();
		DHIBDIGFJIF();
		if (OPMKILEGAIL)
		{
			OPMKILEGAIL = false;
			DDHNCGOFEIO();
			NKAOAEGNLFJ();
		}
	}

	private void OOGAPINONJL()
	{
		foreach (KeyValuePair<uint, GLMODAAAOHM> item in KPCNJJDNGEM)
		{
			item.Value.MHEEICBDOEE();
		}
		KPCNJJDNGEM.Clear();
		for (int i = 0; i < CHGMEMAANFC.Count; i++)
		{
			CHGMEMAANFC.get_Item(i).MHEEICBDOEE();
		}
		CHGMEMAANFC.Clear();
	}

	private void AEPIBJBLBOK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OPMKILEGAIL = true;
	}

	private void MAIFJPCNBGP()
	{
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Chapters/Chapter/Reward");
	}

	private GLMODAAAOHM KIGIGGGAMDF(uint IHCHOJFOAAJ)
	{
		foreach (KeyValuePair<uint, GLMODAAAOHM> item in KPCNJJDNGEM)
		{
			if (item.Value.DLMPLBKPLHF != null && item.Value.DLMPLBKPLHF.IHCHOJFOAAJ == IHCHOJFOAAJ)
			{
				return item.Value;
			}
		}
		return null;
	}

	private void KPBHHDCFEFK()
	{
		CNIHEGJDDHA cNIHEGJDDHA = HOMJKCMHFCE.EMLOPPOHFDH(EOKKEJFALAJ);
		if (cNIHEGJDDHA == null)
		{
			NGKJADAJGNH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			return;
		}
		bool eCACABAAFDJ = Singleton<ANLAMDLLMCM>.Instance.CJLBGANBOBI(cNIHEGJDDHA.AKLDKDNDKIP);
		NGKJADAJGNH.gameObject.JMHGAPHAOEO(eCACABAAFDJ);
	}

	private void DHIBDIGFJIF()
	{
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(EOKKEJFALAJ);
		if (dataById == null)
		{
			return;
		}
		AAINJJBBNDM aAINJJBBNDM = Singleton<ANLAMDLLMCM>.Instance.CPBDEJODHNC(dataById, 1u);
		if (aAINJJBBNDM == null)
		{
			NJGMHJCBGPN.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
		else
		{
			OALJOPHHFKL CS_0024_003C_003E8__locals9 = new OALJOPHHFKL();
			CS_0024_003C_003E8__locals9._003C_003E4__this = this;
			NJGMHJCBGPN.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			CS_0024_003C_003E8__locals9.isUnlockOfDifficulty1 = Singleton<ANLAMDLLMCM>.Instance.JHIENMAPIJD(aAINJJBBNDM.IHCHOJFOAAJ);
			if (OKPEMBMHCDF != null)
			{
				OKPEMBMHCDF.OFCHJEBIIKP();
			}
			OKPEMBMHCDF = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(5, (object obj) =>
			{
				CS_0024_003C_003E8__locals9._003C_003E4__this.BDPIGGDOLMI.SetBool("UnLocked", CS_0024_003C_003E8__locals9.isUnlockOfDifficulty1);
			});
			NJGMHJCBGPN.interactable = dataById.LLCFCPHDLLG != 1;
			NJGMHJCBGPN.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			bool flag = Singleton<ANLAMDLLMCM>.Instance.JDOCHIBBGDP(aAINJJBBNDM.IHCHOJFOAAJ) != 0;
			bool flag2 = Singleton<ANLAMDLLMCM>.Instance.BEGHKJJJLPE(aAINJJBBNDM.IHCHOJFOAAJ) != 0;
			CEAJEBOGHNH.gameObject.JMHGAPHAOEO(CS_0024_003C_003E8__locals9.isUnlockOfDifficulty1 && (flag | flag2));
		}
		AAINJJBBNDM aAINJJBBNDM2 = Singleton<ANLAMDLLMCM>.Instance.CPBDEJODHNC(dataById, 2u);
		if (aAINJJBBNDM2 == null)
		{
			NJGMHJCBGPN.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			HKPJMOHGEAF.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			HNPDKPBBNJF.EJIOKCJNFOL(HPLCJNDIFHB, JLDANEKNAAH: false);
			return;
		}
		PECGOILLPDE CS_0024_003C_003E8__locals11 = new PECGOILLPDE();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		HKPJMOHGEAF.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		HNPDKPBBNJF.EJIOKCJNFOL(HPLCJNDIFHB, JLDANEKNAAH: true);
		CS_0024_003C_003E8__locals11.isUnlockOfDifficulty2 = Singleton<ANLAMDLLMCM>.Instance.JHIENMAPIJD(aAINJJBBNDM2.IHCHOJFOAAJ);
		if (OLLKKNNEPBO != null)
		{
			OLLKKNNEPBO.OFCHJEBIIKP();
		}
		if (HHAPOIFGEMN.NCICHELCNFC())
		{
			OLLKKNNEPBO = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object BPNAMLNEDMJ) =>
			{
				BEFCEEDLHJO.SetBool("UnLocked", value: true);
			});
		}
		else
		{
			OLLKKNNEPBO = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(5, (object obj) =>
			{
				CS_0024_003C_003E8__locals11._003C_003E4__this.BEFCEEDLHJO.SetBool("UnLocked", CS_0024_003C_003E8__locals11.isUnlockOfDifficulty2);
			});
		}
		HKPJMOHGEAF.interactable = dataById.LLCFCPHDLLG != 2;
		HKPJMOHGEAF.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		HNPDKPBBNJF.EJIOKCJNFOL(HPLCJNDIFHB, JLDANEKNAAH: true);
		bool flag3 = Singleton<ANLAMDLLMCM>.Instance.JDOCHIBBGDP(aAINJJBBNDM2.IHCHOJFOAAJ) != 0;
		bool flag4 = Singleton<ANLAMDLLMCM>.Instance.BEGHKJJJLPE(aAINJJBBNDM2.IHCHOJFOAAJ) != 0;
		AKOMAJEHGJJ.gameObject.JMHGAPHAOEO(CS_0024_003C_003E8__locals11.isUnlockOfDifficulty2 && (flag3 | flag4));
	}

	private void KJHHLACPEDH(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void GAJHAOBNJHD(GameObject PJIBLJBPEAO)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1393u, null);
		GMDIKMGMOOP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
	}

	[CompilerGenerated]
	private void PBLHAJEGHLD(object ACCGGGPIHAM)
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

	private void MNABACLAKPG(GameObject PJIBLJBPEAO)
	{
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(EOKKEJFALAJ);
		if (dataById == null)
		{
			return;
		}
		AAINJJBBNDM aAINJJBBNDM = Singleton<ANLAMDLLMCM>.Instance.CPBDEJODHNC(dataById, 2u);
		if (aAINJJBBNDM == null)
		{
			return;
		}
		if (!HHAPOIFGEMN.NCICHELCNFC())
		{
			string text = MHCKECCEIAH.DDJAFONMJDC(aAINJJBBNDM.AKJFLNJEBCF);
			if (text.Length > 0)
			{
				PDOCNHDPILG.DLPJCGHFIBL(text);
				return;
			}
		}
		if (EOKKEJFALAJ != aAINJJBBNDM.IHCHOJFOAAJ)
		{
			EOKKEJFALAJ = aAINJJBBNDM.IHCHOJFOAAJ;
			GHIMGEHGKFB = (uint)HLKODPCMKNO.FABGEBBEBHI((int)EOKKEJFALAJ);
			MADNJGCAPDB = ((EOKKEJFALAJ == GKOAPIEPFFD) ? MADNJGCAPDB : 0u);
			GKOAPIEPFFD = EOKKEJFALAJ;
			PIDFNONKNAN.enabled = false;
			PCBOBHFDMAN = false;
			KOBJKFPOPFB = false;
			BIEBGDNCECP = null;
			KNLOEPNJDIK.SetTrigger("Next");
			MNKKBCOADOF.velocity = Vector2.zero;
			HEIOIBOCHLK();
			Singleton<MessageSystemEx>.Instance.SendMessage(1908u, null);
		}
	}

	[CompilerGenerated]
	private void FJEPPCFIHNA(object BPNAMLNEDMJ)
	{
		BEFCEEDLHJO.SetBool("UnLocked", value: true);
	}

	private void NKMPMKEDGGJ()
	{
		OHAAPFJNKMC?.OFCHJEBIIKP();
		OHAAPFJNKMC = null;
	}

	public JEFIKHAHELD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		GHAKKGHIOOI = BLBAOLKJKLI.NOLAIMNLFKF;
		if (BLBAOLKJKLI.CEGOMBCLFEM is int[] || BLBAOLKJKLI.CEGOMBCLFEM is uint[])
		{
			ACECHABGADF = new MPMAFBLGAIJ();
			int mJFOKKLDAHN = (BLBAOLKJKLI.CEGOMBCLFEM as uint[]).Length;
			ACECHABGADF.MJFOKKLDAHN = (LIPNPIHMJOH)mJFOKKLDAHN;
			IJIDMJJCANC = BLBAOLKJKLI.CEGOMBCLFEM as uint[];
			if (IJIDMJJCANC.Length == 1)
			{
				ACECHABGADF.LKPEEDNGBHN = IJIDMJJCANC[0];
				ACECHABGADF.HLGOBEKGCCA = IJIDMJJCANC[0];
			}
		}
		else
		{
			ACECHABGADF = BLBAOLKJKLI.CEGOMBCLFEM as MPMAFBLGAIJ;
		}
	}

	[CompilerGenerated]
	private void HLMDEBHOIGM()
	{
		HCLBJNDHMPL = true;
		HMFCJOEIOIM.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DNBBEIKFFEO();
		HCLBJNDHMPL = true;
		ILIHBMBKMAK = Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC.GetComponent<RectTransform>().sizeDelta.x;
		if (ACECHABGADF != null)
		{
			if (ACECHABGADF.MJFOKKLDAHN != LIPNPIHMJOH.UsebehaviorId)
			{
				switch (ACECHABGADF.MJFOKKLDAHN)
				{
				case LIPNPIHMJOH.Length4:
				{
					if (IJIDMJJCANC[2] != 0)
					{
						EOKKEJFALAJ = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(IJIDMJJCANC[2]).DDEBGGPJONC;
						MDGMBFOFPGL = IJIDMJJCANC[2];
						break;
					}
					CNIHEGJDDHA cNIHEGJDDHA2 = null;
					if (IJIDMJJCANC[1] != 0)
					{
						cNIHEGJDDHA2 = Singleton<ANLAMDLLMCM>.Instance.DLILOIIKAGF(IJIDMJJCANC[1], IJIDMJJCANC[3]);
						EOKKEJFALAJ = IJIDMJJCANC[1];
					}
					else if (IJIDMJJCANC[1] == 0)
					{
						cNIHEGJDDHA2 = Singleton<ANLAMDLLMCM>.Instance.KHHHDNEHNGH(IJIDMJJCANC[0], IJIDMJJCANC[3]);
						EOKKEJFALAJ = Singleton<ANLAMDLLMCM>.Instance.IEHCFKOEMEI(IJIDMJJCANC[0]);
					}
					MDGMBFOFPGL = cNIHEGJDDHA2.IHCHOJFOAAJ;
					break;
				}
				case LIPNPIHMJOH.Length3:
				{
					if (IJIDMJJCANC[2] != 0)
					{
						EOKKEJFALAJ = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(IJIDMJJCANC[2]).DDEBGGPJONC;
						MDGMBFOFPGL = IJIDMJJCANC[2];
						break;
					}
					CNIHEGJDDHA cNIHEGJDDHA = null;
					if (IJIDMJJCANC[1] != 0)
					{
						cNIHEGJDDHA = Singleton<ANLAMDLLMCM>.Instance.DLILOIIKAGF(IJIDMJJCANC[2]);
					}
					else if (IJIDMJJCANC[1] == 0)
					{
						cNIHEGJDDHA = Singleton<ANLAMDLLMCM>.Instance.KHHHDNEHNGH(IJIDMJJCANC[0]);
					}
					EOKKEJFALAJ = cNIHEGJDDHA.DDEBGGPJONC;
					MDGMBFOFPGL = cNIHEGJDDHA.IHCHOJFOAAJ;
					break;
				}
				case LIPNPIHMJOH.Length2:
					if (IJIDMJJCANC[1] != 0)
					{
						EOKKEJFALAJ = IJIDMJJCANC[1];
					}
					else
					{
						EOKKEJFALAJ = Singleton<ANLAMDLLMCM>.Instance.IEHCFKOEMEI(IJIDMJJCANC[0]);
					}
					break;
				}
				AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(EOKKEJFALAJ);
				if (HPOCMCCPGLA == 0)
				{
					HPOCMCCPGLA = dataById.PAPJDGEPNMB;
				}
				GHIMGEHGKFB = (uint)HLKODPCMKNO.FABGEBBEBHI((int)EOKKEJFALAJ);
				MADNJGCAPDB = ((EOKKEJFALAJ == GKOAPIEPFFD) ? MADNJGCAPDB : 0u);
				GKOAPIEPFFD = EOKKEJFALAJ;
				return;
			}
			if (GHAKKGHIOOI != 0)
			{
				uint jBNLGMDCFFI = 0u;
				if (GHAKKGHIOOI == 6)
				{
					jBNLGMDCFFI = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(ACECHABGADF.LKPEEDNGBHN).DDEBGGPJONC;
					MDGMBFOFPGL = ACECHABGADF.LKPEEDNGBHN;
				}
				else if (GHAKKGHIOOI == 1)
				{
					jBNLGMDCFFI = ACECHABGADF.HLGOBEKGCCA;
					MDGMBFOFPGL = ACECHABGADF.HLGOBEKGCCA;
				}
				EOKKEJFALAJ = (uint)HLKODPCMKNO.FABGEBBEBHI((int)jBNLGMDCFFI);
				GHIMGEHGKFB = EOKKEJFALAJ;
			}
			else if (GKOAPIEPFFD != 0)
			{
				EOKKEJFALAJ = GKOAPIEPFFD;
				GHIMGEHGKFB = (uint)HLKODPCMKNO.FABGEBBEBHI((int)EOKKEJFALAJ);
			}
			else
			{
				EOKKEJFALAJ = ACECHABGADF.HLGOBEKGCCA;
				GHIMGEHGKFB = (uint)HLKODPCMKNO.FABGEBBEBHI((int)EOKKEJFALAJ);
			}
			MADNJGCAPDB = ((EOKKEJFALAJ == GKOAPIEPFFD) ? MADNJGCAPDB : 0u);
			GKOAPIEPFFD = EOKKEJFALAJ;
		}
		EBPOFLJGDIC.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RT, HPLCJNDIFHB, () =>
		{
			AAPFBEOIBGE();
		});
	}

	private void AAPFBEOIBGE()
	{
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(EOKKEJFALAJ);
		if (dataById != null)
		{
			if (dataById.LLCFCPHDLLG == 1)
			{
				MNABACLAKPG(null);
			}
			else
			{
				GKEMFHIKMGD(null);
			}
		}
	}

	private void IMIBENHPHMI(GameObject PJIBLJBPEAO)
	{
		FGOAPHEFFMO();
	}

	private void KGPPODCPOOP()
	{
		if (PIFNBHOHFHJ == null || PCBOBHFDMAN)
		{
			return;
		}
		float num = PIFNBHOHFHJ.rect.size.x - NNOPGIEGMPN.rect.size.x;
		float num2 = 0f;
		JMLNEOIMHDG = ((num <= 0f) ? 0f : num);
		GLMODAAAOHM gLMODAAAOHM = null;
		bool flag = false;
		foreach (KeyValuePair<uint, GLMODAAAOHM> item in KPCNJJDNGEM)
		{
			GLMODAAAOHM value = item.Value;
			if (value.DLMPLBKPLHF == null)
			{
				continue;
			}
			if (MDGMBFOFPGL != 0)
			{
				if (value.DLMPLBKPLHF.IHCHOJFOAAJ == MDGMBFOFPGL && value.IGEOKNILOCF)
				{
					gLMODAAAOHM = value;
					flag = true;
					break;
				}
			}
			else if (HPBJMNILNKA != 0 && value.DLMPLBKPLHF.IHCHOJFOAAJ == HPBJMNILNKA && value.IGEOKNILOCF)
			{
				gLMODAAAOHM = value;
				flag = false;
				break;
			}
			if (MADNJGCAPDB != 0)
			{
				if (MADNJGCAPDB == value.DLMPLBKPLHF.IHCHOJFOAAJ)
				{
					gLMODAAAOHM = value;
				}
			}
			else if (value.IGEOKNILOCF && value.DLMPLBKPLHF.FGHFNPGKKFM() && num2 <= value.DLMPLBKPLHF.GKMELDANOLP.x)
			{
				num2 = value.DLMPLBKPLHF.GKMELDANOLP.x;
				gLMODAAAOHM = value;
			}
		}
		if (gLMODAAAOHM != null)
		{
			if (flag)
			{
				KEHEANHLMME(gLMODAAAOHM, CGHPPHEPHGK: false, ODAEECLEKKP: false);
			}
			else
			{
				NMJHKFLNJKA(0f - gLMODAAAOHM.OHFHGEIBEFP.transform.localPosition.x);
			}
			EBPOFLJGDIC.JDDIIOKDCEM(PIFNBHOHFHJ, gLMODAAAOHM.OHFHGEIBEFP);
		}
		else
		{
			NNOPGIEGMPN.anchoredPosition = new Vector2(0f, 0f);
		}
		PCBOBHFDMAN = true;
		MDGMBFOFPGL = 0u;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		PIFNBHOHFHJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CombatList");
		DMIKCECDGDC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardRedPoint");
		PEDIPHJIJFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Chapter");
		ICKGFLAIPBJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChapterNum");
		GDBPLBKAJGP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChapterName");
		FPEEIBOAPIJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RewardNum");
		GJFKJBCODGE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ChapterReward");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		HLMJDFGILIO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ViewAVG");
		JIJFBPOCODN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Guide");
		FDICMEEPPGO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Bg");
		NGKJADAJGNH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mTrans_ViewAVG");
		NNOPGIEGMPN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DetailsList");
		EGIEPGNJBLH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObject_RedPoint");
		PIDFNONKNAN = EBPOFLJGDIC.GMBACJEEACH<BgScrollHelper>("mBgScrollHelper");
		MNKKBCOADOF = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpDetailsList");
		KJKAMEKDEBF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Bubble");
		GNMDEMAPHGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Received");
		LMBHCBGDEGI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RewardText");
		PECOHJBOCGA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_RewardIcon");
		GKKAJKLLHJB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RewardBubbleNum");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		FADLIAOMDFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reward");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		PEIJGHAGHEH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityCor");
		PAFEGIPLCBN = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_Root");
		JODMKEBBKFA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CloseDetail");
		HMFCJOEIOIM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Mask");
		HFOFFGELEEF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChapterS");
		PBNALMNMEMM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AllNum");
		NJGMHJCBGPN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Difficulty1");
		HKPJMOHGEAF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Difficulty2");
		BDPIGGDOLMI = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Difficulty1");
		BEFCEEDLHJO = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Difficulty2");
		CJPOOFMFHDF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Hard");
		CEAJEBOGHNH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint1");
		AKOMAJEHGJJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint2");
		GMDIKMGMOOP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_CloseNew");
		POMMBMKFGKD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_HeroMode");
		KOKLIGFLFDA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_HeroModeBg");
		MGMPCHPDDLL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBtnGoto_PS");
		HPLCJNDIFHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBtnSwitch_PS");
	}

	private void JKIAOOGDKGN(GameObject PJIBLJBPEAO)
	{
		KECMOMBLHJL.MJCGJPPMLNB(HOMJKCMHFCE.EMLOPPOHFDH(EOKKEJFALAJ).AKLDKDNDKIP, POAGNKEACJG.FIRST_ENTER_CHAPTER);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void BCJKPCFDEMJ(bool HFBMPMPJPHE)
	{
		if (HFBMPMPJPHE)
		{
			KOBJKFPOPFB = false;
			PCBOBHFDMAN = false;
			HEIOIBOCHLK();
		}
		else
		{
			KOBJKFPOPFB = false;
			NFNLBNEDAFK = false;
			HEIOIBOCHLK();
			NFNLBNEDAFK = true;
			OOJLEKALKEG();
		}
	}

	private void ELGCNDJLEPH(GameObject PJIBLJBPEAO)
	{
		DLHAOHNLNBL dLHAOHNLNBL = new DLHAOHNLNBL();
		dLHAOHNLNBL.KGKBBHMKDGP = 1;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComGuideDialogV2PPT, dLHAOHNLNBL);
	}

	private void HKGCKPDAKCA()
	{
		bool iDJOLHPECMD = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(EOKKEJFALAJ).CJFJOPHNDBB != 0;
		EJLIIOAIEDH.AGHHMENBCAK(iDJOLHPECMD);
		DDHNCGOFEIO();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		Singleton<ANLAMDLLMCM>.Instance.LBPKEDKDJJB = EOKKEJFALAJ;
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Chapters/Chapter/Reward");
	}

	private void NBNHIFEDPLG()
	{
		if (LHDBHFGNLEJ != BJKMCPFBHCH.RecoverShow && LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(EOKKEJFALAJ).IHCHOJFOAAJ == 2)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(301088u, null);
		}
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		EOKKEJFALAJ = HLKODPCMKNO.CANNPAJBCGI();
		HEIOIBOCHLK();
		OPMKILEGAIL = false;
	}

	private void OOJLEKALKEG()
	{
		if (NNOPGIEGMPN.localPosition.x != 0f)
		{
			Vector3 localPosition = NNOPGIEGMPN.localPosition;
			localPosition.x = 0f;
			UITweenManager.LCEIHKKFAJM(NNOPGIEGMPN, NNOPGIEGMPN.localPosition, localPosition, 0.8f, null, Ease.OutCubic);
		}
		foreach (KeyValuePair<uint, GLMODAAAOHM> item in KPCNJJDNGEM)
		{
			item.Value.OCJHPGDFPFE(AEGBDPPNNHC: false);
		}
	}

	private void KEHEANHLMME(GLMODAAAOHM OIAPNLFMIFI, bool CGHPPHEPHGK, bool ODAEECLEKKP)
	{
		if (OIAPNLFMIFI != null)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(301095u, OIAPNLFMIFI.DLMPLBKPLHF);
		}
		MADNJGCAPDB = OIAPNLFMIFI.DLMPLBKPLHF.IHCHOJFOAAJ;
		HNOIJIAPLAD hNOIJIAPLAD = HOMJKCMHFCE.AFEFBLCNOHI(OIAPNLFMIFI.DLMPLBKPLHF.AKLDKDNDKIP);
		if (hNOIJIAPLAD != null)
		{
			OJKLJBHFLLF lJFHMANBFNC = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(hNOIJIAPLAD.IHCHOJFOAAJ);
			if (!ODAEECLEKKP)
			{
				FBJMIPPOLGO(lJFHMANBFNC, OIAPNLFMIFI.DLMPLBKPLHF, hNOIJIAPLAD);
				NMJHKFLNJKA(0f - OIAPNLFMIFI.OHFHGEIBEFP.transform.localPosition.x, CGHPPHEPHGK, FAPMMFAGJFE: true);
				OIAPNLFMIFI.OCJHPGDFPFE(AEGBDPPNNHC: true);
				BIEBGDNCECP = OIAPNLFMIFI;
			}
			else
			{
				NMJHKFLNJKA(0f - OIAPNLFMIFI.OHFHGEIBEFP.transform.localPosition.x, CGHPPHEPHGK, FAPMMFAGJFE: true);
			}
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void NKAOAEGNLFJ()
	{
		if (PCBOBHFDMAN)
		{
			foreach (KeyValuePair<uint, GLMODAAAOHM> item in KPCNJJDNGEM)
			{
				if (item.Value.DLMPLBKPLHF != null)
				{
					item.Value.PCHJACLDKCP();
				}
			}
			return;
		}
		List<CNIHEGJDDHA> list = HOMJKCMHFCE.DDIKJJEAFPH(EOKKEJFALAJ, EPDPIGGHLGA: false);
		if (list == null || list.Count <= 0)
		{
			return;
		}
		uint num = Singleton<ANLAMDLLMCM>.Instance.MFOOKHGNMPH(EOKKEJFALAJ);
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(EOKKEJFALAJ);
		bool flag = Singleton<ANLAMDLLMCM>.Instance.KOJKIPNHJLC(EOKKEJFALAJ);
		OLKKOBBKJHK = (uint)list.Count;
		CNIHEGJDDHA cNIHEGJDDHA = list.get_Item(0);
		CNIHEGJDDHA cNIHEGJDDHA2 = list.get_Item(0);
		for (int i = 0; i < list.Count && (list.get_Item(i).PAPJDGEPNMB != 3 || flag); i++)
		{
			if (list.get_Item(i).GKMELDANOLP.x > cNIHEGJDDHA.GKMELDANOLP.x)
			{
				cNIHEGJDDHA = list.get_Item(i);
			}
			if (list.get_Item(i).GKMELDANOLP.x < cNIHEGJDDHA2.GKMELDANOLP.x)
			{
				cNIHEGJDDHA2 = list.get_Item(i);
			}
		}
		OFHJIGPFODK(cNIHEGJDDHA2, cNIHEGJDDHA);
		ICKGFLAIPBJ.text = dataById.LOODGNLKIJB;
		HFOFFGELEEF.text = HOMJKCMHFCE.OEFJKLGKDEC(615, dataById.LOODGNLKIJB);
		GDBPLBKAJGP.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		foreach (KeyValuePair<uint, GLMODAAAOHM> item2 in KPCNJJDNGEM)
		{
			item2.Value.PKBKGFGNFBL(EOKKEJFALAJ, null);
		}
		List<CNIHEGJDDHA> list2 = new List<CNIHEGJDDHA>();
		List<CNIHEGJDDHA> list3 = new List<CNIHEGJDDHA>();
		List<CNIHEGJDDHA> list4 = new List<CNIHEGJDDHA>();
		List<CNIHEGJDDHA> list5 = new List<CNIHEGJDDHA>();
		List<CNIHEGJDDHA> list6 = new List<CNIHEGJDDHA>();
		for (int j = 0; j < list.Count; j++)
		{
			if (list.get_Item(j).PAPJDGEPNMB == 1)
			{
				list2.Add(list.get_Item(j));
			}
			else if (list.get_Item(j).PAPJDGEPNMB == 5)
			{
				list2.Add(list.get_Item(j));
			}
			else if (list.get_Item(j).PAPJDGEPNMB == 11)
			{
				list3.Add(list.get_Item(j));
			}
			else if (list.get_Item(j).HFBJFLFAOCI())
			{
				list4.Add(list.get_Item(j));
			}
			else if (list.get_Item(j).PAPJDGEPNMB == 3)
			{
				list5.Add(list.get_Item(j));
			}
			else if (list.get_Item(j).PAPJDGEPNMB == 6)
			{
				list6.Add(list.get_Item(j));
			}
		}
		list4.Sort((CNIHEGJDDHA a, CNIHEGJDDHA b) => (int)((a.PAPJDGEPNMB == b.PAPJDGEPNMB) ? (a.IHCHOJFOAAJ - b.IHCHOJFOAAJ) : (a.PAPJDGEPNMB - b.PAPJDGEPNMB)));
		double lNMBPJHDCHD = LKPKEOCIFAI.NFHGNKKDPII.OFDGNHENHMC * (double)ILIHBMBKMAK;
		for (int num2 = 0; num2 < list2.Count; num2++)
		{
			GLMODAAAOHM value = null;
			uint key = list2.get_Item(num2).IHCHOJFOAAJ;
			if (!KPCNJJDNGEM.TryGetValue(key, out value))
			{
				value = ((num != 1) ? ((GLMODAAAOHM)new PBFGJOGFJIC(PIFNBHOHFHJ)) : ((GLMODAAAOHM)new KAGKHJCJOCC(PIFNBHOHFHJ)));
				KPCNJJDNGEM.set_Item(key, value);
			}
			else
			{
				value = KPCNJJDNGEM.get_Item(key);
			}
			value.PKBKGFGNFBL(EOKKEJFALAJ, list2.get_Item(num2));
			value.BDMCJKAAOCL(lNMBPJHDCHD);
			value.FKMOPLFDHKC(KEHEANHLMME);
			value.HHMMGKMILOG();
		}
		for (int num3 = 0; num3 < list6.Count; num3++)
		{
			GLMODAAAOHM value2 = null;
			uint key2 = list6.get_Item(num3).IHCHOJFOAAJ;
			if (!KPCNJJDNGEM.TryGetValue(key2, out value2))
			{
				value2 = new KAGKHJCJOCC(PIFNBHOHFHJ);
				KPCNJJDNGEM.set_Item(key2, value2);
			}
			else
			{
				value2 = KPCNJJDNGEM.get_Item(key2);
			}
			value2.PKBKGFGNFBL(EOKKEJFALAJ, list6.get_Item(num3));
			value2.BDMCJKAAOCL(lNMBPJHDCHD);
			value2.FKMOPLFDHKC(KEHEANHLMME);
			value2.HHMMGKMILOG();
		}
		for (int num4 = 0; num4 < list3.Count; num4++)
		{
			GLMODAAAOHM value3 = null;
			uint key3 = list3.get_Item(num4).IHCHOJFOAAJ;
			if (!KPCNJJDNGEM.TryGetValue(key3, out value3))
			{
				value3 = new KAGKHJCJOCC(PIFNBHOHFHJ);
				KPCNJJDNGEM.set_Item(key3, value3);
			}
			else
			{
				value3 = KPCNJJDNGEM.get_Item(key3);
			}
			value3.PKBKGFGNFBL(EOKKEJFALAJ, list3.get_Item(num4));
			value3.BDMCJKAAOCL(lNMBPJHDCHD);
			value3.FKMOPLFDHKC(KEHEANHLMME);
			value3.HHMMGKMILOG();
		}
		for (int num5 = 0; num5 < list4.Count; num5++)
		{
			GLMODAAAOHM value4 = null;
			uint key4 = list4.get_Item(num5).IHCHOJFOAAJ;
			if (!KPCNJJDNGEM.TryGetValue(key4, out value4))
			{
				value4 = new MEEKIPNHNIL(PIFNBHOHFHJ);
				KPCNJJDNGEM.set_Item(key4, value4);
			}
			else
			{
				value4 = KPCNJJDNGEM.get_Item(key4);
			}
			value4.PKBKGFGNFBL(EOKKEJFALAJ, list4.get_Item(num5));
			value4.BDMCJKAAOCL(lNMBPJHDCHD);
			value4.FKMOPLFDHKC(KEHEANHLMME);
			value4.HHMMGKMILOG();
		}
		for (int num6 = 0; num6 < list5.Count; num6++)
		{
			GLMODAAAOHM value5 = null;
			uint key5 = list5.get_Item(num6).IHCHOJFOAAJ;
			if (!KPCNJJDNGEM.TryGetValue(key5, out value5))
			{
				value5 = new KAGKHJCJOCC(PIFNBHOHFHJ);
				KPCNJJDNGEM.set_Item(key5, value5);
			}
			else
			{
				value5 = KPCNJJDNGEM.get_Item(key5);
			}
			value5.PKBKGFGNFBL(EOKKEJFALAJ, list5.get_Item(num6));
			value5.BDMCJKAAOCL(lNMBPJHDCHD);
			value5.FKMOPLFDHKC(KEHEANHLMME);
			value5.HHMMGKMILOG();
		}
		foreach (KeyValuePair<uint, GLMODAAAOHM> item3 in KPCNJJDNGEM)
		{
			CNIHEGJDDHA cNIHEGJDDHA3 = item3.Value.DLMPLBKPLHF;
			if (cNIHEGJDDHA3 == null || cNIHEGJDDHA3.FHGHOBHELNK.Count <= 0)
			{
				continue;
			}
			for (int num7 = 0; num7 < cNIHEGJDDHA3.FHGHOBHELNK.Count; num7++)
			{
				GLMODAAAOHM gLMODAAAOHM = KIGIGGGAMDF(cNIHEGJDDHA3.FHGHOBHELNK[num7]);
				if (gLMODAAAOHM != null)
				{
					item3.Value.JOFACNGGJHI = gLMODAAAOHM;
					if (cNIHEGJDDHA3.LBEDCAADOGB() && gLMODAAAOHM.DLMPLBKPLHF.FGHFNPGKKFM())
					{
						gLMODAAAOHM.LFGLKOPNHPI = item3.Value;
					}
					else
					{
						gLMODAAAOHM.ABNHPANKMDI = item3.Value;
					}
					if (gLMODAAAOHM.OHFHGEIBEFP.GetSiblingIndex() > item3.Value.OHFHGEIBEFP.GetSiblingIndex())
					{
						item3.Value.OHFHGEIBEFP.SetSiblingIndex(gLMODAAAOHM.OHFHGEIBEFP.GetSiblingIndex() + 1);
					}
				}
			}
		}
	}

	private void GEGAOBODHOE()
	{
		bool flag = Singleton<ANLAMDLLMCM>.Instance.JDOCHIBBGDP(EOKKEJFALAJ) != 0;
		int num = Singleton<ANLAMDLLMCM>.Instance.KFCABKNJNAI(EOKKEJFALAJ);
		int num2 = Singleton<ANLAMDLLMCM>.Instance.HGACKAHLJGL(EOKKEJFALAJ);
		GNMDEMAPHGN.gameObject.JMHGAPHAOEO(num < 0);
		FADLIAOMDFA.gameObject.JMHGAPHAOEO(num == 0);
		KJKAMEKDEBF.gameObject.JMHGAPHAOEO(num > 0);
		if (num > 0)
		{
			AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(EOKKEJFALAJ);
			string[] array = dataById.IOPGMMMFOBC.Split('|');
			HDNOCBKKKCH.gameObject.JMHGAPHAOEO(flag);
			int num3 = num;
			for (int i = 1; i <= num; i++)
			{
				if (Singleton<ANLAMDLLMCM>.Instance.DAJMEAJJEFH(EOKKEJFALAJ, (uint)i) == 1)
				{
					num3 = i;
				}
			}
			uint num4 = dataById.INJMNEOMHJB[num - 1];
			int num5 = Singleton<ANLAMDLLMCM>.Instance.KBBJNLFKJOG(EOKKEJFALAJ);
			LMBHCBGDEGI.text = ((!flag) ? HOMJKCMHFCE.CEKDGPMKOLP(103098, (num4 - num5).ToString()) : HOMJKCMHFCE.OEFJKLGKDEC(103099));
			for (int j = 1; j <= num2; j++)
			{
				if (num3 != j)
				{
					continue;
				}
				List<BDBNLPPIPMC> list = new List<BDBNLPPIPMC>();
				string[] array2 = array[j - 1].Split(',');
				for (int k = 0; k < array2.Length; k++)
				{
					string[] array3 = array2[k].Split(':');
					BDBNLPPIPMC bDBNLPPIPMC = new BDBNLPPIPMC();
					bDBNLPPIPMC.HFECNFHCGGM = array3[0].KBPCOLMMOPB();
					bDBNLPPIPMC.MBDABOECGJH = array3[1].KBPCOLMMOPB();
					list.Add(bDBNLPPIPMC);
				}
				for (int l = 0; l < list.Count; l++)
				{
					uint hFECNFHCGGM = list.get_Item(l).HFECNFHCGGM;
					if (hFECNFHCGGM == dataById.OMDHGEBCLDK[(uint)j])
					{
						OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(hFECNFHCGGM);
						PECOHJBOCGA.sprite = APCFNMEIDEM.JDOODAFMHIC(hFECNFHCGGM);
						PEIJGHAGHEH.color = HOMJKCMHFCE.BNKHNBLJLLJ(oIJFLKHENML.LLHOLOLDGHL);
					}
				}
			}
		}
		else
		{
			DMIKCECDGDC.gameObject.SetActive(flag);
		}
	}

	private void OFHCNBPGOEJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GMDIKMGMOOP.gameObject.SetActive(value: true);
	}

	private void NMJHKFLNJKA(float LPICGJCFEKF, bool NHEFMGGNBKI = false, bool FAPMMFAGJFE = false)
	{
		RectTransform pIFNBHOHFHJ = PIFNBHOHFHJ;
		double num = LKPKEOCIFAI.NFHGNKKDPII.GPDJILMHBLA;
		LPICGJCFEKF = (float)((double)ILIHBMBKMAK * (num - 0.5) + (double)LPICGJCFEKF);
		Vector3 vector = new Vector3(LPICGJCFEKF, pIFNBHOHFHJ.localPosition.y, 0f);
		float num2 = Mathf.Max(pIFNBHOHFHJ.sizeDelta.x, 2325f) - ILIHBMBKMAK / 2f;
		float num3 = ILIHBMBKMAK / 2f;
		if (Mathf.Abs(LPICGJCFEKF) > Mathf.Abs(num2))
		{
			MLBIMOAHPFF CS_0024_003C_003E8__locals16 = new MLBIMOAHPFF();
			CS_0024_003C_003E8__locals16._003C_003E4__this = this;
			float num4 = Mathf.Abs(LPICGJCFEKF) - Mathf.Abs(pIFNBHOHFHJ.localPosition.x);
			float num5 = Mathf.Abs(LPICGJCFEKF) - Mathf.Abs(num2);
			float num6 = Mathf.Abs(num2) - Mathf.Abs(pIFNBHOHFHJ.localPosition.x);
			vector.x = 0f - num2;
			CS_0024_003C_003E8__locals16.deltaPos = NNOPGIEGMPN.localPosition;
			CS_0024_003C_003E8__locals16.deltaPos.x = 0f - num5;
			if (NHEFMGGNBKI)
			{
				MNKKBCOADOF.movementType = ScrollRect.MovementType.Clamped;
				UITweenManager.LCEIHKKFAJM(pIFNBHOHFHJ, pIFNBHOHFHJ.localPosition, vector, 0.4f * (num6 / num4), () =>
				{
					UITweenManager.LCEIHKKFAJM(CS_0024_003C_003E8__locals16._003C_003E4__this.NNOPGIEGMPN, CS_0024_003C_003E8__locals16._003C_003E4__this.NNOPGIEGMPN.localPosition, CS_0024_003C_003E8__locals16.deltaPos, 0.8f, () =>
					{
						CS_0024_003C_003E8__locals16._003C_003E4__this.MNKKBCOADOF.movementType = ScrollRect.MovementType.Elastic;
					}, Ease.OutCubic);
				});
			}
			else
			{
				pIFNBHOHFHJ.localPosition = vector;
				if (FAPMMFAGJFE)
				{
					NNOPGIEGMPN.localPosition = CS_0024_003C_003E8__locals16.deltaPos;
				}
			}
		}
		else if (Mathf.Abs(LPICGJCFEKF) < Mathf.Abs(num3))
		{
			ILEAHBANLBJ CS_0024_003C_003E8__locals15 = new ILEAHBANLBJ();
			CS_0024_003C_003E8__locals15._003C_003E4__this = this;
			float num7 = Mathf.Abs(LPICGJCFEKF) - Mathf.Abs(pIFNBHOHFHJ.localPosition.x);
			float num8 = Mathf.Abs(LPICGJCFEKF) - Mathf.Abs(num3);
			float num9 = Mathf.Abs(num3) - Mathf.Abs(pIFNBHOHFHJ.localPosition.x);
			vector.x = 0f - num3;
			CS_0024_003C_003E8__locals15.deltaPos = NNOPGIEGMPN.localPosition;
			CS_0024_003C_003E8__locals15.deltaPos.x = 0f - num8;
			if (NHEFMGGNBKI)
			{
				UITweenManager.LCEIHKKFAJM(pIFNBHOHFHJ, pIFNBHOHFHJ.localPosition, vector, 0.4f * (num9 / num7), () =>
				{
					UITweenManager.LCEIHKKFAJM(CS_0024_003C_003E8__locals15._003C_003E4__this.NNOPGIEGMPN, CS_0024_003C_003E8__locals15._003C_003E4__this.NNOPGIEGMPN.localPosition, CS_0024_003C_003E8__locals15.deltaPos, 0.8f, null, Ease.OutCubic);
				});
				return;
			}
			pIFNBHOHFHJ.localPosition = vector;
			if (FAPMMFAGJFE)
			{
				NNOPGIEGMPN.localPosition = CS_0024_003C_003E8__locals15.deltaPos;
			}
		}
		else if (NHEFMGGNBKI)
		{
			UITweenManager.LCEIHKKFAJM(pIFNBHOHFHJ, pIFNBHOHFHJ.localPosition, vector, 0.8f, null, Ease.OutCubic);
		}
		else
		{
			pIFNBHOHFHJ.localPosition = vector;
		}
	}
}
