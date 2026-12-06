using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PMJDGNNOPJC : JJJIPEBLKII
{
	public LuaBindingNew ICDBDGDHGAN;

	public Animator IIELBLPBLKC;

	public RectTransform PENLBNBEAFF;

	public RectTransform KKKKKOFKBMB;

	public Button COGODCCAHMB;

	public Button BFNNLKCMBJO;

	public Button MMCNCAJGGFC;

	public RectTransform FKAKPMPGFPF;

	public Text OILDEEEJKKC;

	public Animation POKMALJEKNG;

	public Text EPGNJBNKLJN;

	public Animator CIPNNOHNONP;

	public Text OBJDMLFJKOF;

	public RectTransform NBLOBOFEBJP;

	public Button IEHFBMPHFCN;

	public Button DHFOACIDNLM;

	public RectTransform LLEGPPHIECG;

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		JFECKPKINIC.DEEGNNPPAOH<RectTransform>("mTran_CarState", out var LFMBGFBHEBI);
		GameObject jKMODABLHPC = AGAKLCLLJEN.KELFAFLJCMA(AGAKLCLLJEN.HFDJAMHIMAA<ScrollListChild>(LFMBGFBHEBI).childItem.gameObject, LFMBGFBHEBI);
		ICDBDGDHGAN = AGAKLCLLJEN.HFDJAMHIMAA<LuaBindingNew>(jKMODABLHPC);
		ICDBDGDHGAN.DEEGNNPPAOH<Animator>("mAni_Root", out IIELBLPBLKC);
		ICDBDGDHGAN.DEEGNNPPAOH<RectTransform>("mTran_OverloadBarItem", out PENLBNBEAFF);
		ICDBDGDHGAN.DEEGNNPPAOH<RectTransform>("mTran_OverloadBarRoot", out KKKKKOFKBMB);
		ICDBDGDHGAN.DEEGNNPPAOH<Button>("mBtn_Switch", out COGODCCAHMB);
		ICDBDGDHGAN.DEEGNNPPAOH<Button>("mBtn_Repository", out BFNNLKCMBJO);
		ICDBDGDHGAN.DEEGNNPPAOH<Button>("mBtn_Backward", out MMCNCAJGGFC);
		ICDBDGDHGAN.DEEGNNPPAOH<RectTransform>("mTran_WarnTip", out FKAKPMPGFPF);
		ICDBDGDHGAN.DEEGNNPPAOH<Text>("mText_Add", out OILDEEEJKKC);
		ICDBDGDHGAN.DEEGNNPPAOH<Animation>("mAni_Add", out POKMALJEKNG);
		ICDBDGDHGAN.DEEGNNPPAOH<Text>("mText_StateName", out EPGNJBNKLJN);
		ICDBDGDHGAN.DEEGNNPPAOH<Animator>("mAni_Backward", out CIPNNOHNONP);
		ICDBDGDHGAN.DEEGNNPPAOH<Text>("mTxt_OverloadCD", out OBJDMLFJKOF);
		ICDBDGDHGAN.DEEGNNPPAOH<RectTransform>("mTran_RunLoop", out NBLOBOFEBJP);
		ICDBDGDHGAN.DEEGNNPPAOH<Button>("mBtnBackward_PC", out IEHFBMPHFCN, GFNKLLBLKLK: false);
		ICDBDGDHGAN.DEEGNNPPAOH<Button>("mBtnSwitch_PC", out DHFOACIDNLM, GFNKLLBLKLK: false);
		AGAKLCLLJEN.DEEGNNPPAOH<RectTransform>(JFECKPKINIC, "mGrpCarrierProgress", out LLEGPPHIECG);
	}
}
