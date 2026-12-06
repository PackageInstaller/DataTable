using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EDOBNLMGDBC
{
	public int AAOBPIBKAMJ;

	private MHNFOAMPANH OFENJNLCMIF;

	public int PLOJGEPEHHL;

	public int JGHOMMNALCB;

	public Transform JBJHCCEMGCF;

	public GameObject AADFKLLGNMB;

	public LuaBindingNew CBEAPNDKDDG;

	public Button DKHJOOAMKDH;

	public Button HGBNADKKIMI;

	public GFButton AOKONEHJLOD;

	public Animator ICKKHGNJPLN;

	public GFButton AIJNIENOMLO;

	public Animator LHPHJODNMAN;

	public Button LOHCPNIDDDA;

	public Button OCPCNKCCLEC;

	public Text NDHCKLMGDFE;

	public Text FJAICKOGOPE;

	public Text DOLIOBJLLJP;

	public Text BNNJBMCBLNE;

	public Transform KMDOKKEAJHC;

	public Transform EHMLCJCLKDN;

	public Transform MCNCAOIANND;

	public Transform IPJGNOACDFL;

	public Animator ACGOKKLGCMN;

	public Animator EFLBKFFIEBD;

	private AJKNCHEJGEA OCPNOIBLBDO;

	[CompilerGenerated]
	private HIDInputBindPage DNFJCBMDEGL__BackingField;

	private IMACBEIAMOK OGAHJJLDFAI;

	public HIDInputBindPage IEHGOEAELDO
	{
		[CompilerGenerated]
		get
		{
			return DNFJCBMDEGL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DNFJCBMDEGL__BackingField = value;
		}
	}

	private void NCEBPHBDMEA()
	{
		if (null != ACGOKKLGCMN && null != EFLBKFFIEBD)
		{
			ACGOKKLGCMN.ResetTrigger("FadeIn");
			ACGOKKLGCMN.ResetTrigger("FadeOut");
			ACGOKKLGCMN.SetTrigger("FadeOut");
			EFLBKFFIEBD.ResetTrigger("FadeIn");
			EFLBKFFIEBD.ResetTrigger("FadeOut");
			EFLBKFFIEBD.SetTrigger("FadeOut");
			float num = CPCHHGOFGPK.CPEEOCNICLP(ACGOKKLGCMN, "FadeOut");
			OCPNOIBLBDO?.OFCHJEBIIKP();
			if (num > 0f)
			{
				OCPNOIBLBDO = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num, (object BPHHALPPCME) =>
				{
					JBJHCCEMGCF.gameObject.SetActive(value: false);
					AADFKLLGNMB.gameObject.SetActive(value: false);
					OCPNOIBLBDO = null;
				});
			}
			else
			{
				JBJHCCEMGCF.gameObject.SetActive(value: false);
				AADFKLLGNMB.gameObject.SetActive(value: false);
			}
		}
		else
		{
			JBJHCCEMGCF.gameObject.SetActive(value: false);
			AADFKLLGNMB.gameObject.SetActive(value: false);
		}
	}

	[CompilerGenerated]
	private void NMIOGDGIFOL(object BPHHALPPCME)
	{
		JBJHCCEMGCF.gameObject.SetActive(value: false);
		AADFKLLGNMB.gameObject.SetActive(value: false);
		OCPNOIBLBDO = null;
	}

	private void EJNPGCPDOCC(HIDInputActionBinding PEGKPGKABMP)
	{
		OCPCNKCCLEC.onClick.Invoke();
	}

	public void FPNPPHIPMGF(bool ECACABAAFDJ)
	{
		if (JBJHCCEMGCF.gameObject.activeSelf && !ECACABAAFDJ)
		{
			NCEBPHBDMEA();
			return;
		}
		OCPNOIBLBDO?.OFCHJEBIIKP();
		JBJHCCEMGCF.gameObject.SetActive(ECACABAAFDJ);
		AADFKLLGNMB.gameObject.SetActive(ECACABAAFDJ);
	}

	private void CKEIPMEHGAG(HIDInputActionBinding PEGKPGKABMP)
	{
		LOHCPNIDDDA.onClick.Invoke();
	}

	public void OONPKLNIDAK()
	{
		if (null != AADFKLLGNMB)
		{
			Object.Destroy(AADFKLLGNMB);
			AADFKLLGNMB = null;
		}
	}

	public void IBJBJJHKOGD(bool LHAKAMMMCHM)
	{
		if (LHAKAMMMCHM)
		{
			IEHGOEAELDO?.EKGIFIOJFDL();
		}
		else
		{
			IEHGOEAELDO?.IJHDOHIDJAF();
		}
	}

	public EDOBNLMGDBC(IMACBEIAMOK DOOKDDOEPED, Transform KMJIHGABOMM)
	{
		LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		JBJHCCEMGCF = component.GMBACJEEACH<Transform>("mTrans_Withdraw");
		ScrollListChild component2 = JBJHCCEMGCF.GetComponent<ScrollListChild>();
		AADFKLLGNMB = Object.Instantiate(component2.childItem.gameObject, component2.transform);
		CBEAPNDKDDG = AADFKLLGNMB.GetComponent<LuaBindingNew>();
		DKHJOOAMKDH = CBEAPNDKDDG.GMBACJEEACH<Button>("mBtn_RoundBack");
		HGBNADKKIMI = CBEAPNDKDDG.GMBACJEEACH<Button>("mBtn_RoundForward");
		AOKONEHJLOD = CBEAPNDKDDG.GMBACJEEACH<GFButton>("mBtn_ArrowLeft");
		ICKKHGNJPLN = AOKONEHJLOD.GetComponent<Animator>();
		AIJNIENOMLO = CBEAPNDKDDG.GMBACJEEACH<GFButton>("mBtn_ArrowRight");
		LHPHJODNMAN = AIJNIENOMLO.GetComponent<Animator>();
		LOHCPNIDDDA = CBEAPNDKDDG.GMBACJEEACH<Button>("mBtn_Cancel");
		OCPCNKCCLEC = CBEAPNDKDDG.GMBACJEEACH<Button>("mBtn_Confirm");
		NDHCKLMGDFE = CBEAPNDKDDG.GMBACJEEACH<Text>("mText_Num");
		KMDOKKEAJHC = CBEAPNDKDDG.GMBACJEEACH<Transform>("mLastStepRoot");
		EHMLCJCLKDN = CBEAPNDKDDG.GMBACJEEACH<Transform>("mNextStepRoot");
		MCNCAOIANND = CBEAPNDKDDG.GMBACJEEACH<Transform>("mLastRoundTip");
		IPJGNOACDFL = CBEAPNDKDDG.GMBACJEEACH<Transform>("mNextRoundTip");
		BNNJBMCBLNE = CBEAPNDKDDG.GMBACJEEACH<Text>("mText_Times");
		FJAICKOGOPE = CBEAPNDKDDG.GMBACJEEACH<Text>("mText_Num1");
		DOLIOBJLLJP = CBEAPNDKDDG.GMBACJEEACH<Text>("mText_Num2");
		ACGOKKLGCMN = component.GMBACJEEACH<Animator>("mAnimator_Withdraw");
		EFLBKFFIEBD = CBEAPNDKDDG.GMBACJEEACH<Animator>("mAnimator_Root");
		IEHGOEAELDO = AADFKLLGNMB.GetComponent<HIDInputBindPage>();
		CBEAPNDKDDG.ELDBBLFAKNG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, EJNPGCPDOCC, PPMBNIEFEDN.Common_Submit);
		CBEAPNDKDDG.ELDBBLFAKNG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Cancel, CKEIPMEHGAG, PPMBNIEFEDN.Common_Cancel);
		OGAHJJLDFAI = DOOKDDOEPED;
		FPNPPHIPMGF(ECACABAAFDJ: false);
	}
}
