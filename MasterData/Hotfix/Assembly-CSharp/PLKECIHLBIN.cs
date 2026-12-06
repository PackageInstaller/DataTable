using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PLKECIHLBIN
{
	public class BHAPJBELFAJ
	{
		public uint NLCEOGLCJCH;

		public bool AFGJDJJPBKG;

		public Sprite GPCAEFFCAME;

		public string MOLMKCBPIAH;

		public string NGKDJOAJPGD;

		public BHAPJBELFAJ()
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
	}

	public static Color ENHEPDINHNM = BJELBPNBMGF.JPDCCPKBBJJ("84817A");

	public static Color JEJBOFDJGAP = BJELBPNBMGF.JPDCCPKBBJJ("E1DFD3");

	[CompilerGenerated]
	private readonly GameObject IBABLGDFIFO__BackingField;

	private BHAPJBELFAJ NEEBPPIPBBP;

	private HLDELJMLCGD DHLLEHIOHMO;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform HEFALGDLDIJ;

	private ScrollListChild BPBNPJJHEKA;

	private RectTransform IDMBNCCPCAP;

	private Text BALPIFAECBK;

	public GameObject MLLNNPOCEDM
	{
		[CompilerGenerated]
		get
		{
			return IBABLGDFIFO__BackingField;
		}
	}

	public PLKECIHLBIN(Transform IIHMKDNGOAA)
	{
		IBABLGDFIFO__BackingField = IIHMKDNGOAA.gameObject;
		CABFAEFNFJI();
	}

	public void PKBKGFGNFBL(BHAPJBELFAJ DMLAAAJAFLL)
	{
		NEEBPPIPBBP = DMLAAAJAFLL;
		HEFALGDLDIJ.gameObject.SetActive(NEEBPPIPBBP.NLCEOGLCJCH == 0);
		IDMBNCCPCAP.gameObject.SetActive(NEEBPPIPBBP.NLCEOGLCJCH == 1);
		if (NEEBPPIPBBP.NLCEOGLCJCH == 0)
		{
			if (DHLLEHIOHMO == null)
			{
				BPBNPJJHEKA.PNIJEOPHBEE();
				Transform iIHMKDNGOAA = BPBNPJJHEKA.JBJILGPFMHJ();
				DHLLEHIOHMO = new HLDELJMLCGD(iIHMKDNGOAA);
			}
			DHLLEHIOHMO.PKBKGFGNFBL(DMLAAAJAFLL);
		}
		else
		{
			BALPIFAECBK.text = NEEBPPIPBBP.NGKDJOAJPGD;
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		HEFALGDLDIJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Speaker");
		BPBNPJJHEKA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild");
		IDMBNCCPCAP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Aside");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
	}

	public void FGCBHAOMAMA(bool BAMHCGEIMLO)
	{
		VerticalLayoutGroup component = BALPIFAECBK.transform.parent.GetComponent<VerticalLayoutGroup>();
		if (!(component == null))
		{
			component.childAlignment = (BAMHCGEIMLO ? TextAnchor.MiddleCenter : TextAnchor.UpperLeft);
		}
	}

	public void IOPCJKIJNOL(bool MBDGOKCACLG)
	{
		if (NEEBPPIPBBP != null)
		{
			BALPIFAECBK.color = (MBDGOKCACLG ? ENHEPDINHNM : JEJBOFDJGAP);
			DHLLEHIOHMO?.PNEEPLALPDA(MBDGOKCACLG);
		}
	}
}
