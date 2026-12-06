using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FKAOHDDCHBP : JJJIPEBLKII
{
	public LuaBindingNew LMLIEHHLBLI;

	public GFButton CPJGKABONAH;

	public GFButton HNIKMGDBOJP;

	public GFButton KOAFIKLDLFD;

	public GFButton OIGMNCDGCGA;

	public Animator HMEJCEFKKLK;

	public ScrollListChild JLNFDENHDOH;

	public ScrollListChild HOBOMKIONOH;

	public ScrollRect KDBHNGBJGIM;

	public RectTransform BJDEIGLIIDB;

	public Animator IIELBLPBLKC;

	public Animator MCGOCMEMHIG;

	public Text MFCKKAOJNPK;

	public RectTransform CMOAPKOFBGB;

	public Text FMOMJMIGKPL;

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		JFECKPKINIC.DEEGNNPPAOH<Button>("mBtn_Aim", out var LFMBGFBHEBI);
		MCGOCMEMHIG = AGAKLCLLJEN.HFDJAMHIMAA<Animator>(LFMBGFBHEBI.gameObject);
		JFECKPKINIC.DEEGNNPPAOH<Animator>("mAni_Root", out IIELBLPBLKC);
		JFECKPKINIC.DEEGNNPPAOH<LuaBindingNew>("mBind_AimUI", out LMLIEHHLBLI);
		LMLIEHHLBLI.DEEGNNPPAOH<GFButton>("mBtn_BtnCancelAim", out CPJGKABONAH);
		LMLIEHHLBLI.DEEGNNPPAOH<GFButton>("mBtn_BtnConfirmAttack", out HNIKMGDBOJP);
		LMLIEHHLBLI.DEEGNNPPAOH<GFButton>("mBtn_BtnLeft", out KOAFIKLDLFD);
		LMLIEHHLBLI.DEEGNNPPAOH<GFButton>("mBtn_BtnRight", out OIGMNCDGCGA);
		LMLIEHHLBLI.DEEGNNPPAOH<Animator>("mAni_AimRoot", out HMEJCEFKKLK);
		LMLIEHHLBLI.DEEGNNPPAOH<ScrollListChild>("mTran_TargetRoot", out JLNFDENHDOH);
		LMLIEHHLBLI.DEEGNNPPAOH<ScrollListChild>("mTran_AttackRoot", out HOBOMKIONOH);
		LMLIEHHLBLI.DEEGNNPPAOH<Text>("mText_Countdown", out MFCKKAOJNPK);
		JFECKPKINIC.DEEGNNPPAOH<RectTransform>("mGrpAttackList", out CMOAPKOFBGB);
		JFECKPKINIC.DEEGNNPPAOH<Text>("mTextAttack", out FMOMJMIGKPL);
		JFECKPKINIC.DEEGNNPPAOH<RectTransform>("mTran_MainUI", out BJDEIGLIIDB);
		LMLIEHHLBLI.DEEGNNPPAOH<ScrollRect>("mScrollRect_Target", out KDBHNGBJGIM);
	}
}
