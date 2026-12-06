using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MJHJCPICCOD
{
	public struct KGBALLOEHNG
	{
		public readonly OIJFLKHENML OEDJAIAEONJ;

		public readonly uint DLNMMODBIIJ;

		public KGBALLOEHNG(uint IHCHOJFOAAJ, uint LLHOLOLDGHL, JPKBLHJDOAI AFAFLDCKAAO, JPKBLHJDOAI LOFOELMBDBM, string DJFJOLENKLI, uint PAPJDGEPNMB, uint INBEPFFJIJG, bool FDENAMCFNOM)
		{
			DLNMMODBIIJ = INBEPFFJIJG;
			OEDJAIAEONJ = new OIJFLKHENML();
			string[] array = DJFJOLENKLI.Split('/');
			if (array.Length < 2)
			{
				Debug.LogError($"Invalid iconStrArray.Length:{array.Length}");
				return;
			}
			OEDJAIAEONJ.BJHIGAPDGBP = IHCHOJFOAAJ;
			OEDJAIAEONJ.IILPPJKCLIO = (int)LLHOLOLDGHL;
			OEDJAIAEONJ.FDKEAEGJICC = DJFJOLENKLI;
			OEDJAIAEONJ.MHEOFPKFHEI = array[0];
			OEDJAIAEONJ.GPCAEFFCAME = array[1];
			OEDJAIAEONJ.BDMPMGPJDOH = AFAFLDCKAAO;
			OEDJAIAEONJ.MOLMKCBPIAH = LOFOELMBDBM;
			OEDJAIAEONJ.NLCEOGLCJCH = (int)PAPJDGEPNMB;
			OEDJAIAEONJ.HMJEEJDNLAI = FDENAMCFNOM;
		}
	}

	[CompilerGenerated]
	private sealed class JOKPLGGKKNO
	{
		public Action callback;

		internal void BOKLFNHOPCH(object obj)
		{
			callback?.Invoke();
		}

		public JOKPLGGKKNO()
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
	private sealed class JACJKILJCCF
	{
		public Action clickAction;

		internal void GNNBBINAMOM(GameObject go)
		{
			clickAction();
		}

		public JACJKILJCCF()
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
	private sealed class FNLCJCHBKIG
	{
		public Action onclick;

		public FNLCJCHBKIG()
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

		internal void OIGJLNHIJEJ(GameObject go)
		{
			onclick?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class FLOAADGHGIE
	{
		public Action callback;

		internal void MFMAMDFPHOP(GameObject go)
		{
			callback();
		}

		public FLOAADGHGIE()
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
	private sealed class KGFAPFDNJCE
	{
		public MJHJCPICCOD _003C_003E4__this;

		public OIJFLKHENML data;

		public Action clickAction;

		internal void HMCDEPODDBP(GameObject go)
		{
			clickAction();
		}

		internal void ICAFGJAHKLL(string s, UnityEngine.Object o, object arg)
		{
			if (o != null)
			{
				_003C_003E4__this.CKGMOEGALKN.sprite = o as Sprite;
			}
			else
			{
				_003C_003E4__this.CKGMOEGALKN.sprite = APCFNMEIDEM.DJPIJMGCPPB("Icon/WeaponCore/" + data.HJANMMINPGN);
			}
		}

		public KGFAPFDNJCE()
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
	private sealed class PDMBPBBEBDH
	{
		public Action<MJHJCPICCOD, object> callback;

		public MJHJCPICCOD _003C_003E4__this;

		public object userData;

		public PDMBPBBEBDH()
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

		internal void OGHFFCAOKLJ(GameObject go)
		{
			callback?.Invoke(_003C_003E4__this, userData);
		}
	}

	[CompilerGenerated]
	private sealed class NPBIFFDOLDN
	{
		public Action callback;

		internal void MFCEKJEIGDL(GameObject go)
		{
			callback?.Invoke();
		}

		public NPBIFFDOLDN()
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
	private sealed class MCCCGJOMMFA
	{
		public Action onClick;

		internal void CBABNHBPCNA(GameObject go)
		{
			onClick?.Invoke();
		}

		public MCCCGJOMMFA()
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
	private sealed class EEFMLIJLMON
	{
		public Action callback;

		internal void HFKIOOEBMEM(GameObject go)
		{
			callback?.Invoke();
		}

		public EEFMLIJLMON()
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
	private sealed class OOICFEAAMKF
	{
		public Action onClickBack;

		public OOICFEAAMKF()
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

		internal void OBJGNFDAHCA(GameObject go)
		{
			onClickBack();
		}
	}

	[CompilerGenerated]
	private sealed class NPDNLHIBBBM
	{
		public MJHJCPICCOD _003C_003E4__this;

		public OIJFLKHENML itemData;

		public uint num;

		internal void BHJBBEAEEEF()
		{
			_003C_003E4__this.IFACNDIOJAG(itemData, num);
		}

		public NPDNLHIBBBM()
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
	private sealed class JLMFOJCPLPE
	{
		public MJHJCPICCOD _003C_003E4__this;

		public OIJFLKHENML itemData;

		public uint num;

		internal void KGJFICABPML(object obj)
		{
			_003C_003E4__this.JMAMJEGMEBP(itemData, num);
		}

		public JLMFOJCPLPE()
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
	private sealed class DFPFOCAHBKI
	{
		public Action<MJHJCPICCOD> callback;

		public MJHJCPICCOD _003C_003E4__this;

		public DFPFOCAHBKI()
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

		internal void AKBHBCFFNOC(GameObject go)
		{
			callback?.Invoke(_003C_003E4__this);
		}
	}

	[CompilerGenerated]
	private sealed class BILBAABBDKD
	{
		public Action callback;

		public BILBAABBDKD()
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

		internal void MGMPJLKHLAK(GameObject go)
		{
			callback?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class FAOFILALPMM
	{
		public Action callback;

		internal void NLKFNGEMBHJ(GameObject go)
		{
			callback?.Invoke();
		}

		public FAOFILALPMM()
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

	public Transform HOODHEPCCMM;

	protected Transform LOHGBAAPMMK;

	protected Transform NGNOFNHIBGP;

	protected Transform CMAMELAILIK;

	protected Transform MLMBNPCKMNF;

	protected Transform IIOJHCBMEDD;

	protected Transform DLKGNKNFGEA;

	protected Transform MNIMDPJAEFF;

	protected Transform GNMDEMAPHGN;

	protected Transform OMBPKDCNDKA;

	protected Transform FLAEANMGIHK;

	protected Transform EJNPDBPILNJ;

	protected Transform HCMMOFMPFGI;

	protected Transform ODEKJBLMEIE;

	protected Transform EJPNLCCMNBC;

	protected Transform EAKMIDEBFMN;

	protected Transform MPIJNJIAOMB;

	public Transform BKMNGIDKECM;

	protected Transform HDNOCBKKKCH;

	protected Transform DOGJCEFFCHE;

	protected Transform MLIFOADNEJB;

	protected Transform EDOGGLLBNCF;

	protected Transform BFOOKOHMLPL;

	protected Transform PKLCMEAKIPB;

	protected Transform KNHCHBNEDKL;

	protected Transform OBEMFJMKBLG;

	protected Transform ABDFHCHKHKF;

	protected Transform ANNKFKNPHML;

	protected Transform DEGIMNBGMGM;

	protected Transform MDHOHHECOGD;

	protected Transform NMJFDODEMHO;

	public Transform LLMACIJAHGJ;

	protected Transform FAAGNOOILOE;

	protected Transform MFMGKGMLHMC;

	protected Transform BHOJBIKKNGJ;

	protected Transform GPODBHLHPDP;

	public Transform PNAICAMEKOF;

	protected Transform BDBDCNCIHKE;

	protected Transform LMNEIACLGAM;

	protected Transform HBHILCBHMNK;

	protected Transform NACCGGHJAGG;

	public Image CKGMOEGALKN;

	protected Image DJCFAFCKOAF;

	protected Image GIODPDLCJOG;

	protected Image AKAENLCMLMC;

	public Image KDPIAODPNDL;

	protected Image FDICMEEPPGO;

	public Image IBCAADCONOO;

	protected Image HLNNAENPBNC;

	protected Image DBCMBDAMDCA;

	protected Image PMIFHILLFCF;

	protected Image MAJDLDEEABL;

	protected Image OKPEIDJDKMK;

	protected Image KHBHEDKOCEI;

	protected Image CECFCAEHLFD;

	protected Image DEHMAFFINHG;

	public Image BLDNEEEOHAB;

	protected Image PAMFBDJKMGO;

	public Text ALECGJNLLNK;

	protected Text HOCBFALEKIO;

	protected Text MDDLPOHHBMC;

	protected Text DHDOIADOFJP;

	protected Text KMFOJIPGKDC;

	protected Text MBKOKEAPHLB;

	protected Text COHCOKLPMNL;

	protected TextImgColorList HFBEKJCNCMB;

	protected Animator IIELBLPBLKC;

	protected CanvasGroup CGHCMPMGBIL;

	public GFButton IBLKJPFNKJE;

	protected GFButton EFMIGAMDBOC;

	public GFButton DODANKLOPFJ;

	protected Transform FEDNMDPIJAK;

	protected Image KJGFINACNOE;

	protected GFButton ODCCCOHJOFC;

	protected Transform NDKDJMEBOGA;

	protected Transform LNPBCLBBDPO;

	[CompilerGenerated]
	private OIJFLKHENML PDPMNPNIAEC__BackingField;

	[CompilerGenerated]
	private PBABGDFGAPJ NMLOIIHMNMK__BackingField;

	[CompilerGenerated]
	private CCLIEPEBJPB JOCONFPFOFP__BackingField;

	private EJNIMGOPKGL JAJDINIHBMH;

	private PACDLCIAFCK KPFNJNACKOC;

	private List<AJKNCHEJGEA> BFKHHPCOGMD = new List<AJKNCHEJGEA>();

	private AJKNCHEJGEA IBHEMJHAGBI;

	private long MMEEDJJFNID;

	public long FPBPNJPKBFG;

	public bool LAAEJEMKHAG;

	private const string AGLNAIDCMHM = "<color=#FF5E41>{0}</color>/{1}";

	private const string CGJKKPGHKOE = "{0}/{1}";

	private Action<MJHJCPICCOD> BIFACKGDONA;

	private LongPressTriggerListener AFIOFNKKECK;

	private LongPressTriggerListener FKCCDHGGECC;

	private const float NIHBKGOFJOM = 0.1f;

	private EHHOIKPPCHM ODABDEPHICM;

	private IKCGAADONGD EAENICLPAFK;

	public int JFDBEBMJNEE;

	public OIJFLKHENML JPCDKDEOKMG
	{
		[CompilerGenerated]
		get
		{
			return PDPMNPNIAEC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PDPMNPNIAEC__BackingField = value;
		}
	}

	public PBABGDFGAPJ JNFHKNADJIA
	{
		[CompilerGenerated]
		get
		{
			return NMLOIIHMNMK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NMLOIIHMNMK__BackingField = value;
		}
	}

	public CCLIEPEBJPB EDCIGNLFJCC
	{
		[CompilerGenerated]
		get
		{
			return JOCONFPFOFP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JOCONFPFOFP__BackingField = value;
		}
	}

	public PACDLCIAFCK NPBNOKNJCDI => KPFNJNACKOC;

	public EHHOIKPPCHM EHHOIKPPCHM => ODABDEPHICM;

	public void HMHGNCFBPGC(bool JNFINIOCLBP)
	{
		BKMNGIDKECM.gameObject.KLCJCELOAKB(JNFINIOCLBP);
	}

	public void GIEADHDPGBM(JJANNPBHAFC OKCLDCCKGEG)
	{
		AFIOFNKKECK.LongPressIntervalEvent = OKCLDCCKGEG;
	}

	public void OEHACFHOMIH(bool CEBFNMDHFAA)
	{
		MDHOHHECOGD.gameObject.JMHGAPHAOEO(CEBFNMDHFAA);
	}

	public void OCDANNKKACN(PBABGDFGAPJ DMLAAAJAFLL, Action JJKNCOLEFOO)
	{
		NPBIFFDOLDN CS_0024_003C_003E8__locals3 = new NPBIFFDOLDN();
		CS_0024_003C_003E8__locals3.callback = JJKNCOLEFOO;
		GGMBBFPLMHH();
		JPCDKDEOKMG = DMLAAAJAFLL.PLFBHDDCCFG;
		JNFHKNADJIA = DMLAAAJAFLL;
		APCFNMEIDEM.KCDPEBICDPI((int)JPCDKDEOKMG.IHCHOJFOAAJ, CKGMOEGALKN);
		GIODPDLCJOG.color = HOMJKCMHFCE.BNKHNBLJLLJ(JPCDKDEOKMG.LLHOLOLDGHL, GIODPDLCJOG.color.a);
		DJCFAFCKOAF.color = HOMJKCMHFCE.BNKHNBLJLLJ(JPCDKDEOKMG.LLHOLOLDGHL, DJCFAFCKOAF.color.a);
		HNPDKPBBNJF.BOCNBCKMHOI(HOODHEPCCMM, ECACABAAFDJ: true);
		HNPDKPBBNJF.BOCNBCKMHOI(MNIMDPJAEFF, ECACABAAFDJ: false);
		bool flag = DMLAAAJAFLL.EINHMLNLKGM != 0;
		HNPDKPBBNJF.BOCNBCKMHOI(EJPNLCCMNBC, flag);
		HNPDKPBBNJF.BOCNBCKMHOI(IBCAADCONOO, flag);
		HNPDKPBBNJF.BOCNBCKMHOI(DLKGNKNFGEA, DMLAAAJAFLL.INKLLJLDMCA);
		bool flag2 = DMAIBPDOCDD.PLFEPCEOJHB.DNBGFMOFDLF(DMLAAAJAFLL.HMGLJLNFOOC) || DMAIBPDOCDD.PLFEPCEOJHB.CJBIHMHCBMB(DMLAAAJAFLL.HMGLJLNFOOC);
		HNPDKPBBNJF.BOCNBCKMHOI(PNAICAMEKOF, (DMLAAAJAFLL.EINHMLNLKGM == 0) & flag2);
		HNPDKPBBNJF.BOCNBCKMHOI(BDBDCNCIHKE, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(LMNEIACLGAM, ECACABAAFDJ: false);
		HFBEKJCNCMB.JPMGGLICMPB(0);
		if (!Singleton<IPOOJMGOLIE>.Instance.LEDINLBANEB(DMLAAAJAFLL.HMGLJLNFOOC))
		{
			HNPDKPBBNJF.BOCNBCKMHOI(MFMGKGMLHMC, ECACABAAFDJ: false);
		}
		else
		{
			HNPDKPBBNJF.BOCNBCKMHOI(MFMGKGMLHMC, Singleton<IPOOJMGOLIE>.Instance.CMPOPIGGAIL(DMLAAAJAFLL.HMGLJLNFOOC));
			if (Singleton<IPOOJMGOLIE>.Instance.GHACIEHDNMB(DMLAAAJAFLL.HMGLJLNFOOC))
			{
				APCFNMEIDEM.DPNKKHIIMPO("Icon_BulletHit_PolarityPlus_S", KHBHEDKOCEI);
			}
			else
			{
				APCFNMEIDEM.DPNKKHIIMPO("Icon_BulletHit_S", KHBHEDKOCEI);
			}
		}
		if (flag)
		{
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(DMLAAAJAFLL.EINHMLNLKGM);
			if (dataById != null)
			{
				APCFNMEIDEM.PLDEMHHKIGI(IBCAADCONOO, "Avatar", dataById.IHCHOJFOAAJ);
			}
		}
		if (CS_0024_003C_003E8__locals3.callback != null)
		{
			ButtonEventTriggerListener.GMBACJEEACH(IBLKJPFNKJE).onClick = (GameObject go) =>
			{
				CS_0024_003C_003E8__locals3.callback?.Invoke();
			};
		}
		else
		{
			Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(IBLKJPFNKJE.gameObject, JPCDKDEOKMG, 0, FHLACNJDNDM: true, NIIFDJDJMNP: false, 0uL);
		}
		NHFJKPLEHLN(IPOOJMGOLIE.DGNFHLBIGKF() && Singleton<IPOOJMGOLIE>.Instance.EEBALJBFGDE(DMLAAAJAFLL.HMGLJLNFOOC));
	}

	public void GEPCEIIKLAO(EHHOIKPPCHM BBCIAKKJAGH)
	{
		ODABDEPHICM = BBCIAKKJAGH;
		AGBIEHDPONB(BBCIAKKJAGH.HLBEMDFFEFE, 0, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
	}

	public void IEJNFLJAEGF(OIJFLKHENML DMLAAAJAFLL, int KKNJLNOCKJM, uint CLAJAFLEIKJ, Action GLJMANKBFFB)
	{
		KGFAPFDNJCE CS_0024_003C_003E8__locals11 = new KGFAPFDNJCE();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.data = DMLAAAJAFLL;
		CS_0024_003C_003E8__locals11.clickAction = GLJMANKBFFB;
		GGMBBFPLMHH();
		JPCDKDEOKMG = CS_0024_003C_003E8__locals11.data;
		Color color = HOMJKCMHFCE.BNKHNBLJLLJ(CS_0024_003C_003E8__locals11.data.LLHOLOLDGHL);
		DJCFAFCKOAF.color = color;
		color.a = GIODPDLCJOG.color.a;
		GIODPDLCJOG.color = color;
		APCFNMEIDEM.NAPOIKEJFPP("Icon/WeaponCore/" + CS_0024_003C_003E8__locals11.data.HJANMMINPGN, (string s, UnityEngine.Object o, object arg) =>
		{
			if (o != null)
			{
				CS_0024_003C_003E8__locals11._003C_003E4__this.CKGMOEGALKN.sprite = o as Sprite;
			}
			else
			{
				CS_0024_003C_003E8__locals11._003C_003E4__this.CKGMOEGALKN.sprite = APCFNMEIDEM.DJPIJMGCPPB("Icon/WeaponCore/" + CS_0024_003C_003E8__locals11.data.HJANMMINPGN);
			}
		});
		LIECKMJFODD(KKNJLNOCKJM >= CLAJAFLEIKJ);
		if (KKNJLNOCKJM >= CLAJAFLEIKJ)
		{
			ALECGJNLLNK.text = KKNJLNOCKJM + "/" + CLAJAFLEIKJ;
		}
		else
		{
			ALECGJNLLNK.text = "<color=#FF5E41>" + KKNJLNOCKJM + "/</color>" + CLAJAFLEIKJ;
		}
		if (CS_0024_003C_003E8__locals11.clickAction != null)
		{
			ButtonEventTriggerListener.GMBACJEEACH(IBLKJPFNKJE).onClick = (GameObject go) =>
			{
				CS_0024_003C_003E8__locals11.clickAction();
			};
		}
	}

	public void FJMNGEOGJKF(bool NJIEDNKDMOC)
	{
		MDHOHHECOGD.gameObject.KLCJCELOAKB(NJIEDNKDMOC);
	}

	public bool JOCCKNHMDJA()
	{
		return HLNNAENPBNC.gameObject.activeSelf;
	}

	public void JLCAAJINKGH(bool JMIBAFKJDJF, uint INBEPFFJIJG = 0u)
	{
		HNPDKPBBNJF.BOCNBCKMHOI(HBHILCBHMNK, JMIBAFKJDJF);
		COHCOKLPMNL.text = INBEPFFJIJG.ToString();
	}

	public void KFBFNAAOBFK(bool JMIBAFKJDJF, int JFDBEBMJNEE, string HJANMMINPGN = "")
	{
		NMJFDODEMHO.gameObject.JMHGAPHAOEO(JMIBAFKJDJF);
		Transform transform = ((NMJFDODEMHO.childCount <= 0) ? NMJFDODEMHO.GetComponent<ScrollListChild>().GHHMGPGKEBD() : NMJFDODEMHO.GetChild(0));
		for (int i = 1; i < 4; i++)
		{
			GameObject gameObject = transform.Find("Trans_ImgDot" + i).gameObject;
			gameObject.SetActive(i <= JFDBEBMJNEE);
			if (!string.IsNullOrEmpty(HJANMMINPGN))
			{
				gameObject.GetComponent<Image>().sprite = APCFNMEIDEM.MGBKLOIFDPP(HJANMMINPGN);
			}
		}
	}

	public void ADCLAKLLJGA(ScrollRect ODKMBEEDKME)
	{
		if (AFIOFNKKECK == null)
		{
			AFIOFNKKECK = LongPressTriggerListener.FEFCMDCNIAL(HOODHEPCCMM.gameObject, 0.05f, JMFAECPCKND: true, ODKMBEEDKME);
			AFIOFNKKECK.interval = 0.1f;
		}
		if (FKCCDHGGECC == null)
		{
			FKCCDHGGECC = LongPressTriggerListener.FEFCMDCNIAL(ODCCCOHJOFC.gameObject, 0.05f, JMFAECPCKND: true, ODKMBEEDKME);
			FKCCDHGGECC.interval = 0.1f;
		}
	}

	public void DAMHKOBHHGM(uint EJJKDLANCNB, int ANLJINCFCMO)
	{
		if (EJJKDLANCNB == 0)
		{
			ALECGJNLLNK.text = ANLJINCFCMO.ToString();
		}
		else
		{
			ALECGJNLLNK.text = $"{EJJKDLANCNB}/{ANLJINCFCMO}";
		}
	}

	public void LIECKMJFODD(bool JMIBAFKJDJF)
	{
		HDNOCBKKKCH.gameObject.JMHGAPHAOEO(JMIBAFKJDJF);
	}

	public void OJGJCLENOBA(bool PJEDNEAJODB)
	{
		HNPDKPBBNJF.BOCNBCKMHOI(DOGJCEFFCHE, PJEDNEAJODB);
	}

	public void HGPHAOJIIHC(int EICKOKPLAJM, int JJDBINEHHEK, Action JJKNCOLEFOO, bool NCJKIJFDPJD, Transform BLPNAKJNIMC)
	{
		FLOAADGHGIE CS_0024_003C_003E8__locals3 = new FLOAADGHGIE();
		CS_0024_003C_003E8__locals3.callback = JJKNCOLEFOO;
		HNPDKPBBNJF.BOCNBCKMHOI(AKAENLCMLMC, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(PAMFBDJKMGO, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(CKGMOEGALKN, ECACABAAFDJ: true);
		JAJDINIHBMH = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(EICKOKPLAJM);
		APCFNMEIDEM.CMJHGGJAGLG(JAJDINIHBMH.NOAHFPNCGBI, CKGMOEGALKN);
		ALECGJNLLNK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), JJDBINEHHEK);
		HNPDKPBBNJF.BOCNBCKMHOI(ALECGJNLLNK.gameObject, ECACABAAFDJ: true);
		DJCFAFCKOAF.color = HOMJKCMHFCE.BNKHNBLJLLJ(JAJDINIHBMH.LLHOLOLDGHL);
		GIODPDLCJOG.color = HOMJKCMHFCE.BNKHNBLJLLJ(JAJDINIHBMH.LLHOLOLDGHL, GIODPDLCJOG.color.a);
		HNPDKPBBNJF.BOCNBCKMHOI(HOODHEPCCMM, ECACABAAFDJ: true);
		Transform transform = ((BLPNAKJNIMC == null) ? IBLKJPFNKJE.transform : BLPNAKJNIMC);
		if (transform != IBLKJPFNKJE.transform)
		{
			CIOOFBPPPHM();
		}
		else
		{
			IBLKJPFNKJE.enabled = true;
		}
		if (CS_0024_003C_003E8__locals3.callback != null)
		{
			ButtonEventTriggerListener.GMBACJEEACH(transform).onClick = (GameObject go) =>
			{
				CS_0024_003C_003E8__locals3.callback();
			};
		}
		else if (NCJKIJFDPJD)
		{
			OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(EICKOKPLAJM);
			Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(transform.gameObject, oEDJAIAEONJ, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
		}
	}

	public void LAHEHCAECDC(Sprite IFECOKPIPNB)
	{
		KDPIAODPNDL.sprite = IFECOKPIPNB;
	}

	public void NKKEJDKGIKJ(bool JJBLGHEKMCD)
	{
		HNPDKPBBNJF.BOCNBCKMHOI(MLMBNPCKMNF, JJBLGHEKMCD);
	}

	private void JMAMJEGMEBP(OIJFLKHENML OEDJAIAEONJ, uint INBEPFFJIJG)
	{
		HNPDKPBBNJF.BOCNBCKMHOI(new List<Component>
		{
			OBEMFJMKBLG, ABDFHCHKHKF, EJPNLCCMNBC, ODEKJBLMEIE, HCMMOFMPFGI, IBCAADCONOO, DLKGNKNFGEA, DBCMBDAMDCA, LLMACIJAHGJ, FAAGNOOILOE,
			HDNOCBKKKCH, AKAENLCMLMC, CMAMELAILIK, NGNOFNHIBGP, ANNKFKNPHML, PAMFBDJKMGO, GPODBHLHPDP, PNAICAMEKOF
		}, ECACABAAFDJ: false);
		DJCFAFCKOAF.color = HOMJKCMHFCE.BNKHNBLJLLJ(OEDJAIAEONJ.IILPPJKCLIO);
		GIODPDLCJOG.color = HOMJKCMHFCE.BNKHNBLJLLJ(OEDJAIAEONJ.IILPPJKCLIO, GIODPDLCJOG.color.a);
		ALECGJNLLNK.text = INBEPFFJIJG.ToString();
		HNPDKPBBNJF.BOCNBCKMHOI(MNIMDPJAEFF, ECACABAAFDJ: true);
		HNPDKPBBNJF.BOCNBCKMHOI(ALECGJNLLNK, ECACABAAFDJ: true);
		APCFNMEIDEM.KCDPEBICDPI((int)OEDJAIAEONJ.BJHIGAPDGBP, CKGMOEGALKN);
		IBLKJPFNKJE.interactable = true;
		Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(IBLKJPFNKJE.gameObject, OEDJAIAEONJ, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
	}

	public MJHJCPICCOD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CIOOFBPPPHM()
	{
		IBLKJPFNKJE.enabled = false;
		ButtonEventTriggerListener component = IBLKJPFNKJE.GetComponent<ButtonEventTriggerListener>();
		if (component != null)
		{
			UnityEngine.Object.Destroy(component);
		}
	}

	public void PPCLPDHBEPJ(Action<MJHJCPICCOD> JJKNCOLEFOO)
	{
		DFPFOCAHBKI CS_0024_003C_003E8__locals4 = new DFPFOCAHBKI();
		CS_0024_003C_003E8__locals4.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		ButtonEventTriggerListener.GMBACJEEACH(IBLKJPFNKJE).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals4.callback?.Invoke(CS_0024_003C_003E8__locals4._003C_003E4__this);
		};
	}

	public void EIMHGINGCII(bool JMIBAFKJDJF)
	{
		HNPDKPBBNJF.BOCNBCKMHOI(IBLKJPFNKJE, JMIBAFKJDJF);
	}

	public bool FMBHABKBHNA()
	{
		if (AFIOFNKKECK != null)
		{
			return AFIOFNKKECK.EHNNPOAKJCA();
		}
		return false;
	}

	public void PHDAODOHMJJ(uint GLMHFKJLMDP)
	{
		IIOJHCBMEDD.KJKHOEOBEPE(GLMHFKJLMDP != 0);
		IBCAADCONOO.KJKHOEOBEPE(GLMHFKJLMDP != 0);
		if (GLMHFKJLMDP != 0)
		{
			APCFNMEIDEM.PLDEMHHKIGI(IBCAADCONOO, "Avatar", GLMHFKJLMDP);
		}
	}

	public void EJPEDHAFEKI(bool LDIKKALICGJ)
	{
		if (LDIKKALICGJ)
		{
			KDPIAODPNDL.sprite = APCFNMEIDEM.CJLKCPOHAAF("Icon_First");
		}
		KDPIAODPNDL.KJKHOEOBEPE(LDIKKALICGJ);
	}

	public int GCEKNIOOFON()
	{
		return AFIOFNKKECK.BNDLOPMCIMD;
	}

	public void NGPCLGECHKI(int IMBDBDFDNLH)
	{
		FKCCDHGGECC.IGLNLOMBIAG(IMBDBDFDNLH);
	}

	public void JKCLALFNJOG(float IMBDBDFDNLH)
	{
		AFIOFNKKECK.KILIFFFKLCM(IMBDBDFDNLH);
	}

	public void EDBLIIGIEDE(PACDLCIAFCK MMPKPAEKMHG, int IKGOBJCMJJN = 0)
	{
		if (MMPKPAEKMHG == null)
		{
			HNPDKPBBNJF.BOCNBCKMHOI(HOODHEPCCMM, ECACABAAFDJ: false);
			return;
		}
		GGMBBFPLMHH();
		KPFNJNACKOC = MMPKPAEKMHG;
		KAFHJHEGKPE();
		HNPDKPBBNJF.BOCNBCKMHOI(MPIJNJIAOMB, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(HOODHEPCCMM, ECACABAAFDJ: true);
		HNPDKPBBNJF.BOCNBCKMHOI(DLKGNKNFGEA, MMPKPAEKMHG.OCPCPAPOHFG);
		if (IKGOBJCMJJN == 1)
		{
			EJPNLCCMNBC.KJKHOEOBEPE(JLDANEKNAAH: false);
			IBCAADCONOO.KJKHOEOBEPE(JLDANEKNAAH: false);
			HCMMOFMPFGI.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public void PEOIGCAJMMG(bool NFEFMONHJEO)
	{
		if (NFEFMONHJEO)
		{
			KDPIAODPNDL.sprite = APCFNMEIDEM.CJLKCPOHAAF("Icon_DarkzoneExplore");
		}
		KDPIAODPNDL.KJKHOEOBEPE(NFEFMONHJEO);
	}

	public GameObject JPIOMFMLCHN()
	{
		return MDHOHHECOGD.gameObject;
	}

	public void OHJIHOFFOAF(int INBEPFFJIJG)
	{
		if (FKCCDHGGECC != null)
		{
			FKCCDHGGECC.FNPHJKMHNCC(INBEPFFJIJG);
		}
	}

	public void FOJPKBGKIKO(OIJFLKHENML OEDJAIAEONJ, bool CEBFNMDHFAA)
	{
		PACDLCIAFCK mMPKPAEKMHG = new PACDLCIAFCK((uint)OEDJAIAEONJ.FJOHFBDLKDH[0]);
		EDBLIIGIEDE(mMPKPAEKMHG, FEGCIFHONOH: false);
		FJMNGEOGJKF(CEBFNMDHFAA);
		HMHGNCFBPGC(JNFINIOCLBP: true);
		EENEPIMEHAC(mMPKPAEKMHG);
		Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(IBLKJPFNKJE.gameObject, OEDJAIAEONJ, 1, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
	}

	public static KGBALLOEHNG LAMMHPFMGNJ(NIBDDEKOMCL DMLAAAJAFLL, uint INBEPFFJIJG)
	{
		return new KGBALLOEHNG(DMLAAAJAFLL.HFECNFHCGGM, DMLAAAJAFLL.OIGGDPAADEG, DMLAAAJAFLL.CGNFHMLHNPA, DMLAAAJAFLL.KADMJBFIAAG, DMLAAAJAFLL.MIAKJHGBGJA, 4u, INBEPFFJIJG, FDENAMCFNOM: true);
	}

	public void GGGPDANDFID(OIJFLKHENML DMLAAAJAFLL, int LKGOIHJCDHI)
	{
		GGMBBFPLMHH();
		JPCDKDEOKMG = DMLAAAJAFLL;
		DJCFAFCKOAF.color = HOMJKCMHFCE.BNKHNBLJLLJ(DMLAAAJAFLL.LLHOLOLDGHL);
		GIODPDLCJOG.color = HOMJKCMHFCE.BNKHNBLJLLJ(DMLAAAJAFLL.LLHOLOLDGHL, GIODPDLCJOG.color.a);
		APCFNMEIDEM.KCDPEBICDPI((int)DMLAAAJAFLL.BJHIGAPDGBP, CKGMOEGALKN);
		int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(JPCDKDEOKMG.IHCHOJFOAAJ, 0L);
		GFKPGFIOMIB(num, LKGOIHJCDHI);
		Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(IBLKJPFNKJE.gameObject, JPCDKDEOKMG, 0, FHLACNJDNDM: true, NIIFDJDJMNP: false, 0uL, null, null, FGIKNNIFKND: false, IDLJBCFKIDJ: false, BFJDPHDKPDP: true, LJDHIANBLPB: false, MNFKNAJENPP: false, null, DMOHOGKAKJN: true);
	}

	public void KKHAKPAOKLN(bool JMIBAFKJDJF)
	{
		HNPDKPBBNJF.BOCNBCKMHOI(ODCCCOHJOFC, JMIBAFKJDJF);
		HNPDKPBBNJF.BOCNBCKMHOI(ODCCCOHJOFC.transform.parent, JMIBAFKJDJF);
	}

	public void OLFBJKKJLAN(bool KGLHBNLBMMA)
	{
		NDKDJMEBOGA.gameObject.BOCNBCKMHOI(KGLHBNLBMMA);
	}

	public void PIFEODEPDGD(bool LOJFBLFMMMJ = true)
	{
		BFEMBIOHJHE();
		MNIMDPJAEFF.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (LOJFBLFMMMJ)
		{
			MOCACBMMNKC(ODABDEPHICM.CBHNBBGNINH > 0);
		}
		if ((ODABDEPHICM.CBHNBBGNINH > 0) & LOJFBLFMMMJ)
		{
			LKOFIPCLDFP(ODABDEPHICM.CBHNBBGNINH + "/" + ODABDEPHICM.MPHHMBBAMOB);
		}
		else
		{
			LKOFIPCLDFP(Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(ODABDEPHICM.JDCOBDCNKLP.OIAPNLFMIFI, 0L).ToString());
		}
	}

	public void BMKDPFLIDEF(Action EKKHGACDHMG)
	{
		FKCCDHGGECC.HMJCHDLIHIG(EKKHGACDHMG);
	}

	public void EOKNLCFCHHI(int INBEPFFJIJG)
	{
		HNPDKPBBNJF.BOCNBCKMHOI(ABDFHCHKHKF, INBEPFFJIJG != 0);
		KMFOJIPGKDC.text = INBEPFFJIJG.ToString();
	}

	public void FBNLMNFOCND()
	{
		if (NCLIFGJMABN.KMAGMOFBKMM())
		{
			HOODHEPCCMM.GetComponent<LuaBindingNew>()?.BOMPAAMLPKN();
		}
	}

	public void ODFPNIBMLGC(bool ENGBAPFCJIJ)
	{
		BFOOKOHMLPL.KJKHOEOBEPE(!ENGBAPFCJIJ);
		LOHGBAAPMMK.KJKHOEOBEPE(!ENGBAPFCJIJ);
	}

	public void DEGKHDAKPCM(bool JMIBAFKJDJF)
	{
		HNPDKPBBNJF.BOCNBCKMHOI(KNHCHBNEDKL, JMIBAFKJDJF);
	}

	public void FODNHJGGLHD(int INBEPFFJIJG)
	{
		AFIOFNKKECK.FODNHJGGLHD(INBEPFFJIJG);
	}

	public void GIPDDBFAEND(OIJFLKHENML OEDJAIAEONJ, int INBEPFFJIJG = 0, bool CEBFNMDHFAA = false, Transform BLPNAKJNIMC = null, bool OKGBPEFICIG = false)
	{
		AKAENLCMLMC.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (OEDJAIAEONJ.PAPJDGEPNMB == LGKMAACCKOO.GunWeapon.GetHashCode())
		{
			HGPHAOJIIHC(OEDJAIAEONJ.FJOHFBDLKDH[0], 1, null, NCJKIJFDPJD: true, BLPNAKJNIMC);
			FJMNGEOGJKF(CEBFNMDHFAA);
		}
		else if (OEDJAIAEONJ.PAPJDGEPNMB == LGKMAACCKOO.WeaponPart.GetHashCode())
		{
			FOJPKBGKIKO(OEDJAIAEONJ, CEBFNMDHFAA);
		}
		else
		{
			AGBIEHDPONB(OEDJAIAEONJ, INBEPFFJIJG, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, BLPNAKJNIMC, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			FJMNGEOGJKF(CEBFNMDHFAA);
			if (OKGBPEFICIG)
			{
				HNPDKPBBNJF.HKAJBNMPFNJ(IBLKJPFNKJE);
				MHCKECCEIAH.NMHPOPBODFP(IBLKJPFNKJE.gameObject);
			}
		}
		if (LLMACIJAHGJ != null && LLMACIJAHGJ.gameObject != null)
		{
			LLMACIJAHGJ.gameObject.SetActive(OEDJAIAEONJ.PAPJDGEPNMB == LGKMAACCKOO.WeaponModSkin.GetHashCode() || OEDJAIAEONJ.PAPJDGEPNMB == LGKMAACCKOO.WeaponSkin.GetHashCode());
			EGJNFCAECNF(OEDJAIAEONJ.IHCHOJFOAAJ);
		}
		if (OEDJAIAEONJ.PAPJDGEPNMB == 170)
		{
			HNPDKPBBNJF.BOCNBCKMHOI(BDBDCNCIHKE, ECACABAAFDJ: true);
			HNPDKPBBNJF.BOCNBCKMHOI(LMNEIACLGAM, ECACABAAFDJ: true);
			MBKOKEAPHLB.text = OEDJAIAEONJ.GEBMKHDCGCH.Split(FOLNGIKNDAM.BMJKGGMKMKC)[0];
			HFBEKJCNCMB.JPMGGLICMPB(1);
		}
		else
		{
			bool eCACABAAFDJ = OEDJAIAEONJ.MIBCGNGAJNJ > 0 && !CPCHHGOFGPK.POGJMBLBMGG((uint)OEDJAIAEONJ.MIBCGNGAJNJ);
			HNPDKPBBNJF.BOCNBCKMHOI(BDBDCNCIHKE, eCACABAAFDJ);
			HNPDKPBBNJF.BOCNBCKMHOI(LMNEIACLGAM, ECACABAAFDJ: false);
			HFBEKJCNCMB.JPMGGLICMPB(0);
		}
	}

	private void KAFHJHEGKPE(uint? NIDLBGEDHMF = null)
	{
		APCFNMEIDEM.AIOOLNJOLDO(KPFNJNACKOC.HJANMMINPGN, CKGMOEGALKN);
		DJCFAFCKOAF.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)KPFNJNACKOC.LLHOLOLDGHL);
		GIODPDLCJOG.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)KPFNJNACKOC.LLHOLOLDGHL, GIODPDLCJOG.color.a);
		CGHCMPMGBIL.alpha = 1f;
		HNPDKPBBNJF.BOCNBCKMHOI(FAAGNOOILOE, KPFNJNACKOC.DBJAPJGPCKD != 0);
		PACDLCIAFCK.EGPALPACCIF(OKPEIDJDKMK, KPFNJNACKOC);
		HNPDKPBBNJF.BOCNBCKMHOI(NGNOFNHIBGP, KPFNJNACKOC.AJNDDJCCPAL);
		if (KPFNJNACKOC.NJHNENBKMKG != null)
		{
			APCFNMEIDEM.AIOOLNJOLDO(KPFNJNACKOC.NJHNENBKMKG.HJANMMINPGN, MAJDLDEEABL, LEMLBJJJKHP: false);
			HNPDKPBBNJF.BOCNBCKMHOI(LLMACIJAHGJ, ECACABAAFDJ: false);
			if (KPFNJNACKOC.NJHNENBKMKG.GIJACPNFDLI == 3 && KPFNJNACKOC.FNFKJJCHCLM != null)
			{
				HNPDKPBBNJF.BOCNBCKMHOI(CMAMELAILIK, ECACABAAFDJ: true);
				if (KPFNJNACKOC.INOOHKKLAAB != 0)
				{
					MNBCNOONEKO dataById = LKPKEOCIFAI.NIGAIOEHJCM.GetDataById(KPFNJNACKOC.INOOHKKLAAB);
					if (dataById != null)
					{
						APCFNMEIDEM.AIOOLNJOLDO(dataById.HOLIGFLIEDK, AKAENLCMLMC, LEMLBJJJKHP: false);
					}
				}
			}
			else
			{
				HNPDKPBBNJF.BOCNBCKMHOI(CMAMELAILIK, ECACABAAFDJ: false);
			}
		}
		else
		{
			HNPDKPBBNJF.BOCNBCKMHOI(LLMACIJAHGJ, ECACABAAFDJ: false);
		}
		PACDLCIAFCK.JIICLDIDBJN(ALECGJNLLNK, KPFNJNACKOC, null, PBLAKEMPMCJ: false, CGHCMPMGBIL, 0.4f);
		HNPDKPBBNJF.BOCNBCKMHOI(MNIMDPJAEFF, ECACABAAFDJ: false);
		long num = (NIDLBGEDHMF.HasValue ? NIDLBGEDHMF.Value : KPFNJNACKOC.LODIDHFFFIH);
		bool flag = num > 0;
		_ = KPFNJNACKOC.OHGOENDCKKI;
		bool flag2 = KPFNJNACKOC.OHGOENDCKKI != 0 && !flag;
		HNPDKPBBNJF.BOCNBCKMHOI(EJPNLCCMNBC, flag);
		HNPDKPBBNJF.BOCNBCKMHOI(IBCAADCONOO, flag);
		HNPDKPBBNJF.BOCNBCKMHOI(HCMMOFMPFGI, flag2);
		if (flag)
		{
			PCODPEIDJAH dataById2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(num);
			if (dataById2 != null)
			{
				APCFNMEIDEM.PLDEMHHKIGI(IBCAADCONOO, "Avatar", dataById2.IHCHOJFOAAJ);
			}
		}
		EKLJLHLAIFM eKLJLHLAIFM = DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ;
		HNPDKPBBNJF.BOCNBCKMHOI(PNAICAMEKOF, ECACABAAFDJ: false);
		if (eKLJLHLAIFM != null)
		{
			bool eCACABAAFDJ = eKLJLHLAIFM.BBIIHNEJOEK(KPFNJNACKOC.IHCHOJFOAAJ) && !flag && !flag2;
			HNPDKPBBNJF.BOCNBCKMHOI(PNAICAMEKOF, eCACABAAFDJ);
		}
	}

	public void FJKEEHAEEPM(OOHGLABPFIJ OKCLDCCKGEG, NMJDHLCPNBL DCIJLKKEMBO)
	{
		if (AFIOFNKKECK != null)
		{
			AFIOFNKKECK.longPressStart = OKCLDCCKGEG;
			AFIOFNKKECK.longPressEnd = DCIJLKKEMBO;
		}
	}

	public void ALADKDLOJDL(bool NEKLDPPKGEA)
	{
		GPODBHLHPDP.gameObject.KLCJCELOAKB(NEKLDPPKGEA);
	}

	public void ANNIBBKJHLA(ulong GNJBJFIDANB, uint IHCHOJFOAAJ, uint HJBMADMLDLD, uint KDKHEAGMKOD = 0u, bool OLNJLCGMCGL = false, Action CFDNLPJPICF = null, bool IEIJKAKKJDO = false, bool EOIFINEGPDO = false)
	{
		OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(IHCHOJFOAAJ);
		AGBIEHDPONB(oEDJAIAEONJ, 0, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, CFDNLPJPICF, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: false, 0L);
		DLKGNKNFGEA.KJKHOEOBEPE(OLNJLCGMCGL);
		bool flag = KDKHEAGMKOD != 0;
		HNPDKPBBNJF.BOCNBCKMHOI(EJPNLCCMNBC, flag);
		HNPDKPBBNJF.BOCNBCKMHOI(IBCAADCONOO, flag);
		if (flag)
		{
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(KDKHEAGMKOD);
			if (dataById != null)
			{
				APCFNMEIDEM.PLDEMHHKIGI(IBCAADCONOO, "Avatar", dataById.IHCHOJFOAAJ);
			}
		}
		bool flag2 = PGCDLFJOLEL.LJKDKLIKALA(FKLGDKPLALF.NDPKCGCDPKM + GNJBJFIDANB);
		bool kGLHBNLBMMA = (EOIFINEGPDO && !flag2) || PGCDLFJOLEL.OOCOIBFDPPE(FKLGDKPLALF.NDPKCGCDPKM + GNJBJFIDANB) == 1;
		OLFBJKKJLAN(kGLHBNLBMMA);
		HNPDKPBBNJF.BOCNBCKMHOI(PNAICAMEKOF, IEIJKAKKJDO && !flag && FKLGDKPLALF.LEHBEBCMBCK(GNJBJFIDANB));
		NJEACMNLNFB dataById2 = LKPKEOCIFAI.POFLOCECNIK.GetDataById(HJBMADMLDLD);
		AKAENLCMLMC.sprite = APCFNMEIDEM.EHPGOAAHIPF(dataById2.HJANMMINPGN);
		AKAENLCMLMC.KJKHOEOBEPE(JLDANEKNAAH: true);
		Color color = HOMJKCMHFCE.BNKHNBLJLLJ((int)LKPKEOCIFAI.LDMGCJOJDPA.GetDataById(IHCHOJFOAAJ).IILPPJKCLIO);
		DJCFAFCKOAF.color = color;
		color.a = GIODPDLCJOG.color.a;
		GIODPDLCJOG.color = color;
		CKGMOEGALKN.NOKAKOLECDM(DNBKKMFEALF(GNJBJFIDANB));
	}

	public void CHNIONLAFDE(int LLHOLOLDGHL, Sprite HJANMMINPGN, int KOKKEMABOMA = -1, int INBEPFFJIJG = -1, Transform BLPNAKJNIMC = null)
	{
		if (HJANMMINPGN != null)
		{
			CKGMOEGALKN.sprite = HJANMMINPGN;
		}
		DJCFAFCKOAF.color = HOMJKCMHFCE.BNKHNBLJLLJ(LLHOLOLDGHL);
		GIODPDLCJOG.color = HOMJKCMHFCE.BNKHNBLJLLJ(LLHOLOLDGHL, GIODPDLCJOG.color.a);
		Transform transform = ((BLPNAKJNIMC == null) ? IBLKJPFNKJE.transform : BLPNAKJNIMC);
		IBLKJPFNKJE.enabled = BLPNAKJNIMC == null;
		if (BLPNAKJNIMC != null)
		{
			CIOOFBPPPHM();
		}
		if (KOKKEMABOMA >= 0)
		{
			Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(transform.gameObject, HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA), 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
		}
		if (INBEPFFJIJG >= 0)
		{
			ALECGJNLLNK.text = INBEPFFJIJG.ToString();
		}
		MNIMDPJAEFF.KJKHOEOBEPE(INBEPFFJIJG >= 0);
	}

	public void OEFDOBHINHI(uint IHCHOJFOAAJ, int INBEPFFJIJG = 0, long FLHJHNHEODB = 0L, bool NNDHIEINDCA = false, bool DFCNLEAMKFG = false, Transform BLPNAKJNIMC = null)
	{
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(IHCHOJFOAAJ);
		if (oIJFLKHENML != null)
		{
			AGBIEHDPONB(oIJFLKHENML, INBEPFFJIJG, FLHJHNHEODB, NNDHIEINDCA, DFCNLEAMKFG, BLPNAKJNIMC, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
		}
	}

	public void HGPHAOJIIHC(CCLIEPEBJPB JPEAMCBKFNF, Action JJKNCOLEFOO, bool NCJKIJFDPJD, Transform BLPNAKJNIMC, bool BPJAJECNJPL = true, bool HNJIBCAJCLP = false)
	{
		GGMBBFPLMHH();
		EDCIGNLFJCC = JPEAMCBKFNF;
		HGPHAOJIIHC((int)JPEAMCBKFNF.CMJCEJMNODO, (int)JPEAMCBKFNF.CBLHHMLLKCE, JJKNCOLEFOO, NCJKIJFDPJD, BLPNAKJNIMC);
		bool flag = JPEAMCBKFNF.KOPEKKOAHAD > 0 && !HNJIBCAJCLP;
		if (flag)
		{
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(JPEAMCBKFNF.KOPEKKOAHAD, ignoreEmpty: true);
			if (dataById != null)
			{
				APCFNMEIDEM.PLDEMHHKIGI(IBCAADCONOO, "Avatar", dataById.IHCHOJFOAAJ);
			}
		}
		if (JPEAMCBKFNF.ABNCCEFKMDP != 0)
		{
			PMIFHILLFCF.sprite = APCFNMEIDEM.IEBFHBLONCB("Img_BreakNum" + JPEAMCBKFNF.ABNCCEFKMDP + "_S");
			PMIFHILLFCF.color = ((JPEAMCBKFNF.ABNCCEFKMDP < JPEAMCBKFNF.IJFOLBMLCGD) ? OGHFECDKBND.JPDCCPKBBJJ("efefef") : OGHFECDKBND.JPDCCPKBBJJ("f0af14"));
			MHCKECCEIAH.DGGKOILCEBJ(PMIFHILLFCF, 1f);
		}
		HNPDKPBBNJF.BOCNBCKMHOI(DLKGNKNFGEA, JPEAMCBKFNF.OCPCPAPOHFG && !HNJIBCAJCLP);
		HNPDKPBBNJF.BOCNBCKMHOI(EJPNLCCMNBC, flag && !HNJIBCAJCLP);
		HNPDKPBBNJF.BOCNBCKMHOI(IBCAADCONOO, flag);
		HNPDKPBBNJF.BOCNBCKMHOI(OBEMFJMKBLG, JPEAMCBKFNF.ABNCCEFKMDP != 0);
		EKLJLHLAIFM eKLJLHLAIFM = DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ;
		HNPDKPBBNJF.BOCNBCKMHOI(PNAICAMEKOF, ECACABAAFDJ: false);
		if (eKLJLHLAIFM != null)
		{
			bool flag2 = eKLJLHLAIFM.KAKONPFADAI(JPEAMCBKFNF.IHCHOJFOAAJ) && !flag;
			HNPDKPBBNJF.BOCNBCKMHOI(PNAICAMEKOF, BPJAJECNJPL & flag2);
		}
	}

	private void BFEMBIOHJHE()
	{
		OLFBJKKJLAN(ODABDEPHICM.FODBJDFHHJC);
	}

	public void BFDNIMKCBJB(KGBALLOEHNG NLAAMLBEDBF, Action GAMHBELBNHH)
	{
		OOICFEAAMKF CS_0024_003C_003E8__locals3 = new OOICFEAAMKF();
		CS_0024_003C_003E8__locals3.onClickBack = GAMHBELBNHH;
		if (Singleton<NAPNGFEDADM>.Instance.DKBLOCMJINJ(Singleton<FDBHFFLALCK>.Instance.FKGAHJNLFDI) == CDPIKJODCFN.CJOBGLMBHBN.NotOpen)
		{
			OEFDOBHINHI(NLAAMLBEDBF.OEDJAIAEONJ.IHCHOJFOAAJ, (int)NLAAMLBEDBF.DLNMMODBIIJ, 0L);
		}
		ALECGJNLLNK.text = NLAAMLBEDBF.DLNMMODBIIJ.ToString();
		HNPDKPBBNJF.BOCNBCKMHOI(MNIMDPJAEFF, NLAAMLBEDBF.DLNMMODBIIJ != 0);
		CKGMOEGALKN.sprite = APCFNMEIDEM.DJPIJMGCPPB(NLAAMLBEDBF.OEDJAIAEONJ.FDKEAEGJICC);
		DJCFAFCKOAF.color = HOMJKCMHFCE.BNKHNBLJLLJ(NLAAMLBEDBF.OEDJAIAEONJ.IILPPJKCLIO);
		GIODPDLCJOG.color = HOMJKCMHFCE.BNKHNBLJLLJ(NLAAMLBEDBF.OEDJAIAEONJ.IILPPJKCLIO, GIODPDLCJOG.color.a);
		if (CS_0024_003C_003E8__locals3.onClickBack != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(IBLKJPFNKJE.gameObject).onClick = (GameObject go) =>
			{
				CS_0024_003C_003E8__locals3.onClickBack();
			};
		}
		else
		{
			Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(IBLKJPFNKJE.gameObject, NLAAMLBEDBF.OEDJAIAEONJ, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
		}
	}

	public void FNPHJKMHNCC(int INBEPFFJIJG)
	{
		if (AFIOFNKKECK != null)
		{
			AFIOFNKKECK.FNPHJKMHNCC(INBEPFFJIJG);
		}
	}

	public void GFIFGKEEDLM(int IHCHOJFOAAJ, int INBEPFFJIJG, Action KJLINAEHFBG)
	{
		FNLCJCHBKIG CS_0024_003C_003E8__locals2 = new FNLCJCHBKIG();
		CS_0024_003C_003E8__locals2.onclick = KJLINAEHFBG;
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(IHCHOJFOAAJ);
		if (oIJFLKHENML != null)
		{
			ALECGJNLLNK.text = INBEPFFJIJG.ToString();
			APCFNMEIDEM.KCDPEBICDPI(IHCHOJFOAAJ, CKGMOEGALKN);
			DJCFAFCKOAF.color = HOMJKCMHFCE.BNKHNBLJLLJ(oIJFLKHENML.LLHOLOLDGHL);
			GIODPDLCJOG.color = HOMJKCMHFCE.BNKHNBLJLLJ(oIJFLKHENML.LLHOLOLDGHL, GIODPDLCJOG.color.a);
			MHCKECCEIAH.DCCGIKDBLPO(IBLKJPFNKJE).onClick = (GameObject go) =>
			{
				CS_0024_003C_003E8__locals2.onclick?.Invoke();
			};
		}
	}

	public virtual void MHEEICBDOEE()
	{
		for (int i = 0; i < BFKHHPCOGMD.Count; i++)
		{
			BFKHHPCOGMD.get_Item(i).OFCHJEBIIKP();
			BFKHHPCOGMD.set_Item(i, (AJKNCHEJGEA)null);
		}
		BFKHHPCOGMD.Clear();
		if (IBHEMJHAGBI != null)
		{
			IBHEMJHAGBI.OFCHJEBIIKP();
			IBHEMJHAGBI = null;
		}
		if (null != HOODHEPCCMM)
		{
			UnityEngine.Object.Destroy(HOODHEPCCMM.gameObject);
		}
	}

	private void IGEEDENCGJL(float LMPKNNDBFFF, Action JJKNCOLEFOO)
	{
		JOKPLGGKKNO CS_0024_003C_003E8__locals2 = new JOKPLGGKKNO();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		AJKNCHEJGEA item = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(LMPKNNDBFFF, (object obj) =>
		{
			CS_0024_003C_003E8__locals2.callback?.Invoke();
		});
		BFKHHPCOGMD.Add(item);
	}

	public void NHFJKPLEHLN(bool IDJOLHPECMD)
	{
		NACCGGHJAGG.KJKHOEOBEPE(IDJOLHPECMD);
	}

	public void PKMMEHHCFEG(bool FMDHHEJLPML)
	{
		DOGJCEFFCHE.KJKHOEOBEPE(FMDHHEJLPML);
	}

	public void KGCFLHBIACL(bool FMDHHEJLPML = true)
	{
		HLNNAENPBNC.KJKHOEOBEPE(FMDHHEJLPML);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		HOODHEPCCMM = IIHMKDNGOAA;
		LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LOHGBAAPMMK = component.GMBACJEEACH<Transform>("mTrans_QualityNum");
		NGNOFNHIBGP = component.GMBACJEEACH<Transform>("mTrans_SpIcon");
		CMAMELAILIK = component.GMBACJEEACH<Transform>("mTrans_SuitRoot");
		MLMBNPCKMNF = component.GMBACJEEACH<Transform>("mTrans_Choose");
		IIOJHCBMEDD = component.GMBACJEEACH<Transform>("mTrans_Equipped");
		DLKGNKNFGEA = component.GMBACJEEACH<Transform>("mTrans_Lock");
		MNIMDPJAEFF = component.GMBACJEEACH<Transform>("mTrans_Num");
		GNMDEMAPHGN = component.GMBACJEEACH<Transform>("mTrans_Received");
		OMBPKDCNDKA = component.GMBACJEEACH<Transform>("mTrans_GrpReduce");
		FLAEANMGIHK = component.GMBACJEEACH<Transform>("mTrans_DarkZoneEquipped");
		EJNPDBPILNJ = component.GMBACJEEACH<Transform>("mTrans_JPText");
		HCMMOFMPFGI = component.GMBACJEEACH<Transform>("mTrans_Equipped_InWeapon");
		ODEKJBLMEIE = component.GMBACJEEACH<Transform>("mTrans_Equipped_HasParts");
		EJPNLCCMNBC = component.GMBACJEEACH<Transform>("mTrans_Equipped_InGun");
		EAKMIDEBFMN = component.GMBACJEEACH<Transform>("mTrans_Select");
		MPIJNJIAOMB = component.GMBACJEEACH<Transform>("mTrans_Add");
		BKMNGIDKECM = component.GMBACJEEACH<Transform>("mTrans_QualityLine");
		HDNOCBKKKCH = component.GMBACJEEACH<Transform>("mTrans_RedPoint");
		DOGJCEFFCHE = component.GMBACJEEACH<Transform>("mTrans_SelNow");
		MLIFOADNEJB = component.GMBACJEEACH<Transform>("mTrans_Reduce");
		EDOGGLLBNCF = component.GMBACJEEACH<Transform>("mTrans_GrpBg");
		BFOOKOHMLPL = component.GMBACJEEACH<Transform>("mTrans_GrpItem");
		PKLCMEAKIPB = component.GMBACJEEACH<Transform>("mTrans_Fadein");
		KNHCHBNEDKL = component.GMBACJEEACH<Transform>("mTrans_ImgHL");
		OBEMFJMKBLG = component.GMBACJEEACH<Transform>("mTrans_BreakNum");
		ABDFHCHKHKF = component.GMBACJEEACH<Transform>("mTrans_ChooseNum");
		ANNKFKNPHML = component.GMBACJEEACH<Transform>("mTrans_WeaponLocked");
		DEGIMNBGMGM = component.GMBACJEEACH<Transform>("mTrans_RewardEffect");
		MDHOHHECOGD = component.GMBACJEEACH<Transform>("mTrans_ReceivedIcon");
		NMJFDODEMHO = component.GMBACJEEACH<Transform>("mTrans_TargetIcon");
		LLMACIJAHGJ = component.GMBACJEEACH<Transform>("mTrans_PartsEffectType");
		FAAGNOOILOE = component.GMBACJEEACH<Transform>("mTrans_PolarityIcon");
		MFMGKGMLHMC = component.GMBACJEEACH<Transform>("mTrans_TalentDevelop");
		BHOJBIKKNGJ = component.GMBACJEEACH<Transform>("mTrans_CardDisplay");
		GPODBHLHPDP = component.GMBACJEEACH<Transform>("mTrans_Recommend");
		PNAICAMEKOF = component.GMBACJEEACH<Transform>("mTrans_Formation");
		BDBDCNCIHKE = component.GMBACJEEACH<Transform>("mTrans_TimeLimit");
		LMNEIACLGAM = component.GMBACJEEACH<Transform>("mTrans_TimeLimitText");
		HBHILCBHMNK = component.GMBACJEEACH<Transform>("mTrans_SlotNum");
		NACCGGHJAGG = component.GMBACJEEACH<Transform>("mTrans_ChrTalentCopy");
		CKGMOEGALKN = component.GMBACJEEACH<Image>("mImage_Icon");
		DJCFAFCKOAF = component.GMBACJEEACH<Image>("mImage_Rank");
		GIODPDLCJOG = component.GMBACJEEACH<Image>("mImage_Rank2");
		AKAENLCMLMC = component.GMBACJEEACH<Image>("mImage_SuitIcon");
		KDPIAODPNDL = component.GMBACJEEACH<Image>("mImg_RightTop");
		FDICMEEPPGO = component.GMBACJEEACH<Image>("mImage_Bg");
		IBCAADCONOO = component.GMBACJEEACH<Image>("mImage_Head");
		HLNNAENPBNC = component.GMBACJEEACH<Image>("mImg_Sel");
		DBCMBDAMDCA = component.GMBACJEEACH<Image>("mEquip_Light");
		PMIFHILLFCF = component.GMBACJEEACH<Image>("mImg_BreakNum");
		MAJDLDEEABL = component.GMBACJEEACH<Image>("mImg_PartsEffectType");
		OKPEIDJDKMK = component.GMBACJEEACH<Image>("mImg_PolarityIcon");
		KHBHEDKOCEI = component.GMBACJEEACH<Image>("mImg_PolarityIcon_1");
		CECFCAEHLFD = component.GMBACJEEACH<Image>("mImg_WeaponLock");
		DEHMAFFINHG = component.GMBACJEEACH<Image>("mImg_Lock");
		BLDNEEEOHAB = component.GMBACJEEACH<Image>("mImg_Dropup");
		PAMFBDJKMGO = component.GMBACJEEACH<Image>("mImg_PlayerTitle");
		ALECGJNLLNK = component.GMBACJEEACH<Text>("mText_Num");
		HOCBFALEKIO = component.GMBACJEEACH<Text>("mText_Hint");
		MDDLPOHHBMC = component.GMBACJEEACH<Text>("mText_SelectCount");
		DHDOIADOFJP = component.GMBACJEEACH<Text>("mText_JPText");
		KMFOJIPGKDC = component.GMBACJEEACH<Text>("mTxt_ChooseNum");
		MBKOKEAPHLB = component.GMBACJEEACH<Text>("mText_TimeLimit");
		COHCOKLPMNL = component.GMBACJEEACH<Text>("mText_SlotNum");
		HFBEKJCNCMB = component.GMBACJEEACH<TextImgColorList>("mColor_TimeLimit");
		IIELBLPBLKC = component.GMBACJEEACH<Animator>("mAni_Root");
		CGHCMPMGBIL = component.GMBACJEEACH<CanvasGroup>("mCanvasGroup_Text");
		IBLKJPFNKJE = component.GMBACJEEACH<GFButton>("mBtn_Select");
		EFMIGAMDBOC = component.GMBACJEEACH<GFButton>("mBtn_Minus");
		DODANKLOPFJ = component.GMBACJEEACH<GFButton>("mBtn_Reduce");
		FEDNMDPIJAK = component.GMBACJEEACH<Transform>("mTrans_DromFeel");
		KJGFINACNOE = component.GMBACJEEACH<Image>("mImg_Feel");
		ODCCCOHJOFC = component.GMBACJEEACH<GFButton>("mBtn_DromReduce");
		NDKDJMEBOGA = component.GMBACJEEACH<Transform>("mTrans_New");
		LNPBCLBBDPO = component.GMBACJEEACH<Transform>("mTrans_Support");
		ButtonEventTriggerListener.GMBACJEEACH(IBLKJPFNKJE).onClick = (GameObject PJIBLJBPEAO) =>
		{
			MFHKLOCOCCF();
		};
	}

	public void LKOFIPCLDFP(uint EJJKDLANCNB, int ANLJINCFCMO)
	{
		ALECGJNLLNK.text = $"{EJJKDLANCNB}/{ANLJINCFCMO}";
	}

	public void JFGFJEMDPNI(int INBEPFFJIJG)
	{
		FKCCDHGGECC.FODNHJGGLHD(INBEPFFJIJG);
	}

	public virtual void MFHKLOCOCCF(KOOODOBOGBA.OFPKOLFGBEM NCIOMIIICEK = KOOODOBOGBA.OFPKOLFGBEM.Default)
	{
		if (JPCDKDEOKMG != null)
		{
			if (BIFACKGDONA != null)
			{
				BIFACKGDONA(this);
			}
			else if (JPCDKDEOKMG.PAPJDGEPNMB == 10)
			{
				KOOODOBOGBA.OFPKOLFGBEM kEBIICHNIML = ((!Singleton<FBMILMFLJFI>.Instance.IILJAEKLDOK()) ? KOOODOBOGBA.OFPKOLFGBEM.Default : KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
				Singleton<BAOMMGKLFOI>.Instance.NFGAIENEODE((uint)JPCDKDEOKMG.FJOHFBDLKDH[0], kEBIICHNIML);
			}
			else
			{
				NLMJDPDDGON.JLKLAKGIIAK(JPCDKDEOKMG, -1, BIOLIGKLMKG: false, NHFOLONOJIO: false, (ulong)MMEEDJJFNID, null, LEOJMAMPPDH: true);
			}
		}
	}

	public void FBIEDOCDLAP(OOHGLABPFIJ OKCLDCCKGEG, NMJDHLCPNBL DCIJLKKEMBO)
	{
		if (FKCCDHGGECC != null)
		{
			FKCCDHGGECC.longPressStart = OKCLDCCKGEG;
			FKCCDHGGECC.longPressEnd = DCIJLKKEMBO;
		}
	}

	public void DAFEIGDONAF(bool JMIBAFKJDJF)
	{
		MNIMDPJAEFF.gameObject.KLCJCELOAKB(JMIBAFKJDJF);
	}

	public void PCBIJAGGCOP(bool JMIBAFKJDJF)
	{
		HCMMOFMPFGI.gameObject.KLCJCELOAKB(JMIBAFKJDJF);
	}

	public void AIGLICAHNKA(float IMBDBDFDNLH)
	{
		FKCCDHGGECC.KILIFFFKLCM(IMBDBDFDNLH);
	}

	public long BDAJNBJMNKM()
	{
		return MMEEDJJFNID;
	}

	public void CKLMCBCEDHE(bool JMIBAFKJDJF)
	{
		KDPIAODPNDL.KJKHOEOBEPE(JMIBAFKJDJF);
	}

	public void BHJCFLHOJKN(JJANNPBHAFC OKCLDCCKGEG)
	{
		FKCCDHGGECC.GIEADHDPGBM(OKCLDCCKGEG);
	}

	public MJHJCPICCOD(Transform NMMILDIJDLE, bool OCGOGGDCOFE)
	{
		string oICLNGFHCKK = "UICommonFramework/ComItem.prefab";
		GameObject gameObject = UnityEngine.Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(oICLNGFHCKK, MOAEJIFDJCF: false), NMMILDIJDLE);
		MHCKECCEIAH.CDGBJPIFIIN(gameObject.gameObject, NMMILDIJDLE.gameObject);
		gameObject.AJCPPGBMDJO().anchoredPosition = Vector2.zero;
		CABFAEFNFJI(gameObject.transform);
	}

	public void KEAPIOBKENE()
	{
		HNPDKPBBNJF.BOCNBCKMHOI(EJPNLCCMNBC, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(IBCAADCONOO, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(HCMMOFMPFGI, ECACABAAFDJ: false);
	}

	public void NKIIDOOHOBB(Action JJKNCOLEFOO)
	{
		EEFMLIJLMON CS_0024_003C_003E8__locals3 = new EEFMLIJLMON();
		CS_0024_003C_003E8__locals3.callback = JJKNCOLEFOO;
		if (CS_0024_003C_003E8__locals3.callback != null)
		{
			ButtonEventTriggerListener.GMBACJEEACH(ODCCCOHJOFC).onClick = (GameObject go) =>
			{
				CS_0024_003C_003E8__locals3.callback?.Invoke();
			};
		}
	}

	public void MDNMPHICDCM(uint IHCHOJFOAAJ, uint INBEPFFJIJG)
	{
		NPDNLHIBBBM CS_0024_003C_003E8__locals6 = new NPDNLHIBBBM();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.num = INBEPFFJIJG;
		CS_0024_003C_003E8__locals6.itemData = HOMJKCMHFCE.OMFPOKKFHHO(IHCHOJFOAAJ);
		HNPDKPBBNJF.BOCNBCKMHOI(BHOJBIKKNGJ, ECACABAAFDJ: true);
		IGEEDENCGJL(0.7f, () =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.IFACNDIOJAG(CS_0024_003C_003E8__locals6.itemData, CS_0024_003C_003E8__locals6.num);
		});
	}

	public void LLGOPJKHHGB(float IMBDBDFDNLH)
	{
		FKCCDHGGECC.PDGKNKGNPGI(IMBDBDFDNLH);
	}

	public void KJHJBEKMLPC()
	{
		IIELBLPBLKC.SetTrigger("FadeIn");
	}

	public void MPCKKADMPJF(float IMBDBDFDNLH = 0.1f)
	{
		AFIOFNKKECK.interval = IMBDBDFDNLH;
	}

	public void CODEKEIIPJE(OIJFLKHENML DMLAAAJAFLL, Action FAPMMFAGJFE)
	{
		MCCCGJOMMFA CS_0024_003C_003E8__locals2 = new MCCCGJOMMFA();
		CS_0024_003C_003E8__locals2.onClick = FAPMMFAGJFE;
		JPCDKDEOKMG = DMLAAAJAFLL;
		HNPDKPBBNJF.BOCNBCKMHOI(ALECGJNLLNK, ECACABAAFDJ: false);
		APCFNMEIDEM.KCDPEBICDPI((int)DMLAAAJAFLL.IHCHOJFOAAJ, CKGMOEGALKN);
		DJCFAFCKOAF.color = HOMJKCMHFCE.BNKHNBLJLLJ(DMLAAAJAFLL.LLHOLOLDGHL);
		GIODPDLCJOG.color = HOMJKCMHFCE.BNKHNBLJLLJ(DMLAAAJAFLL.LLHOLOLDGHL, GIODPDLCJOG.color.a);
		ButtonEventTriggerListener.GMBACJEEACH(IBLKJPFNKJE).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals2.onClick?.Invoke();
		};
	}

	public void BPAEJGPFFHI(uint BGANPGHFEGM)
	{
		KDPIAODPNDL.KJKHOEOBEPE(JLDANEKNAAH: true);
		APCFNMEIDEM.PHILPLBDEFB(KDPIAODPNDL, BGANPGHFEGM);
	}

	private void OCHFOBPHIAM(OIJFLKHENML OEDJAIAEONJ)
	{
		APCFNMEIDEM.PLDEMHHKIGI(IBCAADCONOO, "Avatar", (uint)OEDJAIAEONJ.FJOHFBDLKDH[0]);
		HNPDKPBBNJF.BOCNBCKMHOI(EJPNLCCMNBC, ECACABAAFDJ: true);
		HNPDKPBBNJF.BOCNBCKMHOI(IBCAADCONOO, ECACABAAFDJ: true);
	}

	public void GNGMDHBKFLG(uint JMHGBDBALDF, uint NNCCABNHDEN)
	{
		if (JMHGBDBALDF < NNCCABNHDEN)
		{
			MNIMDPJAEFF.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
			ALECGJNLLNK.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
			ALECGJNLLNK.text = JMHGBDBALDF + "-" + NNCCABNHDEN;
		}
	}

	public void IOAFGKDEACK(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, string LCJCBNNGCPP, RectTransform MEDBFFEIMGC = null, PPMBNIEFEDN JPPAJHDGPPI = PPMBNIEFEDN.None, int KFHKDLHKMLC = 0, Action<HIDInputBindPage> MEKIKKJOCCL = null)
	{
		if (!NCLIFGJMABN.KMAGMOFBKMM())
		{
			return;
		}
		LuaBindingNew component = HOODHEPCCMM.GetComponent<LuaBindingNew>();
		if (!(component == null) && !(component.JOKJKBCBJAG(LCJCBNNGCPP) == null))
		{
			HIDInputBindPage hIDInputBindPage = HOODHEPCCMM.GGIKAPJFCNL<HIDInputBindPage>();
			hIDInputBindPage.ActiveMode = CHPMMABNCFI.NavigableGrid;
			component.PCADGMCDCHB(EKKHGACDHMG, component.JOKJKBCBJAG(LCJCBNNGCPP).transform, MEDBFFEIMGC, JPPAJHDGPPI, KFHKDLHKMLC);
			if (MEKIKKJOCCL != null)
			{
				hIDInputBindPage.OnSelectAction = (Action<HIDInputBindPage>)Delegate.Combine(hIDInputBindPage.OnSelectAction, MEKIKKJOCCL);
			}
		}
	}

	public void CAOOCLNAOJO(IKCGAADONGD DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL != null)
		{
			EAENICLPAFK = DMLAAAJAFLL;
			ALECGJNLLNK.KJKHOEOBEPE(JLDANEKNAAH: true);
			CGHCMPMGBIL.alpha = 1f;
			if (DMLAAAJAFLL.OEDJAIAEONJ != null)
			{
				AGBIEHDPONB(HOMJKCMHFCE.OMFPOKKFHHO(DMLAAAJAFLL.OEDJAIAEONJ.IHCHOJFOAAJ), 0, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L, CHEKMPBOPHL: false, HKOEGMLAKNC: true);
				KKHAKPAOKLN(DMLAAAJAFLL.GFDNJMBJKEN > 0);
				MLMBNPCKMNF.KJKHOEOBEPE(JLDANEKNAAH: false);
				DAMHKOBHHGM((uint)DMLAAAJAFLL.GFDNJMBJKEN, Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(DMLAAAJAFLL.OEDJAIAEONJ.IHCHOJFOAAJ, MDNIILLFDAD: false, 0L));
				MNIMDPJAEFF.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			else if (DMLAAAJAFLL.JJMOIGJDDKD != null)
			{
				EDBLIIGIEDE(DMLAAAJAFLL.JJMOIGJDDKD, FEGCIFHONOH: true);
				KKHAKPAOKLN(JMIBAFKJDJF: false);
				MLMBNPCKMNF.KJKHOEOBEPE(DMLAAAJAFLL.GFDNJMBJKEN > 0);
				MNIMDPJAEFF.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			HOODHEPCCMM.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			HOODHEPCCMM.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public void HDDEOMCNIEJ(bool KGLHBNLBMMA)
	{
		KDPIAODPNDL.gameObject.BOCNBCKMHOI(KGLHBNLBMMA);
		KDPIAODPNDL.sprite = APCFNMEIDEM.CJLKCPOHAAF("Icon_First");
	}

	public void EDBLIIGIEDE(PACDLCIAFCK MMPKPAEKMHG, bool FEGCIFHONOH, Action<MJHJCPICCOD, object> JJKNCOLEFOO = null, object LCHDHKPOFMB = null, uint? NIDLBGEDHMF = null)
	{
		PDMBPBBEBDH CS_0024_003C_003E8__locals7 = new PDMBPBBEBDH();
		CS_0024_003C_003E8__locals7.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.userData = LCHDHKPOFMB;
		if (MMPKPAEKMHG == null)
		{
			HNPDKPBBNJF.BOCNBCKMHOI(HOODHEPCCMM, ECACABAAFDJ: false);
			return;
		}
		GGMBBFPLMHH();
		KPFNJNACKOC = MMPKPAEKMHG;
		KAFHJHEGKPE(NIDLBGEDHMF);
		KAEKFEPMOGF(JMIBAFKJDJF: false);
		HNPDKPBBNJF.BOCNBCKMHOI(MPIJNJIAOMB, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(HOODHEPCCMM, ECACABAAFDJ: true);
		HNPDKPBBNJF.BOCNBCKMHOI(DLKGNKNFGEA, FEGCIFHONOH && MMPKPAEKMHG.OCPCPAPOHFG);
		if (CS_0024_003C_003E8__locals7.callback != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(IBLKJPFNKJE).onClick = (GameObject go) =>
			{
				CS_0024_003C_003E8__locals7.callback?.Invoke(CS_0024_003C_003E8__locals7._003C_003E4__this, CS_0024_003C_003E8__locals7.userData);
			};
		}
	}

	public void LKOFIPCLDFP(string FMJJMJLKOPC)
	{
		ALECGJNLLNK.text = FMJJMJLKOPC;
	}

	public void NLHFGFIMHHH(float IMBDBDFDNLH)
	{
		AFIOFNKKECK.PDGKNKGNPGI(IMBDBDFDNLH);
	}

	public void GGNMLMHFFMP(OIJFLKHENML DMLAAAJAFLL, int LKGOIHJCDHI)
	{
		GGMBBFPLMHH();
		JPCDKDEOKMG = DMLAAAJAFLL;
		DJCFAFCKOAF.color = HOMJKCMHFCE.BNKHNBLJLLJ(DMLAAAJAFLL.LLHOLOLDGHL);
		GIODPDLCJOG.color = HOMJKCMHFCE.BNKHNBLJLLJ(DMLAAAJAFLL.LLHOLOLDGHL, GIODPDLCJOG.color.a);
		APCFNMEIDEM.OLEOJDEHIMH("Icon/Item/" + DMLAAAJAFLL.HJANMMINPGN, CKGMOEGALKN);
		int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(JPCDKDEOKMG.IHCHOJFOAAJ, 0L);
		ALECGJNLLNK.text = num.ToString();
		if (num >= LKGOIHJCDHI)
		{
			ALECGJNLLNK.color = BJELBPNBMGF.JPDCCPKBBJJ("EFEFEF");
		}
		else
		{
			ALECGJNLLNK.color = BJELBPNBMGF.JPDCCPKBBJJ("FF5E41");
		}
		Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(IBLKJPFNKJE.gameObject, JPCDKDEOKMG, 0, FHLACNJDNDM: true, NIIFDJDJMNP: false, 0uL, null, null, FGIKNNIFKND: false, IDLJBCFKIDJ: false, BFJDPHDKPDP: true);
	}

	public static Sprite DNBKKMFEALF(ulong GNJBJFIDANB)
	{
		FKLGDKPLALF fKLGDKPLALF = Singleton<LIKELBFEHGG>.Instance.NNCKKPJHFAB(GNJBJFIDANB);
		if (fKLGDKPLALF == null)
		{
			return null;
		}
		int num = (int)fKLGDKPLALF.IPOLIIDKOEJ.First();
		NKIPIDONODB dataById = LKPKEOCIFAI.JHPPBKAKDBO.GetDataById(num);
		if (dataById == null)
		{
			return null;
		}
		return APCFNMEIDEM.BJPNHDBKMPC(dataById.BLLCDKMMMCF);
	}

	public void CKDLKBIOEAE(float IMBDBDFDNLH = 0.1f)
	{
		FKCCDHGGECC.interval = IMBDBDFDNLH;
	}

	public void MMGENNMKPJJ()
	{
		DEHMAFFINHG.color = OGHFECDKBND.JPDCCPKBBJJ("C9C8CE");
	}

	public void NEKENOLFAJM(bool OLNJLCGMCGL)
	{
		DLKGNKNFGEA.gameObject.JMHGAPHAOEO(OLNJLCGMCGL);
	}

	public void CIDOEJIEPNH(string PNGCMDKCJHK)
	{
		FEDNMDPIJAK.gameObject.SetActive(PNGCMDKCJHK != "");
		if (PNGCMDKCJHK != "")
		{
			KJGFINACNOE.sprite = APCFNMEIDEM.DJPIJMGCPPB("Dorm", PNGCMDKCJHK);
		}
	}

	public void MOCACBMMNKC(bool HAGLNLAFGNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 82;
		/*Error near IL_0004: Unknown opcode: 0xAA*/;
	}

	public void FLMAELDAEOK(bool OLNJLCGMCGL)
	{
		ANNKFKNPHML.gameObject.SetActive(OLNJLCGMCGL);
		if (CECFCAEHLFD != null)
		{
			CECFCAEHLFD.gameObject.SetActive(value: true);
		}
	}

	public void NKIFDEBDADN(bool NMBFAHLNFFF)
	{
		Animation componentInChildren = HDNOCBKKKCH.GetComponentInChildren<Animation>();
		if (componentInChildren != null)
		{
			componentInChildren.enabled = NMBFAHLNFFF;
		}
	}

	public int FIAPNMBMPEE()
	{
		return FKCCDHGGECC.BNDLOPMCIMD;
	}

	public void KAEKFEPMOGF(bool JMIBAFKJDJF)
	{
		HNPDKPBBNJF.BOCNBCKMHOI(EAKMIDEBFMN, JMIBAFKJDJF);
	}

	public void AFDKFACFPBI(OIJFLKHENML OEDJAIAEONJ)
	{
		bool flag = Singleton<KCCEOAPFOEH>.Instance.CPDADNGFIOM(OEDJAIAEONJ.IHCHOJFOAAJ);
		FEDNMDPIJAK.gameObject.SetActive(flag);
		if (flag)
		{
			KJGFINACNOE.sprite = Singleton<JIHMNDGPNMF>.Instance.LNACCOBCIAP("GeneralUI/Icon_LobbyColor");
		}
	}

	private void EENEPIMEHAC(PACDLCIAFCK MMPKPAEKMHG)
	{
		if (MMPKPAEKMHG == null)
		{
			HNPDKPBBNJF.BOCNBCKMHOI(HOODHEPCCMM, ECACABAAFDJ: false);
			return;
		}
		HNPDKPBBNJF.BOCNBCKMHOI(MPIJNJIAOMB, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(HOODHEPCCMM, ECACABAAFDJ: true);
		APCFNMEIDEM.JONMPCMJAGD(MMPKPAEKMHG.HJANMMINPGN, CKGMOEGALKN);
		DJCFAFCKOAF.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)MMPKPAEKMHG.LLHOLOLDGHL);
		GIODPDLCJOG.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)MMPKPAEKMHG.LLHOLOLDGHL, GIODPDLCJOG.color.a);
	}

	public void HMJCHDLIHIG(Action EKKHGACDHMG)
	{
		AFIOFNKKECK.HMJCHDLIHIG(EKKHGACDHMG);
	}

	public void MHHDAIGPGJD(int INBEPFFJIJG)
	{
		FKCCDHGGECC.ECLJHLHHIEH(INBEPFFJIJG);
	}

	public void FCCAHDPPBFK(bool KGLHBNLBMMA)
	{
		KDPIAODPNDL.gameObject.BOCNBCKMHOI(KGLHBNLBMMA);
	}

	public Transform IGPGPFPFPKL()
	{
		return HOODHEPCCMM;
	}

	private void IFACNDIOJAG(OIJFLKHENML OEDJAIAEONJ, uint INBEPFFJIJG)
	{
		JLMFOJCPLPE CS_0024_003C_003E8__locals6 = new JLMFOJCPLPE();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.itemData = OEDJAIAEONJ;
		CS_0024_003C_003E8__locals6.num = INBEPFFJIJG;
		if (IBHEMJHAGBI != null)
		{
			IBHEMJHAGBI.OFCHJEBIIKP();
			IBHEMJHAGBI = null;
		}
		IBHEMJHAGBI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.3f, (object obj) =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.JMAMJEGMEBP(CS_0024_003C_003E8__locals6.itemData, CS_0024_003C_003E8__locals6.num);
		});
	}

	public void GGMBBFPLMHH()
	{
		HNPDKPBBNJF.BOCNBCKMHOI(new List<Component>
		{
			OBEMFJMKBLG, BHOJBIKKNGJ, ABDFHCHKHKF, EJPNLCCMNBC, ODEKJBLMEIE, HCMMOFMPFGI, IBCAADCONOO, DLKGNKNFGEA, DBCMBDAMDCA, LLMACIJAHGJ,
			FAAGNOOILOE, HDNOCBKKKCH, AKAENLCMLMC, CMAMELAILIK, NGNOFNHIBGP, ANNKFKNPHML, PAMFBDJKMGO, GPODBHLHPDP, PNAICAMEKOF, MFMGKGMLHMC,
			LNPBCLBBDPO, NACCGGHJAGG
		}, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(MNIMDPJAEFF, ECACABAAFDJ: true);
		HNPDKPBBNJF.BOCNBCKMHOI(ALECGJNLLNK, ECACABAAFDJ: true);
		OLFBJKKJLAN(KGLHBNLBMMA: false);
		CGHCMPMGBIL.alpha = 1f;
	}

	public void PFCPJLGOLFJ(bool CMBIENOKPJB)
	{
		HNPDKPBBNJF.BOCNBCKMHOI(BLDNEEEOHAB, CMBIENOKPJB);
		APCFNMEIDEM.KCDPEBICDPI("Icon_LobbyBuff", BLDNEEEOHAB);
	}

	public void AJPNHAKJPKP(uint IHCHOJFOAAJ, int LLHOLOLDGHL, int INBEPFFJIJG = 0, long FLHJHNHEODB = 0L, bool NNDHIEINDCA = false, bool DFCNLEAMKFG = false, Transform BLPNAKJNIMC = null, Action PLCGFDNJJPI = null)
	{
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(IHCHOJFOAAJ);
		if (oIJFLKHENML != null)
		{
			AGBIEHDPONB(oIJFLKHENML, INBEPFFJIJG, FLHJHNHEODB, NNDHIEINDCA, DFCNLEAMKFG, BLPNAKJNIMC, PLCGFDNJJPI, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			if (oIJFLKHENML.PAPJDGEPNMB == 174)
			{
				HNPDKPBBNJF.BOCNBCKMHOI(BDBDCNCIHKE, ECACABAAFDJ: true);
				HNPDKPBBNJF.BOCNBCKMHOI(LMNEIACLGAM, ECACABAAFDJ: false);
				HFBEKJCNCMB.JPMGGLICMPB(0);
			}
			Color color = HOMJKCMHFCE.BNKHNBLJLLJ(LLHOLOLDGHL);
			DJCFAFCKOAF.color = color;
			color.a = GIODPDLCJOG.color.a;
			GIODPDLCJOG.color = color;
		}
	}

	public void GFKPGFIOMIB(long PKBBDPBFJNI, long PCGGPJCJDNJ)
	{
		string text = MHCKECCEIAH.DGFGJMINGKG(PKBBDPBFJNI);
		string text2 = MHCKECCEIAH.DGFGJMINGKG(PCGGPJCJDNJ);
		if (PKBBDPBFJNI < PCGGPJCJDNJ)
		{
			ALECGJNLLNK.text = "<color=#FF5E41>" + text + "</color>/" + text2;
		}
		else
		{
			ALECGJNLLNK.text = text + "/" + text2;
		}
	}

	public void CCHABJBDALL(GFPDJEOLCMC DMLAAAJAFLL, Action JJKNCOLEFOO = null, bool OFHHHEICDGH = false)
	{
		FAOFILALPMM CS_0024_003C_003E8__locals3 = new FAOFILALPMM();
		CS_0024_003C_003E8__locals3.callback = JJKNCOLEFOO;
		GGMBBFPLMHH();
		EGAJENCNBJL eGAJENCNBJL = DMLAAAJAFLL.INPCDELNIBI();
		if (DMLAAAJAFLL == null || eGAJENCNBJL == null)
		{
			return;
		}
		JPCDKDEOKMG = HOMJKCMHFCE.OMFPOKKFHHO(DMLAAAJAFLL.MCGAGLHLLPG);
		APCFNMEIDEM.KCDPEBICDPI((int)JPCDKDEOKMG.IHCHOJFOAAJ, CKGMOEGALKN);
		GIODPDLCJOG.color = HOMJKCMHFCE.BNKHNBLJLLJ(JPCDKDEOKMG.LLHOLOLDGHL, GIODPDLCJOG.color.a);
		DJCFAFCKOAF.color = HOMJKCMHFCE.BNKHNBLJLLJ(JPCDKDEOKMG.LLHOLOLDGHL, DJCFAFCKOAF.color.a);
		HNPDKPBBNJF.BOCNBCKMHOI(HOODHEPCCMM, ECACABAAFDJ: true);
		HNPDKPBBNJF.BOCNBCKMHOI(MNIMDPJAEFF, ECACABAAFDJ: false);
		bool eCACABAAFDJ = OFHHHEICDGH && Singleton<CDKEAIBCBLG>.Instance.IOFPDCPPKLC(DMLAAAJAFLL.BJHIGAPDGBP);
		HNPDKPBBNJF.BOCNBCKMHOI(LNPBCLBBDPO.parent, eCACABAAFDJ);
		HNPDKPBBNJF.BOCNBCKMHOI(LNPBCLBBDPO, eCACABAAFDJ);
		HNPDKPBBNJF.BOCNBCKMHOI(DLKGNKNFGEA, DMLAAAJAFLL.GMAAODLDPNI);
		HNPDKPBBNJF.BOCNBCKMHOI(BDBDCNCIHKE, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(LMNEIACLGAM, ECACABAAFDJ: false);
		PMIFHILLFCF.sprite = APCFNMEIDEM.IEBFHBLONCB("Img_BreakNum" + (DMLAAAJAFLL.ABNCCEFKMDP + 1) + "_S");
		PMIFHILLFCF.color = ((DMLAAAJAFLL.ABNCCEFKMDP < eGAJENCNBJL.BIKAHDKDGHE) ? OGHFECDKBND.JPDCCPKBBJJ("efefef") : OGHFECDKBND.JPDCCPKBBJJ("f0af14"));
		OBEMFJMKBLG.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (CS_0024_003C_003E8__locals3.callback != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(IBLKJPFNKJE).onClick = (GameObject go) =>
			{
				CS_0024_003C_003E8__locals3.callback?.Invoke();
			};
		}
	}

	public void FPNPPHIPMGF(bool JMIBAFKJDJF)
	{
		HOODHEPCCMM.gameObject.KLCJCELOAKB(JMIBAFKJDJF);
	}

	public void CBIPHMHCHHI(bool GFDABLKFBKG)
	{
		IBLKJPFNKJE.interactable = !GFDABLKFBKG;
		EAKMIDEBFMN.KJKHOEOBEPE(GFDABLKFBKG);
	}

	public void IKBIKOEMPNH(bool KGLHBNLBMMA)
	{
		if (KGLHBNLBMMA)
		{
			KDPIAODPNDL.KJKHOEOBEPE(KGLHBNLBMMA);
			APCFNMEIDEM.KCDPEBICDPI("Icon_ItemExtra", KDPIAODPNDL);
		}
	}

	public void AGBIEHDPONB(OIJFLKHENML OEDJAIAEONJ, int INBEPFFJIJG = 0, long FLHJHNHEODB = 0L, bool NNDHIEINDCA = false, bool DFCNLEAMKFG = false, Transform BLPNAKJNIMC = null, Action GLJMANKBFFB = null, bool LOJFBLFMMMJ = false, bool GLHLJCMAEEH = false, bool EKLEMOKFHNL = true, long HKPEGBNEMKM = 0L, bool CHEKMPBOPHL = false, bool HKOEGMLAKNC = false)
	{
		JACJKILJCCF CS_0024_003C_003E8__locals3 = new JACJKILJCCF();
		CS_0024_003C_003E8__locals3.clickAction = GLJMANKBFFB;
		GGMBBFPLMHH();
		JPCDKDEOKMG = OEDJAIAEONJ;
		MMEEDJJFNID = FLHJHNHEODB;
		FPBPNJPKBFG = HKPEGBNEMKM;
		int num = JPCDKDEOKMG.PAPJDGEPNMB;
		bool flag = num == 37;
		PAMFBDJKMGO.gameObject.KLCJCELOAKB(flag);
		CKGMOEGALKN.gameObject.KLCJCELOAKB(!flag);
		if (EKLEMOKFHNL)
		{
			if (flag)
			{
				LCNDODPFMJK dataById = LKPKEOCIFAI.PGCEGBCHNLE.GetDataById(JPCDKDEOKMG.IHCHOJFOAAJ);
				if (dataById != null)
				{
					APCFNMEIDEM.DGKDEOMDLPM(dataById.HJANMMINPGN, PAMFBDJKMGO);
				}
				else
				{
					APCFNMEIDEM.KCDPEBICDPI((int)JPCDKDEOKMG.IHCHOJFOAAJ, CKGMOEGALKN);
				}
			}
			else
			{
				APCFNMEIDEM.KCDPEBICDPI((int)JPCDKDEOKMG.IHCHOJFOAAJ, CKGMOEGALKN);
			}
		}
		Color color = HOMJKCMHFCE.BNKHNBLJLLJ(JPCDKDEOKMG.LLHOLOLDGHL);
		DJCFAFCKOAF.color = color;
		color.a = GIODPDLCJOG.color.a;
		GIODPDLCJOG.color = color;
		int num2 = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(JPCDKDEOKMG.IHCHOJFOAAJ, MDNIILLFDAD: false, 0L);
		string text = INBEPFFJIJG.ToString();
		bool flag2 = !CPCHHGOFGPK.OOPINDOCFFJ.Contains(num);
		if (flag2 & NNDHIEINDCA)
		{
			string arg = num2.ToString();
			if (LAAEJEMKHAG)
			{
				arg = CPCHHGOFGPK.GBNNCEMEJID(num2);
				text = CPCHHGOFGPK.GBNNCEMEJID(INBEPFFJIJG);
			}
			string format = "{0}/{1}";
			if (num2 < INBEPFFJIJG)
			{
				format = "<color=#FF5E41>{0}</color>/{1}";
			}
			ALECGJNLLNK.text = string.Format(format, arg, text);
		}
		else
		{
			ALECGJNLLNK.text = text;
		}
		MNIMDPJAEFF.gameObject.KLCJCELOAKB(flag2 && INBEPFFJIJG > 0);
		Transform transform = ((BLPNAKJNIMC == null) ? IBLKJPFNKJE.transform : BLPNAKJNIMC);
		if (transform != IBLKJPFNKJE.transform)
		{
			CIOOFBPPPHM();
		}
		else
		{
			IBLKJPFNKJE.enabled = true;
		}
		if (CS_0024_003C_003E8__locals3.clickAction != null)
		{
			ButtonEventTriggerListener.GMBACJEEACH(transform).onClick = (GameObject go) =>
			{
				CS_0024_003C_003E8__locals3.clickAction();
			};
		}
		else if (!HKOEGMLAKNC)
		{
			Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(transform.gameObject, OEDJAIAEONJ, 0, DFCNLEAMKFG, NIIFDJDJMNP: false, (ulong)FLHJHNHEODB, null, null, FGIKNNIFKND: false, GLHLJCMAEEH, CHEKMPBOPHL, LOJFBLFMMMJ);
		}
		LLMACIJAHGJ.KJKHOEOBEPE(JPCDKDEOKMG.PAPJDGEPNMB == 60 || JPCDKDEOKMG.PAPJDGEPNMB == 61);
		EGJNFCAECNF(JPCDKDEOKMG.IHCHOJFOAAJ);
		if (num == 170 || FPBPNJPKBFG != 0L)
		{
			HNPDKPBBNJF.BOCNBCKMHOI(BDBDCNCIHKE, ECACABAAFDJ: true);
			HNPDKPBBNJF.BOCNBCKMHOI(LMNEIACLGAM, ECACABAAFDJ: true);
			if (FPBPNJPKBFG == 0L)
			{
				MBKOKEAPHLB.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(1117), OEDJAIAEONJ.GEBMKHDCGCH.Split(FOLNGIKNDAM.BMJKGGMKMKC)[0]);
				HFBEKJCNCMB.JPMGGLICMPB(1);
			}
			else
			{
				MBKOKEAPHLB.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(1117), NJLJGIPKOMP.BOHEOKDPIOB(FPBPNJPKBFG));
				HFBEKJCNCMB.JPMGGLICMPB(0);
			}
		}
		else
		{
			bool eCACABAAFDJ = OEDJAIAEONJ.MIBCGNGAJNJ > 0 && !CPCHHGOFGPK.POGJMBLBMGG((uint)OEDJAIAEONJ.MIBCGNGAJNJ);
			HNPDKPBBNJF.BOCNBCKMHOI(BDBDCNCIHKE, eCACABAAFDJ);
			HNPDKPBBNJF.BOCNBCKMHOI(LMNEIACLGAM, ECACABAAFDJ: false);
			HFBEKJCNCMB.JPMGGLICMPB(0);
		}
		if (OEDJAIAEONJ.NLCEOGLCJCH == 165)
		{
			OCHFOBPHIAM(OEDJAIAEONJ);
		}
		if (OEDJAIAEONJ.NLCEOGLCJCH == 31)
		{
			MNIMDPJAEFF.KJKHOEOBEPE(JLDANEKNAAH: false);
			bool flag3 = IPOOJMGOLIE.DGNFHLBIGKF();
			NHFJKPLEHLN(flag3 && Singleton<IPOOJMGOLIE>.Instance.EEBALJBFGDE((ulong)FLHJHNHEODB));
		}
		AFDKFACFPBI(OEDJAIAEONJ);
	}

	public void BKMIPJHJKBD(CCLIEPEBJPB DMLAAAJAFLL, Action JJKNCOLEFOO, bool BPJAJECNJPL = true)
	{
		HGPHAOJIIHC(DMLAAAJAFLL, JJKNCOLEFOO, NCJKIJFDPJD: false, null, BPJAJECNJPL);
		FLMAELDAEOK(OLNJLCGMCGL: false);
	}

	[CompilerGenerated]
	private void JJOPHIKAFIC(GameObject PJIBLJBPEAO)
	{
		MFHKLOCOCCF();
	}

	public void ELFNLKIGMFA(Sprite GNBFEIFBMOJ, string BELCNPIMCGB)
	{
		if (GNBFEIFBMOJ != null)
		{
			CKGMOEGALKN.sprite = GNBFEIFBMOJ;
		}
		ALECGJNLLNK.text = BELCNPIMCGB;
	}

	public bool GGAMCFHBHBP()
	{
		return HOODHEPCCMM.gameObject.activeSelf;
	}

	public void ECLJHLHHIEH(int INBEPFFJIJG)
	{
		AFIOFNKKECK.ECLJHLHHIEH(INBEPFFJIJG);
	}

	public void EMEKLHGJJBL(bool JMIBAFKJDJF)
	{
		DEGIMNBGMGM.gameObject.JMHGAPHAOEO(JMIBAFKJDJF);
	}

	private void EGJNFCAECNF(uint KOKKEMABOMA)
	{
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA);
		if (oIJFLKHENML == null)
		{
			return;
		}
		if (oIJFLKHENML.PAPJDGEPNMB == 60)
		{
			MKMOGDHAEGO dataById = LKPKEOCIFAI.HOPDEKKEICI.GetDataById(KOKKEMABOMA);
			if (dataById != null)
			{
				MAJDLDEEABL?.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(dataById.GEELFIJMOKP ? "UIRes/Sprites/GeneralUI/Icon_WeaponPaint_Effect" : "UIRes/Sprites/GeneralUI/Icon_WeaponPaint"));
			}
		}
		else if (oIJFLKHENML.PAPJDGEPNMB == 61)
		{
			IPLKCKKPEBM dataById2 = LKPKEOCIFAI.CIIMGBJJPDD.GetDataById(KOKKEMABOMA);
			if (dataById2 != null)
			{
				MAJDLDEEABL?.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(dataById2.GEELFIJMOKP ? "UIRes/Sprites/GeneralUI/Icon_WeaponPaint_Effect" : "UIRes/Sprites/GeneralUI/Icon_WeaponPaint"));
			}
		}
	}

	public void HIEGOIPGMAI(CCACJCMPLPE DMLAAAJAFLL, Action JJKNCOLEFOO = null, bool OFHHHEICDGH = false)
	{
		BILBAABBDKD CS_0024_003C_003E8__locals3 = new BILBAABBDKD();
		CS_0024_003C_003E8__locals3.callback = JJKNCOLEFOO;
		GGMBBFPLMHH();
		if (DMLAAAJAFLL == null)
		{
			return;
		}
		JPCDKDEOKMG = HOMJKCMHFCE.OMFPOKKFHHO(DMLAAAJAFLL.MCGAGLHLLPG);
		APCFNMEIDEM.KCDPEBICDPI((int)JPCDKDEOKMG.IHCHOJFOAAJ, CKGMOEGALKN);
		GIODPDLCJOG.color = HOMJKCMHFCE.BNKHNBLJLLJ(JPCDKDEOKMG.LLHOLOLDGHL, GIODPDLCJOG.color.a);
		DJCFAFCKOAF.color = HOMJKCMHFCE.BNKHNBLJLLJ(JPCDKDEOKMG.LLHOLOLDGHL, DJCFAFCKOAF.color.a);
		HNPDKPBBNJF.BOCNBCKMHOI(HOODHEPCCMM, ECACABAAFDJ: true);
		HNPDKPBBNJF.BOCNBCKMHOI(MNIMDPJAEFF, ECACABAAFDJ: false);
		bool eCACABAAFDJ = OFHHHEICDGH && Singleton<CDKEAIBCBLG>.Instance.KAKBEKDDDHA(DMLAAAJAFLL.BJHIGAPDGBP);
		HNPDKPBBNJF.BOCNBCKMHOI(LNPBCLBBDPO.parent, eCACABAAFDJ);
		HNPDKPBBNJF.BOCNBCKMHOI(LNPBCLBBDPO, eCACABAAFDJ);
		HNPDKPBBNJF.BOCNBCKMHOI(DLKGNKNFGEA, DMLAAAJAFLL.GMAAODLDPNI);
		HNPDKPBBNJF.BOCNBCKMHOI(BDBDCNCIHKE, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(LMNEIACLGAM, ECACABAAFDJ: false);
		if (CS_0024_003C_003E8__locals3.callback != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(IBLKJPFNKJE).onClick = (GameObject go) =>
			{
				CS_0024_003C_003E8__locals3.callback?.Invoke();
			};
		}
	}

	public void HAOHFPOEOHO(string MNGPLOBIJOI, string PNGCMDKCJHK)
	{
		FEDNMDPIJAK.gameObject.SetActive(PNGCMDKCJHK != "");
		if (PNGCMDKCJHK != "")
		{
			KJGFINACNOE.sprite = APCFNMEIDEM.DJPIJMGCPPB(MNGPLOBIJOI, PNGCMDKCJHK);
		}
	}

	public void IGLNLOMBIAG(int IMBDBDFDNLH)
	{
		AFIOFNKKECK.IGLNLOMBIAG(IMBDBDFDNLH);
	}
}
