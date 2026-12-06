using System.Runtime.CompilerServices;
using UnityEngine;

public class JAINFMOJEAI
{
	[CompilerGenerated]
	private CoverObjectCtrl LBLEFJHEBJC__BackingField;

	[CompilerGenerated]
	private CoverArtCtrl GIAFPGFJKGA__BackingField;

	private Transform HLPLOOKCNDC;

	private Transform GEEJIIJEKKM;

	private Transform AAJOFGDBKOG;

	public JHCNJGMFCCE HFFKEIHENNM;

	public CoverObjectCtrl INJNDJNFGHN
	{
		[CompilerGenerated]
		get
		{
			return LBLEFJHEBJC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LBLEFJHEBJC__BackingField = value;
		}
	}

	public CoverArtCtrl NBHJGHCBMAG
	{
		[CompilerGenerated]
		get
		{
			return GIAFPGFJKGA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GIAFPGFJKGA__BackingField = value;
		}
	}

	public int OCAFLKDHIBM => INJNDJNFGHN.LogicArtConnectID;

	public JAINFMOJEAI()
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

	public void DKJHOHFBDMA()
	{
		NBHJGHCBMAG = null;
	}

	public void KFCDBHDEIIP(CoverArtCtrl NPOONBKCEDO)
	{
		NBHJGHCBMAG = NPOONBKCEDO;
		HFFKEIHENNM = new JHCNJGMFCCE(NBHJGHCBMAG.transform);
	}

	public void HFAHGAILAEI(CoverObjectCtrl NPOONBKCEDO)
	{
		INJNDJNFGHN = NPOONBKCEDO;
		HLPLOOKCNDC = NPOONBKCEDO.transform.Find("ForShow_BeforeChange");
		GEEJIIJEKKM = NPOONBKCEDO.transform.Find("ForShow_AfterChange");
		AAJOFGDBKOG = NPOONBKCEDO.transform.Find("ForShow_AfterDestroy");
	}

	public void IDIDOFCOCFI()
	{
		if (null != NBHJGHCBMAG)
		{
			NBHJGHCBMAG.gameObject.SetActive(value: true);
			HFFKEIHENNM.ICBIIMHHPHG(BOKGBPANEEH.Normal, AMCEBBACCPD.ENone, DDILEODAMJI.ENone, JDJMLAFMMEG: false);
		}
		else if (null != INJNDJNFGHN)
		{
			if (HLPLOOKCNDC != null)
			{
				HLPLOOKCNDC.gameObject.SetActive(value: true);
			}
			if (GEEJIIJEKKM != null)
			{
				GEEJIIJEKKM.gameObject.SetActive(value: true);
			}
			if (AAJOFGDBKOG != null)
			{
				AAJOFGDBKOG.gameObject.SetActive(value: true);
			}
		}
	}
}
