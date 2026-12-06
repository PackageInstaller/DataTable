using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class NOLAKFMHDBG : OHIMIDAKCFI
{
	[CompilerGenerated]
	private bool OFMCGKJLHJF__BackingField = true;

	[CompilerGenerated]
	private MHFMELJNKHH OKCJANNEIFN__BackingField;

	[CompilerGenerated]
	private HCBCJBILGHI AEIKFCMHBND__BackingField;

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

	public MHFMELJNKHH OMLJOLDNBOE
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

	public HCBCJBILGHI PGLFKGMIOIB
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
			case HCBCJBILGHI.Down:
				GKALHOKINIG.OnPointerDown(eventData);
				break;
			case HCBCJBILGHI.Up:
				GKALHOKINIG.OnPointerUp(eventData);
				break;
			case HCBCJBILGHI.Click:
				GKALHOKINIG.OnPointerClick(eventData);
				break;
			case HCBCJBILGHI.Hold:
			case HCBCJBILGHI.DoubleClick:
				break;
			}
		}
	}

	public NOLAKFMHDBG(MHFMELJNKHH JJHIEGJDPCP, HCBCJBILGHI PEDPBELODOD, GFButton IGFOELMFLOP, int KBOMBCDDAMK = 0)
	{
		OMLJOLDNBOE = JJHIEGJDPCP;
		PGLFKGMIOIB = PEDPBELODOD;
		GKALHOKINIG = IGFOELMFLOP;
		HPFDHLGBAFD = KBOMBCDDAMK;
	}
}
