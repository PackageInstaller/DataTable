using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AKLBDCPCEBK : JJJIPEBLKII
{
	public ScrollListChild BCOHOPEGAKM;

	public LuaBindingNew GHJPFIFLAAE;

	public LuaBindingNew FJIJHIHLDEA;

	public Transform NLNFPGCCLNB;

	public RectTransform POBCDCMOKCN;

	public RectTransform MINHDGPHJGC;

	public RectTransform OFMBPPGNLDD;

	public VirtualListEx OMJDIKADBPJ;

	public SmoothMask FFFOGBPJLBP;

	public ScrollListChild KNNJBABJPCL;

	private Transform CABBLGPNCBJ;

	private Text CIONBIDELHB;

	public Animator MDGHBPNAAEA;

	public void DFAJOCDCDOH(string IHIJNGMLPPK)
	{
		AGAKLCLLJEN.MEGBENKDIPG(CIONBIDELHB, IHIJNGMLPPK);
	}

	public void GMHLAAFMGDN()
	{
		if (CABBLGPNCBJ == null)
		{
			CABBLGPNCBJ = KNNJBABJPCL.JBJILGPFMHJ();
			CIONBIDELHB = CABBLGPNCBJ.LMJLCJPLEBA("Text_Tip")?.GetComponent<Text>();
			MDGHBPNAAEA = CABBLGPNCBJ.GetComponent<Animator>();
		}
	}

	public void HNLHJGAMCDG(bool IDJOLHPECMD)
	{
		AGAKLCLLJEN.FPNPPHIPMGF(KNNJBABJPCL, IDJOLHPECMD);
	}

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		JFECKPKINIC.DEEGNNPPAOH<ScrollListChild>("mTran_InteractiveItemRoot", out BCOHOPEGAKM);
		JFECKPKINIC.DEEGNNPPAOH<LuaBindingNew>("mTran_InteractiveRoot", out GHJPFIFLAAE);
		FJIJHIHLDEA = GHJPFIFLAAE;
		JFECKPKINIC.DEEGNNPPAOH<Transform>("mTran_Pool", out NLNFPGCCLNB);
		JFECKPKINIC.DEEGNNPPAOH<VirtualListEx>("mVir_InteractiveUI", out OMJDIKADBPJ);
		JFECKPKINIC.DEEGNNPPAOH<ScrollListChild>("mTran_NameRoot", out var LFMBGFBHEBI);
		OFMBPPGNLDD = LFMBGFBHEBI.AJCPPGBMDJO();
		JFECKPKINIC.DEEGNNPPAOH<RectTransform>("mTrans_InterTipRoot", out POBCDCMOKCN);
		JFECKPKINIC.DEEGNNPPAOH<RectTransform>("mTran_PickTips", out MINHDGPHJGC);
		FFFOGBPJLBP = FJIJHIHLDEA.GMBACJEEACH<SmoothMask>("mMask_Bar");
		JFECKPKINIC.DEEGNNPPAOH<ScrollListChild>("mChild_InterTipRoot", out KNNJBABJPCL);
	}
}
