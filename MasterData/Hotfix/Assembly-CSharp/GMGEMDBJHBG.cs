using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GMGEMDBJHBG
{
	protected uint FFEKBIMOLKK;

	protected EDMDMPHADHM BLFOEJILJML;

	protected bool EMACNEOIEIL;

	protected Text IAPMKEEDCFA;

	protected Text HELBENEJFGD;

	protected Button LGIJLGKEHGO;

	protected Animator AMJLOGNJABH;

	protected GameObject JKKICAIJMFE;

	protected Text OKKKBEKNCMN;

	public bool IOOIJIKCDLO(LuaBindingNew PEGKPGKABMP)
	{
		if (PEGKPGKABMP == null)
		{
			LoggerHelper.Error("福利页缺少绑定" + FFEKBIMOLKK);
			return false;
		}
		GFButton iLBHDFODPJI = PEGKPGKABMP.GMBACJEEACH<GFButton>("mBtn");
		Animator jEDHEGIGAOL = PEGKPGKABMP.GMBACJEEACH<Animator>("mAnimator");
		Text pOMFNBJIKHB = PEGKPGKABMP.GMBACJEEACH<Text>("mTextOpen");
		Text fEPDMADCGIA = PEGKPGKABMP.GMBACJEEACH<Text>("mTextClose");
		RectTransform hDNDPBNGFDI = PEGKPGKABMP.GMBACJEEACH<RectTransform>("mTransReddot");
		Text iNLCPEBICPJ = PEGKPGKABMP.GMBACJEEACH<Text>("mTextTip");
		return IOOIJIKCDLO(iLBHDFODPJI, pOMFNBJIKHB, fEPDMADCGIA, jEDHEGIGAOL, hDNDPBNGFDI, iNLCPEBICPJ);
	}

	[CompilerGenerated]
	private void KONGCCCGIKG(GameObject PJIBLJBPEAO)
	{
		LFOBCGNGCPB();
	}

	public GMGEMDBJHBG(uint IHCHOJFOAAJ, bool DGBNBDCLHGE = false)
	{
		FFEKBIMOLKK = IHCHOJFOAAJ;
		EMACNEOIEIL = DGBNBDCLHGE;
		BLFOEJILJML = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(IHCHOJFOAAJ);
	}

	public GameObject MGCOPDABNFO()
	{
		return JKKICAIJMFE;
	}

	protected virtual void GJBKKHADHDA(out long FEAGEMNHLIM, out long KEBMMDLKJJG)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ != (int)(uint)(/*Error near IL_0003: Stack underflow*/ % /*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0006: Invalid metadata token*/;
	}

	protected virtual void HPOMOPFMMLA()
	{
		if (BLFOEJILJML.KNEMMMIOCAB != 0)
		{
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)BLFOEJILJML.KNEMMMIOCAB);
		}
	}

	protected virtual string GFCCEGCNCLD()
	{
		return $"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_WelfareItemClick_{FFEKBIMOLKK}";
	}

	public static string OOIIANCJLMP(long DJBGJECPPLA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error near IL_0003: Unknown opcode: 0xAD*/;
	}

	public Button MJLBLFMILPK()
	{
		return LGIJLGKEHGO;
	}

	protected virtual bool HPEKGOLDKMC()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool MGOMLMNJBOA()
	{
		GJBKKHADHDA(out var FEAGEMNHLIM, out var KEBMMDLKJJG);
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (FEAGEMNHLIM < num)
		{
			return KEBMMDLKJJG > num;
		}
		return false;
	}

	public bool HIIEBPJCGFN()
	{
		if (!MGOMLMNJBOA())
		{
			return false;
		}
		if (PlayerPrefs.GetInt(GFCCEGCNCLD()) != 1)
		{
			return true;
		}
		return GMGDHOOCDEN();
	}

	public void LFOBCGNGCPB()
	{
		GJBKKHADHDA(out var FEAGEMNHLIM, out var KEBMMDLKJJG);
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num < FEAGEMNHLIM)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(272000));
			return;
		}
		if (num > KEBMMDLKJJG)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(272001));
			return;
		}
		PlayerPrefs.SetInt(GFCCEGCNCLD(), 1);
		HPOMOPFMMLA();
		JKKICAIJMFE.SetActive(HIIEBPJCGFN());
	}

	public bool IOOIJIKCDLO(Button ILBHDFODPJI, Text POMFNBJIKHB, Text FEPDMADCGIA, Animator JEDHEGIGAOL, Transform HDNDPBNGFDI, Text INLCPEBICPJ = null)
	{
		IAPMKEEDCFA = POMFNBJIKHB;
		HELBENEJFGD = FEPDMADCGIA;
		LGIJLGKEHGO = ILBHDFODPJI;
		AMJLOGNJABH = JEDHEGIGAOL;
		JKKICAIJMFE = HDNDPBNGFDI.gameObject;
		OKKKBEKNCMN = INLCPEBICPJ;
		GJBKKHADHDA(out var FEAGEMNHLIM, out var KEBMMDLKJJG);
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (POMFNBJIKHB != null)
		{
			POMFNBJIKHB.text = OOIIANCJLMP(FEAGEMNHLIM);
		}
		if (FEPDMADCGIA != null)
		{
			if (EMACNEOIEIL)
			{
				FEPDMADCGIA.text = DKPKAKAEJLO.EEOAMDDGONL((uint)KEBMMDLKJJG).ToString("MM.dd");
			}
			else
			{
				FEPDMADCGIA.text = OOIIANCJLMP(KEBMMDLKJJG);
			}
		}
		AMJLOGNJABH?.SetBool("Finish", num > KEBMMDLKJJG);
		if (LGIJLGKEHGO != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(LGIJLGKEHGO).onClick = (GameObject PJIBLJBPEAO) =>
			{
				LFOBCGNGCPB();
			};
		}
		JKKICAIJMFE.KJKHOEOBEPE(HIIEBPJCGFN());
		return HPEKGOLDKMC();
	}

	public static void FIHEHCJBOBF(GameObject ILBHDFODPJI)
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Lobby))
		{
			string text = HOMJKCMHFCE.MLEHGIHHCMN(PIMBOIHDNAI.Lobby);
			if (!string.IsNullOrWhiteSpace(text))
			{
				PDOCNHDPILG.DLPJCGHFIBL(text);
			}
		}
		else if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyDailyMisshion))
		{
			string text2 = HOMJKCMHFCE.MLEHGIHHCMN(PIMBOIHDNAI.LobbyDailyMisshion);
			if (!string.IsNullOrWhiteSpace(text2))
			{
				PDOCNHDPILG.DLPJCGHFIBL(text2);
			}
		}
		else
		{
			Singleton<BNBBMLJDNKF>.Instance.HDNKEOHMGAC(1, FLKFODDFPPH: false);
		}
	}

	protected string DIOJNKKBDNB()
	{
		return $"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_WelfareItemUnlock_{FFEKBIMOLKK}";
	}

	protected virtual bool GMGDHOOCDEN()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}
}
