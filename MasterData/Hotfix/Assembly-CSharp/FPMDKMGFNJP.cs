using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF.DarKov.AVG;
using GF2.Message;
using UnityEngine;

public sealed class FPMDKMGFNJP : JJLHGCCHEDD, LKNPLACOLKF
{
	private readonly struct LGGPLFDEIDO(uint KANBFHACCCK, string HIJCLIPIHLO)
	{
		public readonly uint DMHCKOJOPNN = KANBFHACCCK;

		public readonly string GAOCGIAIMNH = HIJCLIPIHLO;
	}

	private sealed class IAKAPCPEGLK
	{
		public uint DMHCKOJOPNN;

		public string PGOIBKFGLIA;

		public string JIHMJKMMILL;

		public string GAOCGIAIMNH;

		public bool DAJCLJDFIEC;

		public CCKAKICGKCH LFGDCEDABMF;

		public IAKAPCPEGLK()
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

	private enum DMMIGILMOPE
	{
		Idle,
		PreparingView,
		Finishing,
		Playing,
		Error
	}

	private sealed class DHDEGAEFPJP
	{
		public readonly DarKovAVGCommandData GHLHMEDANLJ;

		public readonly MKKDKGOLNNB MDIGJKCMJOO;

		public float OFANECFKGCB;

		public bool IOPBHEECAFM;

		public bool BKIMACNDIIK;

		public DHDEGAEFPJP(DarKovAVGCommandData IPGDKGJKDNO, MKKDKGOLNNB HBLPAOKBJDK)
		{
			GHLHMEDANLJ = IPGDKGJKDNO;
			MDIGJKCMJOO = HBLPAOKBJDK;
		}
	}

	[CompilerGenerated]
	private sealed class AEBNNLPBCGJ
	{
		public string startPageId;

		public FPMDKMGFNJP _003C_003E4__this;

		internal unsafe void PIDGCOFMDAP()
		{
			//IL_0008: Invalid comparison between Unknown and F8
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0007: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((double)/*Error near IL_000a: Stack underflow*/ < *(double*)(nint)/*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000f: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0011: Stack underflow*/ != /*Error near IL_0011: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 7;
			/*Error: End of method reached without returning.*/;
		}

		internal unsafe void MCAJOCGOFNJ()
		{
			//IL_0008: Invalid comparison between Unknown and F8
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0007: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((double)/*Error near IL_000a: Stack underflow*/ < *(double*)(nint)/*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000f: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0011: Stack underflow*/ != /*Error near IL_0011: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 7;
			/*Error: End of method reached without returning.*/;
		}

		internal bool HNNMMFGELPC(DarKovAVGPage page)
		{
			if (page != null)
			{
				return string.Equals(page.pageId, startPageId, StringComparison.Ordinal);
			}
			return false;
		}

		public AEBNNLPBCGJ()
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
	private sealed class OJOEOCLKNFP
	{
		public int session;

		public FPMDKMGFNJP _003C_003E4__this;

		internal void OHEIIOJIEHE(DarKovAVGDebugOverlay overlay)
		{
			if (session == _003C_003E4__this.JOCCDBMKDAG && _003C_003E4__this.HDIMBONJPPF)
			{
				_003C_003E4__this.HDIMBONJPPF = false;
				_003C_003E4__this.MLKHBMKAFCG = true;
				_003C_003E4__this.HCMDFLKEFBN = overlay;
				_003C_003E4__this.EEOIBIFLHDJ();
				_003C_003E4__this.LCIPHECOAEC();
				Action iGKPFJAEJIO = _003C_003E4__this.IGKPFJAEJIO;
				_003C_003E4__this.IGKPFJAEJIO = null;
				iGKPFJAEJIO?.Invoke();
			}
		}

		public OJOEOCLKNFP()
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

		internal void HFALEEAJLHI(string error)
		{
			if (session == _003C_003E4__this.JOCCDBMKDAG)
			{
				_003C_003E4__this.HDIMBONJPPF = false;
				_003C_003E4__this.IGKPFJAEJIO = null;
				_003C_003E4__this.NJFDHFEIJLN("AVG 正式 UI 初始化失败：" + error);
			}
		}
	}

	[CompilerGenerated]
	private sealed class IAMCKGDAMCF
	{
		public FPMDKMGFNJP _003C_003E4__this;

		public string pageId;

		internal unsafe void HOPHMIDOBHO()
		{
			//IL_000f: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0004: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0011: Stack underflow*/ != ((byte[])/*Error near IL_000f: Stack underflow*/)[*(ushort*)456145234])
			{
				/*Error: Invalid branch target*/;
			}
			_ = 7;
			/*Error: End of method reached without returning.*/;
		}

		internal unsafe void CKFLCBGEJLI()
		{
			//IL_000f: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0004: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0011: Stack underflow*/ != ((byte[])/*Error near IL_000f: Stack underflow*/)[*(ushort*)456145234])
			{
				/*Error: Invalid branch target*/;
			}
			_ = 7;
			/*Error: End of method reached without returning.*/;
		}

		public IAMCKGDAMCF()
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
	private sealed class GGEIAGOAIEB
	{
		public FPMDKMGFNJP _003C_003E4__this;

		public JOLFJKEJHFD reason;

		public string error;

		public CFIGJCCHPIM interruptReason;

		internal void INPABICDDKH()
		{
			_003C_003E4__this.KOHHCEFAPJP(reason, error, interruptReason);
		}

		public GGEIAGOAIEB()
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

	private const float LJGAGMLGHHE = 1f;

	private const float HCOOCKEFHLE = 0.5f;

	private const float LADGIPIIPGO = 10f;

	private OCFCBBLHGHM ANGPGCKJFIB;

	private readonly DFIMDKEMGFB DDMDNCJLLJD = new DFIMDKEMGFB();

	private DarKovAVGDebugOverlay HCMDFLKEFBN;

	private DarKovAVGInGameNarrationView HANIMAIOFHN;

	private DarKovAVGScenario EACOCLKPGJN;

	private DarKovAVGDialogueLine LGIMHNGGCBC;

	private int DOFCFOAIAOB = -1;

	private bool KFIMPICGKDJ;

	private DMKMMCGGAKC? MBGHDIACEIA;

	private string KGKMPPENDHP = string.Empty;

	private string KHBPIIJMNOB = string.Empty;

	private DMMIGILMOPE AGJGCDIDOIH;

	private Dictionary<string, DarKovAVGPage> HFMAIPHEGAP;

	private DarKovAVGPage OPKJBFFOBDK;

	private int IOKAKACKOIB;

	private float GOPKODBBODC;

	private float NDGBGICJCHA;

	private DarKovAVGCommandData GHJKILDDNAO;

	private readonly List<DHDEGAEFPJP> EDJPDAKFANN = new List<DHDEGAEFPJP>();

	private DarKovAVGPresentation EOOMNCKCGFA;

	private DAEMFKDMBDP IKNJDDMONKG;

	private readonly List<IDisposable> FGGBGDEDNIB = new List<IDisposable>();

	private readonly Queue<LGGPLFDEIDO> DKEHGFJLKPN = new Queue<LGGPLFDEIDO>();

	private readonly Queue<LGGPLFDEIDO> GDAOMKLFEKB = new Queue<LGGPLFDEIDO>();

	private IAKAPCPEGLK KGKHABIKDHJ;

	private bool CCJCMKGDIBG;

	private CCKAKICGKCH IDHOAIIELKP;

	private bool HHDCNKCLLBO;

	private CCKAKICGKCH LIGMECDHBOA;

	private bool CFAALIFPLDE;

	private bool KLJHDEFEFEL;

	private JLIMJEELNFH PMENKMAIEBE;

	private bool NJHFLHHBJCK;

	private bool FKNNEMJAFFJ;

	private bool CEAOAHHACEN;

	private float IHMIGNGJCKG = -1f;

	private float FEEHNKHNFFE = -1f;

	private float BJEDFINODJP = -1f;

	private readonly PCEBOPNAFCJ EIKCEGKIACF = new PCEBOPNAFCJ();

	private bool NGJKALGKKDC;

	private string NIEOIMGCECF;

	private bool FLIHLGBLBCF;

	private Action JCHHJJDBMFK;

	private bool KGAMMINGJKP;

	private uint PGBBJICJCIO;

	private bool CGCPLPPIFFC;

	private uint LHLADAMKBPO;

	private bool CPFLMFKIAAA;

	private bool PMJECBOEJJO;

	private bool NNBBPEIAKCH;

	private bool LNNOKDKLBIP;

	private bool IHDLHHPFCMI = true;

	private JOLFJKEJHFD HKFDPCEEBJB = JOLFJKEJHFD.Aborted;

	private CFIGJCCHPIM MCIIOPAFNKO;

	private bool JPCFFPNJLCA;

	private bool JEJCBMCDDCJ;

	private bool LDBAPGIMPAD;

	private EFMHHANNLLE OHMMLMKCMHO;

	private string EHJBCEKDEOC = "AVGWindow";

	private string EKJKJBHHAMG;

	private string LLNFMAEEGHA = "Avatar_Head_CHA_FacilitatorC";

	private Sprite JFNAAPEONBJ;

	private readonly ANIPIMKLNGF JCHMDFLIJAF;

	private bool MLKHBMKAFCG;

	private bool HDIMBONJPPF;

	private int JOCCDBMKDAG;

	private Action IGKPFJAEJIO;

	private bool NEKNCDLECIF;

	private float MLAPKDGCMEL;

	private Action JCHMKDJFJBF;

	private bool OIMDPMKMBED;

	[CompilerGenerated]
	private bool BMJGLGBDGHL__BackingField;

	private bool CDFNIFDOPFK;

	private bool EEAGCBGPDGC
	{
		get
		{
			if (!OIMDPMKMBED)
			{
				if (HANIMAIOFHN != null)
				{
					return HANIMAIOFHN.GABIINNFGKN;
				}
				return false;
			}
			return true;
		}
	}

	private bool IGLGGMJCDCJ
	{
		get
		{
			if (EACOCLKPGJN != null)
			{
				return OHMMLMKCMHO == EFMHHANNLLE.InGameNarration;
			}
			return false;
		}
	}

	private bool DFFAIPHJMNK
	{
		get
		{
			if (!JEJCBMCDDCJ)
			{
				return JCHMDFLIJAF.KPBAMJJPMJB;
			}
			return false;
		}
	}

	private bool JMPMDLNJKKJ
	{
		get
		{
			if (AGJGCDIDOIH != DMMIGILMOPE.Playing && AGJGCDIDOIH != DMMIGILMOPE.PreparingView)
			{
				return AGJGCDIDOIH == DMMIGILMOPE.Finishing;
			}
			return true;
		}
	}

	public bool GNIHNLMGBFH
	{
		[CompilerGenerated]
		get
		{
			return BMJGLGBDGHL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BMJGLGBDGHL__BackingField = value;
		}
	}

	public bool FOKJCICPHJH => JMPMDLNJKKJ;

	public bool FBMHJNOPDKE
	{
		get
		{
			if (AGJGCDIDOIH == DMMIGILMOPE.Playing)
			{
				return OHMMLMKCMHO != EFMHHANNLLE.InGameNarration;
			}
			return false;
		}
	}

	private EEFIHPPLCOE NEBODKGPJLG
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	private bool HHMIKLEKMNJ
	{
		get
		{
			if (JMPMDLNJKKJ)
			{
				return true;
			}
			if (GDAOMKLFEKB.Count > 0 || MLKHBMKAFCG || HDIMBONJPPF)
			{
				return true;
			}
			if (DKEHGFJLKPN.Count > 0)
			{
				return HFCEILPGGCP();
			}
			return false;
		}
	}

	private bool DGHLLPACIFK
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	private string JDDFNGEEOJD => string.Format("avg state={0} id={1} lane={2}", AGJGCDIDOIH, PGBBJICJCIO, CCJCMKGDIBG ? IDHOAIIELKP.ToString() : "-") + $" normalQ={DKEHGFJLKPN.Count} nestedQ={GDAOMKLFEKB.Count}" + " suspended=" + (KGKHABIKDHJ?.PGOIBKFGLIA ?? "-") + "/" + (KGKHABIKDHJ?.JIHMJKMMILL ?? "-") + $" panel={MLKHBMKAFCG}/{HDIMBONJPPF}";

	public override bool PNGDGPHKMAF => true;

	public event Action<DarKovAVGFinishResult> HGOLLIJAOMA;

	public event Action FDKENPKFEKB;

	public event Action LMLJINCLFPI;

	private void GDIDNJGLGDM(bool MPPMONFCFDI)
	{
		DDMDNCJLLJD.GGMBBFPLMHH();
		DOBEOKCDLHM();
		PGBBJICJCIO = 0u;
		NIEOIMGCECF = null;
		CCJCMKGDIBG = false;
		EKJKJBHHAMG = null;
		JCHHJJDBMFK = null;
		if (HCMDFLKEFBN != null)
		{
			HCMDFLKEFBN.EHMAIGAACAG();
		}
		OEADPNOLPJF();
		IKNJDDMONKG?.HHBIKEHCDKD();
		GOFKIHEONOL();
		JNOFHJPAIFG();
		OIMDPMKMBED = false;
		AHCHABKEDNL();
		if (HCMDFLKEFBN != null)
		{
			HCMDFLKEFBN.BNMIMODLHDJ();
			HCMDFLKEFBN.GAAMPHKHEIN();
		}
		if (HANIMAIOFHN != null)
		{
			HANIMAIOFHN.BNMIMODLHDJ();
			HANIMAIOFHN.DDNAFOLLLAL();
		}
		if (HDIMBONJPPF || (!ELJBAGGJIPK() && !JCHMDFLIJAF.DNGJFJKKMAF))
		{
			PNDPLAECINI();
		}
		EACOCLKPGJN = null;
		OHMMLMKCMHO = EFMHHANNLLE.FullScreen;
		EHJBCEKDEOC = "AVGWindow";
		LGIMHNGGCBC = null;
		DOFCFOAIAOB = -1;
		KFIMPICGKDJ = false;
		OPKJBFFOBDK = null;
		HFMAIPHEGAP = null;
		EDJPDAKFANN.Clear();
		GHJKILDDNAO = null;
		FKNNEMJAFFJ = false;
		NGJKALGKKDC = false;
		PMJECBOEJJO = false;
		CEAOAHHACEN = false;
		IHMIGNGJCKG = -1f;
		FEEHNKHNFFE = -1f;
		BJEDFINODJP = -1f;
		LLNFMAEEGHA = "Avatar_Head_CHA_FacilitatorC";
		JFNAAPEONBJ = null;
		if (EOOMNCKCGFA != null)
		{
			EOOMNCKCGFA.KGMHJINBNED();
		}
		AGJGCDIDOIH = DMMIGILMOPE.Idle;
		if (!CDFNIFDOPFK && !ELJBAGGJIPK())
		{
			AGFEKNEEHPK(ECACABAAFDJ: false);
		}
		if (MPPMONFCFDI)
		{
			KGKMPPENDHP = string.Empty;
			KHBPIIJMNOB = string.Empty;
		}
	}

	private bool BHKAOANNFMK()
	{
		if (!IGLGGMJCDCJ)
		{
			if (HCMDFLKEFBN != null)
			{
				return HCMDFLKEFBN.JGFCMPIDEGA();
			}
			return false;
		}
		if (HANIMAIOFHN != null)
		{
			return HANIMAIOFHN.JGFCMPIDEGA();
		}
		return false;
	}

	public override void LPGHBBNLIFA()
	{
		KJLMGBDFFNG();
		if (KLJHDEFEFEL)
		{
			PMENKMAIEBE = JLIMJEELNFH.IMEHFOJFKKB;
			PMENKMAIEBE?.HBADCEFODGB(this);
		}
	}

	private void JNOFHJPAIFG()
	{
		if (JPCFFPNJLCA && KGKHABIKDHJ == null)
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(110089u, GMAEOPGFOHI);
			JPCFFPNJLCA = false;
		}
	}

	private void CMKMFIELLGJ()
	{
		if (FHPPCFNGEEC(OPKJBFFOBDK))
		{
			FKNNEMJAFFJ = true;
			KFIMPICGKDJ = false;
			LCIPHECOAEC();
			HCMDFLKEFBN.CEENGEIKLPH(PPPEAFMFOCE: false);
			HCMDFLKEFBN.BCDANIFDOMP(OPKJBFFOBDK.option, IOINMGKJOFF);
		}
	}

	public int JKIBHKHFDJL(CCKAKICGKCH EMONFLOJIAG)
	{
		if (EMONFLOJIAG != CCKAKICGKCH.Nested)
		{
			return DKEHGFJLKPN.Count;
		}
		return GDAOMKLFEKB.Count;
	}

	private void LMKBFBDNOEK(float PHLIBECGKMO)
	{
		if (!KHHJLJGONBG.IKBACHHINGG(EHJBCEKDEOC) || !KFIMPICGKDJ || FKNNEMJAFFJ || CEAOAHHACEN || GHJKILDDNAO != null || FHPPCFNGEEC(OPKJBFFOBDK) || IJOLKFMGDAP() || KLKNBIEJKBO() || BJEDFINODJP >= 0f || OJEKPINMJFC() || BHKAOANNFMK())
		{
			FEEHNKHNFFE = -1f;
			return;
		}
		if (FEEHNKHNFFE < 0f)
		{
			FEEHNKHNFFE = 0.5f;
			return;
		}
		FEEHNKHNFFE -= PHLIBECGKMO;
		if (!(FEEHNKHNFFE > 0f))
		{
			FEEHNKHNFFE = -1f;
			MCHDLFOLIFB();
		}
	}

	private void DDLPGDHLCFK(string BHOGADKFOCF, string FGLFAKPDCAB, string HIJCLIPIHLO)
	{
		KJLMGBDFFNG();
		EPHBCNIJPGM();
		NIEOIMGCECF = HIJCLIPIHLO;
		BHOGADKFOCF = BHOGADKFOCF?.Trim();
		GLEMHGHJLOF(0u, BHOGADKFOCF, FGLFAKPDCAB);
		if (string.IsNullOrEmpty(BHOGADKFOCF))
		{
			NJFDHFEIJLN("AVG 播放失败：剧情 ID 不能为空");
			return;
		}
		DDMDNCJLLJD.NAJGOAKOHFA = DFIMDKEMGFB.GGCDOCNGCEF.Loading;
		if (!ANGPGCKJFIB.NCHMKAODIHA(BHOGADKFOCF, out EACOCLKPGJN, out var PGJKIKKCAPJ))
		{
			NJFDHFEIJLN(PGJKIKKCAPJ);
		}
		else
		{
			JAAGCPGNACH(BHOGADKFOCF, FGLFAKPDCAB);
		}
	}

	private void ENNNBINFMJD(string FGLFAKPDCAB)
	{
		HFMAIPHEGAP = (from page in EACOCLKPGJN.pages
			where page != null && !string.IsNullOrWhiteSpace(page.pageId)
			group page by page.pageId).ToDictionary((IGrouping<string, DarKovAVGPage> group) => group.Key, (IGrouping<string, DarKovAVGPage> group) => group.First());
		if (HFMAIPHEGAP.Count == 0)
		{
			NJFDHFEIJLN("AVG 图结构没有有效 Page");
			return;
		}
		foreach (DarKovAVGPage value in HFMAIPHEGAP.Values)
		{
			NCEMFKODKPI(value);
			CIGCHBOKHEG(value);
		}
		string dDDBJCFCICI;
		if (string.IsNullOrWhiteSpace(FGLFAKPDCAB))
		{
			dDDBJCFCICI = ((!string.IsNullOrWhiteSpace(EACOCLKPGJN.entryPageId)) ? EACOCLKPGJN.entryPageId : EACOCLKPGJN.pages.FirstOrDefault((DarKovAVGPage page) => page != null && !string.IsNullOrWhiteSpace(page.pageId))?.pageId);
		}
		else
		{
			dDDBJCFCICI = FGLFAKPDCAB;
		}
		IGNOCBJHPDL(dDDBJCFCICI);
	}

	private bool OJEKPINMJFC()
	{
		if (!IGLGGMJCDCJ)
		{
			if (HCMDFLKEFBN != null)
			{
				return HCMDFLKEFBN.OJACHNFHIDJ();
			}
			return false;
		}
		if (HANIMAIOFHN != null)
		{
			return HANIMAIOFHN.OJACHNFHIDJ();
		}
		return false;
	}

	public void KGENPKENDLN(bool DOPNDNCHIAB)
	{
		JEJCBMCDDCJ = DOPNDNCHIAB;
	}

	private void NOIGKAJMJFH(uint PKLHLHFFCLD)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.EsAvgPlotLog, null, new ODKDBJNFPGG
		{
			NEHAAJCANMG = 0u,
			DMHCKOJOPNN = PGBBJICJCIO,
			OFCHBADIANN = PKLHLHFFCLD,
			FOOAJHAKAPD = LHLADAMKBPO,
			ECACHAFPGOH = (CPFLMFKIAAA ? 1u : 0u)
		});
	}

	private void NJFDHFEIJLN(string PGJKIKKCAPJ)
	{
		string text = (string.IsNullOrEmpty(PGJKIKKCAPJ) ? "未知 AVG 错误" : PGJKIKKCAPJ);
		DFIMDKEMGFB.NIBCPOHBOBF fEIMEFLPJGM = DDMDNCJLLJD.CGDGFIMPEEE(text, EACOCLKPGJN?.id);
		HKFKJDGGMLI(JOLFJKEJHFD.Error, text);
		AGJGCDIDOIH = DMMIGILMOPE.Error;
		KGKMPPENDHP = text;
		Debug.LogError("[DarKovAVG] " + KGKMPPENDHP);
		DFIMDKEMGFB.KEOEILEBBKO(fEIMEFLPJGM);
	}

	private unsafe void IGNOCBJHPDL(string DDDBJCFCICI)
	{
		IAMCKGDAMCF CS_0024_003C_003E8__locals6 = new IAMCKGDAMCF();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.pageId = DDDBJCFCICI;
		if (string.IsNullOrWhiteSpace(CS_0024_003C_003E8__locals6.pageId))
		{
			HKFKJDGGMLI(KGAMMINGJKP ? JOLFJKEJHFD.Skipped : JOLFJKEJHFD.Completed);
			return;
		}
		if (HFMAIPHEGAP == null || !HFMAIPHEGAP.TryGetValue(CS_0024_003C_003E8__locals6.pageId, out var value))
		{
			NJFDHFEIJLN("AVG Page 不存在 pageId=" + CS_0024_003C_003E8__locals6.pageId);
			return;
		}
		string text = PAMEMNNBLIG.NJEBAEIGFJE(value, EHJBCEKDEOC);
		EFMHHANNLLE eFMHHANNLLE = PAMEMNNBLIG.FOMGGNIAHKO(text);
		if (!KHHJLJGONBG.IKBACHHINGG(text) && HCMDFLKEFBN != null && HCMDFLKEFBN.ABEHEMFLMAE())
		{
			AHCHABKEDNL();
			EKJKJBHHAMG = CS_0024_003C_003E8__locals6.pageId;
		}
		else if ((eFMHHANNLLE != EFMHHANNLLE.FullScreen || OCALAKALOIF(() =>
		{
			//IL_000f: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0004: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0011: Stack underflow*/ != ((byte[])/*Error near IL_000f: Stack underflow*/)[*(ushort*)456145234])
			{
				/*Error: Invalid branch target*/;
			}
			_ = 7;
			/*Error: End of method reached without returning.*/;
		})) && (eFMHHANNLLE != EFMHHANNLLE.InGameNarration || ECPIGLCOHPO(() =>
		{
			//IL_000f: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0004: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0011: Stack underflow*/ != ((byte[])/*Error near IL_000f: Stack underflow*/)[*(ushort*)456145234])
			{
				/*Error: Invalid branch target*/;
			}
			_ = 7;
			/*Error: End of method reached without returning.*/;
		})))
		{
			AHCHABKEDNL();
			OPKJBFFOBDK = value;
			EHJBCEKDEOC = text;
			try
			{
				HPNOIOLNHEJ(eFMHHANNLLE);
			}
			catch (Exception ex)
			{
				NJFDHFEIJLN("AVG UI 格式切换失败 format=" + text + ": " + ex.Message);
				return;
			}
			if (HCMDFLKEFBN != null)
			{
				HCMDFLKEFBN.LBLDLGMGLDM();
			}
			IOKAKACKOIB = 0;
			GHJKILDDNAO = null;
			GOPKODBBODC = 0f;
			NDGBGICJCHA = 0f;
			FKNNEMJAFFJ = false;
			KFIMPICGKDJ = false;
			IHMIGNGJCKG = -1f;
			FEEHNKHNFFE = -1f;
			BJEDFINODJP = -1f;
			if (HCMDFLKEFBN != null)
			{
				HCMDFLKEFBN.CEENGEIKLPH(PPPEAFMFOCE: true);
			}
			COJECFNINEH();
			GJEHLFKILNJ();
		}
	}

	private void EPHBCNIJPGM()
	{
		if (!HHDCNKCLLBO)
		{
			LJLLNDELKDE();
		}
		CDFNIFDOPFK = true;
		try
		{
			if (JMPMDLNJKKJ)
			{
				HKFKJDGGMLI(IGLGGMJCDCJ ? JOLFJKEJHFD.Interrupted : JOLFJKEJHFD.Aborted, string.Empty, IGLGGMJCDCJ ? CFIGJCCHPIM.Replaced : CFIGJCCHPIM.None, EGJMJPGDGIL: true);
			}
			else
			{
				FHDCJJFFLPF(MPPMONFCFDI: false);
			}
		}
		finally
		{
			CDFNIFDOPFK = false;
		}
		EIKCEGKIACF.DPKIFEBIKEK();
		FLIHLGBLBCF = false;
	}

	private void GOFKIHEONOL()
	{
		if (HCMDFLKEFBN == null)
		{
			HCMDFLKEFBN = null;
			IKNJDDMONKG = null;
		}
		if (EOOMNCKCGFA == null)
		{
			EOOMNCKCGFA = null;
			IKNJDDMONKG = null;
		}
		if (HANIMAIOFHN == null)
		{
			HANIMAIOFHN = null;
		}
	}

	private bool KLKNBIEJKBO()
	{
		return EDJPDAKFANN.Any((DHDEGAEFPJP item) => item.MDIGJKCMJOO == MKKDKGOLNNB.InputWait || item.MDIGJKCMJOO == MKKDKGOLNNB.InputWaitSkippable);
	}

	private static bool HMJGALHBBFB(string IMBDBDFDNLH, bool HHENFOPAKGD)
	{
		if (bool.TryParse(IMBDBDFDNLH, out var result))
		{
			return result;
		}
		if (int.TryParse(IMBDBDFDNLH, out var result2))
		{
			return result2 != 0;
		}
		return HHENFOPAKGD;
	}

	internal void LGGPPNAFBJP(string BHOGADKFOCF, string DDDBJCFCICI)
	{
		DDLPGDHLCFK(BHOGADKFOCF, DDDBJCFCICI, null);
	}

	private void GJEHLFKILNJ()
	{
		List<DarKovAVGCommandData> list = OPKJBFFOBDK.commands ?? new List<DarKovAVGCommandData>();
		while (IOKAKACKOIB < list.Count)
		{
			DarKovAVGCommandData darKovAVGCommandData = list.get_Item(IOKAKACKOIB++);
			if (darKovAVGCommandData == null)
			{
				continue;
			}
			if (darKovAVGCommandData.commandId == "PlotOver")
			{
				HKFKJDGGMLI(KGAMMINGJKP ? JOLFJKEJHFD.Skipped : JOLFJKEJHFD.Completed);
				return;
			}
			MKKDKGOLNNB iLCDJPJKMIA = ((!(darKovAVGCommandData.commandId == "Wait") && !(darKovAVGCommandData.commandId == "DisableClick")) ? MKKDKGOLNNB.NoWait : MKKDKGOLNNB.Default);
			MKKDKGOLNNB mKKDKGOLNNB = PHDMMBFCHDH.COKLNKHMAIG(darKovAVGCommandData.waitType, iLCDJPJKMIA);
			if (mKKDKGOLNNB == MKKDKGOLNNB.NoWait || mKKDKGOLNNB == MKKDKGOLNNB.Add || mKKDKGOLNNB == MKKDKGOLNNB.AddSkippable || mKKDKGOLNNB == MKKDKGOLNNB.PageWait || mKKDKGOLNNB == MKKDKGOLNNB.PageWaitSkippable || mKKDKGOLNNB == MKKDKGOLNNB.InputWait || mKKDKGOLNNB == MKKDKGOLNNB.InputWaitSkippable)
			{
				EDJPDAKFANN.Add(new DHDEGAEFPJP(darKovAVGCommandData, mKKDKGOLNNB));
				continue;
			}
			GHJKILDDNAO = darKovAVGCommandData;
			GOPKODBBODC = JJMAELGHLNH(darKovAVGCommandData);
			if (GOPKODBBODC <= 0f)
			{
				HBBFMJGODOE();
			}
			return;
		}
		BONBOFDJCNI(0f);
		if (AGJGCDIDOIH == DMMIGILMOPE.Playing && OPKJBFFOBDK != null)
		{
			PBAKEKJLCGM();
		}
	}

	private static void CIGCHBOKHEG(DarKovAVGPage LHKIBIICEFP)
	{
		List<DarKovAVGCommandData> list = LHKIBIICEFP?.commands;
		if (list == null || list.Count == 0)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			DarKovAVGCommandData darKovAVGCommandData = list.get_Item(i);
			if (darKovAVGCommandData == null || !string.Equals(darKovAVGCommandData.commandId, "Particle", StringComparison.OrdinalIgnoreCase) || !LBGFIIOAFHJ(darKovAVGCommandData.sourceMacro))
			{
				continue;
			}
			if (darKovAVGCommandData.resolvedResources == null)
			{
				darKovAVGCommandData.resolvedResources = new Dictionary<string, string>();
			}
			darKovAVGCommandData.resolvedResources.set_Item("communicationAnchor", "Character");
			if (string.IsNullOrWhiteSpace(darKovAVGCommandData.GetResolved("targetCharacter")))
			{
				string value = CMMBBAHOILH(list, i, darKovAVGCommandData.sourceMacro);
				if (!string.IsNullOrWhiteSpace(value))
				{
					darKovAVGCommandData.resolvedResources.set_Item("targetCharacter", value);
				}
			}
		}
	}

	private bool BMMMICBAPAO()
	{
		if (AGJGCDIDOIH != DMMIGILMOPE.Playing || !IGLGGMJCDCJ)
		{
			return false;
		}
		if (!JEJCBMCDDCJ && DMAIBPDOCDD.FGBACJJCFIB != null)
		{
			GPIGNBCAPEM(!DMAIBPDOCDD.FGBACJJCFIB.FLIEAFHCOJM);
		}
		return EEAGCBGPDGC;
	}

	private static bool IOIHMJGPGBE(DarKovAVGCommandData IPGDKGJKDNO, string EAOCOPKFKBH, out string JPPNLLAHIOL)
	{
		JPPNLLAHIOL = string.Empty;
		if (IPGDKGJKDNO == null || !string.Equals(IPGDKGJKDNO.sourceMacro, EAOCOPKFKBH, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (!string.Equals(IPGDKGJKDNO.commandId, "AddEffect", StringComparison.OrdinalIgnoreCase) && !string.Equals(IPGDKGJKDNO.commandId, "Tween", StringComparison.OrdinalIgnoreCase) && !string.Equals(IPGDKGJKDNO.commandId, "CustomCharacter", StringComparison.OrdinalIgnoreCase) && !string.Equals(IPGDKGJKDNO.commandId, "CharacterOff", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		JPPNLLAHIOL = IPGDKGJKDNO.Get("Arg1").Trim();
		return !string.IsNullOrEmpty(JPPNLLAHIOL);
	}

	private void KOHHCEFAPJP(JOLFJKEJHFD MOCNOCHBIGD, string PGJKIKKCAPJ, CFIGJCCHPIM BLHBIODBDMD)
	{
		string bHOGADKFOCF = EACOCLKPGJN?.id ?? string.Empty;
		FHDCJJFFLPF(MOCNOCHBIGD != JOLFJKEJHFD.Error);
		HKFDPCEEBJB = MOCNOCHBIGD;
		MCIIOPAFNKO = BLHBIODBDMD;
		if (MOCNOCHBIGD == JOLFJKEJHFD.Error)
		{
			KGKMPPENDHP = PGJKIKKCAPJ ?? string.Empty;
			AGJGCDIDOIH = DMMIGILMOPE.Error;
		}
		if (!FLIHLGBLBCF)
		{
			FLIHLGBLBCF = true;
			NJHFLHHBJCK = DKEHGFJLKPN.Count > 0 || GDAOMKLFEKB.Count > 0 || KGKHABIKDHJ != null;
			HGOLLIJAOMA?.Invoke(new DarKovAVGFinishResult(MOCNOCHBIGD, bHOGADKFOCF, PGJKIKKCAPJ, BLHBIODBDMD));
		}
	}

	private void OPJAOEOCFCN()
	{
		IKNJDDMONKG?.HHBIKEHCDKD();
		IKNJDDMONKG = null;
		if (HCMDFLKEFBN != null)
		{
			HCMDFLKEFBN.Clicked = null;
			HCMDFLKEFBN.SkipClicked = null;
			HCMDFLKEFBN.BackClicked = null;
			HCMDFLKEFBN.LogClicked = null;
			HCMDFLKEFBN.BacklogCloseRequested = null;
			HCMDFLKEFBN.FKBEHNIDJED();
		}
		HCMDFLKEFBN = null;
		if (EOOMNCKCGFA != null)
		{
			EOOMNCKCGFA.FKBEHNIDJED();
		}
		EOOMNCKCGFA = null;
	}

	private void COJECFNINEH()
	{
		if (IGLGGMJCDCJ || HCMDFLKEFBN == null || OPKJBFFOBDK == null)
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		List<DarKovAVGCommandData> commands = OPKJBFFOBDK.commands;
		if (commands != null)
		{
			foreach (DarKovAVGCommandData item in commands)
			{
				if (item != null && (string.Equals(item.commandId, "Character", StringComparison.OrdinalIgnoreCase) || string.Equals(item.commandId, "ShowLive2D", StringComparison.OrdinalIgnoreCase)))
				{
					string text = item.Get("Arg3");
					if (string.IsNullOrWhiteSpace(text))
					{
						text = item.Get("position");
					}
					if (HNHFAFFMNNM(text))
					{
						flag = true;
					}
					else if (LEHHJCOEOKL(text))
					{
						flag2 = true;
					}
				}
			}
		}
		if (!flag)
		{
			HCMDFLKEFBN.GAAMPHKHEIN("Left");
		}
		if (!flag2)
		{
			HCMDFLKEFBN.GAAMPHKHEIN("Right");
		}
	}

	private bool PGBHLKPHKID(string IMBDBDFDNLH, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		bool nDIHHOANPCB = ACLGDNFGNMA.CNMIGNIMOPM(IMBDBDFDNLH) && Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD == 1;
		if (!ACLGDNFGNMA.BLENEJLLNKJ(IMBDBDFDNLH, nDIHHOANPCB, out var NOMCGIHAALC, out var AIAFJJENNMK, out PGJKIKKCAPJ))
		{
			return false;
		}
		if (string.IsNullOrWhiteSpace(IMBDBDFDNLH))
		{
			LLNFMAEEGHA = "Avatar_Head_CHA_FacilitatorC";
			JFNAAPEONBJ = null;
			if (HANIMAIOFHN != null)
			{
				HANIMAIOFHN.DDNAFOLLLAL();
			}
			return true;
		}
		if (string.Equals(LLNFMAEEGHA, NOMCGIHAALC, StringComparison.Ordinal) && JFNAAPEONBJ != null)
		{
			if (HANIMAIOFHN != null)
			{
				HANIMAIOFHN.KPGDDECJGOJ(JFNAAPEONBJ);
			}
			return true;
		}
		Sprite sprite;
		try
		{
			sprite = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(AIAFJJENNMK);
		}
		catch (Exception arg)
		{
			PGJKIKKCAPJ = $"旁白头像加载异常 path={AIAFJJENNMK}\n{arg}";
			return false;
		}
		if (sprite == null)
		{
			PGJKIKKCAPJ = "旁白头像加载失败 path=" + AIAFJJENNMK;
			return false;
		}
		LLNFMAEEGHA = NOMCGIHAALC;
		JFNAAPEONBJ = sprite;
		if (HANIMAIOFHN != null)
		{
			HANIMAIOFHN.KPGDDECJGOJ(sprite);
		}
		return true;
	}

	private void AGFEKNEEHPK(bool ECACABAAFDJ)
	{
		if (GNIHNLMGBFH != ECACABAAFDJ)
		{
			GNIHNLMGBFH = ECACABAAFDJ;
			if (ECACABAAFDJ)
			{
				FDKENPKFEKB?.Invoke();
			}
			else
			{
				LMLJINCLFPI?.Invoke();
			}
		}
	}

	private static bool HNHFAFFMNNM(string OPADFCOKLIM)
	{
		string text = OPADFCOKLIM?.Trim();
		if (!string.IsNullOrEmpty(text) && !string.Equals(text, "Left", StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(text, "左", StringComparison.Ordinal);
		}
		return true;
	}

	private void GLEMHGHJLOF(uint KANBFHACCCK, string BHOGADKFOCF, string FGLFAKPDCAB)
	{
		string text;
		if (HHDCNKCLLBO)
		{
			text = $"PlayQueued/{LIGMECDHBOA}";
		}
		else
		{
			text = (string.IsNullOrWhiteSpace(FGLFAKPDCAB) ? "Play" : "PlayFromPage");
		}
		string text2;
		if (JEJCBMCDDCJ)
		{
			text2 = "预览";
		}
		else
		{
			text2 = ((JCHMDFLIJAF is BEPLLNIMPGC) ? "局外" : "局内");
		}
		DDMDNCJLLJD.DPKIFEBIKEK(KANBFHACCCK, BHOGADKFOCF, text + "/" + text2);
	}

	private bool BJGJGIMLJBF(string DDDBJCFCICI, out string DCPJCKFKKAP, out bool FDFLGJMJDOE, out string PGJKIKKCAPJ)
	{
		DCPJCKFKKAP = string.Empty;
		FDFLGJMJDOE = false;
		PGJKIKKCAPJ = string.Empty;
		HashSet<string> hashSet = new HashSet<string>();
		while (!string.IsNullOrWhiteSpace(DDDBJCFCICI))
		{
			if (!hashSet.Add(DDDBJCFCICI))
			{
				PGJKIKKCAPJ = "AVG 跳过路径存在循环 pageId=" + DDDBJCFCICI;
				return false;
			}
			if (HFMAIPHEGAP == null || !HFMAIPHEGAP.TryGetValue(DDDBJCFCICI, out var value))
			{
				PGJKIKKCAPJ = "AVG 跳过目标 Page 不存在 pageId=" + DDDBJCFCICI;
				return false;
			}
			if (FHPPCFNGEEC(value))
			{
				DCPJCKFKKAP = DDDBJCFCICI;
				FDFLGJMJDOE = true;
				return true;
			}
			DDDBJCFCICI = ((value.option?.items == null || value.option.items.Count <= 0 || !string.Equals(value.option.mode, "PureRandom", StringComparison.OrdinalIgnoreCase)) ? ((!string.IsNullOrWhiteSpace(value.skipToPageId)) ? value.skipToPageId : value.nextPageIds?.FirstOrDefault()) : DLGEAIMAEBJ(value.option.items));
		}
		return true;
	}

	public bool JENDKHIKJIM(uint KANBFHACCCK, CCKAKICGKCH EMONFLOJIAG)
	{
		if (AGJGCDIDOIH == DMMIGILMOPE.Playing || AGJGCDIDOIH == DMMIGILMOPE.Finishing)
		{
			return NLKIKMIHBCG(KANBFHACCCK, EMONFLOJIAG);
		}
		return false;
	}

	private bool GOFNOHNJLPO(DarKovAVGCommandData IPGDKGJKDNO, out float MKLGCENPBKL, out string PGJKIKKCAPJ)
	{
		if (string.Equals(IPGDKGJKDNO.commandId, "SetNarrationAvatar", StringComparison.OrdinalIgnoreCase))
		{
			MKLGCENPBKL = 0f;
			return PGBHLKPHKID(IPGDKGJKDNO.Get("Arg1"), out PGJKIKKCAPJ);
		}
		if (string.Equals(IPGDKGJKDNO.commandId, "SetUIFormat", StringComparison.OrdinalIgnoreCase) && KHHJLJGONBG.DJCKCJAGMKN(IPGDKGJKDNO.Get("Arg1")))
		{
			MKLGCENPBKL = 0f;
			PGJKIKKCAPJ = string.Empty;
			return true;
		}
		if (!IGLGGMJCDCJ)
		{
			return IKNJDDMONKG.DGFCIHCNDKP(IPGDKGJKDNO, out MKLGCENPBKL, out PGJKIKKCAPJ);
		}
		MKLGCENPBKL = 0f;
		PGJKIKKCAPJ = string.Empty;
		if (string.Equals(IPGDKGJKDNO.commandId, "SetUIFormat", StringComparison.OrdinalIgnoreCase) || string.Equals(IPGDKGJKDNO.commandId, "PlotOver", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (string.Equals(IPGDKGJKDNO.commandId, "Wait", StringComparison.OrdinalIgnoreCase))
		{
			MKLGCENPBKL = EMNDFIBKDBE(IPGDKGJKDNO.Get("Arg6"));
			return true;
		}
		PGJKIKKCAPJ = "局内旁白运行时不支持指令 " + IPGDKGJKDNO.commandId + " pageId=" + OPKJBFFOBDK?.pageId;
		return false;
	}

	private void BONBOFDJCNI(float PHLIBECGKMO)
	{
		int num = 0;
		while (num < EDJPDAKFANN.Count)
		{
			DHDEGAEFPJP dHDEGAEFPJP = EDJPDAKFANN.get_Item(num);
			if (!dHDEGAEFPJP.IOPBHEECAFM)
			{
				if (!dHDEGAEFPJP.BKIMACNDIIK)
				{
					dHDEGAEFPJP.OFANECFKGCB = JJMAELGHLNH(dHDEGAEFPJP.GHLHMEDANLJ);
					dHDEGAEFPJP.BKIMACNDIIK = true;
				}
				dHDEGAEFPJP.OFANECFKGCB -= PHLIBECGKMO;
				if (dHDEGAEFPJP.OFANECFKGCB > 0f)
				{
					num++;
					continue;
				}
				if (!GOFNOHNJLPO(dHDEGAEFPJP.GHLHMEDANLJ, out var MKLGCENPBKL, out var PGJKIKKCAPJ))
				{
					NJFDHFEIJLN(PGJKIKKCAPJ);
					break;
				}
				dHDEGAEFPJP.IOPBHEECAFM = true;
				dHDEGAEFPJP.OFANECFKGCB = MKLGCENPBKL;
			}
			else
			{
				dHDEGAEFPJP.OFANECFKGCB -= PHLIBECGKMO;
			}
			if (dHDEGAEFPJP.IOPBHEECAFM && dHDEGAEFPJP.OFANECFKGCB <= 0f)
			{
				EDJPDAKFANN.RemoveAt(num);
			}
			else
			{
				num++;
			}
		}
	}

	private void KLPCIKCNCCF(float PHLIBECGKMO)
	{
		if (!KFIMPICGKDJ || FKNNEMJAFFJ || GHJKILDDNAO != null || IJOLKFMGDAP() || KLKNBIEJKBO() || BJEDFINODJP >= 0f)
		{
			IHMIGNGJCKG = -1f;
			return;
		}
		if (OJEKPINMJFC() || BHKAOANNFMK())
		{
			IHMIGNGJCKG = -1f;
			return;
		}
		if (IHMIGNGJCKG < 0f)
		{
			IHMIGNGJCKG = 1f;
			return;
		}
		IHMIGNGJCKG -= PHLIBECGKMO;
		if (!(IHMIGNGJCKG > 0f))
		{
			IHMIGNGJCKG = -1f;
			if (OPKJBFFOBDK.option?.items != null && OPKJBFFOBDK.option.items.Count > 0 && string.Equals(OPKJBFFOBDK.option.mode, "PureRandom", StringComparison.OrdinalIgnoreCase))
			{
				LKKAIGONGHI();
			}
			else
			{
				NBKLKMBJLIL(OPKJBFFOBDK.nextPageIds?.FirstOrDefault());
			}
		}
	}

	internal FPMDKMGFNJP(ANIPIMKLNGF EIPIMJNNHOG)
	{
		JCHMDFLIJAF = EIPIMJNNHOG ?? throw new ArgumentNullException("host");
	}

	public void NOMCJFLBEOE(bool DOPNDNCHIAB)
	{
		LDBAPGIMPAD = DOPNDNCHIAB;
		if (HCMDFLKEFBN != null)
		{
			HCMDFLKEFBN.CMHKIJOIMMJ(!DOPNDNCHIAB);
		}
	}

	private bool AMLOHDPCLJP()
	{
		if (GDAOMKLFEKB.Count > 0 && AGJGCDIDOIH == DMMIGILMOPE.Playing && IGLGGMJCDCJ && OPKJBFFOBDK != null)
		{
			if (CCJCMKGDIBG)
			{
				return IDHOAIIELKP != CCKAKICGKCH.Nested;
			}
			return true;
		}
		return false;
	}

	public LNBFEPOACDO HFIIKLOKECD()
	{
		int lLJEHEONHAH = EACOCLKPGJN?.pages?.Count ?? 0;
		return new LNBFEPOACDO
		{
			GCKEKIHDCJN = (AGJGCDIDOIH == DMMIGILMOPE.Playing || AGJGCDIDOIH == DMMIGILMOPE.Finishing),
			GABIINNFGKN = EEAGCBGPDGC,
			PGOIBKFGLIA = (EACOCLKPGJN?.id ?? string.Empty),
			GLLCHDDIAPA = DOFCFOAIAOB,
			LLJEHEONHAH = lLJEHEONHAH,
			OAHMOBBHIMK = (LGIMHNGGCBC?.lineId ?? string.Empty),
			KPHIHNFHHIM = (LGIMHNGGCBC?.displayName ?? string.Empty),
			FHOCHHDIFHH = (LGIMHNGGCBC?.speaker ?? string.Empty),
			OJACHNFHIDJ = (AGJGCDIDOIH == DMMIGILMOPE.Playing && OJEKPINMJFC()),
			FBENCFKBLLJ = (LGIMHNGGCBC?.voiceId ?? 0),
			JGFCMPIDEGA = (AGJGCDIDOIH == DMMIGILMOPE.Playing && BHKAOANNFMK()),
			KFOCIFGMMBM = (KHBPIIJMNOB ?? string.Empty),
			JELGLMDOMKP = (KGKMPPENDHP ?? string.Empty),
			BABLHNJIEMO = (OPKJBFFOBDK?.pageId ?? string.Empty),
			HKJGKKDBGIK = HPAGKBMHJEC(),
			ADKHMNNFFGE = (OPKJBFFOBDK?.option?.items?.Select((DarKovAVGOptionItem item) => item.text).ToArray() ?? new string[0]),
			EAEGONGDJAC = MNIBKBCMIEH(),
			GADBBELKONH = NGJKALGKKDC,
			NBEFBMHMBLG = EIKCEGKIACF.PLOJGEPEHHL,
			PBEJHPEPEMJ = HKFDPCEEBJB,
			AGGCKEHJILL = OHMMLMKCMHO,
			BNBHNLLHAGO = MCIIOPAFNKO,
			OKLHLPMFEBE = DKEHGFJLKPN.Count + GDAOMKLFEKB.Count
		};
	}

	private void DDLPGDHLCFK(uint KANBFHACCCK, string FGLFAKPDCAB, string HIJCLIPIHLO)
	{
		KJLMGBDFFNG();
		EPHBCNIJPGM();
		NIEOIMGCECF = HIJCLIPIHLO;
		GLEMHGHJLOF(KANBFHACCCK, null, FGLFAKPDCAB);
		if (KANBFHACCCK == 0)
		{
			NJFDHFEIJLN("AVG 播放失败：avgId 不能为 0");
			return;
		}
		DDMDNCJLLJD.NAJGOAKOHFA = DFIMDKEMGFB.GGCDOCNGCEF.Loading;
		if (!ANGPGCKJFIB.NCHMKAODIHA(KANBFHACCCK, out EACOCLKPGJN, out var PGJKIKKCAPJ))
		{
			NJFDHFEIJLN(PGJKIKKCAPJ);
			return;
		}
		PGBBJICJCIO = KANBFHACCCK;
		CCJCMKGDIBG = HHDCNKCLLBO;
		IDHOAIIELKP = LIGMECDHBOA;
		JAAGCPGNACH(EACOCLKPGJN.id ?? KANBFHACCCK.ToString(), FGLFAKPDCAB);
	}

	private void HBBFMJGODOE()
	{
		if (GHJKILDDNAO == null)
		{
			return;
		}
		if (!GOFNOHNJLPO(GHJKILDDNAO, out NDGBGICJCHA, out var PGJKIKKCAPJ))
		{
			NJFDHFEIJLN(PGJKIKKCAPJ);
			return;
		}
		if (GHJKILDDNAO.commandId == "DisableClick")
		{
			CEAOAHHACEN = HMJGALHBBFB(GHJKILDDNAO.Get("Arg1"), HHENFOPAKGD: true);
		}
		if (NDGBGICJCHA <= 0f)
		{
			GHJKILDDNAO = null;
			GJEHLFKILNJ();
		}
	}

	private void OPDJDAIIHJJ()
	{
		if (!JPCFFPNJLCA)
		{
			Singleton<MessageSystemEx>.Instance.AddListener(110089u, GMAEOPGFOHI);
			JPCFFPNJLCA = true;
		}
	}

	private bool HFCEILPGGCP()
	{
		DHGFHPBEKHN dHGFHPBEKHN = DMAIBPDOCDD.FGBACJJCFIB;
		PMGFNCDEIDC pMGFNCDEIDC = dHGFHPBEKHN?.AODCMHPPFDK(DCILKJOMDEC.ESMainPCPanel);
		PMGFNCDEIDC pMGFNCDEIDC2 = dHGFHPBEKHN?.AODCMHPPFDK(DCILKJOMDEC.ESMainMobilePanel);
		if ((pMGFNCDEIDC == null || !pMGFNCDEIDC.FDIOCHKGNKC) && (pMGFNCDEIDC2 == null || !pMGFNCDEIDC2.FDIOCHKGNKC))
		{
			return false;
		}
		return !dHGFHPBEKHN.FJBPPHEIODA(this);
	}

	private void KJLMGBDFFNG()
	{
		if (ANGPGCKJFIB == null)
		{
			ANGPGCKJFIB = new OCFCBBLHGHM();
		}
	}

	public void IMCEAAIMCFL()
	{
		if (AGJGCDIDOIH != DMMIGILMOPE.Playing || NGJKALGKKDC || FKNNEMJAFFJ || EKJKJBHHAMG != null)
		{
			return;
		}
		if (IGLGGMJCDCJ)
		{
			KGAMMINGJKP = true;
			LHLADAMKBPO++;
			CPFLMFKIAAA = true;
			HKFKJDGGMLI(JOLFJKEJHFD.Skipped);
			return;
		}
		if (OPKJBFFOBDK == null)
		{
			MCHDLFOLIFB();
			return;
		}
		KGAMMINGJKP = true;
		LHLADAMKBPO++;
		EIKCEGKIACF.MKBEBOFGGKC();
		if (HCMDFLKEFBN != null)
		{
			HCMDFLKEFBN.IBINBMPJNIO();
		}
		CPBDPPFOCFM(IGKHFNOBOAI: true);
		if (HCMDFLKEFBN != null)
		{
			HCMDFLKEFBN.IBINBMPJNIO();
		}
		string dDDBJCFCICI = ((!string.IsNullOrWhiteSpace(OPKJBFFOBDK.skipToPageId)) ? OPKJBFFOBDK.skipToPageId : OPKJBFFOBDK.nextPageIds?.FirstOrDefault());
		if (!BJGJGIMLJBF(dDDBJCFCICI, out var DCPJCKFKKAP, out var FDFLGJMJDOE, out var PGJKIKKCAPJ))
		{
			NJFDHFEIJLN(PGJKIKKCAPJ);
		}
		else if (string.IsNullOrWhiteSpace(DCPJCKFKKAP))
		{
			CPFLMFKIAAA = true;
			HKFKJDGGMLI(JOLFJKEJHFD.Skipped);
		}
		else
		{
			PMJECBOEJJO = FDFLGJMJDOE;
			NBKLKMBJLIL(DCPJCKFKKAP);
		}
	}

	private void OANAGAOCBME(DarKovAVGDialogueLine ODKPJDPIGOE, int GLNDALCDJJO, int CAPJLKIJNKM)
	{
		if (IGLGGMJCDCJ)
		{
			MDGKDDOLNFE();
			HANIMAIOFHN.FJCKNDEFDKB(ODKPJDPIGOE);
		}
		else
		{
			NBKFADHCPJL();
			HCMDFLKEFBN.FJCKNDEFDKB(EACOCLKPGJN, ODKPJDPIGOE, GLNDALCDJJO, CAPJLKIJNKM);
		}
	}

	private static bool LBGFIIOAFHJ(string EAOCOPKFKBH)
	{
		//IL_000d: Invalid comparison between Unknown and I8
		//IL_0050: Invalid comparison between Unknown and I4
		//IL_005e: Invalid comparison between Unknown and I4
		//IL_0059: Invalid comparison between Unknown and I4
		//IL_005e->IL005e: Incompatible stack heights: 0 vs 1
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ > /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_000f: Stack underflow*/ >= checked((long)/*Error near IL_000d: Stack underflow*/))
		{
			uint num;
			if (/*Error near IL_0011: Stack underflow*/ == /*Error near IL_0011: Stack underflow*/)
			{
				checked
				{
					if (/*Error near IL_0013: Stack underflow*/ <= /*Error near IL_0013: Stack underflow*/)
					{
						_ = (nint)/*Error near IL_0014: Stack underflow*/;
						/*Error near IL_0014: Unknown opcode: 0xBF*/;
					}
					if (/*Error near IL_0058: Stack underflow*/ <= /*Error near IL_0058: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
				}
				if ((int)/*Error near IL_005e: Stack underflow*/ <= 3)
				{
					/*Error: Invalid branch target*/;
				}
			}
			else
			{
				if ((int)/*Error near IL_0052: Stack underflow*/ > (int)checked((uint)/*Error near IL_0050: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0054: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				num = checked((uint)5134445790029361459L);
			}
			if ((int)/*Error near IL_0060: Stack underflow*/ > (int)num)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2.2034633761916724E-192;
			/*Error: End of method reached without returning.*/;
		}
		/*Error near IL_0040: Unknown opcode: 0xEF*/;
	}

	private static string CMMBBAHOILH(IReadOnlyList<DarKovAVGCommandData> HALJJBCLPNK, int NFMMNNNAGDL, string EAOCOPKFKBH)
	{
		for (int i = 1; i < HALJJBCLPNK.Count; i++)
		{
			int num = NFMMNNNAGDL + i;
			if (num < HALJJBCLPNK.Count && IOIHMJGPGBE(HALJJBCLPNK.get_Item(num), EAOCOPKFKBH, out var JPPNLLAHIOL))
			{
				return JPPNLLAHIOL;
			}
			int num2 = NFMMNNNAGDL - i;
			if (num2 >= 0 && IOIHMJGPGBE(HALJJBCLPNK.get_Item(num2), EAOCOPKFKBH, out var JPPNLLAHIOL2))
			{
				return JPPNLLAHIOL2;
			}
		}
		return string.Empty;
	}

	public void PADJHECFOCO(string BHOGADKFOCF)
	{
		PADJHECFOCO(BHOGADKFOCF, null);
	}

	public void PELPBLMCPPH()
	{
		if (IGLGGMJCDCJ || AGJGCDIDOIH != DMMIGILMOPE.Playing || NGJKALGKKDC || HCMDFLKEFBN == null || EKJKJBHHAMG != null)
		{
			return;
		}
		BJEDFINODJP = -1f;
		HCMDFLKEFBN.NIFKNICFMKK();
		NGJKALGKKDC = true;
		try
		{
			HCMDFLKEFBN.PELPBLMCPPH(EIKCEGKIACF.GDOEKGIEMNB(), EIKCEGKIACF.OCNGOBCFBFB, NIEOIMGCECF);
		}
		catch (Exception ex)
		{
			NGJKALGKKDC = false;
			NJFDHFEIJLN("AVG 对话记录打开失败：" + ex.Message);
		}
	}

	private bool FAAJIIKBPOF(int JLJHBKBMGJD, string FCLKOPMCDAO, out string PGJKIKKCAPJ)
	{
		if (IGLGGMJCDCJ)
		{
			MDGKDDOLNFE();
			return HANIMAIOFHN.AEBKIKIFKMO(JLJHBKBMGJD, out PGJKIKKCAPJ);
		}
		NBKFADHCPJL();
		return HCMDFLKEFBN.AEBKIKIFKMO(JLJHBKBMGJD, FCLKOPMCDAO, out PGJKIKKCAPJ);
	}

	private bool IJOLKFMGDAP()
	{
		return EDJPDAKFANN.Any((DHDEGAEFPJP item) => item.MDIGJKCMJOO == MKKDKGOLNNB.PageWait || item.MDIGJKCMJOO == MKKDKGOLNNB.PageWaitSkippable || item.MDIGJKCMJOO == MKKDKGOLNNB.Add || item.MDIGJKCMJOO == MKKDKGOLNNB.AddSkippable);
	}

	public void FMPODOCCAND()
	{
		KJLMGBDFFNG();
		GMJOLPHAPIC();
		if (JMPMDLNJKKJ)
		{
			HKFKJDGGMLI(JOLFJKEJHFD.Aborted, "", CFIGJCCHPIM.None, EGJMJPGDGIL: true);
		}
		else
		{
			FHDCJJFFLPF(MPPMONFCFDI: false);
		}
		if (!ANGPGCKJFIB.FMPODOCCAND(out var PGJKIKKCAPJ))
		{
			NJFDHFEIJLN(PGJKIKKCAPJ);
		}
		else
		{
			KGKMPPENDHP = "索引重新加载成功";
		}
	}

	private void AHCHABKEDNL()
	{
		if (HCMDFLKEFBN != null)
		{
			HCMDFLKEFBN.NIFKNICFMKK();
		}
		if (HANIMAIOFHN != null)
		{
			HANIMAIOFHN.NIFKNICFMKK();
		}
	}

	public void NFKAKDEFIBM(uint KANBFHACCCK, CCKAKICGKCH EMONFLOJIAG, string HIJCLIPIHLO)
	{
		LGGPLFDEIDO item = new LGGPLFDEIDO(KANBFHACCCK, HIJCLIPIHLO);
		if (EMONFLOJIAG == CCKAKICGKCH.Nested)
		{
			GDAOMKLFEKB.Enqueue(item);
		}
		else
		{
			DKEHGFJLKPN.Enqueue(item);
		}
		NJHFLHHBJCK = true;
	}

	[CompilerGenerated]
	private void LODDOFAPKPC()
	{
		NGJKALGKKDC = false;
	}

	private void HPNOIOLNHEJ(EFMHHANNLLE LNNOBDACOAD)
	{
		OHMMLMKCMHO = LNNOBDACOAD;
		if (IGLGGMJCDCJ)
		{
			if (!JEJCBMCDDCJ)
			{
				PNDPLAECINI();
			}
			AGFEKNEEHPK(ECACABAAFDJ: false);
			MDGKDDOLNFE();
			if (HCMDFLKEFBN != null)
			{
				HCMDFLKEFBN.BNMIMODLHDJ();
			}
			OPDJDAIIHJJ();
		}
		else
		{
			if (HANIMAIOFHN != null)
			{
				HANIMAIOFHN.BNMIMODLHDJ();
			}
			JNOFHJPAIFG();
			LCIPHECOAEC();
			HCMDFLKEFBN.NIADHNAEFIP(EHJBCEKDEOC);
		}
	}

	private float JJMAELGHLNH(DarKovAVGCommandData IPGDKGJKDNO)
	{
		string text;
		if (string.Equals(IPGDKGJKDNO.commandId, "LipSyncOff", StringComparison.OrdinalIgnoreCase))
		{
			text = IPGDKGJKDNO.Get("Arg2");
		}
		else
		{
			text = ((!string.Equals(IPGDKGJKDNO.commandId, "CharacterExpression", StringComparison.OrdinalIgnoreCase)) ? IPGDKGJKDNO.Get("Arg7") : IPGDKGJKDNO.Get("Arg3"));
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			return 0f;
		}
		if (!IGLGGMJCDCJ && IKNJDDMONKG != null)
		{
			return IKNJDDMONKG.ACEEPCKCKAC(text);
		}
		if (!float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return 0f;
		}
		return Mathf.Max(0f, result);
	}

	private unsafe void JAAGCPGNACH(string BHOGADKFOCF, string FGLFAKPDCAB)
	{
		AEBNNLPBCGJ CS_0024_003C_003E8__locals9 = new AEBNNLPBCGJ();
		CS_0024_003C_003E8__locals9.startPageId = FGLFAKPDCAB;
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		DDMDNCJLLJD.NAJGOAKOHFA = DFIMDKEMGFB.GGCDOCNGCEF.Validating;
		if (!JCHMDFLIJAF.HDCMPNJIAFN(EACOCLKPGJN, out var PGJKIKKCAPJ))
		{
			NJFDHFEIJLN(PGJKIKKCAPJ);
			return;
		}
		if (EACOCLKPGJN?.pages == null || EACOCLKPGJN.pages.Count == 0)
		{
			NJFDHFEIJLN("AVG 没有可播放 Page id=" + BHOGADKFOCF);
			return;
		}
		CS_0024_003C_003E8__locals9.startPageId = CS_0024_003C_003E8__locals9.startPageId?.Trim();
		if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals9.startPageId) && !EACOCLKPGJN.pages.Any((DarKovAVGPage page) => page != null && string.Equals(page.pageId, CS_0024_003C_003E8__locals9.startPageId, StringComparison.Ordinal)))
		{
			NJFDHFEIJLN("AVG 指定页面播放失败：Page 不存在 pageId=" + CS_0024_003C_003E8__locals9.startPageId);
			return;
		}
		DDMDNCJLLJD.NAJGOAKOHFA = DFIMDKEMGFB.GGCDOCNGCEF.PreparingView;
		bool flag = !JEJCBMCDDCJ && JCHMDFLIJAF is FEPANIGPEFC && LBKIEKEGODH.JIJMPHDCPLJ() == DFBCCPBCCKC.HunterRating;
		IHDLHHPFCMI = !DFFAIPHJMNK && !flag;
		if (HCMDFLKEFBN != null)
		{
			HCMDFLKEFBN.ANFLADNALAO(IHDLHHPFCMI);
			HFHGEMIDCCP(NNBBPEIAKCH, LNNOKDKLBIP);
		}
		EHJBCEKDEOC = PAMEMNNBLIG.GPALALOMIFA(EACOCLKPGJN, CS_0024_003C_003E8__locals9.startPageId);
		OHMMLMKCMHO = PAMEMNNBLIG.FOMGGNIAHKO(EHJBCEKDEOC);
		if ((OHMMLMKCMHO != EFMHHANNLLE.FullScreen || OCALAKALOIF(() =>
		{
			//IL_0008: Invalid comparison between Unknown and F8
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0007: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((double)/*Error near IL_000a: Stack underflow*/ < *(double*)(nint)/*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000f: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0011: Stack underflow*/ != /*Error near IL_0011: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 7;
			/*Error: End of method reached without returning.*/;
		})) && (OHMMLMKCMHO != EFMHHANNLLE.InGameNarration || ECPIGLCOHPO(() =>
		{
			//IL_0008: Invalid comparison between Unknown and F8
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0007: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((double)/*Error near IL_000a: Stack underflow*/ < *(double*)(nint)/*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000f: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0011: Stack underflow*/ != /*Error near IL_0011: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 7;
			/*Error: End of method reached without returning.*/;
		})))
		{
			FAGHFDCHKEM(CS_0024_003C_003E8__locals9.startPageId);
		}
	}

	private void NBKFADHCPJL()
	{
		if (HCMDFLKEFBN == null)
		{
			if (!JEJCBMCDDCJ)
			{
				throw new InvalidOperationException("AVG Panel 尚未就绪，正式运行禁止创建独立 Canvas");
			}
			HCMDFLKEFBN = DarKovAVGDebugOverlay.CPHAJOBJLKL();
			EEOIBIFLHDJ();
		}
	}

	public void NFKAKDEFIBM(uint KANBFHACCCK)
	{
		NFKAKDEFIBM(KANBFHACCCK, CCKAKICGKCH.Normal, null);
	}

	private bool OCALAKALOIF(Action IPLKBDGMLIJ)
	{
		OJOEOCLKNFP CS_0024_003C_003E8__locals17 = new OJOEOCLKNFP();
		CS_0024_003C_003E8__locals17._003C_003E4__this = this;
		AGFEKNEEHPK(ECACABAAFDJ: true);
		if (JEJCBMCDDCJ)
		{
			LCIPHECOAEC();
			return true;
		}
		if (MLKHBMKAFCG && HCMDFLKEFBN != null)
		{
			return true;
		}
		IGKPFJAEJIO = IPLKBDGMLIJ;
		if (HDIMBONJPPF)
		{
			return false;
		}
		HDIMBONJPPF = true;
		AGJGCDIDOIH = DMMIGILMOPE.PreparingView;
		CS_0024_003C_003E8__locals17.session = ++JOCCDBMKDAG;
		try
		{
			JCHMDFLIJAF.PGGIPMNNIKI((DarKovAVGDebugOverlay overlay) =>
			{
				if (CS_0024_003C_003E8__locals17.session == CS_0024_003C_003E8__locals17._003C_003E4__this.JOCCDBMKDAG && CS_0024_003C_003E8__locals17._003C_003E4__this.HDIMBONJPPF)
				{
					CS_0024_003C_003E8__locals17._003C_003E4__this.HDIMBONJPPF = false;
					CS_0024_003C_003E8__locals17._003C_003E4__this.MLKHBMKAFCG = true;
					CS_0024_003C_003E8__locals17._003C_003E4__this.HCMDFLKEFBN = overlay;
					CS_0024_003C_003E8__locals17._003C_003E4__this.EEOIBIFLHDJ();
					CS_0024_003C_003E8__locals17._003C_003E4__this.LCIPHECOAEC();
					Action iGKPFJAEJIO = CS_0024_003C_003E8__locals17._003C_003E4__this.IGKPFJAEJIO;
					CS_0024_003C_003E8__locals17._003C_003E4__this.IGKPFJAEJIO = null;
					iGKPFJAEJIO?.Invoke();
				}
			}, (string error) =>
			{
				if (CS_0024_003C_003E8__locals17.session == CS_0024_003C_003E8__locals17._003C_003E4__this.JOCCDBMKDAG)
				{
					CS_0024_003C_003E8__locals17._003C_003E4__this.HDIMBONJPPF = false;
					CS_0024_003C_003E8__locals17._003C_003E4__this.IGKPFJAEJIO = null;
					CS_0024_003C_003E8__locals17._003C_003E4__this.NJFDHFEIJLN("AVG 正式 UI 初始化失败：" + error);
				}
			});
		}
		catch (Exception ex)
		{
			NJFDHFEIJLN("AVG 正式 UI 初始化失败：" + ex.Message);
		}
		return false;
	}

	private void GPIGNBCAPEM(bool LFPOKKAEMHH)
	{
		if (AGJGCDIDOIH == DMMIGILMOPE.Playing && IGLGGMJCDCJ && OIMDPMKMBED != LFPOKKAEMHH)
		{
			OIMDPMKMBED = LFPOKKAEMHH;
			if (LFPOKKAEMHH)
			{
				HANIMAIOFHN?.PBPFEAHOJDM();
			}
			else
			{
				HANIMAIOFHN?.EKELMLFAEFL();
			}
		}
	}

	public void PADJHECFOCO(uint KANBFHACCCK)
	{
		PADJHECFOCO(KANBFHACCCK, null);
	}

	private void EIMGGOMKDFO(float PHLIBECGKMO)
	{
		if (GHJKILDDNAO == null)
		{
			return;
		}
		if (GOPKODBBODC > 0f)
		{
			GOPKODBBODC -= PHLIBECGKMO;
			if (GOPKODBBODC <= 0f)
			{
				HBBFMJGODOE();
			}
			return;
		}
		if (NDGBGICJCHA > 0f)
		{
			NDGBGICJCHA -= PHLIBECGKMO;
			if (NDGBGICJCHA > 0f)
			{
				return;
			}
		}
		if (GHJKILDDNAO != null && GHJKILDDNAO.commandId == "DisableClick" && HMJGALHBBFB(GHJKILDDNAO.Get("Arg1"), HHENFOPAKGD: true))
		{
			CEAOAHHACEN = false;
		}
		GHJKILDDNAO = null;
		GJEHLFKILNJ();
	}

	public override void ANFGKNDPANM(float PHLIBECGKMO)
	{
		if (AGJGCDIDOIH == DMMIGILMOPE.Finishing)
		{
			if (HCMDFLKEFBN == null || HCMDFLKEFBN.DPHDPEKKKJC(Time.unscaledDeltaTime))
			{
				Action jCHHJJDBMFK = JCHHJJDBMFK;
				JCHHJJDBMFK = null;
				jCHHJJDBMFK?.Invoke();
			}
			return;
		}
		CBBIBANIKCO(Time.unscaledDeltaTime);
		JMEPPCGIFGN();
		if (AGJGCDIDOIH == DMMIGILMOPE.Playing && EKJKJBHHAMG != null)
		{
			if (HCMDFLKEFBN == null || HCMDFLKEFBN.AIEOCCFPLOB(Time.unscaledDeltaTime))
			{
				string eKJKJBHHAMG = EKJKJBHHAMG;
				EKJKJBHHAMG = null;
				IGNOCBJHPDL(eKJKJBHHAMG);
			}
		}
		else
		{
			if (BMMMICBAPAO() || AGJGCDIDOIH != DMMIGILMOPE.Playing || NGJKALGKKDC || OPKJBFFOBDK == null)
			{
				return;
			}
			float num = (IGLGGMJCDCJ ? Time.unscaledDeltaTime : PHLIBECGKMO);
			BONBOFDJCNI(num);
			EIMGGOMKDFO(num);
			if (AGJGCDIDOIH != DMMIGILMOPE.Playing || OPKJBFFOBDK == null)
			{
				return;
			}
			if (BJEDFINODJP >= 0f)
			{
				BJEDFINODJP -= num;
				if (BJEDFINODJP <= 0f)
				{
					BJEDFINODJP = -1f;
					OHDKMFAEHKD();
				}
			}
			if (IGLGGMJCDCJ)
			{
				KLPCIKCNCCF(num);
			}
			else if (KFIMPICGKDJ && FHPPCFNGEEC(OPKJBFFOBDK) && !CEAOAHHACEN && GHJKILDDNAO == null && !IJOLKFMGDAP() && !KLKNBIEJKBO() && (HCMDFLKEFBN == null || !HCMDFLKEFBN.OJACHNFHIDJ()))
			{
				EIKCEGKIACF.MKBEBOFGGKC();
				CMKMFIELLGJ();
			}
			else
			{
				LMKBFBDNOEK(num);
			}
		}
	}

	private void KGFBACNFMPN()
	{
		LHLADAMKBPO = 0u;
		CPFLMFKIAAA = false;
		CGCPLPPIFFC = !JEJCBMCDDCJ && PGBBJICJCIO != 0;
		if (CGCPLPPIFFC)
		{
			NOIGKAJMJFH(1u);
		}
	}

	private void OEADPNOLPJF()
	{
		if (NEKNCDLECIF)
		{
			EOHGDGHPAMA.KBELCNEMDOF -= EBGKBFBJHDE;
		}
		NEKNCDLECIF = false;
		MLAPKDGCMEL = 0f;
		JCHMKDJFJBF = null;
	}

	private void BBHINLMFMLI(IEnumerable<KCOENLLBIBO> NAIJCLKMPEF)
	{
		DarKovAVGScenario eACOCLKPGJN = EACOCLKPGJN;
		if (eACOCLKPGJN == null || !eACOCLKPGJN.pauseOriginalBgm || NAIJCLKMPEF == null || FGGBGDEDNIB.Count > 0)
		{
			return;
		}
		foreach (KCOENLLBIBO item in NAIJCLKMPEF)
		{
			if (item != null)
			{
				FGGBGDEDNIB.Add(item.MFOFPDFGOMD());
			}
		}
	}

	public bool FFAOINALCFK(uint KANBFHACCCK, CCKAKICGKCH EMONFLOJIAG)
	{
		Queue<LGGPLFDEIDO> queue = ((EMONFLOJIAG == CCKAKICGKCH.Nested) ? GDAOMKLFEKB : DKEHGFJLKPN);
		bool flag = false;
		int count = queue.Count;
		for (int i = 0; i < count; i++)
		{
			LGGPLFDEIDO item = queue.Dequeue();
			if (!flag && item.DMHCKOJOPNN == KANBFHACCCK)
			{
				flag = true;
			}
			else
			{
				queue.Enqueue(item);
			}
		}
		if (!flag)
		{
			return false;
		}
		if (DKEHGFJLKPN.Count == 0 && GDAOMKLFEKB.Count == 0 && KGKHABIKDHJ == null)
		{
			NJHFLHHBJCK = false;
		}
		if (!JMPMDLNJKKJ && MLKHBMKAFCG && !ELJBAGGJIPK())
		{
			PNDPLAECINI();
		}
		return true;
	}

	private void DFGKALGDFGE()
	{
		IAKAPCPEGLK kGKHABIKDHJ = KGKHABIKDHJ;
		LJLLNDELKDE();
		HHDCNKCLLBO = kGKHABIKDHJ.DAJCLJDFIEC;
		LIGMECDHBOA = kGKHABIKDHJ.LFGDCEDABMF;
		try
		{
			if (kGKHABIKDHJ.DMHCKOJOPNN != 0)
			{
				DDLPGDHLCFK(kGKHABIKDHJ.DMHCKOJOPNN, kGKHABIKDHJ.JIHMJKMMILL, kGKHABIKDHJ.GAOCGIAIMNH);
			}
			else
			{
				DDLPGDHLCFK(kGKHABIKDHJ.PGOIBKFGLIA, kGKHABIKDHJ.JIHMJKMMILL, kGKHABIKDHJ.GAOCGIAIMNH);
			}
		}
		finally
		{
			HHDCNKCLLBO = false;
		}
	}

	public void PADJHECFOCO(string BHOGADKFOCF, string HIJCLIPIHLO)
	{
		DDLPGDHLCFK(BHOGADKFOCF, null, HIJCLIPIHLO);
	}

	public override void GCOIBHGFMOC()
	{
		PMENKMAIEBE?.GNCHLMIOCBK(this);
		PMENKMAIEBE = null;
		GMJOLPHAPIC();
		if (JMPMDLNJKKJ)
		{
			HKFKJDGGMLI(JOLFJKEJHFD.Aborted, "", CFIGJCCHPIM.None, EGJMJPGDGIL: true);
		}
		else
		{
			FHDCJJFFLPF(MPPMONFCFDI: false);
		}
		if (HANIMAIOFHN != null)
		{
			HANIMAIOFHN.SkipClicked = null;
			HANIMAIOFHN.FKBEHNIDJED();
			HANIMAIOFHN = null;
		}
		if (EOOMNCKCGFA != null)
		{
			EOOMNCKCGFA.FKBEHNIDJED();
			EOOMNCKCGFA = null;
			IKNJDDMONKG = null;
		}
		if (HCMDFLKEFBN != null)
		{
			HCMDFLKEFBN.Clicked = null;
			HCMDFLKEFBN.SkipClicked = null;
			HCMDFLKEFBN.BackClicked = null;
			HCMDFLKEFBN.LogClicked = null;
			HCMDFLKEFBN.FKBEHNIDJED();
			HCMDFLKEFBN = null;
		}
		PNDPLAECINI();
		ANGPGCKJFIB = null;
	}

	public override void PAKCEIGMFDA()
	{
	}

	private void CMJLBNKLNIK(LGGPLFDEIDO FAMFIJKJMEL, CCKAKICGKCH EMONFLOJIAG)
	{
		HHDCNKCLLBO = true;
		LIGMECDHBOA = EMONFLOJIAG;
		try
		{
			PADJHECFOCO(FAMFIJKJMEL.DMHCKOJOPNN, FAMFIJKJMEL.GAOCGIAIMNH);
		}
		finally
		{
			HHDCNKCLLBO = false;
		}
	}

	private void NCEMFKODKPI(DarKovAVGPage LHKIBIICEFP)
	{
		if (LHKIBIICEFP == null || LHKIBIICEFP.option != null || LHKIBIICEFP.nextPageIds == null)
		{
			return;
		}
		List<string> list = LHKIBIICEFP.nextPageIds.Where((string id) => !string.IsNullOrWhiteSpace(id)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
		if (list.Count <= 1)
		{
			return;
		}
		LHKIBIICEFP.option = new DarKovAVGOptionData
		{
			mode = "UserInput"
		};
		foreach (string item in list)
		{
			HFMAIPHEGAP.TryGetValue(item, out var value);
			LHKIBIICEFP.option.items.Add(new DarKovAVGOptionItem
			{
				nextPageId = item,
				text = (value?.dialogue?.text ?? item)
			});
		}
		Debug.LogWarning("[DarKovAVG] Page 存在多个出口但缺少 option，已按用户选项兼容 pageId=" + LHKIBIICEFP.pageId);
	}

	private static string DLGEAIMAEBJ(IReadOnlyList<DarKovAVGOptionItem> FJCKKPPFOEF)
	{
		if (FJCKKPPFOEF == null || FJCKKPPFOEF.Count == 0)
		{
			return string.Empty;
		}
		int max = FJCKKPPFOEF.Sum((DarKovAVGOptionItem item) =>
		{
			if (/*Error near IL_0003: Stack underflow*/ <= /*Error: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4.7061770204723565E-09;
			_ = 2;
			/*Error: End of method reached without returning.*/;
		});
		int num = UnityEngine.Random.Range(0, max);
		foreach (DarKovAVGOptionItem item in FJCKKPPFOEF)
		{
			num -= Mathf.Max(1, item.weight);
			if (num < 0)
			{
				return item.nextPageId;
			}
		}
		return FJCKKPPFOEF.get_Item(FJCKKPPFOEF.Count - 1).nextPageId;
	}

	public void MBAFICKMGFI(bool ECHPONAECLP)
	{
		if (HCMDFLKEFBN != null)
		{
			HCMDFLKEFBN.PBCNACDDGOE(ECHPONAECLP ? DHGFHPBEKHN.CBDILAGHPPG.Mobile : DHGFHPBEKHN.CBDILAGHPPG.PC);
		}
	}

	private void CBBIBANIKCO(float PHLIBECGKMO)
	{
		if (NEKNCDLECIF)
		{
			MLAPKDGCMEL -= Mathf.Max(0f, PHLIBECGKMO);
			if (MLAPKDGCMEL <= 0f)
			{
				NJFDHFEIJLN("AVG 正式 UI 初始化失败：等待主界面 NpcTalking 旁白节点超时");
			}
		}
	}

	public FPMDKMGFNJP()
		: this(new FEPANIGPEFC())
	{
	}

	public bool NLPJNGKDIGH(uint KANBFHACCCK, CCKAKICGKCH EMONFLOJIAG)
	{
		foreach (LGGPLFDEIDO item in (EMONFLOJIAG == CCKAKICGKCH.Nested) ? GDAOMKLFEKB : DKEHGFJLKPN)
		{
			if (item.DMHCKOJOPNN == KANBFHACCCK)
			{
				return true;
			}
		}
		return false;
	}

	private void CPBDPPFOCFM(bool IGKHFNOBOAI)
	{
		if (IGKHFNOBOAI)
		{
			IKNJDDMONKG?.GIKALPBLELN();
		}
		if (!IGKHFNOBOAI)
		{
			EDJPDAKFANN.Clear();
			GHJKILDDNAO = null;
			return;
		}
		EDJPDAKFANN.RemoveAll((DHDEGAEFPJP item) => item.MDIGJKCMJOO == MKKDKGOLNNB.AddSkippable || item.MDIGJKCMJOO == MKKDKGOLNNB.PageWaitSkippable || item.MDIGJKCMJOO == MKKDKGOLNNB.InputWaitSkippable);
		if (GHJKILDDNAO != null)
		{
			MKKDKGOLNNB mKKDKGOLNNB = PHDMMBFCHDH.COKLNKHMAIG(GHJKILDDNAO.waitType);
			if (mKKDKGOLNNB == MKKDKGOLNNB.Skippable || mKKDKGOLNNB == MKKDKGOLNNB.SkippableOnWaitThread)
			{
				GHJKILDDNAO = null;
			}
		}
	}

	private bool NLKIKMIHBCG(uint KANBFHACCCK, CCKAKICGKCH EMONFLOJIAG)
	{
		if (CCJCMKGDIBG && IDHOAIIELKP == EMONFLOJIAG)
		{
			return PGBBJICJCIO == KANBFHACCCK;
		}
		return false;
	}

	public void IOINMGKJOFF(int HIIBPBFHJGB)
	{
		if (AGJGCDIDOIH == DMMIGILMOPE.Playing && FKNNEMJAFFJ && OPKJBFFOBDK?.option?.items != null && HIIBPBFHJGB >= 0 && HIIBPBFHJGB < OPKJBFFOBDK.option.items.Count)
		{
			DarKovAVGOptionItem darKovAVGOptionItem = OPKJBFFOBDK.option.items.get_Item(HIIBPBFHJGB);
			string nextPageId = darKovAVGOptionItem.nextPageId;
			EIKCEGKIACF.CKBOKHNDKOO(OPKJBFFOBDK.pageId, darKovAVGOptionItem.text);
			FKNNEMJAFFJ = false;
			if (HCMDFLKEFBN != null)
			{
				HCMDFLKEFBN.LBLDLGMGLDM();
				HCMDFLKEFBN.CEENGEIKLPH(PPPEAFMFOCE: true);
			}
			NBKLKMBJLIL(nextPageId);
		}
	}

	public void JAEPLMBLFGM(DMKMMCGGAKC? LJOFMCLKPKA)
	{
		MBGHDIACEIA = LJOFMCLKPKA;
		if (HCMDFLKEFBN != null)
		{
			HCMDFLKEFBN.IIECHKEBJMM(LJOFMCLKPKA);
		}
	}

	private static bool FHPPCFNGEEC(DarKovAVGPage LHKIBIICEFP)
	{
		if (LHKIBIICEFP?.option?.items != null && LHKIBIICEFP.option.items.Count > 0)
		{
			return !string.Equals(LHKIBIICEFP.option.mode, "PureRandom", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private bool ELJBAGGJIPK()
	{
		if (GDAOMKLFEKB.Count > 0)
		{
			return true;
		}
		if (DKEHGFJLKPN.Count > 0)
		{
			if (PMENKMAIEBE != null)
			{
				return PMENKMAIEBE.GKINMJIBCBN(EEFIHPPLCOE.Avg, CCKAKICGKCH.Normal);
			}
			return true;
		}
		return false;
	}

	private void NBKLKMBJLIL(string IEELGIJIDAL)
	{
		BJEDFINODJP = -1f;
		AHCHABKEDNL();
		KFIMPICGKDJ = false;
		FKNNEMJAFFJ = false;
		if (HCMDFLKEFBN != null)
		{
			HCMDFLKEFBN.LBLDLGMGLDM();
		}
		CPBDPPFOCFM(IGKHFNOBOAI: false);
		if (string.IsNullOrWhiteSpace(IEELGIJIDAL))
		{
			HKFKJDGGMLI(KGAMMINGJKP ? JOLFJKEJHFD.Skipped : JOLFJKEJHFD.Completed);
		}
		else
		{
			IGNOCBJHPDL(IEELGIJIDAL);
		}
	}

	private void PNDPLAECINI()
	{
		JOCCDBMKDAG++;
		IGKPFJAEJIO = null;
		HDIMBONJPPF = false;
		if (!JEJCBMCDDCJ)
		{
			OPJAOEOCFCN();
			JCHMDFLIJAF.ENGADFKMDHK();
		}
		MLKHBMKAFCG = false;
		if (!CDFNIFDOPFK)
		{
			AGFEKNEEHPK(ECACABAAFDJ: false);
		}
	}

	private void GMAEOPGFOHI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DEOLKPJOOIJ(CFIGJCCHPIM.BossEncounter);
	}

	private void LJLLNDELKDE()
	{
		KGKHABIKDHJ = null;
		if (!IGLGGMJCDCJ)
		{
			JNOFHJPAIFG();
		}
	}

	public void OFCHJEBIIKP()
	{
		GMJOLPHAPIC();
		if (JMPMDLNJKKJ)
		{
			HKFKJDGGMLI(JOLFJKEJHFD.Aborted, "", CFIGJCCHPIM.None, EGJMJPGDGIL: true);
		}
		else
		{
			FHDCJJFFLPF(MPPMONFCFDI: true);
		}
	}

	public void FFCNKILAMDJ()
	{
		if (!NGJKALGKKDC)
		{
			return;
		}
		if (HCMDFLKEFBN == null)
		{
			NGJKALGKKDC = false;
			return;
		}
		HCMDFLKEFBN.FFCNKILAMDJ(() =>
		{
			NGJKALGKKDC = false;
		});
	}

	private static bool LEHHJCOEOKL(string OPADFCOKLIM)
	{
		string a = OPADFCOKLIM?.Trim();
		if (!string.Equals(a, "Right", StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(a, "右", StringComparison.Ordinal);
		}
		return true;
	}

	private void HKFKJDGGMLI(JOLFJKEJHFD MOCNOCHBIGD, string PGJKIKKCAPJ = "", CFIGJCCHPIM BLHBIODBDMD = CFIGJCCHPIM.None, bool EGJMJPGDGIL = false)
	{
		GGEIAGOAIEB CS_0024_003C_003E8__locals15 = new GGEIAGOAIEB();
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		CS_0024_003C_003E8__locals15.reason = MOCNOCHBIGD;
		CS_0024_003C_003E8__locals15.error = PGJKIKKCAPJ;
		CS_0024_003C_003E8__locals15.interruptReason = BLHBIODBDMD;
		if (AGJGCDIDOIH == DMMIGILMOPE.Finishing && !EGJMJPGDGIL && CS_0024_003C_003E8__locals15.reason != JOLFJKEJHFD.Error)
		{
			return;
		}
		if (!EGJMJPGDGIL && AGJGCDIDOIH == DMMIGILMOPE.Playing && !IGLGGMJCDCJ && (CS_0024_003C_003E8__locals15.reason == JOLFJKEJHFD.Completed || CS_0024_003C_003E8__locals15.reason == JOLFJKEJHFD.Skipped || CS_0024_003C_003E8__locals15.reason == JOLFJKEJHFD.Aborted) && HCMDFLKEFBN != null)
		{
			AGJGCDIDOIH = DMMIGILMOPE.Finishing;
			BJEDFINODJP = -1f;
			AHCHABKEDNL();
			JCHHJJDBMFK = () =>
			{
				CS_0024_003C_003E8__locals15._003C_003E4__this.KOHHCEFAPJP(CS_0024_003C_003E8__locals15.reason, CS_0024_003C_003E8__locals15.error, CS_0024_003C_003E8__locals15.interruptReason);
			};
			if (HCMDFLKEFBN.EPDECJJCADF())
			{
				return;
			}
		}
		KOHHCEFAPJP(CS_0024_003C_003E8__locals15.reason, CS_0024_003C_003E8__locals15.error, CS_0024_003C_003E8__locals15.interruptReason);
	}

	public void HFHGEMIDCCP(bool EADIPOMDBDN, bool LMMPDBDGJBO)
	{
		NNBBPEIAKCH = EADIPOMDBDN;
		LNNOKDKLBIP = LMMPDBDGJBO;
		if (HCMDFLKEFBN != null)
		{
			HCMDFLKEFBN.HFHGEMIDCCP(NNBBPEIAKCH, LNNOKDKLBIP && !DFFAIPHJMNK);
		}
	}

	private void DOBEOKCDLHM()
	{
		if (CGCPLPPIFFC)
		{
			CGCPLPPIFFC = false;
			NOIGKAJMJFH(2u);
		}
	}

	private void PBAKEKJLCGM()
	{
		DarKovAVGDialogueLine dialogue = OPKJBFFOBDK.dialogue;
		if (dialogue == null || string.IsNullOrWhiteSpace(dialogue.text))
		{
			if (PMJECBOEJJO || FHPPCFNGEEC(OPKJBFFOBDK))
			{
				PMJECBOEJJO = false;
				CMKMFIELLGJ();
			}
			else
			{
				NBKLKMBJLIL(OPKJBFFOBDK.nextPageIds?.FirstOrDefault());
			}
			return;
		}
		bool flag = Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD == 1;
		LGIMHNGGCBC = new DarKovAVGDialogueLine
		{
			lineId = dialogue.lineId,
			uiFormat = dialogue.uiFormat,
			displayName = FMKGMFKNLAO.JLMICOGNMBA(dialogue.displayName),
			speaker = dialogue.speaker,
			text = ((flag && !string.IsNullOrWhiteSpace(dialogue.femaleText)) ? dialogue.femaleText : dialogue.text),
			femaleText = dialogue.femaleText,
			voiceId = ((flag && dialogue.femaleVoiceId > 0) ? dialogue.femaleVoiceId : dialogue.voiceId),
			femaleVoiceId = dialogue.femaleVoiceId,
			voiceDelay = dialogue.voiceDelay,
			noGrayOut = dialogue.noGrayOut
		};
		DOFCFOAIAOB = EACOCLKPGJN.pages.IndexOf(OPKJBFFOBDK);
		KFIMPICGKDJ = true;
		OANAGAOCBME(LGIMHNGGCBC, DOFCFOAIAOB, EACOCLKPGJN.pages.Count);
		if (!IGLGGMJCDCJ)
		{
			EIKCEGKIACF.HHMDONFPJEE(OPKJBFFOBDK.pageId, LGIMHNGGCBC);
		}
		if (LGIMHNGGCBC.voiceId > 0)
		{
			float num = (IGLGGMJCDCJ ? HANIMAIOFHN.FBIIFMANLHF : 0f);
			if (LGIMHNGGCBC.voiceDelay + num > 0f)
			{
				BJEDFINODJP = LGIMHNGGCBC.voiceDelay + num;
			}
			else
			{
				OHDKMFAEHKD();
			}
		}
		if (PMJECBOEJJO)
		{
			PMJECBOEJJO = false;
			HCMDFLKEFBN.AEADIBBHODK();
			EIKCEGKIACF.MKBEBOFGGKC();
			CMKMFIELLGJ();
		}
	}

	public bool JNOLAMLOMEC(uint KANBFHACCCK, CCKAKICGKCH EMONFLOJIAG)
	{
		if (!JMPMDLNJKKJ || !NLKIKMIHBCG(KANBFHACCCK, EMONFLOJIAG))
		{
			return false;
		}
		HKFKJDGGMLI(JOLFJKEJHFD.Aborted, "", CFIGJCCHPIM.None, EGJMJPGDGIL: true);
		return true;
	}

	public void EBOAIFHGNCL()
	{
		if (JMPMDLNJKKJ)
		{
			HKFKJDGGMLI(JOLFJKEJHFD.Aborted);
		}
	}

	private string HPAGKBMHJEC()
	{
		if (AGJGCDIDOIH == DMMIGILMOPE.Finishing)
		{
			return "FadeOut";
		}
		if (EEAGCBGPDGC)
		{
			return "PausedByUI";
		}
		if (FKNNEMJAFFJ)
		{
			return "Option";
		}
		if (GHJKILDDNAO != null)
		{
			return "Command";
		}
		if (IJOLKFMGDAP())
		{
			return "PageWait";
		}
		if (KFIMPICGKDJ)
		{
			if (!KHHJLJGONBG.IKBACHHINGG(EHJBCEKDEOC))
			{
				return "Input";
			}
			return "Auto";
		}
		return string.Empty;
	}

	public void DEOLKPJOOIJ(CFIGJCCHPIM MOCNOCHBIGD = CFIGJCCHPIM.External)
	{
		LJLLNDELKDE();
		if (AGJGCDIDOIH == DMMIGILMOPE.Playing && IGLGGMJCDCJ)
		{
			HKFKJDGGMLI(JOLFJKEJHFD.Interrupted, string.Empty, MOCNOCHBIGD);
		}
	}

	public void NFKAKDEFIBM(uint KANBFHACCCK, string HIJCLIPIHLO)
	{
		NFKAKDEFIBM(KANBFHACCCK, CCKAKICGKCH.Normal, HIJCLIPIHLO);
	}

	private void EAJAIAAFLJM()
	{
		KGKHABIKDHJ = new IAKAPCPEGLK
		{
			DMHCKOJOPNN = PGBBJICJCIO,
			PGOIBKFGLIA = EACOCLKPGJN.id,
			JIHMJKMMILL = OPKJBFFOBDK.pageId,
			GAOCGIAIMNH = NIEOIMGCECF,
			DAJCLJDFIEC = CCJCMKGDIBG,
			LFGDCEDABMF = IDHOAIIELKP
		};
		HKFKJDGGMLI(JOLFJKEJHFD.Interrupted, string.Empty, CFIGJCCHPIM.Replaced, EGJMJPGDGIL: true);
	}

	private static float EMNDFIBKDBE(string IMBDBDFDNLH, float HHENFOPAKGD = 0f)
	{
		if (!float.TryParse(IMBDBDFDNLH, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return HHENFOPAKGD;
		}
		return Mathf.Max(0f, result);
	}

	private bool ECPIGLCOHPO(Action IPLKBDGMLIJ)
	{
		if (JEJCBMCDDCJ || EOHGDGHPAMA.IHAKNJBNBLI() != null)
		{
			return true;
		}
		JCHMKDJFJBF = IPLKBDGMLIJ;
		if (!NEKNCDLECIF)
		{
			NEKNCDLECIF = true;
			MLAPKDGCMEL = 10f;
			EOHGDGHPAMA.KBELCNEMDOF += EBGKBFBJHDE;
		}
		AGJGCDIDOIH = DMMIGILMOPE.PreparingView;
		return false;
	}

	public void MCHDLFOLIFB()
	{
		if (IGLGGMJCDCJ || AGJGCDIDOIH != DMMIGILMOPE.Playing || NGJKALGKKDC || !KFIMPICGKDJ || EKJKJBHHAMG != null || (HCMDFLKEFBN != null && HCMDFLKEFBN.AEADIBBHODK()) || OPKJBFFOBDK == null || CEAOAHHACEN || GHJKILDDNAO != null || IJOLKFMGDAP() || KLKNBIEJKBO())
		{
			return;
		}
		EIKCEGKIACF.MKBEBOFGGKC();
		if (OPKJBFFOBDK.option?.items != null && OPKJBFFOBDK.option.items.Count > 0)
		{
			if (string.Equals(OPKJBFFOBDK.option.mode, "PureRandom", StringComparison.OrdinalIgnoreCase))
			{
				LKKAIGONGHI();
			}
			else
			{
				CMKMFIELLGJ();
			}
		}
		else
		{
			NBKLKMBJLIL(OPKJBFFOBDK.nextPageIds?.FirstOrDefault());
		}
	}

	private void FHDCJJFFLPF(bool MPPMONFCFDI)
	{
		try
		{
			GDIDNJGLGDM(MPPMONFCFDI);
		}
		finally
		{
			POFNLDCBLEM();
		}
	}

	private void EEOIBIFLHDJ()
	{
		if (!(HCMDFLKEFBN == null))
		{
			HCMDFLKEFBN.Clicked = MCHDLFOLIFB;
			HCMDFLKEFBN.SkipClicked = IMCEAAIMCFL;
			HCMDFLKEFBN.BackClicked = EBOAIFHGNCL;
			HCMDFLKEFBN.LogClicked = PELPBLMCPPH;
			HCMDFLKEFBN.BacklogCloseRequested = FFCNKILAMDJ;
			HCMDFLKEFBN.IIECHKEBJMM(MBGHDIACEIA);
			HCMDFLKEFBN.HFHGEMIDCCP(NNBBPEIAKCH, LNNOKDKLBIP && !DFFAIPHJMNK);
			HCMDFLKEFBN.CMHKIJOIMMJ(!LDBAPGIMPAD);
			HCMDFLKEFBN.ANFLADNALAO(IHDLHHPFCMI);
			if (!JEJCBMCDDCJ)
			{
				HCMDFLKEFBN.PBCNACDDGOE(JCHMDFLIJAF.APCHGALNNDA);
			}
			else if (JEJCBMCDDCJ)
			{
				HCMDFLKEFBN.PBCNACDDGOE(LBKIEKEGODH.KAKGOBDGHCI() ? DHGFHPBEKHN.CBDILAGHPPG.Mobile : DHGFHPBEKHN.CBDILAGHPPG.PC);
			}
		}
	}

	public override void DNGOOEBKGBL(DMIHKOCAINA HOLGLJJKALN)
	{
		KLJHDEFEFEL = HOLGLJJKALN != null;
	}

	private void JMEPPCGIFGN()
	{
		if (!NJHFLHHBJCK)
		{
			return;
		}
		if (JMPMDLNJKKJ)
		{
			if (AMLOHDPCLJP() && HFCEILPGGCP())
			{
				EAJAIAAFLJM();
			}
		}
		else if (DKEHGFJLKPN.Count == 0 && GDAOMKLFEKB.Count == 0 && KGKHABIKDHJ == null)
		{
			NJHFLHHBJCK = false;
		}
		else
		{
			if (!HFCEILPGGCP())
			{
				return;
			}
			if (GDAOMKLFEKB.Count > 0)
			{
				NJHFLHHBJCK = false;
				CMJLBNKLNIK(GDAOMKLFEKB.Dequeue(), CCKAKICGKCH.Nested);
				return;
			}
			if (PMENKMAIEBE != null && !PMENKMAIEBE.GKINMJIBCBN(EEFIHPPLCOE.Avg, CCKAKICGKCH.Normal, out var _))
			{
				if (MLKHBMKAFCG)
				{
					PNDPLAECINI();
				}
				if (!CFAALIFPLDE && DKEHGFJLKPN.Count > 0)
				{
					CFAALIFPLDE = true;
					IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Story);
				}
				return;
			}
			CFAALIFPLDE = false;
			if (KGKHABIKDHJ != null)
			{
				DHGFHPBEKHN dHGFHPBEKHN = DMAIBPDOCDD.FGBACJJCFIB;
				if (dHGFHPBEKHN != null && dHGFHPBEKHN.FLIEAFHCOJM)
				{
					NJHFLHHBJCK = false;
					DFGKALGDFGE();
				}
			}
			else
			{
				NJHFLHHBJCK = false;
				CMJLBNKLNIK(DKEHGFJLKPN.Dequeue(), CCKAKICGKCH.Normal);
			}
		}
	}

	public override void NHLCAJHFPLF()
	{
	}

	internal void LGGPPNAFBJP(uint KANBFHACCCK, string DDDBJCFCICI)
	{
		DDLPGDHLCFK(KANBFHACCCK, DDDBJCFCICI, null);
	}

	public bool LALACNIHING(uint KANBFHACCCK, out string PGJKIKKCAPJ)
	{
		KJLMGBDFFNG();
		if (KANBFHACCCK == 0)
		{
			PGJKIKKCAPJ = "avgId 不能为 0";
			return false;
		}
		DarKovAVGScenario NMLOGDNDIPP;
		return ANGPGCKJFIB.NCHMKAODIHA(KANBFHACCCK, out NMLOGDNDIPP, out PGJKIKKCAPJ);
	}

	private void LKKAIGONGHI()
	{
		List<DarKovAVGOptionItem> list = OPKJBFFOBDK?.option?.items;
		if (list == null || list.Count == 0)
		{
			return;
		}
		int max = list.Sum((DarKovAVGOptionItem item) =>
		{
			if (/*Error near IL_0003: Stack underflow*/ <= /*Error: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4.7061770204723565E-09;
			_ = 2;
			/*Error: End of method reached without returning.*/;
		});
		int num = UnityEngine.Random.Range(0, max);
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			num -= Mathf.Max(1, list.get_Item(num2).weight);
			if (num < 0)
			{
				NBKLKMBJLIL(list.get_Item(num2).nextPageId);
				return;
			}
		}
		NBKLKMBJLIL(list.get_Item(list.Count - 1).nextPageId);
	}

	public void GMJOLPHAPIC()
	{
		LJLLNDELKDE();
		DKEHGFJLKPN.Clear();
		GDAOMKLFEKB.Clear();
		CFAALIFPLDE = false;
		NJHFLHHBJCK = false;
		if (!JMPMDLNJKKJ && MLKHBMKAFCG)
		{
			PNDPLAECINI();
		}
	}

	private void POFNLDCBLEM()
	{
		foreach (IDisposable item in FGGBGDEDNIB)
		{
			try
			{
				item.Dispose();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}
		FGGBGDEDNIB.Clear();
	}

	private void FAGHFDCHKEM(string FGLFAKPDCAB)
	{
		try
		{
			HPNOIOLNHEJ(OHMMLMKCMHO);
			BBHINLMFMLI(CriWareAudioController.IMEHFOJFKKB?.bgmSources);
		}
		catch (Exception ex)
		{
			NJFDHFEIJLN("AVG 起播初始化失败：" + ex.Message);
			return;
		}
		DOFCFOAIAOB = -1;
		LGIMHNGGCBC = null;
		KFIMPICGKDJ = false;
		AGJGCDIDOIH = DMMIGILMOPE.Playing;
		KGKMPPENDHP = string.Empty;
		KHBPIIJMNOB = string.Empty;
		EIKCEGKIACF.DPKIFEBIKEK();
		FLIHLGBLBCF = false;
		KGAMMINGJKP = false;
		PMJECBOEJJO = false;
		MCIIOPAFNKO = CFIGJCCHPIM.None;
		try
		{
			KGFBACNFMPN();
			DDMDNCJLLJD.IDOPKDJHEKH(EACOCLKPGJN?.id);
			ENNNBINFMJD(FGLFAKPDCAB);
		}
		catch (Exception ex2)
		{
			NJFDHFEIJLN("AVG 起播失败：" + ex2.Message);
		}
	}

	private void EBGKBFBJHDE()
	{
		if (NEKNCDLECIF && !(EOHGDGHPAMA.IHAKNJBNBLI() == null))
		{
			Action jCHMKDJFJBF = JCHMKDJFJBF;
			OEADPNOLPJF();
			jCHMKDJFJBF?.Invoke();
		}
	}

	private void LCIPHECOAEC()
	{
		NBKFADHCPJL();
		if (EOOMNCKCGFA == null)
		{
			EOOMNCKCGFA = DarKovAVGPresentation.CPHAJOBJLKL(HCMDFLKEFBN.OJBAOMMPPNJ(), JEJCBMCDDCJ ? null : HCMDFLKEFBN.DAAKNBNCNJC());
		}
		if (IKNJDDMONKG == null)
		{
			IKNJDDMONKG = new DAEMFKDMBDP(HCMDFLKEFBN, EOOMNCKCGFA, JCHMDFLIJAF.EDIGFOHFJPF());
		}
	}

	public void NFKAKDEFIBM(uint KANBFHACCCK, CCKAKICGKCH EMONFLOJIAG)
	{
		NFKAKDEFIBM(KANBFHACCCK, EMONFLOJIAG, null);
	}

	private void MDGKDDOLNFE()
	{
		if (HANIMAIOFHN == null)
		{
			HANIMAIOFHN = DarKovAVGInGameNarrationView.CPHAJOBJLKL(JEJCBMCDDCJ);
			HANIMAIOFHN.SkipClicked = IMCEAAIMCFL;
		}
		if (JFNAAPEONBJ != null)
		{
			HANIMAIOFHN.KPGDDECJGOJ(JFNAAPEONBJ);
		}
		else
		{
			HANIMAIOFHN.DDNAFOLLLAL();
		}
	}

	public void PADJHECFOCO(uint KANBFHACCCK, string HIJCLIPIHLO)
	{
		DDLPGDHLCFK(KANBFHACCCK, null, HIJCLIPIHLO);
	}

	internal void GFOCEMKJFPK(bool LFPOKKAEMHH)
	{
		if (JEJCBMCDDCJ)
		{
			GPIGNBCAPEM(LFPOKKAEMHH);
		}
	}

	private void OHDKMFAEHKD()
	{
		if (LGIMHNGGCBC != null && LGIMHNGGCBC.voiceId > 0 && !FAAJIIKBPOF(LGIMHNGGCBC.voiceId, LGIMHNGGCBC.speaker, out KHBPIIJMNOB))
		{
			Debug.LogWarning("[DarKovAVG] " + KHBPIIJMNOB);
		}
	}

	private string[] MNIBKBCMIEH()
	{
		List<string> list = EDJPDAKFANN.Select((DHDEGAEFPJP item) => item.GHLHMEDANLJ.commandId).ToList();
		if (GHJKILDDNAO != null)
		{
			list.Add(GHJKILDDNAO.commandId);
		}
		return list.ToArray();
	}
}
