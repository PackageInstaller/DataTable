using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IIKDOAMIHLK
{
	private uint PGBNJOCBELJ;

	private string MHODPBLAJME;

	private bool MDGMOALONOI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton OFEBLDDJEIM;

	private RectTransform HCCCMKBBEIF;

	private Image PGHLPHAELAP;

	public uint DMIOBCMDCGG => PGBNJOCBELJ;

	public GFButton CMKFLNLEABM => OFEBLDDJEIM;

	public Transform HPIHCFMCCNA => HCCCMKBBEIF.transform;

	public bool OCPCPAPOHFG => MDGMOALONOI;

	public bool NFPCBJLKFBL
	{
		get
		{
			if (!(CMKFLNLEABM == null))
			{
				return CMKFLNLEABM.gameObject.activeInHierarchy;
			}
			return false;
		}
	}

	public void PKBKGFGNFBL()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		OFEBLDDJEIM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CommandCenterTab3ItemV2");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		PGHLPHAELAP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_CommandCenterTabIcon");
	}

	public void MHEEICBDOEE()
	{
	}

	private void FDFPFAIDEKE()
	{
	}

	public void BIPHEMFGAFD(uint BIHGBDDFFIH, string PPLJJKBFGDO)
	{
		PGBNJOCBELJ = BIHGBDDFFIH;
		MHODPBLAJME = PPLJJKBFGDO;
		FDFPFAIDEKE();
	}

	public IIKDOAMIHLK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void EHCHFGJNPJH()
	{
		if (MDGMOALONOI = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PGBNJOCBELJ))
		{
			PGHLPHAELAP.sprite = APCFNMEIDEM.EJMNAMPLIBC("Icon_CommandCenter_" + MHODPBLAJME);
		}
		else
		{
			PGHLPHAELAP.sprite = APCFNMEIDEM.EJMNAMPLIBC("Icon_CommandCenter_" + MHODPBLAJME + "_Lock");
		}
	}
}
