using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;

public class GFPSNavigableGrid : NavigableGridBase
{
	public NavigableGridType navigableType;

	[SerializeField]
	public NavGridData data;

	private IDFDOGBMKJG JALABCANOGA;

	public override bool OMJFENNDBBK => navigableType == NavigableGridType.ComplexGrid;

	public IDFDOGBMKJG PJMNDLBALJK
	{
		get
		{
			if (JALABCANOGA == null)
			{
				FAGHHFMMNLH();
			}
			return JALABCANOGA;
		}
	}

	public override object ICOGGLOKGGK()
	{
		return PJMNDLBALJK.ICOGGLOKGGK();
	}

	public override void IFDOLALENLD()
	{
		PJMNDLBALJK.IFDOLALENLD();
	}

	public GFPSNavigableGrid()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	protected override bool DDEFHOLDBOF()
	{
		return PJMNDLBALJK.DDEFHOLDBOF();
	}

	public override void MADLFDAGOMO()
	{
		PJMNDLBALJK.MADLFDAGOMO();
	}

	protected override void HLKJAGCFBGG()
	{
		base.HLKJAGCFBGG();
		JALABCANOGA?.HMIAOFJIMBH();
		JALABCANOGA = null;
	}

	public override bool NDHADJJPAMN(int JINOKPDFADM, int HIHDCPBDGDB)
	{
		if (NDLPBGGFIIO.HJNBMOAKBCH())
		{
			return false;
		}
		if (MainPage == null)
		{
			return false;
		}
		if (MainPage != null && MainPage.CNHFFANOGKF())
		{
			return false;
		}
		return PJMNDLBALJK.NDHADJJPAMN(JINOKPDFADM, HIHDCPBDGDB);
	}

	public override bool OEMJMBAPGAO()
	{
		return PJMNDLBALJK.OEMJMBAPGAO();
	}

	protected override void MHEJBBMLIGN()
	{
		JALABCANOGA.AFKAKMADGHJ();
	}

	public override bool MNCIHCNFOFJ()
	{
		return PJMNDLBALJK.MNCIHCNFOFJ();
	}

	public override bool OGELFBACAHG(Vector3 MJKKFAGFKPA)
	{
		if (NDLPBGGFIIO.HJNBMOAKBCH())
		{
			return false;
		}
		if (MainPage == null)
		{
			return false;
		}
		if (MainPage != null && MainPage.CNHFFANOGKF())
		{
			return false;
		}
		return PJMNDLBALJK.OGELFBACAHG(MJKKFAGFKPA);
	}

	public void BPJPIHBMKKP(Transform CKFNLEDBAAG, bool MJCHDMEICGH = false)
	{
		if (!(CKFNLEDBAAG == null))
		{
			PJMNDLBALJK.BPJPIHBMKKP(CKFNLEDBAAG, MJCHDMEICGH);
		}
	}

	protected override void FCNJILPJJJP()
	{
		PJMNDLBALJK.OOFJEIMNNFE();
		PJMNDLBALJK.FCNJILPJJJP();
	}

	public bool FODGCMLGBBG()
	{
		if (!data.NeedScrollToBottom || bindScroll == null)
		{
			return false;
		}
		return ACIBCKBEFJB.LECJLDPOIPP(bindScroll, data.NeedScrollTolerance);
	}

	protected override void EAJPPNFGPKC()
	{
		PJMNDLBALJK.EAJPPNFGPKC();
	}

	protected override void HPFBKDLFPIF()
	{
		PJMNDLBALJK.HPFBKDLFPIF();
		PJMNDLBALJK.OOFJEIMNNFE();
	}

	protected override void FAGHHFMMNLH()
	{
		if (data == null)
		{
			data = new NavGridData();
		}
		if (data.scrollRect == null)
		{
			data.scrollRect = bindScroll;
			if (data.scrollRect == null)
			{
				data.scrollRect = GetComponent<ScrollRect>();
			}
		}
		if (JALABCANOGA == null)
		{
			JALABCANOGA = OFKLLILEOND.GCDFEMFLFAL(this);
			JALABCANOGA.LPGHBBNLIFA(this);
		}
	}

	protected override void PMMCMFCDMEI()
	{
		base.PMMCMFCDMEI();
		PJMNDLBALJK.PMMCMFCDMEI();
	}

	public override bool NMHODFCCHHF()
	{
		return PJMNDLBALJK.NMHODFCCHHF();
	}

	protected override bool MOELLDJAFMN()
	{
		return PJMNDLBALJK.MOELLDJAFMN();
	}

	public override bool CIOHBKBLNPK(MonoBehaviour MMMFCJKPJBP, int JINOKPDFADM, int HIHDCPBDGDB)
	{
		return PJMNDLBALJK.CIOHBKBLNPK(MMMFCJKPJBP, JINOKPDFADM, HIHDCPBDGDB);
	}

	public void GNHICEIEJMP(object OIAPNLFMIFI)
	{
		PJMNDLBALJK.GNHICEIEJMP(OIAPNLFMIFI);
	}

	public override void HPLJKFPDDLE(object OIAPNLFMIFI, bool MJCHDMEICGH = false)
	{
		PJMNDLBALJK.HPLJKFPDDLE(OIAPNLFMIFI, MJCHDMEICGH);
	}

	public LoopGridViewItem OGDIFOLALLN()
	{
		return PJMNDLBALJK.OGDIFOLALLN();
	}

	public override void EBIKHOOHOCH(bool EECHJBEKAJE = true)
	{
		if (NCLIFGJMABN.KMAGMOFBKMM())
		{
			PJMNDLBALJK.EBIKHOOHOCH(EECHJBEKAJE);
		}
	}
}
