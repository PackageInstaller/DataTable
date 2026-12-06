using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CNKCGIBKPIK
{
	private static readonly int OBIJECNIPDF = Animator.StringToHash("UnLock");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator PLFNHEGCNCP;

	private Text JDHONFBEKIM;

	private Text BMIBOPANLAG;

	public CNKCGIBKPIK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void ABAGOKIGIEJ(uint JJDBINEHHEK)
	{
		PBOAHFAGLBP dataById = LKPKEOCIFAI.AJHIBKPAOCD.GetDataById(JJDBINEHHEK);
		JDHONFBEKIM.text = HOMJKCMHFCE.OEFJKLGKDEC(590005, JJDBINEHHEK);
		BMIBOPANLAG.text = dataById.GOLBJICPKEE.ToString();
	}

	public void LPPAJJGAGKC(bool FKKNGOKHIFF)
	{
		PLFNHEGCNCP.SetBool(OBIJECNIPDF, FKKNGOKHIFF);
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PLFNHEGCNCP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_State");
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level");
		BMIBOPANLAG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PointNum");
	}
}
