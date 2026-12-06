using System;
using System.Collections.Generic;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LDMENBGKIJH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class IELKILNPLGN
	{
		public uint HFECNFHCGGM;

		public uint PLOJGEPEHHL;

		public bool BBLMCHADOPG;

		public IELKILNPLGN()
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

	public class OBLFBAJCNJF
	{
		public List<IELKILNPLGN> CDLGLPAMBLK;

		public bool NAKOOJHAIBA;

		public string IHCJFLMFEPO = string.Empty;

		public Action BCCJGGAOEBJ;
	}

	private OBLFBAJCNJF GCEMMBPAAFA;

	private readonly List<IELKILNPLGN> MJBEIBBKNIN = new List<IELKILNPLGN>();

	private readonly List<CBCGPNPIKAL> ILGGFPCLDGM = new List<CBCGPNPIKAL>();

	private readonly Dictionary<CBCGPNPIKAL, IELKILNPLGN> OEDJAIAEONJ = new Dictionary<CBCGPNPIKAL, IELKILNPLGN>();

	private GJLLHNIDDDH LBKKHGLGIPH;

	private RectTransform HOKEMLLEGDJ;

	private float EFIOFGODJLE;

	private const float PBDPBBMNIDO = 0.5f;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Text PNDCIAEAIHM;

	private RectTransform HBJOOEGJGMF;

	private RectTransform JFIJGBDJFNL;

	private Text DOAJLEEHMAH;

	private ScrollListChild AABKHJJJHIK;

	private ScrollListChild JLFJIOMAGMH;

	private SuperGridScrollerController DGCPPIEOFKP;

	private Text MDPHBEDHNFI;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(2005041);
		AGAKLCLLJEN.IBMAIAPBOFM(GDAFPBPJKPG, PMFPKGHKKNI);
		DGCPPIEOFKP.FNDPOPNPFMI = GKLOCCJHCMN;
		DGCPPIEOFKP.PLPAJEHLGFB = LHHHPBKIBJF;
		DGCPPIEOFKP.BONEDDNPILJ += BONEDDNPILJ;
		PKBKGFGNFBL(GCEMMBPAAFA ?? (MMCIMBBDCPD.CEGOMBCLFEM as OBLFBAJCNJF));
	}

	private void EGKBLNBLLPO()
	{
		LBKKHGLGIPH?.AGHHMENBCAK(IDJOLHPECMD: false);
		HOKEMLLEGDJ = null;
		JLFJIOMAGMH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
	}

	protected override void FALCDMCOLAO()
	{
		Action action = GCEMMBPAAFA?.BCCJGGAOEBJ;
		AGAKLCLLJEN.IHDPIKDLLLP(GDAFPBPJKPG, PMFPKGHKKNI);
		DGCPPIEOFKP.BONEDDNPILJ -= BONEDDNPILJ;
		DGCPPIEOFKP.FNDPOPNPFMI = null;
		DGCPPIEOFKP.PLPAJEHLGFB = null;
		foreach (CBCGPNPIKAL item in ILGGFPCLDGM)
		{
			item.BLIEONLPDPM(null);
		}
		ILGGFPCLDGM.Clear();
		OEDJAIAEONJ.Clear();
		MJBEIBBKNIN.Clear();
		LBKKHGLGIPH?.MHEEICBDOEE();
		LBKKHGLGIPH = null;
		HOKEMLLEGDJ = null;
		JLFJIOMAGMH.PNIJEOPHBEE();
		GCEMMBPAAFA = null;
		EBPOFLJGDIC = null;
		base.FALCDMCOLAO();
		action?.Invoke();
	}

	private void PMFPKGHKKNI()
	{
		if (!BDMIKEEGEHP && !(Time.unscaledTime < EFIOFGODJLE))
		{
			if (HOKEMLLEGDJ != null)
			{
				EGKBLNBLLPO();
			}
			else
			{
				OBBAHOMKLNP();
			}
		}
	}

	public void PKBKGFGNFBL(OBLFBAJCNJF DMLAAAJAFLL)
	{
		GCEMMBPAAFA = DMLAAAJAFLL ?? new OBLFBAJCNJF();
		MJBEIBBKNIN.Clear();
		if (GCEMMBPAAFA.CDLGLPAMBLK != null)
		{
			foreach (IELKILNPLGN item in GCEMMBPAAFA.CDLGLPAMBLK)
			{
				if (item != null && item.HFECNFHCGGM != 0 && item.PLOJGEPEHHL != 0)
				{
					MJBEIBBKNIN.Add(item);
				}
			}
		}
		if (EBPOFLJGDIC != null)
		{
			IPPHGLHMOEI();
		}
	}

	public LDMENBGKIJH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		EFIOFGODJLE = Time.unscaledTime + 0.5f;
	}

	private void GKLOCCJHCMN(LoopGridViewItem BPNAMLNEDMJ)
	{
		CBCGPNPIKAL cBCGPNPIKAL = new CBCGPNPIKAL(BPNAMLNEDMJ.transform);
		cBCGPNPIKAL.BLIEONLPDPM(FKKHFNPNKLA);
		BPNAMLNEDMJ.DMLAAAJAFLL = cBCGPNPIKAL;
		ILGGFPCLDGM.Add(cBCGPNPIKAL);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		PNDCIAEAIHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tip");
		HBJOOEGJGMF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCompose");
		JFIJGBDJFNL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BPLv");
		DOAJLEEHMAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextDes");
		AABKHJJJHIK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpWeaponProps");
		JLFJIOMAGMH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItemProps");
		DGCPPIEOFKP = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpItemList");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
	}

	private void FKKHFNPNKLA(CBCGPNPIKAL OIAPNLFMIFI)
	{
		if (BDMIKEEGEHP || !OEDJAIAEONJ.TryGetValue(OIAPNLFMIFI, out var value))
		{
			return;
		}
		if (LBKKHGLGIPH == null)
		{
			RectTransform rectTransform = JLFJIOMAGMH.transform as RectTransform;
			VerticalLayoutGroup component = rectTransform.GetComponent<VerticalLayoutGroup>();
			if (component != null)
			{
				component.enabled = false;
			}
			ContentSizeFitter component2 = rectTransform.GetComponent<ContentSizeFitter>();
			if (component2 != null)
			{
				component2.enabled = false;
			}
			RectTransform rectTransform2 = JLFJIOMAGMH.JBJILGPFMHJ() as RectTransform;
			Vector2 anchorMin = (rectTransform2.anchorMax = new Vector2(0.5f, 0.5f));
			rectTransform2.anchorMin = anchorMin;
			rectTransform2.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, rectTransform.rect.width);
			LBKKHGLGIPH = new GJLLHNIDDDH(rectTransform2);
			LBKKHGLGIPH.FHDOCAGAKBK(IKJOHEINOBO: false);
			LBKKHGLGIPH.NKLKOPNMBPJ(IKJOHEINOBO: false);
			LBKKHGLGIPH.NAOMPDDNLFK(EGKBLNBLLPO);
			LBKKHGLGIPH.KDFGIBAMGCN(BNOLMELDINH);
		}
		HOKEMLLEGDJ = OIAPNLFMIFI.IIOABMACGMK as RectTransform;
		JLFJIOMAGMH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		uint hFECNFHCGGM = value.HFECNFHCGGM;
		int iNBEPFFJIJG = (int)Math.Min(value.PLOJGEPEHHL, 2147483647u);
		int num = HIHIFAFGBPG.ABHIINOGDJE(hFECNFHCGGM);
		HIHIFAFGBPG nHLEBPEOJLC = new HIHIFAFGBPG(hFECNFHCGGM, iNBEPFFJIJG, 0L, -1, 0, num, num, 0, 0, 0, MDGMOALONOI: false, 0u, 0uL);
		LBKKHGLGIPH.AGBIEHDPONB(new EEMEEGIEHAE(nHLEBPEOJLC), null);
		BNOLMELDINH();
	}

	private void IPPHGLHMOEI()
	{
		EGKBLNBLLPO();
		OEDJAIAEONJ.Clear();
		HBJOOEGJGMF.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		JFIJGBDJFNL.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		AABKHJJJHIK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		DOAJLEEHMAH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		PNDCIAEAIHM.text = GCEMMBPAAFA.IHCJFLMFEPO ?? string.Empty;
		PNDCIAEAIHM.gameObject.JMHGAPHAOEO(GCEMMBPAAFA.NAKOOJHAIBA);
		DGCPPIEOFKP.FHFAPLPACHG(MJBEIBBKNIN.Count);
		DGCPPIEOFKP.ACJOBJIEFBO();
		DGCPPIEOFKP.OOBMAFNFHCM();
	}

	protected override void JGJOPCJFIDH()
	{
		PMFPKGHKKNI();
	}

	private void BONEDDNPILJ(PointerEventData IKDKPBFGCLO)
	{
		EGKBLNBLLPO();
	}

	private void LHHHPBKIBJF(int JFDBEBMJNEE, LoopGridViewItem BPNAMLNEDMJ)
	{
		CBCGPNPIKAL cBCGPNPIKAL = BPNAMLNEDMJ.DMLAAAJAFLL as CBCGPNPIKAL;
		IELKILNPLGN iELKILNPLGN = MJBEIBBKNIN.get_Item(JFDBEBMJNEE);
		cBCGPNPIKAL.PKBKGFGNFBL(iELKILNPLGN.HFECNFHCGGM, iELKILNPLGN.PLOJGEPEHHL);
		cBCGPNPIKAL.EMEKLHGJJBL(iELKILNPLGN.BBLMCHADOPG);
		OEDJAIAEONJ.set_Item(cBCGPNPIKAL, iELKILNPLGN);
	}

	private void BNOLMELDINH()
	{
		if (LBKKHGLGIPH != null && HOKEMLLEGDJ != null)
		{
			LOONBGNPPGE.BMPKMJAHGJB(LBKKHGLGIPH.EDICDGJFIHB(), HOKEMLLEGDJ);
		}
	}
}
