using CommonFrameWork;
using GF2.FixedMath;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IMKOMMAAPJP
{
	private LuaBindingNew CHGDHFKLIFB;

	private Image OIFCCMIBCOP;

	private SmoothMask KAHNDAGCEIJ;

	private Image LEMCAAICEDD;

	private Transform NJNLDFBBJCI;

	private Text PPNDIGFPCNF;

	private GFButton CIFANPMKBKP;

	private GameObject LAOIBIKIIMH;

	public GEDOJPFMCMG IOGFBKLIEBA;

	private CanvasGroup PEJCECIFKLE;

	public IMKOMMAAPJP()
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

	public bool IGCFMDGKKEH()
	{
		return !CIFANPMKBKP.interactable;
	}

	public GEDOJPFMCMG DDJDDCHPFFB()
	{
		return IOGFBKLIEBA;
	}

	public void NKKEJDKGIKJ(HCMEGELGGDA IOJPEFJHEJM)
	{
		bool flag = IOJPEFJHEJM == IOGFBKLIEBA;
		CIFANPMKBKP.interactable = !flag;
		PEJCECIFKLE.alpha = (flag ? 1f : 0.7f);
	}

	public void MBOOHBLOAEI(Transform IIHMKDNGOAA)
	{
		LAOIBIKIIMH = Singleton<KACKDCBAFGE>.Instance.LPDINHOOIPE<GameObject>("Combat/BtnCombatRTSTargetItem.prefab", IIHMKDNGOAA);
		CHGDHFKLIFB = LAOIBIKIIMH.transform.GetComponent<LuaBindingNew>();
		OIFCCMIBCOP = CHGDHFKLIFB.JOKJKBCBJAG("HeadImage").GetComponent<Image>();
		KAHNDAGCEIJ = CHGDHFKLIFB.JOKJKBCBJAG("HPImage").GetComponent<SmoothMask>();
		LEMCAAICEDD = CHGDHFKLIFB.JOKJKBCBJAG("ElementImage").GetComponent<Image>();
		NJNLDFBBJCI = CHGDHFKLIFB.JOKJKBCBJAG("TransKillSign") as Transform;
		PPNDIGFPCNF = CHGDHFKLIFB.JOKJKBCBJAG("TxtHit").GetComponent<Text>();
		CIFANPMKBKP = LAOIBIKIIMH.transform.GetComponent<GFButton>();
		PEJCECIFKLE = LAOIBIKIIMH.transform.GetComponent<CanvasGroup>();
		CIFANPMKBKP.onClick.AddListener(LFOBCGNGCPB);
	}

	public void LFOBCGNGCPB()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(5001222u, IOGFBKLIEBA);
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(LAOIBIKIIMH);
	}

	public void PKBKGFGNFBL(GEDOJPFMCMG IOJPEFJHEJM, float HCAMKFEPJJI, bool FBDELNLIKLJ, bool GFDABLKFBKG)
	{
		if (IOJPEFJHEJM == null || IOJPEFJHEJM.MDOEPDEILIN == null)
		{
			Debug.LogError("EnemyTargetItem >> role is null! Please Check.");
			return;
		}
		if (OIFCCMIBCOP == null)
		{
			Debug.LogError("EnemyTargetItem >> gameObject is null! Please Check.");
			return;
		}
		if (IOJPEFJHEJM is IMIPKEGHHMP)
		{
			OIFCCMIBCOP.sprite = APCFNMEIDEM.MGDHICNJGFG(IOJPEFJHEJM.BOJNNPENBGF.NMNNDHHFFIC, IOJPEFJHEJM.BOJNNPENBGF.BFBADFOJAOI);
		}
		else if (IOJPEFJHEJM is MJDGGFCLNLM)
		{
			OIFCCMIBCOP.sprite = APCFNMEIDEM.MGDHICNJGFG(IOJPEFJHEJM.BOJNNPENBGF.NMNNDHHFFIC, IOJPEFJHEJM.BOJNNPENBGF.BFBADFOJAOI);
		}
		else if (IOJPEFJHEJM is BALGKLDJEIK)
		{
			OIFCCMIBCOP.sprite = APCFNMEIDEM.DDEDPMEPMNJ(IOJPEFJHEJM.BOJNNPENBGF.BFBADFOJAOI);
		}
		LEMCAAICEDD.sprite = APCFNMEIDEM.FAOMBHHIHNA(IOJPEFJHEJM.BGNGHDPGLFL);
		IOGFBKLIEBA = IOJPEFJHEJM;
		KAHNDAGCEIJ.FillAmount = 1f * (float)IOJPEFJHEJM.FNLEFMLEHNK / (float)IOJPEFJHEJM.BOLNHJPCGLC;
		PPNDIGFPCNF.transform.parent.gameObject.SetActive(HCAMKFEPJJI != 0f);
		PPNDIGFPCNF.text = GFMath.CeilToInt(fix64.MEKONCAOKFG((double)HCAMKFEPJJI * 0.1)) + "%";
		NJNLDFBBJCI.gameObject.SetActive(FBDELNLIKLJ);
		CIFANPMKBKP.interactable = !GFDABLKFBKG;
		PEJCECIFKLE.alpha = (GFDABLKFBKG ? 1f : 0.7f);
	}
}
