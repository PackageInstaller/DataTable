using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PGBHFBFOJID
{
	private static int IAKHJOOMJPE = Animator.StringToHash("Bool");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private Image LKAPJHBNDDK;

	private RectTransform AJDMOLIAKMJ;

	private RectTransform PBEGKGABFBE;

	private Image PFLMIFILLCD;

	private Image JMIFMGJCBAB;

	private TestColor PBLAMLEFCHJ;

	private Animator IFIEFOOCOEE;

	private RectTransform JKGFPEAMHJH;

	private Image FIEILNIJNOI;

	private RectTransform GPODBHLHPDP;

	private RectTransform LBJAMBJGDIO;

	public PGBHFBFOJID(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void ECBLHLCPHJH(double CPCNGMIMIAG, double ADMFKLMEHJJ, double PMKLHKKBMAO = 0.0)
	{
		if (ADMFKLMEHJJ == 0.0)
		{
			JMIFMGJCBAB.fillAmount = 0f;
			PFLMIFILLCD.fillAmount = 0f;
		}
		else
		{
			JMIFMGJCBAB.fillAmount = (float)(1.0 * CPCNGMIMIAG / ADMFKLMEHJJ);
			PFLMIFILLCD.fillAmount = (float)(1.0 * PMKLHKKBMAO / ADMFKLMEHJJ);
		}
	}

	public void JNPPEMAIADP(bool NEKLDPPKGEA)
	{
		HNPDKPBBNJF.EJIOKCJNFOL(GPODBHLHPDP, NEKLDPPKGEA);
	}

	public void MHCBHMHCEJC(string LOFOELMBDBM, bool GFALGCOPOFA = false)
	{
		DCLHIBHKHKB.text = LOFOELMBDBM;
		JKGFPEAMHJH.KJKHOEOBEPE(GFALGCOPOFA);
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void FJCKNDEFDKB()
	{
		IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public void MMKGGBLDOPP(bool JMIBAFKJDJF)
	{
		ALECGJNLLNK.KJKHOEOBEPE(JMIBAFKJDJF);
	}

	public void BJEALCJJCKG(string GIANBBJADPH)
	{
		ALECGJNLLNK.text = GIANBBJADPH;
	}

	public void MJCGNPKCEIG(bool ANAAOEDCDAA)
	{
		IFIEFOOCOEE.SetBool(IAKHJOOMJPE, !ANAAOEDCDAA);
	}

	public void LFKIBFBHCEK(bool HAMJCPFIONN)
	{
		AJDMOLIAKMJ.KJKHOEOBEPE(HAMJCPFIONN);
		GEDICHJCIBN(!HAMJCPFIONN);
	}

	public void ECBLHLCPHJH(uint CPCNGMIMIAG, uint ADMFKLMEHJJ, uint PMKLHKKBMAO = 0u)
	{
		if (ADMFKLMEHJJ == 0)
		{
			JMIFMGJCBAB.fillAmount = 0f;
			PFLMIFILLCD.fillAmount = 0f;
		}
		else
		{
			JMIFMGJCBAB.fillAmount = 1f * (float)CPCNGMIMIAG / (float)ADMFKLMEHJJ;
			PFLMIFILLCD.fillAmount = 1f * (float)PMKLHKKBMAO / (float)ADMFKLMEHJJ;
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		LKAPJHBNDDK = EBPOFLJGDIC.GMBACJEEACH<Image>("Img_Calibration");
		AJDMOLIAKMJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ProgressBar");
		PBEGKGABFBE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ProgressBar1");
		PFLMIFILLCD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBarAfter");
		JMIFMGJCBAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBarBefore");
		PBLAMLEFCHJ = EBPOFLJGDIC.GMBACJEEACH<TestColor>("mTestColor_Text_Num");
		IFIEFOOCOEE = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ChrTalentAttributeListItem");
		JKGFPEAMHJH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgIcon");
		FIEILNIJNOI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgLine");
		GPODBHLHPDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Recommend");
		LBJAMBJGDIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLine");
	}

	public void BNMIMODLHDJ()
	{
		IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void HEFNMPNECFI(double IMBDBDFDNLH, bool DALNCAFCBKH = false)
	{
		ALECGJNLLNK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(592052), $"{IMBDBDFDNLH:F1}");
		Color color = PBLAMLEFCHJ.colorList.get_Item(DALNCAFCBKH ? 1 : 0);
		ALECGJNLLNK.color = color;
	}

	public void GEDICHJCIBN(bool HAMJCPFIONN)
	{
		FIEILNIJNOI.KJKHOEOBEPE(HAMJCPFIONN);
	}
}
