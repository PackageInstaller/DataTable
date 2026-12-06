using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MKNLJLNEKIK
{
	[CompilerGenerated]
	private int PDPMDLFAKGG__BackingField;

	[CompilerGenerated]
	private int FGFPKGDLDJK__BackingField;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LPLDMHNHBLH;

	private Image LIPEHOILKHA;

	private Image HCMKEOIPPDH;

	public int MCECGOJNAPA
	{
		[CompilerGenerated]
		get
		{
			return PDPMDLFAKGG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PDPMDLFAKGG__BackingField = value;
		}
	}

	public int JAOCCBIECPE
	{
		[CompilerGenerated]
		get
		{
			return FGFPKGDLDJK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FGFPKGDLDJK__BackingField = value;
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public MKNLJLNEKIK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHMLDPNDDH(int MGGLMBMIOLE)
	{
		if (JAOCCBIECPE != MGGLMBMIOLE && MGGLMBMIOLE >= 1)
		{
			JAOCCBIECPE = MGGLMBMIOLE;
			LPLDMHNHBLH.text = JAOCCBIECPE.ToString();
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LPLDMHNHBLH = EBPOFLJGDIC.GMBACJEEACH<Text>("mLevelTxt");
		LIPEHOILKHA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImgBg");
		HCMKEOIPPDH = EBPOFLJGDIC.GMBACJEEACH<Image>("mICon");
	}

	public void PKBKGFGNFBL(IAECLCFMGFI EEOLFINPNEK, int MGGLMBMIOLE)
	{
		MCECGOJNAPA = EEOLFINPNEK.BJHIGAPDGBP;
		HCMKEOIPPDH.sprite = APCFNMEIDEM.HKAOKHNKAIE(EEOLFINPNEK.JJKJECDMNJC);
		AGHMLDPNDDH(MGGLMBMIOLE);
	}

	public void MHEEICBDOEE()
	{
		MCECGOJNAPA = 0;
		JAOCCBIECPE = 0;
	}
}
