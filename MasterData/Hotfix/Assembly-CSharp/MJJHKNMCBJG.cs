using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MJJHKNMCBJG : IHOLFPCHAGL
{
	[CompilerGenerated]
	private bool OFMCGKJLHJF__BackingField = true;

	[CompilerGenerated]
	private AMGPMBCLBIO OKCJANNEIFN__BackingField;

	[CompilerGenerated]
	private OAFLPPPGJKF AEIKFCMHBND__BackingField;

	[CompilerGenerated]
	private int LAECMHHFDFF__BackingField;

	private GFButton GKALHOKINIG;

	public bool JEKKLONAJKK
	{
		[CompilerGenerated]
		get
		{
			return OFMCGKJLHJF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OFMCGKJLHJF__BackingField = value;
		}
	}

	public AMGPMBCLBIO OMLJOLDNBOE
	{
		[CompilerGenerated]
		get
		{
			return OKCJANNEIFN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OKCJANNEIFN__BackingField = value;
		}
	}

	public OAFLPPPGJKF PGLFKGMIOIB
	{
		[CompilerGenerated]
		get
		{
			return AEIKFCMHBND__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AEIKFCMHBND__BackingField = value;
		}
	}

	public int HPFDHLGBAFD
	{
		[CompilerGenerated]
		get
		{
			return LAECMHHFDFF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LAECMHHFDFF__BackingField = value;
		}
	}

	public MJJHKNMCBJG(AMGPMBCLBIO JJHIEGJDPCP, OAFLPPPGJKF PEDPBELODOD, GFButton IGFOELMFLOP, int KBOMBCDDAMK = 0)
	{
		OMLJOLDNBOE = JJHIEGJDPCP;
		PGLFKGMIOIB = PEDPBELODOD;
		GKALHOKINIG = IGFOELMFLOP;
		HPFDHLGBAFD = KBOMBCDDAMK;
	}

	public void BCAPDAOGDPO()
	{
		if (!JEKKLONAJKK)
		{
			return;
		}
		if (GKALHOKINIG == null)
		{
			JEKKLONAJKK = false;
		}
		else if (GKALHOKINIG.isActiveAndEnabled)
		{
			PointerEventData eventData = new PointerEventData(Singleton<KOOODOBOGBA>.Instance.BAEBDOKBFOI)
			{
				button = PointerEventData.InputButton.Left
			};
			switch (PGLFKGMIOIB)
			{
			case OAFLPPPGJKF.Down:
				GKALHOKINIG.OnPointerDown(eventData);
				break;
			case OAFLPPPGJKF.Up:
				GKALHOKINIG.OnPointerUp(eventData);
				break;
			case OAFLPPPGJKF.Click:
				GKALHOKINIG.OnPointerClick(eventData);
				break;
			case OAFLPPPGJKF.Hold:
			case OAFLPPPGJKF.DoubleClick:
				break;
			}
		}
	}
}
